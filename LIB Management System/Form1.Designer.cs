namespace LIB_Management_System
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TopPanel = new Panel();
            btnHelp = new Button();
            btnLecturers = new Button();
            btnModules = new Button();
            btnStudents = new Button();
            btnCourses = new Button();
            btnDepartments = new Button();
            statusPanel = new Panel();
            statusLabel = new Label();
            lblTitle = new Label();
            lblSubtitle = new Label();
            cardDepartments = new Panel();
            lblDeptSub = new Label();
            lblDeptTitle = new Label();
            cardCourses = new Panel();
            lblCourseSub = new Label();
            lblCourseTitle = new Label();
            cardStudents = new Panel();
            lblStudentSub = new Label();
            lblStudentTitle = new Label();
            cardModules = new Panel();
            lblModuleSub = new Label();
            lblModuleTitle = new Label();
            cardLecturers = new Panel();
            lblLecturerSub = new Label();
            lblLecturerTitle = new Label();
            TopPanel.SuspendLayout();
            statusPanel.SuspendLayout();
            cardDepartments.SuspendLayout();
            cardCourses.SuspendLayout();
            cardStudents.SuspendLayout();
            cardModules.SuspendLayout();
            cardLecturers.SuspendLayout();
            SuspendLayout();
            // 
            // TopPanel
            // 
            TopPanel.BackColor = SystemColors.ActiveCaptionText;
            TopPanel.Controls.Add(btnHelp);
            TopPanel.Controls.Add(btnLecturers);
            TopPanel.Controls.Add(btnModules);
            TopPanel.Controls.Add(btnStudents);
            TopPanel.Controls.Add(btnCourses);
            TopPanel.Controls.Add(btnDepartments);
            TopPanel.Dock = DockStyle.Top;
            TopPanel.Location = new Point(0, 0);
            TopPanel.Name = "TopPanel";
            TopPanel.Size = new Size(1410, 70);
            TopPanel.TabIndex = 0;
            // 
            // btnHelp
            // 
            btnHelp.FlatStyle = FlatStyle.Flat;
            btnHelp.Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHelp.ForeColor = Color.DeepSkyBlue;
            btnHelp.Location = new Point(1065, 17);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size(150, 46);
            btnHelp.TabIndex = 5;
            btnHelp.Text = "Help";
            btnHelp.UseVisualStyleBackColor = true;
            btnHelp.Click += btnHelp_Click;
            // 
            // btnLecturers
            // 
            btnLecturers.FlatStyle = FlatStyle.Flat;
            btnLecturers.Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLecturers.ForeColor = Color.DeepSkyBlue;
            btnLecturers.Location = new Point(872, 17);
            btnLecturers.Name = "btnLecturers";
            btnLecturers.Size = new Size(150, 46);
            btnLecturers.TabIndex = 4;
            btnLecturers.Text = "Lecturers";
            btnLecturers.UseVisualStyleBackColor = true;
            btnLecturers.Click += btnLecturers_Click;
            // 
            // btnModules
            // 
            btnModules.FlatStyle = FlatStyle.Flat;
            btnModules.Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnModules.ForeColor = Color.DeepSkyBlue;
            btnModules.Location = new Point(667, 17);
            btnModules.Name = "btnModules";
            btnModules.Size = new Size(150, 46);
            btnModules.TabIndex = 3;
            btnModules.Text = "Modules";
            btnModules.UseVisualStyleBackColor = true;
            btnModules.Click += btnModules_Click;
            // 
            // btnStudents
            // 
            btnStudents.FlatStyle = FlatStyle.Flat;
            btnStudents.Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnStudents.ForeColor = Color.DeepSkyBlue;
            btnStudents.Location = new Point(474, 17);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(150, 46);
            btnStudents.TabIndex = 2;
            btnStudents.Text = "Students";
            btnStudents.UseVisualStyleBackColor = true;
            btnStudents.Click += btnStudents_Click;
            // 
            // btnCourses
            // 
            btnCourses.FlatStyle = FlatStyle.Flat;
            btnCourses.Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCourses.ForeColor = Color.DeepSkyBlue;
            btnCourses.Location = new Point(278, 17);
            btnCourses.Name = "btnCourses";
            btnCourses.Size = new Size(150, 46);
            btnCourses.TabIndex = 1;
            btnCourses.Text = "Courses";
            btnCourses.UseVisualStyleBackColor = true;
            btnCourses.Click += btnCourses_Click;
            // 
            // btnDepartments
            // 
            btnDepartments.BackColor = Color.Black;
            btnDepartments.FlatStyle = FlatStyle.Flat;
            btnDepartments.Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDepartments.ForeColor = Color.DeepSkyBlue;
            btnDepartments.Location = new Point(76, 17);
            btnDepartments.Name = "btnDepartments";
            btnDepartments.Size = new Size(168, 46);
            btnDepartments.TabIndex = 0;
            btnDepartments.Text = "Departments";
            btnDepartments.UseVisualStyleBackColor = false;
            btnDepartments.Click += btnDepartments_Click;
            // 
            // statusPanel
            // 
            statusPanel.BackColor = Color.Black;
            statusPanel.BorderStyle = BorderStyle.FixedSingle;
            statusPanel.Controls.Add(statusLabel);
            statusPanel.Dock = DockStyle.Bottom;
            statusPanel.ForeColor = Color.DeepSkyBlue;
            statusPanel.Location = new Point(0, 840);
            statusPanel.Name = "statusPanel";
            statusPanel.Size = new Size(1410, 43);
            statusPanel.TabIndex = 8;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Font = new Font("Segoe UI", 9F);
            statusLabel.ForeColor = Color.Gray;
            statusLabel.Location = new Point(10, 5);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(150, 32);
            statusLabel.TabIndex = 0;
            statusLabel.Text = "● Checking...";
            // 
            // lblTitle
            // 
            lblTitle.FlatStyle = FlatStyle.Flat;
            lblTitle.Font = new Font("Impact", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(150, 100);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1108, 85);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Welcome To College Management System";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Impact", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(367, 185);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(654, 57);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Select a module below to get started.";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardDepartments
            // 
            cardDepartments.BackColor = Color.DeepSkyBlue;
            cardDepartments.BorderStyle = BorderStyle.Fixed3D;
            cardDepartments.Controls.Add(lblDeptSub);
            cardDepartments.Controls.Add(lblDeptTitle);
            cardDepartments.Location = new Point(16, 275);
            cardDepartments.Name = "cardDepartments";
            cardDepartments.Size = new Size(400, 200);
            cardDepartments.TabIndex = 3;
            cardDepartments.Click += cardDepartments_Click;
            // 
            // lblDeptSub
            // 
            lblDeptSub.AutoSize = true;
            lblDeptSub.Font = new Font("Gabriola", 13.875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblDeptSub.Location = new Point(43, 82);
            lblDeptSub.Name = "lblDeptSub";
            lblDeptSub.Size = new Size(291, 68);
            lblDeptSub.TabIndex = 1;
            lblDeptSub.Text = "Manage Departments";
            // 
            // lblDeptTitle
            // 
            lblDeptTitle.AutoSize = true;
            lblDeptTitle.Font = new Font("Impact", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeptTitle.Location = new Point(74, 19);
            lblDeptTitle.Name = "lblDeptTitle";
            lblDeptTitle.Size = new Size(216, 45);
            lblDeptTitle.TabIndex = 0;
            lblDeptTitle.Text = "Departments";
            lblDeptTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardCourses
            // 
            cardCourses.BackColor = Color.DeepSkyBlue;
            cardCourses.BorderStyle = BorderStyle.Fixed3D;
            cardCourses.Controls.Add(lblCourseSub);
            cardCourses.Controls.Add(lblCourseTitle);
            cardCourses.Location = new Point(474, 275);
            cardCourses.Name = "cardCourses";
            cardCourses.Size = new Size(400, 200);
            cardCourses.TabIndex = 4;
            cardCourses.Click += cardCourses_Click;
            // 
            // lblCourseSub
            // 
            lblCourseSub.AutoSize = true;
            lblCourseSub.Font = new Font("Gabriola", 13.875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblCourseSub.Location = new Point(84, 82);
            lblCourseSub.Name = "lblCourseSub";
            lblCourseSub.Size = new Size(229, 68);
            lblCourseSub.TabIndex = 1;
            lblCourseSub.Text = "Manage Courses";
            // 
            // lblCourseTitle
            // 
            lblCourseTitle.AutoSize = true;
            lblCourseTitle.Font = new Font("Impact", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCourseTitle.Location = new Point(115, 19);
            lblCourseTitle.Name = "lblCourseTitle";
            lblCourseTitle.Size = new Size(144, 45);
            lblCourseTitle.TabIndex = 0;
            lblCourseTitle.Text = "Courses";
            // 
            // cardStudents
            // 
            cardStudents.BackColor = Color.DeepSkyBlue;
            cardStudents.BorderStyle = BorderStyle.Fixed3D;
            cardStudents.Controls.Add(lblStudentSub);
            cardStudents.Controls.Add(lblStudentTitle);
            cardStudents.Location = new Point(927, 275);
            cardStudents.Name = "cardStudents";
            cardStudents.Size = new Size(400, 200);
            cardStudents.TabIndex = 5;
            cardStudents.Click += cardStudents_Click;
            // 
            // lblStudentSub
            // 
            lblStudentSub.AutoSize = true;
            lblStudentSub.Font = new Font("Gabriola", 13.875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblStudentSub.Location = new Point(77, 82);
            lblStudentSub.Name = "lblStudentSub";
            lblStudentSub.Size = new Size(252, 68);
            lblStudentSub.TabIndex = 1;
            lblStudentSub.Text = "Application Forms";
            // 
            // lblStudentTitle
            // 
            lblStudentTitle.AutoSize = true;
            lblStudentTitle.Font = new Font("Impact", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStudentTitle.Location = new Point(120, 19);
            lblStudentTitle.Name = "lblStudentTitle";
            lblStudentTitle.Size = new Size(154, 45);
            lblStudentTitle.TabIndex = 0;
            lblStudentTitle.Text = "Students";
            // 
            // cardModules
            // 
            cardModules.BackColor = Color.DeepSkyBlue;
            cardModules.BorderStyle = BorderStyle.Fixed3D;
            cardModules.Controls.Add(lblModuleSub);
            cardModules.Controls.Add(lblModuleTitle);
            cardModules.Location = new Point(266, 540);
            cardModules.Name = "cardModules";
            cardModules.Size = new Size(400, 200);
            cardModules.TabIndex = 6;
            cardModules.Click += cardModules_Click;
            // 
            // lblModuleSub
            // 
            lblModuleSub.AutoSize = true;
            lblModuleSub.Font = new Font("Gabriola", 13.875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblModuleSub.Location = new Point(84, 79);
            lblModuleSub.Name = "lblModuleSub";
            lblModuleSub.Size = new Size(236, 68);
            lblModuleSub.TabIndex = 1;
            lblModuleSub.Text = "Manage Modules";
            // 
            // lblModuleTitle
            // 
            lblModuleTitle.AutoSize = true;
            lblModuleTitle.Font = new Font("Impact", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblModuleTitle.Location = new Point(122, 21);
            lblModuleTitle.Name = "lblModuleTitle";
            lblModuleTitle.Size = new Size(150, 45);
            lblModuleTitle.TabIndex = 0;
            lblModuleTitle.Text = "Modules";
            // 
            // cardLecturers
            // 
            cardLecturers.BackColor = Color.DeepSkyBlue;
            cardLecturers.BorderStyle = BorderStyle.Fixed3D;
            cardLecturers.Controls.Add(lblLecturerSub);
            cardLecturers.Controls.Add(lblLecturerTitle);
            cardLecturers.Location = new Point(731, 540);
            cardLecturers.Name = "cardLecturers";
            cardLecturers.Size = new Size(400, 200);
            cardLecturers.TabIndex = 7;
            cardLecturers.Click += cardLecturers_Click;
            // 
            // lblLecturerSub
            // 
            lblLecturerSub.AutoSize = true;
            lblLecturerSub.Font = new Font("Gabriola", 13.875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLecturerSub.Location = new Point(72, 79);
            lblLecturerSub.Name = "lblLecturerSub";
            lblLecturerSub.Size = new Size(246, 68);
            lblLecturerSub.TabIndex = 1;
            lblLecturerSub.Text = "Manage Lecturers";
            // 
            // lblLecturerTitle
            // 
            lblLecturerTitle.AutoSize = true;
            lblLecturerTitle.Font = new Font("Impact", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLecturerTitle.Location = new Point(114, 21);
            lblLecturerTitle.Name = "lblLecturerTitle";
            lblLecturerTitle.Size = new Size(163, 45);
            lblLecturerTitle.TabIndex = 0;
            lblLecturerTitle.Text = "Lecturers";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSkyBlue;
            ClientSize = new Size(1410, 883);
            Controls.Add(statusPanel);
            Controls.Add(cardLecturers);
            Controls.Add(cardModules);
            Controls.Add(cardStudents);
            Controls.Add(cardCourses);
            Controls.Add(cardDepartments);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(TopPanel);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Management System";
            Load += Form1_Load;
            TopPanel.ResumeLayout(false);
            statusPanel.ResumeLayout(false);
            statusPanel.PerformLayout();
            cardDepartments.ResumeLayout(false);
            cardDepartments.PerformLayout();
            cardCourses.ResumeLayout(false);
            cardCourses.PerformLayout();
            cardStudents.ResumeLayout(false);
            cardStudents.PerformLayout();
            cardModules.ResumeLayout(false);
            cardModules.PerformLayout();
            cardLecturers.ResumeLayout(false);
            cardLecturers.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel TopPanel;
        private Panel statusPanel;
        private Label statusLabel;
        private Button btnLecturers;
        private Button btnModules;
        private Button btnStudents;
        private Button btnCourses;
        private Button btnDepartments;
        private Button btnHelp;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel cardDepartments;
        private Label lblDeptTitle;
        private Panel cardCourses;
        private Panel cardStudents;
        private Panel cardModules;
        private Panel cardLecturers;
        private Label lblDeptSub;
        private Label lblCourseSub;
        private Label lblCourseTitle;
        private Label lblStudentSub;
        private Label lblStudentTitle;
        private Label lblModuleSub;
        private Label lblModuleTitle;
        private Label lblLecturerSub;
        private Label lblLecturerTitle;
    }
}
