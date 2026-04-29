using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Drawing;
using System.Drawing.Printing;

namespace LIB_Management_System
{
    public partial class StudentsForm : Form
    {
        private Bitmap? bitmap;
        private DataTable originalData;

        public StudentsForm()
        {
            InitializeComponent();
        }

        // VIEW
        private void btnView_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents()
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "SELECT * FROM Student";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                originalData = dt.Copy();
                dgvStudents.DataSource = dt;
                txtSearch.Clear();
            }
        }

        // ADD
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "INSERT INTO Student (StudentID, FirstName, LastName, Age, CourseName) VALUES (@id, @fname, @lname, @age, @course)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", txtStudentID.Text);
                cmd.Parameters.AddWithValue("@fname", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@lname", txtLastName.Text);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);
                cmd.Parameters.AddWithValue("@course", txtCourseName.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                // Send welcome email automatically to admin
                string fullName = txtFirstName.Text + " " + txtLastName.Text;
                string studentEmail = txtStudentID.Text + "@student.lib.edu"; // Generate email from ID
                EmailService.SendStudentWelcomeEmail(studentEmail, fullName, txtStudentID.Text);

                MessageBox.Show("Student Added & Welcome Email Sent to Admin!");
                LoadStudents();
            }
        }

        // UPDATE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = @"UPDATE Student 
                                 SET FirstName=@fname, 
                                     LastName=@lname, 
                                     Age=@age, 
                                     CourseName=@course 
                                 WHERE StudentID=@id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@fname", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@lname", txtLastName.Text);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);
                cmd.Parameters.AddWithValue("@course", txtCourseName.Text);
                cmd.Parameters.AddWithValue("@id", txtStudentID.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Student Updated");
                LoadStudents();
            }
        }

        // DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "DELETE FROM Student WHERE StudentID=@id";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", txtStudentID.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Student Deleted");
                LoadStudents();
            }
        }

        // CLICK ROW
        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

                txtStudentID.Text = row.Cells["StudentID"].Value.ToString();
                txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();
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
                    for (int i = 0; i < dgvStudents.Columns.Count; i++)
                    {
                        sw.Write(dgvStudents.Columns[i].HeaderText);
                        if (i < dgvStudents.Columns.Count - 1)
                            sw.Write(",");
                    }
                    sw.WriteLine();

                    foreach (DataGridViewRow row in dgvStudents.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dgvStudents.Columns.Count; i++)
                            {
                                sw.Write(row.Cells[i].Value?.ToString());
                                if (i < dgvStudents.Columns.Count - 1)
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
            int height = dgvStudents.Height;
            dgvStudents.Height = dgvStudents.RowCount * dgvStudents.RowTemplate.Height;

            bitmap = new Bitmap(dgvStudents.Width, dgvStudents.Height);
            dgvStudents.DrawToBitmap(bitmap, new Rectangle(0, 0, dgvStudents.Width, dgvStudents.Height));

            dgvStudents.Height = height;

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
                dgvStudents.DataSource = originalData.Copy();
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

            dgvStudents.DataSource = filteredData;
        }
    }
}