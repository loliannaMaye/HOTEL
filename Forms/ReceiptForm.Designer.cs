namespace HotelRS.Forms
{
    partial class ReceiptForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReceiptForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.BtnPrintRecpt = new System.Windows.Forms.Button();
            this.BtnBackRecptF = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.rtbReceipt = new System.Windows.Forms.RichTextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.BtnPrintRecpt);
            this.panel1.Controls.Add(this.BtnBackRecptF);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Location = new System.Drawing.Point(0, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(613, 72);
            this.panel1.TabIndex = 9;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(20, 13);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(57, 48);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // BtnPrintRecpt
            // 
            this.BtnPrintRecpt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnPrintRecpt.FlatAppearance.BorderSize = 0;
            this.BtnPrintRecpt.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnPrintRecpt.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnPrintRecpt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnPrintRecpt.Font = new System.Drawing.Font("Bahnschrift", 11.25F);
            this.BtnPrintRecpt.ForeColor = System.Drawing.Color.White;
            this.BtnPrintRecpt.Location = new System.Drawing.Point(327, 21);
            this.BtnPrintRecpt.Name = "BtnPrintRecpt";
            this.BtnPrintRecpt.Size = new System.Drawing.Size(116, 30);
            this.BtnPrintRecpt.TabIndex = 8;
            this.BtnPrintRecpt.Text = "Print";
            this.BtnPrintRecpt.UseVisualStyleBackColor = false;
            // 
            // BtnBackRecptF
            // 
            this.BtnBackRecptF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnBackRecptF.FlatAppearance.BorderSize = 0;
            this.BtnBackRecptF.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(53)))));
            this.BtnBackRecptF.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.BtnBackRecptF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnBackRecptF.Font = new System.Drawing.Font("Bahnschrift", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnBackRecptF.ForeColor = System.Drawing.Color.White;
            this.BtnBackRecptF.Location = new System.Drawing.Point(449, 21);
            this.BtnBackRecptF.Name = "BtnBackRecptF";
            this.BtnBackRecptF.Size = new System.Drawing.Size(116, 30);
            this.BtnBackRecptF.TabIndex = 10;
            this.BtnBackRecptF.Text = "Back ";
            this.BtnBackRecptF.UseVisualStyleBackColor = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.label13.Location = new System.Drawing.Point(83, 21);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(207, 30);
            this.label13.TabIndex = 1;
            this.label13.Text = "Avyra Hotel Receipt";
            // 
            // rtbReceipt
            // 
            this.rtbReceipt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(247)))), ((int)(((byte)(242)))));
            this.rtbReceipt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbReceipt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbReceipt.Location = new System.Drawing.Point(76, 93);
            this.rtbReceipt.Name = "rtbReceipt";
            this.rtbReceipt.Size = new System.Drawing.Size(442, 407);
            this.rtbReceipt.TabIndex = 10;
            this.rtbReceipt.Text = "";
            // 
            // ReceiptForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(594, 529);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.rtbReceipt);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ReceiptForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Avyra Hotel Reservation System";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button BtnPrintRecpt;
        private System.Windows.Forms.Button BtnBackRecptF;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.RichTextBox rtbReceipt;
    }
}