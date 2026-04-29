using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LIB_Management_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CheckDatabaseConnection();
            CenterCards();
            this.Resize += Form1_Resize;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            CenterCards();
        }

        private void CenterCards()
        {
            // Card width and height
            int cardWidth = 400;
            int cardHeight = 200;
            int cardSpacing = 50;
            int topMargin = 275;

            // Calculate total width needed for 3 cards in a row
            int totalCardsWidth = (cardWidth * 3) + (cardSpacing * 2);

            // Calculate left position to center the cards
            int startX = (this.ClientSize.Width - totalCardsWidth) / 2;
            if (startX < 10) startX = 10; // Minimum margin

            // First row - 3 cards
            cardDepartments.Location = new Point(startX, topMargin);
            cardCourses.Location = new Point(startX + cardWidth + cardSpacing, topMargin);
            cardStudents.Location = new Point(startX + (cardWidth + cardSpacing) * 2, topMargin);

            // Second row - 2 cards (centered)
            int totalSecondRowWidth = (cardWidth * 2) + cardSpacing;
            int secondRowStartX = (this.ClientSize.Width - totalSecondRowWidth) / 2;
            if (secondRowStartX < 10) secondRowStartX = 10;

            cardModules.Location = new Point(secondRowStartX, topMargin + cardHeight + cardSpacing);
            cardLecturers.Location = new Point(secondRowStartX + cardWidth + cardSpacing, topMargin + cardHeight + cardSpacing);

            // Center the title and subtitle
            lblTitle.Left = (this.ClientSize.Width - lblTitle.Width) / 2;
            lblSubtitle.Left = (this.ClientSize.Width - lblSubtitle.Width) / 2;
        }

        private void CheckDatabaseConnection()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
                {
                    con.Open();
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        // Connection successful
                        statusLabel.Text = "● Connected";
                        statusLabel.ForeColor = Color.Green;
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                // Connection failed
                statusLabel.Text = "● Disconnected";
                statusLabel.ForeColor = Color.Red;
                MessageBox.Show("Database Connection Error: " + ex.Message, "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cardDepartments_Click(object sender, EventArgs e)
        {
            DepartmentsForm form = new DepartmentsForm();
            form.Show();
        }

        private void cardCourses_Click(object sender, EventArgs e)
        {
            CoursesForm form = new CoursesForm();
            form.Show();
        }

        private void cardStudents_Click(object sender, EventArgs e)
        {
            StudentsForm form = new StudentsForm();
            form.Show();
        }

        private void cardModules_Click(object sender, EventArgs e)
        {
            ModulesForm form = new ModulesForm();
            form.Show();
        }

        private void cardLecturers_Click(object sender, EventArgs e)
        {
            LecturersForm form = new LecturersForm();
            form.Show();
        }

        // Button click handlers for top navigation
        private void btnDepartments_Click(object sender, EventArgs e)
        {
            DepartmentsForm form = new DepartmentsForm();
            form.Show();
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            CoursesForm form = new CoursesForm();
            form.Show();
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            StudentsForm form = new StudentsForm();
            form.Show();
        }

        private void btnModules_Click(object sender, EventArgs e)
        {
            ModulesForm form = new ModulesForm();
            form.Show();
        }

        private void btnLecturers_Click(object sender, EventArgs e)
        {
            LecturersForm form = new LecturersForm();
            form.Show();
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "LIB Management System - Help\n\n" +
                "Departments: Manage departments in the college\n" +
                "Courses: Manage courses offered\n" +
                "Students: Manage student information\n" +
                "Modules: Manage course modules\n" +
                "Lecturers: Manage lecturer information\n\n" +
                "Click on any card or button to access the respective module.",
                "Help", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}