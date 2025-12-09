namespace ch_7IMAXTheatre_mckenna
{
    partial class UserControl1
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.picIMAXTheatre = new System.Windows.Forms.PictureBox();
            this.cboTicketType = new System.Windows.Forms.ComboBox();
            this.btnCost = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblTickerLead = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtTicketInput = new System.Windows.Forms.TextBox();
            this.lblHeader = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picIMAXTheatre)).BeginInit();
            this.SuspendLayout();
            // 
            // picIMAXTheatre
            // 
            this.picIMAXTheatre.Location = new System.Drawing.Point(0, 0);
            this.picIMAXTheatre.Name = "picIMAXTheatre";
            this.picIMAXTheatre.Size = new System.Drawing.Size(386, 450);
            this.picIMAXTheatre.TabIndex = 0;
            this.picIMAXTheatre.TabStop = false;
            // 
            // cboTicketType
            // 
            this.cboTicketType.FormattingEnabled = true;
            this.cboTicketType.Location = new System.Drawing.Point(542, 140);
            this.cboTicketType.Name = "cboTicketType";
            this.cboTicketType.Size = new System.Drawing.Size(121, 21);
            this.cboTicketType.TabIndex = 1;
            // 
            // btnCost
            // 
            this.btnCost.Location = new System.Drawing.Point(565, 253);
            this.btnCost.Name = "btnCost";
            this.btnCost.Size = new System.Drawing.Size(75, 23);
            this.btnCost.TabIndex = 2;
            this.btnCost.Text = "button1";
            this.btnCost.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(565, 318);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 26);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "button2";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // lblTickerLead
            // 
            this.lblTickerLead.AutoSize = true;
            this.lblTickerLead.Location = new System.Drawing.Point(579, 179);
            this.lblTickerLead.Name = "lblTickerLead";
            this.lblTickerLead.Size = new System.Drawing.Size(35, 13);
            this.lblTickerLead.TabIndex = 4;
            this.lblTickerLead.Text = "label1";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(569, 385);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(35, 13);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "label2";
            // 
            // txtTicketInput
            // 
            this.txtTicketInput.Location = new System.Drawing.Point(565, 207);
            this.txtTicketInput.Name = "txtTicketInput";
            this.txtTicketInput.Size = new System.Drawing.Size(60, 20);
            this.txtTicketInput.TabIndex = 6;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Location = new System.Drawing.Point(562, 44);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(35, 13);
            this.lblHeader.TabIndex = 7;
            this.lblHeader.Text = "label3";
            // 
            // UserControl1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.txtTicketInput);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblTickerLead);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCost);
            this.Controls.Add(this.cboTicketType);
            this.Controls.Add(this.picIMAXTheatre);
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(800, 450);
            this.Load += new System.EventHandler(this.UserControl1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picIMAXTheatre)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picIMAXTheatre;
        private System.Windows.Forms.ComboBox cboTicketType;
        private System.Windows.Forms.Button btnCost;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblTickerLead;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtTicketInput;
        private System.Windows.Forms.Label lblHeader;
    }
}
