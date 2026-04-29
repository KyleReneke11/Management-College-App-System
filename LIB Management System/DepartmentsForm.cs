using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Drawing;
using System.Drawing.Printing;

namespace LIB_Management_System
{
    public partial class DepartmentsForm : Form
    {
        private Bitmap? bitmap;
        private DataTable originalData;

        public DepartmentsForm()
        {
            InitializeComponent();
        }

        // VIEW (Load Data)
        private void btnView_Click(object sender, EventArgs e)
        {
            LoadDepartments();
        }

        private void LoadDepartments()
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "SELECT * FROM Department";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                originalData = dt.Copy();
                dgvDepartments.DataSource = dt;
                txtSearch.Clear();
            }
        }

        // ADD
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "INSERT INTO Department (DepartmentID, DepartmentName, Building) VALUES (@id, @name, @building)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", txtDepartmentID.Text);
                cmd.Parameters.AddWithValue("@name", txtDepartmentName.Text);
                cmd.Parameters.AddWithValue("@building", txtBuilding.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                // Send notification email automatically
                EmailService.SendDepartmentNotification("kyle11jan@gmail.com", txtDepartmentName.Text, txtBuilding.Text);

                MessageBox.Show("Department Added & Notification Email Sent!");
                LoadDepartments();
            }
        }

        // UPDATE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "UPDATE Department SET DepartmentName=@name WHERE DepartmentID=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", txtDepartmentName.Text);
                cmd.Parameters.AddWithValue("@id", txtDepartmentID.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Department Updated");
                LoadDepartments();
            }
        }

        // DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "DELETE FROM Department WHERE DepartmentID=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", txtDepartmentID.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Department Deleted");
                LoadDepartments();
            }
        }

        // CLICK ROW → FILL TEXTBOXES
        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    // headers
                    for (int i = 0; i < dgvDepartments.Columns.Count; i++)
                    {
                        sw.Write(dgvDepartments.Columns[i].HeaderText);
                        if (i < dgvDepartments.Columns.Count - 1)
                            sw.Write(",");
                    }
                    sw.WriteLine();

                    // rows
                    foreach (DataGridViewRow row in dgvDepartments.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dgvDepartments.Columns.Count; i++)
                            {
                                sw.Write(row.Cells[i].Value?.ToString());
                                if (i < dgvDepartments.Columns.Count - 1)
                                    sw.Write(",");
                            }
                            sw.WriteLine();
                        }
                    }
                }

                MessageBox.Show("Exported successfully!");
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            int height = dgvDepartments.Height;
            dgvDepartments.Height = dgvDepartments.RowCount * dgvDepartments.RowTemplate.Height;

            bitmap = new Bitmap(dgvDepartments.Width, dgvDepartments.Height);
            dgvDepartments.DrawToBitmap(bitmap, new Rectangle(0, 0, dgvDepartments.Width, dgvDepartments.Height));

            dgvDepartments.Height = height;

            PrintDocument pd = new PrintDocument();
            pd.PrintPage += Pd_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = pd;
            preview.ShowDialog();
        }

        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (bitmap != null)
            {
                e.Graphics.DrawImage(bitmap, 0, 0);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterData();
        }

        private void FilterData()
        {
            if (originalData == null || originalData.Rows.Count == 0)
                return;

            string searchText = txtSearch.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                dgvDepartments.DataSource = originalData.Copy();
                return;
            }

            DataTable filteredData = originalData.Clone();

            foreach (DataRow row in originalData.Rows)
            {
                bool matchFound = false;
                foreach (DataColumn column in originalData.Columns)
                {
                    if (row[column].ToString().ToLower().Contains(searchText))
                    {
                        matchFound = true;
                        break;
                    }
                }

                if (matchFound)
                {
                    filteredData.ImportRow(row);
                }
            }

            dgvDepartments.DataSource = filteredData;
        }
    }
}

