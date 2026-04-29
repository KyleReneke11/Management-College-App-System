namespace LIB_Management_System
{
    partial class DepartmentsForm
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
            dgvDepartments = new DataGridView();
            label1 = new Label();
            lblDepartmentID = new Label();
            lblDepartmentName = new Label();
            txtDepartmentID = new TextBox();
            txtDepartmentName = new TextBox();
            btnView = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            label2 = new Label();
            txtBuilding = new TextBox();
            btnExportCSV = new Button();
            btnPrint = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvDepartments).BeginInit();
            SuspendLayout();
            // 
            // dgvDepartments
            // 
            dgvDepartments.BackgroundColor = SystemColors.ActiveCaption;
            dgvDepartments.BorderStyle = BorderStyle.Fixed3D;
            dgvDepartments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDepartments.Location = new Point(681, 180);
            dgvDepartments.Name = "dgvDepartments";
            dgvDepartments.RowHeadersWidth = 82;
            dgvDepartments.Size = new Size(824, 617);
            dgvDepartments.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(84, 21);
            label1.Name = "label1";
            label1.Size = new Size(573, 117);
            label1.TabIndex = 1;
            label1.Text = "Departments";
            // 
            // lblDepartmentID
            // 
            lblDepartmentID.AutoSize = true;
            lblDepartmentID.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDepartmentID.Location = new Point(50, 197);
            lblDepartmentID.Name = "lblDepartmentID";
            lblDepartmentID.Size = new Size(186, 36);
            lblDepartmentID.TabIndex = 2;
            lblDepartmentID.Text = "Department ID";
            // 
            // lblDepartmentName
            // 
            lblDepartmentName.AutoSize = true;
            lblDepartmentName.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDepartmentName.Location = new Point(50, 276);
            lblDepartmentName.Name = "lblDepartmentName";
            lblDepartmentName.Size = new Size(230, 36);
            lblDepartmentName.TabIndex = 3;
            lblDepartmentName.Text = "Department Name";
            // 
            // txtDepartmentID
            // 
            txtDepartmentID.Location = new Point(313, 200);
            txtDepartmentID.Name = "txtDepartmentID";
            txtDepartmentID.Size = new Size(344, 39);
            txtDepartmentID.TabIndex = 4;
            // 
            // txtDepartmentName
            // 
            txtDepartmentName.Location = new Point(313, 277);
            txtDepartmentName.Name = "txtDepartmentName";
            txtDepartmentName.Size = new Size(344, 39);
            txtDepartmentName.TabIndex = 5;
            // 
            // btnView
            // 
            btnView.BackColor = Color.DeepSkyBlue;
            btnView.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnView.Location = new Point(12, 590);
            btnView.Name = "btnView";
            btnView.Size = new Size(150, 46);
            btnView.TabIndex = 6;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DeepSkyBlue;
            btnAdd.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(168, 590);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 46);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DeepSkyBlue;
            btnUpdate.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(324, 590);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(150, 46);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DeepSkyBlue;
            btnDelete.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(480, 590);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 46);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(50, 339);
            label2.Name = "label2";
            label2.Size = new Size(120, 36);
            label2.TabIndex = 10;
            label2.Text = "Building ";
            // 
            // txtBuilding
            // 
            txtBuilding.Location = new Point(313, 340);
            txtBuilding.Name = "txtBuilding";
            txtBuilding.Size = new Size(344, 39);
            txtBuilding.TabIndex = 11;
            // 
            // btnExportCSV
            // 
            btnExportCSV.BackColor = Color.DeepSkyBlue;
            btnExportCSV.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExportCSV.Location = new Point(12, 662);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(177, 46);
            btnExportCSV.TabIndex = 12;
            btnExportCSV.Text = "Export CSV";
            btnExportCSV.UseVisualStyleBackColor = false;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.DeepSkyBlue;
            btnPrint.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPrint.Location = new Point(195, 662);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(150, 46);
            btnPrint.TabIndex = 13;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(681, 127);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(105, 36);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.875F);
            txtSearch.Location = new Point(794, 127);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(711, 46);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // DepartmentsForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSkyBlue;
            ClientSize = new Size(1569, 827);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnPrint);
            Controls.Add(btnExportCSV);
            Controls.Add(txtBuilding);
            Controls.Add(label2);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnView);
            Controls.Add(txtDepartmentName);
            Controls.Add(txtDepartmentID);
            Controls.Add(lblDepartmentName);
            Controls.Add(lblDepartmentID);
            Controls.Add(label1);
            Controls.Add(dgvDepartments);
            Name = "DepartmentsForm";
            Text = "DepartmentsForm";
            ((System.ComponentModel.ISupportInitialize)dgvDepartments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDepartments;
        private Label label1;
        private Label lblDepartmentID;
        private Label lblDepartmentName;
        private TextBox txtDepartmentID;
        private TextBox txtDepartmentName;
        private Button btnView;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label2;
        private TextBox txtBuilding;
        private Button btnExportCSV;
        private Button btnPrint;
        private Label lblSearch;
        private TextBox txtSearch;
    }
}