namespace HotelRS.Forms
{
    partial class Payments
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payments));
            this.BtnAddPay = new System.Windows.Forms.Button();
            this.BtnDeletePay = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewPay = new System.Windows.Forms.DataGridView();
            this.BtnStaffPay = new System.Windows.Forms.Button();
            this.BtnServPay = new System.Windows.Forms.Button();
            this.BtnRoPay = new System.Windows.Forms.Button();
            this.BtnResPay = new System.Windows.Forms.Button();
            this.BtnGIPay = new System.Windows.Forms.Button();
            this.BtnDashPay = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.BtnSearchPay = new System.Windows.Forms.TextBox();
            this.BtnSearch = new System.Windows.Forms.Button();
            this.BtnLogout = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.BtnEditPay = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPay)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // BtnAddPay
            // 
            this.BtnAddPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnAddPay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnAddPay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnAddPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAddPay.Font = new System.Drawing.Font("Bahnschrift", 11.25F);
            this.BtnAddPay.ForeColor = System.Drawing.Color.White;
            this.BtnAddPay.Location = new System.Drawing.Point(496, 661);
            this.BtnAddPay.Name = "BtnAddPay";
            this.BtnAddPay.Size = new System.Drawing.Size(163, 38);
            this.BtnAddPay.TabIndex = 102;
            this.BtnAddPay.Text = "Add Payment";
            this.BtnAddPay.UseVisualStyleBackColor = false;
            this.BtnAddPay.Click += new System.EventHandler(this.BtnAddPay_Click_1);
            // 
            // BtnDeletePay
            // 
            this.BtnDeletePay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnDeletePay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnDeletePay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnDeletePay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnDeletePay.Font = new System.Drawing.Font("Bahnschrift", 11.25F);
            this.BtnDeletePay.ForeColor = System.Drawing.Color.White;
            this.BtnDeletePay.Location = new System.Drawing.Point(1144, 661);
            this.BtnDeletePay.Name = "BtnDeletePay";
            this.BtnDeletePay.Size = new System.Drawing.Size(163, 38);
            this.BtnDeletePay.TabIndex = 105;
            this.BtnDeletePay.Text = "Delete Payment";
            this.BtnDeletePay.UseVisualStyleBackColor = false;
            this.BtnDeletePay.Click += new System.EventHandler(this.BtnDeletePay_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(731, 131);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(576, 515);
            this.tableLayoutPanel1.TabIndex = 106;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Payment Status";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 130;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Payment Method";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 130;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Reservation ID";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 120;
            // 
            // dataGridViewPay
            // 
            this.dataGridViewPay.AllowUserToAddRows = false;
            this.dataGridViewPay.AllowUserToDeleteRows = false;
            this.dataGridViewPay.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Bahnschrift", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewPay.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridViewPay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPay.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3});
            this.dataGridViewPay.GridColor = System.Drawing.SystemColors.ControlDarkDark;
            this.dataGridViewPay.Location = new System.Drawing.Point(236, 131);
            this.dataGridViewPay.Name = "dataGridViewPay";
            this.dataGridViewPay.ReadOnly = true;
            this.dataGridViewPay.Size = new System.Drawing.Size(423, 515);
            this.dataGridViewPay.TabIndex = 107;
            // 
            // BtnStaffPay
            // 
            this.BtnStaffPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnStaffPay.FlatAppearance.BorderSize = 0;
            this.BtnStaffPay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnStaffPay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnStaffPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnStaffPay.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnStaffPay.ForeColor = System.Drawing.Color.White;
            this.BtnStaffPay.Location = new System.Drawing.Point(0, 410);
            this.BtnStaffPay.Name = "BtnStaffPay";
            this.BtnStaffPay.Size = new System.Drawing.Size(166, 76);
            this.BtnStaffPay.TabIndex = 11;
            this.BtnStaffPay.Text = "Staff";
            this.BtnStaffPay.UseVisualStyleBackColor = false;
            this.BtnStaffPay.Click += new System.EventHandler(this.BtnStaffPay_Click);
            // 
            // BtnServPay
            // 
            this.BtnServPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnServPay.FlatAppearance.BorderSize = 0;
            this.BtnServPay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnServPay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnServPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnServPay.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnServPay.ForeColor = System.Drawing.Color.White;
            this.BtnServPay.Location = new System.Drawing.Point(0, 328);
            this.BtnServPay.Name = "BtnServPay";
            this.BtnServPay.Size = new System.Drawing.Size(166, 76);
            this.BtnServPay.TabIndex = 9;
            this.BtnServPay.Text = "Services";
            this.BtnServPay.UseVisualStyleBackColor = false;
            this.BtnServPay.Click += new System.EventHandler(this.BtnServPay_Click);
            // 
            // BtnRoPay
            // 
            this.BtnRoPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnRoPay.FlatAppearance.BorderSize = 0;
            this.BtnRoPay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnRoPay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnRoPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRoPay.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnRoPay.ForeColor = System.Drawing.Color.White;
            this.BtnRoPay.Location = new System.Drawing.Point(0, 246);
            this.BtnRoPay.Name = "BtnRoPay";
            this.BtnRoPay.Size = new System.Drawing.Size(166, 76);
            this.BtnRoPay.TabIndex = 8;
            this.BtnRoPay.Text = "Rooms";
            this.BtnRoPay.UseVisualStyleBackColor = false;
            this.BtnRoPay.Click += new System.EventHandler(this.BtnRoPay_Click);
            // 
            // BtnResPay
            // 
            this.BtnResPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnResPay.FlatAppearance.BorderSize = 0;
            this.BtnResPay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnResPay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnResPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnResPay.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnResPay.ForeColor = System.Drawing.Color.White;
            this.BtnResPay.Location = new System.Drawing.Point(0, 164);
            this.BtnResPay.Name = "BtnResPay";
            this.BtnResPay.Size = new System.Drawing.Size(166, 76);
            this.BtnResPay.TabIndex = 7;
            this.BtnResPay.Text = "Reservations";
            this.BtnResPay.UseVisualStyleBackColor = false;
            this.BtnResPay.Click += new System.EventHandler(this.BtnResPay_Click);
            // 
            // BtnGIPay
            // 
            this.BtnGIPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnGIPay.FlatAppearance.BorderSize = 0;
            this.BtnGIPay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnGIPay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnGIPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGIPay.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnGIPay.ForeColor = System.Drawing.Color.White;
            this.BtnGIPay.Location = new System.Drawing.Point(0, 82);
            this.BtnGIPay.Name = "BtnGIPay";
            this.BtnGIPay.Size = new System.Drawing.Size(166, 76);
            this.BtnGIPay.TabIndex = 6;
            this.BtnGIPay.Text = "Guest Information";
            this.BtnGIPay.UseVisualStyleBackColor = false;
            this.BtnGIPay.Click += new System.EventHandler(this.BtnGIPay_Click);
            // 
            // BtnDashPay
            // 
            this.BtnDashPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnDashPay.FlatAppearance.BorderSize = 0;
            this.BtnDashPay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnDashPay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnDashPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnDashPay.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnDashPay.ForeColor = System.Drawing.Color.White;
            this.BtnDashPay.Location = new System.Drawing.Point(0, 3);
            this.BtnDashPay.Name = "BtnDashPay";
            this.BtnDashPay.Size = new System.Drawing.Size(166, 76);
            this.BtnDashPay.TabIndex = 5;
            this.BtnDashPay.Text = "Dashboard";
            this.BtnDashPay.UseVisualStyleBackColor = false;
            this.BtnDashPay.Click += new System.EventHandler(this.BtnDashPay_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.panel2.Controls.Add(this.BtnStaffPay);
            this.panel2.Controls.Add(this.BtnServPay);
            this.panel2.Controls.Add(this.BtnRoPay);
            this.panel2.Controls.Add(this.BtnResPay);
            this.panel2.Controls.Add(this.BtnGIPay);
            this.panel2.Controls.Add(this.BtnDashPay);
            this.panel2.Location = new System.Drawing.Point(1, 95);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(166, 669);
            this.panel2.TabIndex = 103;
            // 
            // BtnSearchPay
            // 
            this.BtnSearchPay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.BtnSearchPay.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSearchPay.Location = new System.Drawing.Point(638, 79);
            this.BtnSearchPay.Name = "BtnSearchPay";
            this.BtnSearchPay.Size = new System.Drawing.Size(419, 25);
            this.BtnSearchPay.TabIndex = 0;
            // 
            // BtnSearch
            // 
            this.BtnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSearch.Font = new System.Drawing.Font("Bahnschrift", 11.25F);
            this.BtnSearch.ForeColor = System.Drawing.Color.White;
            this.BtnSearch.Location = new System.Drawing.Point(494, 76);
            this.BtnSearch.Name = "BtnSearch";
            this.BtnSearch.Size = new System.Drawing.Size(123, 33);
            this.BtnSearch.TabIndex = 1;
            this.BtnSearch.Text = "Search";
            this.BtnSearch.UseVisualStyleBackColor = false;
            // 
            // BtnLogout
            // 
            this.BtnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnLogout.FlatAppearance.BorderSize = 0;
            this.BtnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnLogout.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnLogout.ForeColor = System.Drawing.Color.White;
            this.BtnLogout.Location = new System.Drawing.Point(1239, 74);
            this.BtnLogout.Name = "BtnLogout";
            this.BtnLogout.Size = new System.Drawing.Size(93, 30);
            this.BtnLogout.TabIndex = 12;
            this.BtnLogout.Text = "Logout";
            this.BtnLogout.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(61, 44);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(101, 83);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.label1.Location = new System.Drawing.Point(204, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "Payments";
            // 
            // BtnEditPay
            // 
            this.BtnEditPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnEditPay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnEditPay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnEditPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEditPay.Font = new System.Drawing.Font("Bahnschrift", 11.25F);
            this.BtnEditPay.ForeColor = System.Drawing.Color.White;
            this.BtnEditPay.Location = new System.Drawing.Point(731, 661);
            this.BtnEditPay.Name = "BtnEditPay";
            this.BtnEditPay.Size = new System.Drawing.Size(163, 38);
            this.BtnEditPay.TabIndex = 104;
            this.BtnEditPay.Text = "Edit Payment";
            this.BtnEditPay.UseVisualStyleBackColor = false;
            this.BtnEditPay.Click += new System.EventHandler(this.BtnEditPay_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.panel1.Controls.Add(this.BtnSearchPay);
            this.panel1.Controls.Add(this.BtnSearch);
            this.panel1.Controls.Add(this.BtnLogout);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-25, -35);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1400, 133);
            this.panel1.TabIndex = 101;
            // 
            // Payments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1350, 729);
            this.Controls.Add(this.BtnAddPay);
            this.Controls.Add(this.BtnDeletePay);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.dataGridViewPay);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.BtnEditPay);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Payments";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Avyra Hotel Reservation System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPay)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BtnAddPay;
        private System.Windows.Forms.Button BtnDeletePay;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridView dataGridViewPay;
        private System.Windows.Forms.Button BtnStaffPay;
        private System.Windows.Forms.Button BtnServPay;
        private System.Windows.Forms.Button BtnRoPay;
        private System.Windows.Forms.Button BtnResPay;
        private System.Windows.Forms.Button BtnGIPay;
        private System.Windows.Forms.Button BtnDashPay;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox BtnSearchPay;
        private System.Windows.Forms.Button BtnSearch;
        private System.Windows.Forms.Button BtnLogout;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnEditPay;
        private System.Windows.Forms.Panel panel1;
    }
}