using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Drawing;
using System.Drawing.Printing;

namespace LIB_Management_System
{
    public partial class ModulesForm : Form
    {
        private Bitmap? bitmap;
        private DataTable originalData;

        public ModulesForm()
        {
            InitializeComponent();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadModules();
        }

        private void LoadModules()
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "SELECT * FROM Module";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                originalData = dt.Copy();
                dgvModules.DataSource = dt;
                txtSearch.Clear();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "INSERT INTO Module (ModuleID, ModuleName, Credits, CourseName) VALUES (@id, @name, @credits, @course)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", txtModuleID.Text);
                cmd.Parameters.AddWithValue("@name", txtModuleName.Text);
                cmd.Parameters.AddWithValue("@credits", txtCredits.Text);
                cmd.Parameters.AddWithValue("@course", txtCourseName.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                // Send notification email automatically
                EmailService.SendModuleNotification("kyle11jan@gmail.com", txtModuleName.Text, txtCredits.Text, txtCourseName.Text);

                MessageBox.Show("Module Added & Notification Email Sent!");
                LoadModules();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = @"UPDATE Module 
                                 SET ModuleName=@name, 
                                     Credits=@credits, 
                                     CourseName=@course 
                                 WHERE ModuleID=@id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", txtModuleName.Text);
                cmd.Parameters.AddWithValue("@credits", txtCredits.Text);
                cmd.Parameters.AddWithValue("@course", txtCourseName.Text);
                cmd.Parameters.AddWithValue("@id", txtModuleID.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Module Updated");
                LoadModules();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "DELETE FROM Module WHERE ModuleID=@id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", txtModuleID.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Module Deleted");
                LoadModules();
            }
        }

        private void dgvModules_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvModules.Rows[e.RowIndex];

                txtModuleID.Text = row.Cells["ModuleID"].Value.ToString();
                txtModuleName.Text = row.Cells["ModuleName"].Value.ToString();
                txtCredits.Text = row.Cells["Credits"].Value.ToString();
                txtCourseName.Text = row.Cells["CourseName"].Value.ToString();
            }
        }

        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    for (int i = 0; i < dgvModules.Columns.Count; i++)
                    {
                        sw.Write(dgvModules.Columns[i].HeaderText);
                        if (i < dgvModules.Columns.Count - 1)
                            sw.Write(",");
                    }
                    sw.WriteLine();

                    foreach (DataGridViewRow row in dgvModules.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dgvModules.Columns.Count; i++)
                            {
                                sw.Write(row.Cells[i].Value?.ToString());
                                if (i < dgvModules.Columns.Count - 1)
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
            int height = dgvModules.Height;
            dgvModules.Height = dgvModules.RowCount * dgvModules.RowTemplate.Height;

            bitmap = new Bitmap(dgvModules.Width, dgvModules.Height);
            dgvModules.DrawToBitmap(bitmap, new Rectangle(0, 0, dgvModules.Width, dgvModules.Height));

            dgvModules.Height = height;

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
                dgvModules.DataSource = originalData.Copy();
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

            dgvModules.DataSource = filteredData;
        }
    }
}
