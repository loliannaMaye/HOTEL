namespace HotelRS.Forms
{
    partial class GuestInformation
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GuestInformation));
            this.BtnAddG = new System.Windows.Forms.Button();
            this.BtnDeleteG = new System.Windows.Forms.Button();
            this.BtnEditG = new System.Windows.Forms.Button();
            this.dataGridViewGI = new System.Windows.Forms.DataGridView();
            this.BtnStaffGI = new System.Windows.Forms.Button();
            this.BtnPayG = new System.Windows.Forms.Button();
            this.BtnServG = new System.Windows.Forms.Button();
            this.BtnRoG = new System.Windows.Forms.Button();
            this.BtnResG = new System.Windows.Forms.Button();
            this.BtnDashG = new System.Windows.Forms.Button();
            this.TxtbxSearchG = new System.Windows.Forms.TextBox();
            this.BtnSearch = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.BtnLgout = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.gueststblBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewGI)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gueststblBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // BtnAddG
            // 
            this.BtnAddG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnAddG.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnAddG.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnAddG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAddG.Font = new System.Drawing.Font("Bahnschrift", 11.25F);
            this.BtnAddG.ForeColor = System.Drawing.Color.White;
            this.BtnAddG.Location = new System.Drawing.Point(1157, 193);
            this.BtnAddG.Name = "BtnAddG";
            this.BtnAddG.Size = new System.Drawing.Size(136, 42);
            this.BtnAddG.TabIndex = 102;
            this.BtnAddG.Text = "Add Guest";
            this.BtnAddG.UseVisualStyleBackColor = false;
            this.BtnAddG.Click += new System.EventHandler(this.BtnAddG_Click);
            // 
            // BtnDeleteG
            // 
            this.BtnDeleteG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnDeleteG.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnDeleteG.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnDeleteG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnDeleteG.Font = new System.Drawing.Font("Bahnschrift", 11.25F);
            this.BtnDeleteG.ForeColor = System.Drawing.Color.White;
            this.BtnDeleteG.Location = new System.Drawing.Point(1157, 522);
            this.BtnDeleteG.Name = "BtnDeleteG";
            this.BtnDeleteG.Size = new System.Drawing.Size(136, 42);
            this.BtnDeleteG.TabIndex = 105;
            this.BtnDeleteG.Text = "Delete Guest";
            this.BtnDeleteG.UseVisualStyleBackColor = false;
            this.BtnDeleteG.Click += new System.EventHandler(this.BtnDeleteG_Click);
            // 
            // BtnEditG
            // 
            this.BtnEditG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnEditG.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnEditG.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnEditG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEditG.Font = new System.Drawing.Font("Bahnschrift", 11.25F);
            this.BtnEditG.ForeColor = System.Drawing.Color.White;
            this.BtnEditG.Location = new System.Drawing.Point(1157, 309);
            this.BtnEditG.Name = "BtnEditG";
            this.BtnEditG.Size = new System.Drawing.Size(136, 42);
            this.BtnEditG.TabIndex = 104;
            this.BtnEditG.Text = "Edit Guest";
            this.BtnEditG.UseVisualStyleBackColor = false;
            this.BtnEditG.Click += new System.EventHandler(this.BtnEditG_Click);
            // 
            // dataGridViewGI
            // 
            this.dataGridViewGI.AllowUserToAddRows = false;
            this.dataGridViewGI.AllowUserToDeleteRows = false;
            this.dataGridViewGI.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Bahnschrift", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewGI.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewGI.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewGI.GridColor = System.Drawing.SystemColors.ControlDarkDark;
            this.dataGridViewGI.Location = new System.Drawing.Point(224, 140);
            this.dataGridViewGI.Name = "dataGridViewGI";
            this.dataGridViewGI.ReadOnly = true;
            this.dataGridViewGI.Size = new System.Drawing.Size(893, 515);
            this.dataGridViewGI.TabIndex = 106;
            // 
            // BtnStaffGI
            // 
            this.BtnStaffGI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnStaffGI.FlatAppearance.BorderSize = 0;
            this.BtnStaffGI.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnStaffGI.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnStaffGI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnStaffGI.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnStaffGI.ForeColor = System.Drawing.Color.White;
            this.BtnStaffGI.Location = new System.Drawing.Point(0, 427);
            this.BtnStaffGI.Name = "BtnStaffGI";
            this.BtnStaffGI.Size = new System.Drawing.Size(166, 76);
            this.BtnStaffGI.TabIndex = 11;
            this.BtnStaffGI.Text = "Staff";
            this.BtnStaffGI.UseVisualStyleBackColor = false;
            this.BtnStaffGI.Click += new System.EventHandler(this.BtnStaffGI_Click);
            // 
            // BtnPayG
            // 
            this.BtnPayG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnPayG.FlatAppearance.BorderSize = 0;
            this.BtnPayG.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnPayG.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnPayG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnPayG.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnPayG.ForeColor = System.Drawing.Color.White;
            this.BtnPayG.Location = new System.Drawing.Point(0, 328);
            this.BtnPayG.Name = "BtnPayG";
            this.BtnPayG.Size = new System.Drawing.Size(166, 76);
            this.BtnPayG.TabIndex = 9;
            this.BtnPayG.Text = "Payments";
            this.BtnPayG.UseVisualStyleBackColor = false;
            this.BtnPayG.Click += new System.EventHandler(this.BtnPayG_Click);
            // 
            // BtnServG
            // 
            this.BtnServG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnServG.FlatAppearance.BorderSize = 0;
            this.BtnServG.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnServG.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnServG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnServG.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnServG.ForeColor = System.Drawing.Color.White;
            this.BtnServG.Location = new System.Drawing.Point(0, 246);
            this.BtnServG.Name = "BtnServG";
            this.BtnServG.Size = new System.Drawing.Size(166, 76);
            this.BtnServG.TabIndex = 8;
            this.BtnServG.Text = "Services";
            this.BtnServG.UseVisualStyleBackColor = false;
            this.BtnServG.Click += new System.EventHandler(this.BtnServG_Click);
            // 
            // BtnRoG
            // 
            this.BtnRoG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnRoG.FlatAppearance.BorderSize = 0;
            this.BtnRoG.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnRoG.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnRoG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRoG.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnRoG.ForeColor = System.Drawing.Color.White;
            this.BtnRoG.Location = new System.Drawing.Point(0, 164);
            this.BtnRoG.Name = "BtnRoG";
            this.BtnRoG.Size = new System.Drawing.Size(166, 76);
            this.BtnRoG.TabIndex = 7;
            this.BtnRoG.Text = "Rooms";
            this.BtnRoG.UseVisualStyleBackColor = false;
            this.BtnRoG.Click += new System.EventHandler(this.BtnRoG_Click);
            // 
            // BtnResG
            // 
            this.BtnResG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnResG.FlatAppearance.BorderSize = 0;
            this.BtnResG.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnResG.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnResG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnResG.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnResG.ForeColor = System.Drawing.Color.White;
            this.BtnResG.Location = new System.Drawing.Point(0, 82);
            this.BtnResG.Name = "BtnResG";
            this.BtnResG.Size = new System.Drawing.Size(166, 76);
            this.BtnResG.TabIndex = 6;
            this.BtnResG.Text = "Reservations";
            this.BtnResG.UseVisualStyleBackColor = false;
            this.BtnResG.Click += new System.EventHandler(this.BtnResG_Click);
            // 
            // BtnDashG
            // 
            this.BtnDashG.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnDashG.FlatAppearance.BorderSize = 0;
            this.BtnDashG.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnDashG.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnDashG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnDashG.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnDashG.ForeColor = System.Drawing.Color.White;
            this.BtnDashG.Location = new System.Drawing.Point(0, 3);
            this.BtnDashG.Name = "BtnDashG";
            this.BtnDashG.Size = new System.Drawing.Size(166, 76);
            this.BtnDashG.TabIndex = 5;
            this.BtnDashG.Text = "Dashboard";
            this.BtnDashG.UseVisualStyleBackColor = false;
            this.BtnDashG.Click += new System.EventHandler(this.BtnDashG_Click);
            // 
            // TxtbxSearchG
            // 
            this.TxtbxSearchG.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtbxSearchG.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtbxSearchG.Location = new System.Drawing.Point(638, 79);
            this.TxtbxSearchG.Name = "TxtbxSearchG";
            this.TxtbxSearchG.Size = new System.Drawing.Size(419, 25);
            this.TxtbxSearchG.TabIndex = 0;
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
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.panel1.Controls.Add(this.TxtbxSearchG);
            this.panel1.Controls.Add(this.BtnLgout);
            this.panel1.Controls.Add(this.BtnSearch);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-25, -35);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1400, 133);
            this.panel1.TabIndex = 101;
            // 
            // BtnLgout
            // 
            this.BtnLgout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnLgout.FlatAppearance.BorderSize = 0;
            this.BtnLgout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnLgout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnLgout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnLgout.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnLgout.ForeColor = System.Drawing.Color.White;
            this.BtnLgout.Location = new System.Drawing.Point(1239, 74);
            this.BtnLgout.Name = "BtnLgout";
            this.BtnLgout.Size = new System.Drawing.Size(93, 30);
            this.BtnLgout.TabIndex = 12;
            this.BtnLgout.Text = "Logout";
            this.BtnLgout.UseVisualStyleBackColor = false;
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
            this.label1.Size = new System.Drawing.Size(78, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "Guests";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.panel2.Controls.Add(this.BtnStaffGI);
            this.panel2.Controls.Add(this.BtnPayG);
            this.panel2.Controls.Add(this.BtnServG);
            this.panel2.Controls.Add(this.BtnRoG);
            this.panel2.Controls.Add(this.BtnResG);
            this.panel2.Controls.Add(this.BtnDashG);
            this.panel2.Location = new System.Drawing.Point(1, 95);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(166, 669);
            this.panel2.TabIndex = 103;
            // 
            // gueststblBindingSource
            // 
            this.gueststblBindingSource.DataMember = "Guests_tbl";
            // 
            // GuestInformation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1350, 729);
            this.Controls.Add(this.BtnAddG);
            this.Controls.Add(this.BtnDeleteG);
            this.Controls.Add(this.BtnEditG);
            this.Controls.Add(this.dataGridViewGI);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "GuestInformation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Avyra Hotel Reservation System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewGI)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gueststblBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BtnAddG;
        private System.Windows.Forms.Button BtnDeleteG;
        private System.Windows.Forms.Button BtnEditG;
        private System.Windows.Forms.DataGridView dataGridViewGI;
        private System.Windows.Forms.BindingSource gueststblBindingSource;
        private System.Windows.Forms.Button BtnStaffGI;
        private System.Windows.Forms.Button BtnPayG;
        private System.Windows.Forms.Button BtnServG;
        private System.Windows.Forms.Button BtnRoG;
        private System.Windows.Forms.Button BtnResG;
        private System.Windows.Forms.Button BtnDashG;
        private System.Windows.Forms.TextBox TxtbxSearchG;
        private System.Windows.Forms.Button BtnSearch;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BtnLgout;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
    }
}