namespace LIB_Management_System
{
    partial class ModulesForm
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
            dgvModules = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtModuleID = new TextBox();
            txtModuleName = new TextBox();
            txtCredits = new TextBox();
            txtCourseName = new TextBox();
            btnView = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnExportCSV = new Button();
            btnPrint = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvModules).BeginInit();
            SuspendLayout();
            // 
            // dgvModules
            // 
            dgvModules.BackgroundColor = SystemColors.ActiveCaption;
            dgvModules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvModules.Location = new Point(677, 101);
            dgvModules.Name = "dgvModules";
            dgvModules.RowHeadersWidth = 82;
            dgvModules.Size = new Size(828, 532);
            dgvModules.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Impact", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(178, 19);
            label1.Name = "label1";
            label1.Size = new Size(349, 117);
            label1.TabIndex = 1;
            label1.Text = "Module";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(45, 158);
            label2.Name = "label2";
            label2.Size = new Size(125, 34);
            label2.TabIndex = 2;
            label2.Text = "Module ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(45, 217);
            label3.Name = "label3";
            label3.Size = new Size(177, 36);
            label3.TabIndex = 3;
            label3.Text = "Module Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(45, 273);
            label4.Name = "label4";
            label4.Size = new Size(102, 36);
            label4.TabIndex = 4;
            label4.Text = "Credits";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Impact", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(45, 328);
            label5.Name = "label5";
            label5.Size = new Size(173, 36);
            label5.TabIndex = 5;
            label5.Text = "Course Name";
            // 
            // txtModuleID
            // 
            txtModuleID.Location = new Point(286, 161);
            txtModuleID.Name = "txtModuleID";
            txtModuleID.Size = new Size(301, 39);
            txtModuleID.TabIndex = 6;
            // 
            // txtModuleName
            // 
            txtModuleName.Location = new Point(286, 217);
            txtModuleName.Name = "txtModuleName";
            txtModuleName.Size = new Size(301, 39);
            txtModuleName.TabIndex = 7;
            // 
            // txtCredits
            // 
            txtCredits.Location = new Point(286, 276);
            txtCredits.Name = "txtCredits";
            txtCredits.Size = new Size(301, 39);
            txtCredits.TabIndex = 8;
            // 
            // txtCourseName
            // 
            txtCourseName.Location = new Point(286, 331);
            txtCourseName.Name = "txtCourseName";
            txtCourseName.Size = new Size(301, 39);
            txtCourseName.TabIndex = 9;
            // 
            // btnView
            // 
            btnView.BackColor = Color.DeepSkyBlue;
            btnView.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnView.Location = new Point(22, 469);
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
            btnAdd.Location = new Point(178, 469);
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
            btnUpdate.Location = new Point(334, 469);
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
            btnDelete.Location = new Point(493, 469);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 46);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnExportCSV
            // 
            btnExportCSV.BackColor = Color.DeepSkyBlue;
            btnExportCSV.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExportCSV.Location = new Point(22, 544);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(173, 47);
            btnExportCSV.TabIndex = 14;
            btnExportCSV.Text = "Export CSV";
            btnExportCSV.UseVisualStyleBackColor = false;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.DeepSkyBlue;
            btnPrint.Font = new Font("Impact", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPrint.Location = new Point(201, 545);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(150, 46);
            btnPrint.TabIndex = 15;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(677, 48);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(107, 40);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10.875F);
            txtSearch.Location = new Point(784, 48);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(721, 46);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // ModulesForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSkyBlue;
            ClientSize = new Size(1577, 669);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnPrint);
            Controls.Add(btnExportCSV);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnView);
            Controls.Add(txtCourseName);
            Controls.Add(txtCredits);
            Controls.Add(txtModuleName);
            Controls.Add(txtModuleID);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvModules);
            Name = "ModulesForm";
            Text = "ModulesForm";
            ((System.ComponentModel.ISupportInitialize)dgvModules).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvModules;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtModuleID;
        private TextBox txtModuleName;
        private TextBox txtCredits;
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