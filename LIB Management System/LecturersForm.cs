using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Drawing;
using System.Drawing.Printing;

namespace LIB_Management_System
{
    public partial class LecturersForm : Form
    {
        private Bitmap? bitmap;
        private DataTable originalData;

        public LecturersForm()
        {
            InitializeComponent();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadLecturers();
        }

        private void LoadLecturers()
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "SELECT * FROM Lecturer";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                originalData = dt.Copy();
                dgvLecturers.DataSource = dt;
                txtSearch.Clear();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "INSERT INTO Lecturer (LecturerID, FirstName, LastName, Salary, DepartmentName) VALUES (@id, @fname, @lname, @salary, @department)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", txtLecturerID.Text);
                cmd.Parameters.AddWithValue("@fname", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@lname", txtLastName.Text);
                cmd.Parameters.AddWithValue("@salary", txtSalary.Text);
                cmd.Parameters.AddWithValue("@department", txtDepartmentName.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                // Send welcome email automatically to admin
                string fullName = txtFirstName.Text + " " + txtLastName.Text;
                string lecturerEmail = txtLecturerID.Text + "@lecturer.lib.edu"; // Generate email from ID
                EmailService.SendLecturerWelcomeEmail(lecturerEmail, fullName, txtLecturerID.Text);

                MessageBox.Show("Lecturer Added & Welcome Email Sent to Admin!");
                LoadLecturers();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = @"UPDATE Lecturer 
                                 SET FirstName=@fname, 
                                     LastName=@lname, 
                                     Salary=@salary, 
                                     DepartmentName=@department 
                                 WHERE LecturerID=@id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@fname", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@lname", txtLastName.Text);
                cmd.Parameters.AddWithValue("@salary", txtSalary.Text);
                cmd.Parameters.AddWithValue("@department", txtDepartmentName.Text);
                cmd.Parameters.AddWithValue("@id", txtLecturerID.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Lecturer Updated");
                LoadLecturers();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "DELETE FROM Lecturer WHERE LecturerID=@id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", txtLecturerID.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Lecturer Deleted");
                LoadLecturers();
            }
        }

        private void dgvLecturers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLecturers.Rows[e.RowIndex];

                txtLecturerID.Text = row.Cells["LecturerID"].Value.ToString();
                txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
                txtSalary.Text = row.Cells["Salary"].Value.ToString();
                txtDepartmentName.Text = row.Cells["DepartmentName"].Value.ToString();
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
                    for (int i = 0; i < dgvLecturers.Columns.Count; i++)
                    {
                        sw.Write(dgvLecturers.Columns[i].HeaderText);
                        if (i < dgvLecturers.Columns.Count - 1)
                            sw.Write(",");
                    }
                    sw.WriteLine();

                    foreach (DataGridViewRow row in dgvLecturers.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dgvLecturers.Columns.Count; i++)
                            {
                                sw.Write(row.Cells[i].Value?.ToString());
                                if (i < dgvLecturers.Columns.Count - 1)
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
            int height = dgvLecturers.Height;
            dgvLecturers.Height = dgvLecturers.RowCount * dgvLecturers.RowTemplate.Height;

            bitmap = new Bitmap(dgvLecturers.Width, dgvLecturers.Height);
            dgvLecturers.DrawToBitmap(bitmap, new Rectangle(0, 0, dgvLecturers.Width, dgvLecturers.Height));

            dgvLecturers.Height = height;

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
                dgvLecturers.DataSource = originalData.Copy();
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

            dgvLecturers.DataSource = filteredData;
        }
    }
}
