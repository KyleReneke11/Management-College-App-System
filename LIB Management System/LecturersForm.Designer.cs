namespace LIB_Management_System
{
    partial class LecturersForm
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
            dgvLecturers = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnView = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            txtLecturerID = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtSalary = new TextBox();
            txtDepartmentName = new TextBox();
            btnExportCSV = new Button();
            btnPrint = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvLecturers).BeginInit();
            SuspendLayout();
            // 
            // dgvLecturers
            // 
            dgvLecturers.BackgroundColor = SystemColors.ActiveCaption;
            dgvLecturers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLecturers.Location = new Point(729, 91);
            dgvLecturers.Name = "dgvLecturers";
            dgvLecturers.RowHeadersWidth = 82;
            dgvLecturers.Size = new Size(817, 567);
            dgvLecturers.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(123, 38);
            label1.Name = "label1";
            label1.Size = new Size(433, 117);
            label1.TabIndex = 1;
            label1.Text = "Lecturers";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(31, 184);
            label2.Name = "label2";
            label2.Size = new Size(143, 36);
            label2.TabIndex = 2;
            label2.Text = "Lecturer ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(29, 237);
            label3.Name = "label3";
            label3.Size = new Size(141, 36);
            label3.TabIndex = 3;
            label3.Text = "First Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(31, 291);
            label4.Name = "label4";
            label4.Size = new Size(137, 36);
            label4.TabIndex = 4;
            label4.Text = "Last Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(31, 341);
            label5.Name = "label5";
            label5.Size = new Size(92, 36);
            label5.TabIndex = 5;
            label5.Text = "Salary";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(31, 392);
            label6.Name = "label6";
            label6.Size = new Size(230, 36);
            label6.TabIndex = 6;
            label6.Text = "Department Name";
            // 
            // btnView
            // 
            btnView.BackColor = Color.DeepSkyBlue;
            btnView.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnView.Location = new Point(45, 498);
            btnView.Name = "btnView";
            btnView.Size = new Size(150, 46);
            btnView.TabIndex = 7;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DeepSkyBlue;
            btnAdd.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(201, 498);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 46);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DeepSkyBlue;
            btnUpdate.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(357, 498);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(150, 46);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DeepSkyBlue;
            btnDelete.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(513, 498);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 46);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtLecturerID
            // 
            txtLecturerID.Location = new Point(292, 185);
            txtLecturerID.Name = "txtLecturerID";
            txtLecturerID.Size = new Size(343, 39);
            txtLecturerID.TabIndex = 11;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(292, 237);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(343, 39);
            txtFirstName.TabIndex = 12;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(292, 291);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(343, 39);
            txtLastName.TabIndex = 13;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(292, 341);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(343, 39);
            txtSalary.TabIndex = 14;
            // 
            // txtDepartmentName
            // 
            txtDepartmentName.Location = new Point(292, 392);
            txtDepartmentName.Name = "txtDepartmentName";
            txtDepartmentName.Size = new Size(343, 39);
            txtDepartmentName.TabIndex = 15;
            // 
            // btnExportCSV
            // 
            btnExportCSV.BackColor = Color.DeepSkyBlue;
            btnExportCSV.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExportCSV.Location = new Point(50, 570);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(173, 46);
            btnExportCSV.TabIndex = 16;
            btnExportCSV.Text = "Export CSV";
            btnExportCSV.UseVisualStyleBackColor = false;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.DeepSkyBlue;
            btnPrint.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPrint.Location = new Point(229, 570);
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
            lblSearch.Location = new Point(729, 38);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(107, 40);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.875F);
            txtSearch.Location = new Point(842, 38);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(704, 46);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // LecturersForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSkyBlue;
            ClientSize = new Size(1581, 689);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnPrint);
            Controls.Add(btnExportCSV);
            Controls.Add(txtDepartmentName);
            Controls.Add(txtSalary);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(txtLecturerID);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnView);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvLecturers);
            Name = "LecturersForm";
            Text = "LecturersForm";
            ((System.ComponentModel.ISupportInitialize)dgvLecturers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvLecturers;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnView;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox txtLecturerID;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtSalary;
        private TextBox txtDepartmentName;
        private Button btnExportCSV;
        private Button btnPrint;
        private Label lblSearch;
        private TextBox txtSearch;
    }
}