namespace Airline.Presentation_Layer
{
    partial class TicketCancelation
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.TidCb = new System.Windows.Forms.ComboBox();
            this.txtCancelFlightCode = new System.Windows.Forms.Label();
            this.txtCancelTicketId = new System.Windows.Forms.Label();
            this.CanId = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblskyjet3 = new System.Windows.Forms.Label();
            this.FcodeTb = new System.Windows.Forms.TextBox();
            this.CancDate = new System.Windows.Forms.DateTimePicker();
            this.lbTakeofDate = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.CancelGDV = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btnBackTicketCancelation = new System.Windows.Forms.Button();
            this.btnResetTicketCancelation = new System.Windows.Forms.Button();
            this.Cancel = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.lblcross1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.CancelGDV)).BeginInit();
            this.SuspendLayout();
            // 
            // TidCb
            // 
            this.TidCb.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TidCb.ForeColor = System.Drawing.Color.Red;
            this.TidCb.FormattingEnabled = true;
            this.TidCb.Location = new System.Drawing.Point(683, 139);
            this.TidCb.Name = "TidCb";
            this.TidCb.Size = new System.Drawing.Size(289, 31);
            this.TidCb.TabIndex = 77;
            this.TidCb.SelectionChangeCommitted += new System.EventHandler(this.TidCb_SelectionChangeCommitted);
            // 
            // txtCancelFlightCode
            // 
            this.txtCancelFlightCode.AutoSize = true;
            this.txtCancelFlightCode.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCancelFlightCode.ForeColor = System.Drawing.Color.Navy;
            this.txtCancelFlightCode.Location = new System.Drawing.Point(42, 206);
            this.txtCancelFlightCode.Name = "txtCancelFlightCode";
            this.txtCancelFlightCode.Size = new System.Drawing.Size(140, 27);
            this.txtCancelFlightCode.TabIndex = 74;
            this.txtCancelFlightCode.Text = "Flight Code";
            // 
            // txtCancelTicketId
            // 
            this.txtCancelTicketId.AutoSize = true;
            this.txtCancelTicketId.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCancelTicketId.ForeColor = System.Drawing.Color.Navy;
            this.txtCancelTicketId.Location = new System.Drawing.Point(547, 143);
            this.txtCancelTicketId.Name = "txtCancelTicketId";
            this.txtCancelTicketId.Size = new System.Drawing.Size(105, 27);
            this.txtCancelTicketId.TabIndex = 73;
            this.txtCancelTicketId.Text = "Ticket Id";
            // 
            // CanId
            // 
            this.CanId.Location = new System.Drawing.Point(220, 148);
            this.CanId.Name = "CanId";
            this.CanId.Size = new System.Drawing.Size(289, 22);
            this.CanId.TabIndex = 72;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(42, 148);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(158, 27);
            this.label2.TabIndex = 71;
            this.label2.Text = "Cancelled Id";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(375, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(277, 34);
            this.label1.TabIndex = 80;
            this.label1.Text = "Ticket Cancellation";
            // 
            // lblskyjet3
            // 
            this.lblskyjet3.AutoSize = true;
            this.lblskyjet3.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblskyjet3.ForeColor = System.Drawing.Color.Red;
            this.lblskyjet3.Location = new System.Drawing.Point(401, 9);
            this.lblskyjet3.Name = "lblskyjet3";
            this.lblskyjet3.Size = new System.Drawing.Size(195, 34);
            this.lblskyjet3.TabIndex = 79;
            this.lblskyjet3.Text = "SkyJet Airline";
            // 
            // FcodeTb
            // 
            this.FcodeTb.Location = new System.Drawing.Point(220, 211);
            this.FcodeTb.Name = "FcodeTb";
            this.FcodeTb.Size = new System.Drawing.Size(289, 22);
            this.FcodeTb.TabIndex = 81;
            this.FcodeTb.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.FcodeTb.TextChanged += new System.EventHandler(this.FcodeTb_TextChanged);
            // 
            // CancDate
            // 
            this.CancDate.CalendarForeColor = System.Drawing.Color.Red;
            this.CancDate.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancDate.Location = new System.Drawing.Point(683, 200);
            this.CancDate.Name = "CancDate";
            this.CancDate.Size = new System.Drawing.Size(289, 32);
            this.CancDate.TabIndex = 83;
            // 
            // lbTakeofDate
            // 
            this.lbTakeofDate.AutoSize = true;
            this.lbTakeofDate.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTakeofDate.ForeColor = System.Drawing.Color.Navy;
            this.lbTakeofDate.Location = new System.Drawing.Point(547, 205);
            this.lbTakeofDate.Name = "lbTakeofDate";
            this.lbTakeofDate.Size = new System.Drawing.Size(65, 27);
            this.lbTakeofDate.TabIndex = 82;
            this.lbTakeofDate.Text = "Date";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(386, 352);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(266, 37);
            this.label10.TabIndex = 89;
            this.label10.Text = "Cancellations List";
            // 
            // CancelGDV
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.CancelGDV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.CancelGDV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.CancelGDV.ColumnHeadersHeight = 4;
            this.CancelGDV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.CancelGDV.DefaultCellStyle = dataGridViewCellStyle3;
            this.CancelGDV.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.CancelGDV.Location = new System.Drawing.Point(21, 410);
            this.CancelGDV.Name = "CancelGDV";
            this.CancelGDV.RowHeadersVisible = false;
            this.CancelGDV.RowHeadersWidth = 51;
            this.CancelGDV.RowTemplate.Height = 24;
            this.CancelGDV.Size = new System.Drawing.Size(982, 249);
            this.CancelGDV.TabIndex = 88;
            this.CancelGDV.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.CancelGDV.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.CancelGDV.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.CancelGDV.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.CancelGDV.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.CancelGDV.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.CancelGDV.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.CancelGDV.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.CancelGDV.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.CancelGDV.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelGDV.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.CancelGDV.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.CancelGDV.ThemeStyle.HeaderStyle.Height = 4;
            this.CancelGDV.ThemeStyle.ReadOnly = false;
            this.CancelGDV.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.CancelGDV.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.CancelGDV.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelGDV.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.CancelGDV.ThemeStyle.RowsStyle.Height = 24;
            this.CancelGDV.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.CancelGDV.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.CancelGDV.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gdvTicketCancelation_CellContentClick);
            // 
            // btnBackTicketCancelation
            // 
            this.btnBackTicketCancelation.BackColor = System.Drawing.Color.Navy;
            this.btnBackTicketCancelation.FlatAppearance.BorderSize = 0;
            this.btnBackTicketCancelation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackTicketCancelation.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackTicketCancelation.ForeColor = System.Drawing.Color.White;
            this.btnBackTicketCancelation.Location = new System.Drawing.Point(651, 276);
            this.btnBackTicketCancelation.Name = "btnBackTicketCancelation";
            this.btnBackTicketCancelation.Size = new System.Drawing.Size(144, 54);
            this.btnBackTicketCancelation.TabIndex = 87;
            this.btnBackTicketCancelation.Text = "Back";
            this.btnBackTicketCancelation.UseVisualStyleBackColor = false;
            this.btnBackTicketCancelation.Click += new System.EventHandler(this.btnBackTicketCancelation_Click);
            // 
            // btnResetTicketCancelation
            // 
            this.btnResetTicketCancelation.BackColor = System.Drawing.Color.Navy;
            this.btnResetTicketCancelation.FlatAppearance.BorderSize = 0;
            this.btnResetTicketCancelation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetTicketCancelation.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetTicketCancelation.ForeColor = System.Drawing.Color.White;
            this.btnResetTicketCancelation.Location = new System.Drawing.Point(468, 276);
            this.btnResetTicketCancelation.Name = "btnResetTicketCancelation";
            this.btnResetTicketCancelation.Size = new System.Drawing.Size(144, 54);
            this.btnResetTicketCancelation.TabIndex = 86;
            this.btnResetTicketCancelation.Text = "Clear";
            this.btnResetTicketCancelation.UseVisualStyleBackColor = false;
            this.btnResetTicketCancelation.Click += new System.EventHandler(this.btnResetTicketCancelation_Click);
            // 
            // Cancel
            // 
            this.Cancel.BackColor = System.Drawing.Color.Navy;
            this.Cancel.FlatAppearance.BorderSize = 0;
            this.Cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Cancel.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cancel.ForeColor = System.Drawing.Color.White;
            this.Cancel.Location = new System.Drawing.Point(284, 276);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(144, 54);
            this.Cancel.TabIndex = 85;
            this.Cancel.Text = "Cancel";
            this.Cancel.UseVisualStyleBackColor = false;
            this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Navy;
            this.label6.Location = new System.Drawing.Point(297, 277);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 27);
            this.label6.TabIndex = 84;
            this.label6.Text = "Phone";
            // 
            // lblcross1
            // 
            this.lblcross1.AutoSize = true;
            this.lblcross1.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcross1.ForeColor = System.Drawing.Color.Red;
            this.lblcross1.Location = new System.Drawing.Point(948, 9);
            this.lblcross1.Name = "lblcross1";
            this.lblcross1.Size = new System.Drawing.Size(34, 34);
            this.lblcross1.TabIndex = 90;
            this.lblcross1.Text = "X";
            this.lblcross1.Click += new System.EventHandler(this.lblcross1_Click);
            // 
            // TicketCancelation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 686);
            this.Controls.Add(this.lblcross1);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.CancelGDV);
            this.Controls.Add(this.btnBackTicketCancelation);
            this.Controls.Add(this.btnResetTicketCancelation);
            this.Controls.Add(this.Cancel);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.CancDate);
            this.Controls.Add(this.lbTakeofDate);
            this.Controls.Add(this.FcodeTb);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblskyjet3);
            this.Controls.Add(this.TidCb);
            this.Controls.Add(this.txtCancelFlightCode);
            this.Controls.Add(this.txtCancelTicketId);
            this.Controls.Add(this.CanId);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TicketCancelation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TicketCancelation";
            this.Load += new System.EventHandler(this.TicketCancelation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CancelGDV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox TidCb;
        private System.Windows.Forms.Label txtCancelFlightCode;
        private System.Windows.Forms.Label txtCancelTicketId;
        private System.Windows.Forms.TextBox CanId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblskyjet3;
        private System.Windows.Forms.TextBox FcodeTb;
        private System.Windows.Forms.DateTimePicker CancDate;
        private System.Windows.Forms.Label lbTakeofDate;
        private System.Windows.Forms.Label label10;
        private Guna.UI2.WinForms.Guna2DataGridView CancelGDV;
        private System.Windows.Forms.Button btnBackTicketCancelation;
        private System.Windows.Forms.Button btnResetTicketCancelation;
        private System.Windows.Forms.Button Cancel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblcross1;
    }
}