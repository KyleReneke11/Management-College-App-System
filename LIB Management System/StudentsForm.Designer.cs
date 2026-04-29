namespace LIB_Management_System
{
    partial class StudentsForm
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
            dgvStudents = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtStudentID = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtAge = new TextBox();
            txtCourseName = new TextBox();
            btnView = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnExportCSV = new Button();
            btnPrint = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // dgvStudents
            // 
            dgvStudents.BackgroundColor = SystemColors.ActiveCaption;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(720, 65);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 82;
            dgvStudents.Size = new Size(784, 544);
            dgvStudents.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(182, 3);
            label1.Name = "label1";
            label1.Size = new Size(410, 117);
            label1.TabIndex = 1;
            label1.Text = "Students";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(56, 120);
            label2.Name = "label2";
            label2.Size = new Size(137, 36);
            label2.TabIndex = 2;
            label2.Text = "Student ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(56, 174);
            label3.Name = "label3";
            label3.Size = new Size(141, 36);
            label3.TabIndex = 3;
            label3.Text = "First Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(56, 230);
            label4.Name = "label4";
            label4.Size = new Size(137, 36);
            label4.TabIndex = 4;
            label4.Text = "Last Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(56, 287);
            label5.Name = "label5";
            label5.Size = new Size(59, 36);
            label5.TabIndex = 5;
            label5.Text = "Age";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(56, 339);
            label6.Name = "label6";
            label6.Size = new Size(173, 36);
            label6.TabIndex = 6;
            label6.Text = "Course Name";
            // 
            // txtStudentID
            // 
            txtStudentID.Location = new Point(279, 123);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(339, 39);
            txtStudentID.TabIndex = 7;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(279, 177);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(339, 39);
            txtFirstName.TabIndex = 8;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(279, 233);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(339, 39);
            txtLastName.TabIndex = 9;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(279, 288);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(339, 39);
            txtAge.TabIndex = 10;
            // 
            // txtCourseName
            // 
            txtCourseName.Location = new Point(279, 342);
            txtCourseName.Name = "txtCourseName";
            txtCourseName.Size = new Size(339, 39);
            txtCourseName.TabIndex = 11;
            // 
            // btnView
            // 
            btnView.BackColor = Color.DeepSkyBlue;
            btnView.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnView.Location = new Point(42, 445);
            btnView.Name = "btnView";
            btnView.Size = new Size(150, 46);
            btnView.TabIndex = 12;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DeepSkyBlue;
            btnAdd.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(198, 445);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 46);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DeepSkyBlue;
            btnUpdate.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(354, 445);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(150, 46);
            btnUpdate.TabIndex = 14;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DeepSkyBlue;
            btnDelete.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(510, 445);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 46);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnExportCSV
            // 
            btnExportCSV.BackColor = Color.DeepSkyBlue;
            btnExportCSV.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExportCSV.Location = new Point(42, 520);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(169, 46);
            btnExportCSV.TabIndex = 16;
            btnExportCSV.Text = "Export CSV";
            btnExportCSV.UseVisualStyleBackColor = false;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.DeepSkyBlue;
            btnPrint.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPrint.Location = new Point(227, 520);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(150, 46);
            btnPrint.TabIndex = 17;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(720, 12);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(107, 40);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.875F);
            txtSearch.Location = new Point(833, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(671, 46);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // StudentsForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSkyBlue;
            ClientSize = new Size(1534, 621);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnPrint);
            Controls.Add(btnExportCSV);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnView);
            Controls.Add(txtCourseName);
            Controls.Add(txtAge);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(txtStudentID);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvStudents);
            Name = "StudentsForm";
            Text = "StudentsForm";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvStudents;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtStudentID;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtAge;
        private TextBox txtCourseName;
        private Button btnView;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnExportCSV;
        private Button btnPrint;
        private Label lblSearch;
        private TextBox txtSearch;
    }
}