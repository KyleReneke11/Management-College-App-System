namespace LIB_Management_System
{
    partial class CoursesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvCourses = new DataGridView();
            label1 = new Label();
            lblCourseID = new Label();
            lblCourseName = new Label();
            lblDurationYears = new Label();
            lblDepartmentID = new Label();
            txtCourseID = new TextBox();
            txtCourseName = new TextBox();
            txtDurationYears = new TextBox();
            txtDepartmentID = new TextBox();
            btnView = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            button1 = new Button();
            btnExportCSV = new Button();
            btnPrint = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            SuspendLayout();
            // 
            // dgvCourses
            // 
            dgvCourses.BackgroundColor = SystemColors.ActiveCaption;
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCourses.Location = new Point(608, 118);
            dgvCourses.Name = "dgvCourses";
            dgvCourses.RowHeadersWidth = 82;
            dgvCourses.Size = new Size(804, 522);
            dgvCourses.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(126, 27);
            label1.Name = "label1";
            label1.Size = new Size(382, 117);
            label1.TabIndex = 1;
            label1.Text = "Courses";
            // 
            // lblCourseID
            // 
            lblCourseID.AutoSize = true;
            lblCourseID.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCourseID.Location = new Point(55, 194);
            lblCourseID.Name = "lblCourseID";
            lblCourseID.Size = new Size(129, 36);
            lblCourseID.TabIndex = 2;
            lblCourseID.Text = "Course ID";
            // 
            // lblCourseName
            // 
            lblCourseName.AutoSize = true;
            lblCourseName.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCourseName.Location = new Point(55, 248);
            lblCourseName.Name = "lblCourseName";
            lblCourseName.Size = new Size(173, 36);
            lblCourseName.TabIndex = 3;
            lblCourseName.Text = "Course Name";
            // 
            // lblDurationYears
            // 
            lblDurationYears.AutoSize = true;
            lblDurationYears.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDurationYears.Location = new Point(55, 309);
            lblDurationYears.Name = "lblDurationYears";
            lblDurationYears.Size = new Size(190, 36);
            lblDurationYears.TabIndex = 4;
            lblDurationYears.Text = "Duration Years";
            // 
            // lblDepartmentID
            // 
            lblDepartmentID.AutoSize = true;
            lblDepartmentID.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDepartmentID.Location = new Point(55, 370);
            lblDepartmentID.Name = "lblDepartmentID";
            lblDepartmentID.Size = new Size(186, 36);
            lblDepartmentID.TabIndex = 5;
            lblDepartmentID.Text = "Department ID";
            // 
            // txtCourseID
            // 
            txtCourseID.Location = new Point(302, 195);
            txtCourseID.Name = "txtCourseID";
            txtCourseID.Size = new Size(267, 39);
            txtCourseID.TabIndex = 6;
            // 
            // txtCourseName
            // 
            txtCourseName.Location = new Point(302, 249);
            txtCourseName.Name = "txtCourseName";
            txtCourseName.Size = new Size(267, 39);
            txtCourseName.TabIndex = 7;
            // 
            // txtDurationYears
            // 
            txtDurationYears.Location = new Point(302, 306);
            txtDurationYears.Name = "txtDurationYears";
            txtDurationYears.Size = new Size(267, 39);
            txtDurationYears.TabIndex = 8;
            // 
            // txtDepartmentID
            // 
            txtDepartmentID.Location = new Point(302, 367);
            txtDepartmentID.Name = "txtDepartmentID";
            txtDepartmentID.Size = new Size(267, 39);
            txtDepartmentID.TabIndex = 9;
            // 
            // btnView
            // 
            btnView.BackColor = Color.DeepSkyBlue;
            btnView.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnView.Location = new Point(46, 473);
            btnView.Name = "btnView";
            btnView.Size = new Size(150, 46);
            btnView.TabIndex = 10;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DeepSkyBlue;
            btnAdd.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(202, 473);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 46);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DeepSkyBlue;
            btnUpdate.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(358, 473);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(150, 46);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DeepSkyBlue;
            btnDelete.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(46, 525);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 46);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // button1
            // 
            button1.Location = new Point(294, 562);
            button1.Name = "button1";
            button1.Size = new Size(8, 8);
            button1.TabIndex = 14;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // btnExportCSV
            // 
            btnExportCSV.BackColor = Color.DeepSkyBlue;
            btnExportCSV.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExportCSV.Location = new Point(202, 527);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(166, 46);
            btnExportCSV.TabIndex = 15;
            btnExportCSV.Text = "Export CSV";
            btnExportCSV.UseVisualStyleBackColor = false;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.DeepSkyBlue;
            btnPrint.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPrint.Location = new Point(374, 527);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(146, 46);
            btnPrint.TabIndex = 16;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(608, 65);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(107, 40);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.875F);
            txtSearch.Location = new Point(721, 65);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(691, 46);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // CoursesForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSkyBlue;
            ClientSize = new Size(1473, 677);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnPrint);
            Controls.Add(btnExportCSV);
            Controls.Add(button1);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnView);
            Controls.Add(txtDepartmentID);
            Controls.Add(txtDurationYears);
            Controls.Add(txtCourseName);
            Controls.Add(txtCourseID);
            Controls.Add(lblDepartmentID);
            Controls.Add(lblDurationYears);
            Controls.Add(lblCourseName);
            Controls.Add(lblCourseID);
            Controls.Add(label1);
            Controls.Add(dgvCourses);
            Name = "CoursesForm";
            Text = "CoursesForm";
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCourses;
        private Label label1;
        private Label lblCourseID;
        private Label lblCourseName;
        private Label lblDurationYears;
        private Label lblDepartmentID;
        private TextBox txtCourseID;
        private TextBox txtCourseName;
        private TextBox txtDurationYears;
        private TextBox txtDepartmentID;
        private Button btnView;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button button1;
        private Button btnExportCSV;
        private Button btnPrint;
        private Label lblSearch;
        private TextBox txtSearch;
    }
}