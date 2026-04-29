using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Drawing;
using System.Drawing.Printing;

namespace LIB_Management_System
{
    public partial class CoursesForm : Form
    {
        private Bitmap? bitmap;
        private DataTable originalData;

        public CoursesForm()
        {
            InitializeComponent();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadCourses();
        }

        private void LoadCourses()
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "SELECT * FROM Course";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                originalData = dt.Copy();
                dgvCourses.DataSource = dt;
                txtSearch.Clear();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "INSERT INTO Course (CourseID, CourseName, DurationYears, DepartmentID) VALUES (@id, @name, @duration, @departmentid)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", txtCourseID.Text);
                cmd.Parameters.AddWithValue("@name", txtCourseName.Text);
                cmd.Parameters.AddWithValue("@duration", txtDurationYears.Text);
                cmd.Parameters.AddWithValue("@departmentid", txtDepartmentID.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                // Send notification email automatically
                EmailService.SendCourseNotification("kyle11jan@gmail.com", txtCourseName.Text, "Lecturer", txtDurationYears.Text);

                MessageBox.Show("Course Added & Notification Email Sent!");
                LoadCourses();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "UPDATE Course SET CourseName=@name, DurationYears=@duration, DepartmentID=@departmentid WHERE CourseID=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", txtCourseName.Text);
                cmd.Parameters.AddWithValue("@duration", txtDurationYears.Text);
                cmd.Parameters.AddWithValue("@departmentid", txtDepartmentID.Text);
                cmd.Parameters.AddWithValue("@id", txtCourseID.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Course Updated");
                LoadCourses();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "DELETE FROM Course WHERE CourseID=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", txtCourseID.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Course Deleted");
                LoadCourses();
            }
        }

        private void dgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCourses.Rows[e.RowIndex];

                txtCourseID.Text = row.Cells["CourseID"].Value.ToString();
                txtCourseName.Text = row.Cells["CourseName"].Value.ToString();
                txtDurationYears.Text = row.Cells["DurationYears"].Value.ToString();
                txtDepartmentID.Text = row.Cells["DepartmentID"].Value.ToString();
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
                    for (int i = 0; i < dgvCourses.Columns.Count; i++)
                    {
                        sw.Write(dgvCourses.Columns[i].HeaderText);
                        if (i < dgvCourses.Columns.Count - 1)
                            sw.Write(",");
                    }
                    sw.WriteLine();

                    foreach (DataGridViewRow row in dgvCourses.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dgvCourses.Columns.Count; i++)
                            {
                                sw.Write(row.Cells[i].Value?.ToString());
                                if (i < dgvCourses.Columns.Count - 1)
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
            int height = dgvCourses.Height;
            dgvCourses.Height = dgvCourses.RowCount * dgvCourses.RowTemplate.Height;

            bitmap = new Bitmap(dgvCourses.Width, dgvCourses.Height);
            dgvCourses.DrawToBitmap(bitmap, new Rectangle(0, 0, dgvCourses.Width, dgvCourses.Height));

            dgvCourses.Height = height;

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
                dgvCourses.DataSource = originalData.Copy();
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

            dgvCourses.DataSource = filteredData;
        }
    }
}