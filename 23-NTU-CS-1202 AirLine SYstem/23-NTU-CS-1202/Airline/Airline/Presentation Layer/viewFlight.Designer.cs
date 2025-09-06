namespace Airline.Presentation_Layer
{
    partial class viewFlight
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblskyjet3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbTakeofDate = new System.Windows.Forms.Label();
            this.FDstCb = new System.Windows.Forms.ComboBox();
            this.lblDestination = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.FCode = new System.Windows.Forms.TextBox();
            this.FSrcCb = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnViewFlightBack = new System.Windows.Forms.Button();
            this.btnViewFlightReset = new System.Windows.Forms.Button();
            this.btnViewFlightDelete = new System.Windows.Forms.Button();
            this.btnUpdate2 = new System.Windows.Forms.Button();
            this.Fseatnum = new System.Windows.Forms.TextBox();
            this.FlightGDV = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblcross1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.FDate = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.FlightGDV)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(363, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(314, 34);
            this.label1.TabIndex = 8;
            this.label1.Text = "View Scheduled Flight";
            // 
            // lblskyjet3
            // 
            this.lblskyjet3.AutoSize = true;
            this.lblskyjet3.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblskyjet3.ForeColor = System.Drawing.Color.Red;
            this.lblskyjet3.Location = new System.Drawing.Point(391, 34);
            this.lblskyjet3.Name = "lblskyjet3";
            this.lblskyjet3.Size = new System.Drawing.Size(195, 34);
            this.lblskyjet3.TabIndex = 7;
            this.lblskyjet3.Text = "SkyJet Airline";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Navy;
            this.label6.Location = new System.Drawing.Point(347, 247);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(157, 27);
            this.label6.TabIndex = 25;
            this.label6.Text = "Num of Seats";
            // 
            // lbTakeofDate
            // 
            this.lbTakeofDate.AutoSize = true;
            this.lbTakeofDate.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTakeofDate.ForeColor = System.Drawing.Color.Navy;
            this.lbTakeofDate.Location = new System.Drawing.Point(12, 173);
            this.lbTakeofDate.Name = "lbTakeofDate";
            this.lbTakeofDate.Size = new System.Drawing.Size(139, 27);
            this.lbTakeofDate.TabIndex = 23;
            this.lbTakeofDate.Text = "TakeofDate";
            // 
            // FDstCb
            // 
            this.FDstCb.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDstCb.ForeColor = System.Drawing.Color.Red;
            this.FDstCb.FormattingEnabled = true;
            this.FDstCb.Items.AddRange(new object[] {
            "Dubai",
            "America",
            "Switzerland",
            "Saudi Arabia",
            "Iran",
            "Turkey "});
            this.FDstCb.Location = new System.Drawing.Point(679, 171);
            this.FDstCb.Name = "FDstCb";
            this.FDstCb.Size = new System.Drawing.Size(291, 31);
            this.FDstCb.TabIndex = 22;
            // 
            // lblDestination
            // 
            this.lblDestination.AutoSize = true;
            this.lblDestination.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestination.ForeColor = System.Drawing.Color.Navy;
            this.lblDestination.Location = new System.Drawing.Point(521, 177);
            this.lblDestination.Name = "lblDestination";
            this.lblDestination.Size = new System.Drawing.Size(137, 27);
            this.lblDestination.TabIndex = 21;
            this.lblDestination.Text = "Destination";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Navy;
            this.label3.Location = new System.Drawing.Point(522, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 27);
            this.label3.TabIndex = 20;
            this.label3.Text = "Source";
            // 
            // FCode
            // 
            this.FCode.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FCode.ForeColor = System.Drawing.Color.Red;
            this.FCode.Location = new System.Drawing.Point(200, 123);
            this.FCode.Name = "FCode";
            this.FCode.Size = new System.Drawing.Size(291, 32);
            this.FCode.TabIndex = 19;
            this.FCode.TextChanged += new System.EventHandler(this.FCode_TextChanged);
            // 
            // FSrcCb
            // 
            this.FSrcCb.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FSrcCb.ForeColor = System.Drawing.Color.Red;
            this.FSrcCb.FormattingEnabled = true;
            this.FSrcCb.Items.AddRange(new object[] {
            "Faisalabad",
            "Islamabad",
            "Lahore",
            "Karachi",
            "Multan"});
            this.FSrcCb.Location = new System.Drawing.Point(679, 118);
            this.FSrcCb.Name = "FSrcCb";
            this.FSrcCb.Size = new System.Drawing.Size(291, 31);
            this.FSrcCb.TabIndex = 18;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(12, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 27);
            this.label2.TabIndex = 17;
            this.label2.Text = "Flight Code";
            // 
            // btnViewFlightBack
            // 
            this.btnViewFlightBack.BackColor = System.Drawing.Color.Navy;
            this.btnViewFlightBack.FlatAppearance.BorderSize = 0;
            this.btnViewFlightBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewFlightBack.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewFlightBack.ForeColor = System.Drawing.Color.White;
            this.btnViewFlightBack.Location = new System.Drawing.Point(743, 316);
            this.btnViewFlightBack.Name = "btnViewFlightBack";
            this.btnViewFlightBack.Size = new System.Drawing.Size(147, 58);
            this.btnViewFlightBack.TabIndex = 29;
            this.btnViewFlightBack.Text = "Back";
            this.btnViewFlightBack.UseVisualStyleBackColor = false;
            this.btnViewFlightBack.Click += new System.EventHandler(this.btnViewFlightBack_Click);
            // 
            // btnViewFlightReset
            // 
            this.btnViewFlightReset.BackColor = System.Drawing.Color.Navy;
            this.btnViewFlightReset.FlatAppearance.BorderSize = 0;
            this.btnViewFlightReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewFlightReset.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewFlightReset.ForeColor = System.Drawing.Color.White;
            this.btnViewFlightReset.Location = new System.Drawing.Point(581, 316);
            this.btnViewFlightReset.Name = "btnViewFlightReset";
            this.btnViewFlightReset.Size = new System.Drawing.Size(147, 58);
            this.btnViewFlightReset.TabIndex = 28;
            this.btnViewFlightReset.Text = "Reset";
            this.btnViewFlightReset.UseVisualStyleBackColor = false;
            this.btnViewFlightReset.Click += new System.EventHandler(this.btnViewFlightReset_Click);
            // 
            // btnViewFlightDelete
            // 
            this.btnViewFlightDelete.BackColor = System.Drawing.Color.Navy;
            this.btnViewFlightDelete.FlatAppearance.BorderSize = 0;
            this.btnViewFlightDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewFlightDelete.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewFlightDelete.ForeColor = System.Drawing.Color.White;
            this.btnViewFlightDelete.Location = new System.Drawing.Point(419, 316);
            this.btnViewFlightDelete.Name = "btnViewFlightDelete";
            this.btnViewFlightDelete.Size = new System.Drawing.Size(147, 58);
            this.btnViewFlightDelete.TabIndex = 27;
            this.btnViewFlightDelete.Text = "Delete";
            this.btnViewFlightDelete.UseVisualStyleBackColor = false;
            this.btnViewFlightDelete.Click += new System.EventHandler(this.btnViewFlightDelete_Click);
            // 
            // btnUpdate2
            // 
            this.btnUpdate2.BackColor = System.Drawing.Color.Navy;
            this.btnUpdate2.FlatAppearance.BorderSize = 0;
            this.btnUpdate2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate2.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate2.ForeColor = System.Drawing.Color.White;
            this.btnUpdate2.Location = new System.Drawing.Point(258, 316);
            this.btnUpdate2.Name = "btnUpdate2";
            this.btnUpdate2.Size = new System.Drawing.Size(147, 58);
            this.btnUpdate2.TabIndex = 30;
            this.btnUpdate2.Text = "Update";
            this.btnUpdate2.UseVisualStyleBackColor = false;
            this.btnUpdate2.Click += new System.EventHandler(this.btnUpdate2_Click);
            // 
            // Fseatnum
            // 
            this.Fseatnum.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Fseatnum.ForeColor = System.Drawing.Color.Red;
            this.Fseatnum.Location = new System.Drawing.Point(526, 242);
            this.Fseatnum.Name = "Fseatnum";
            this.Fseatnum.Size = new System.Drawing.Size(291, 32);
            this.Fseatnum.TabIndex = 32;
            // 
            // FlightGDV
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.FlightGDV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.FlightGDV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.FlightGDV.ColumnHeadersHeight = 4;
            this.FlightGDV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.FlightGDV.DefaultCellStyle = dataGridViewCellStyle3;
            this.FlightGDV.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.FlightGDV.Location = new System.Drawing.Point(29, 409);
            this.FlightGDV.Name = "FlightGDV";
            this.FlightGDV.RowHeadersVisible = false;
            this.FlightGDV.RowHeadersWidth = 51;
            this.FlightGDV.RowTemplate.Height = 24;
            this.FlightGDV.Size = new System.Drawing.Size(980, 249);
            this.FlightGDV.TabIndex = 78;
            this.FlightGDV.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.FlightGDV.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.FlightGDV.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.FlightGDV.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.FlightGDV.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.FlightGDV.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.FlightGDV.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.FlightGDV.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.FlightGDV.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.FlightGDV.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FlightGDV.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.FlightGDV.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.FlightGDV.ThemeStyle.HeaderStyle.Height = 4;
            this.FlightGDV.ThemeStyle.ReadOnly = false;
            this.FlightGDV.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.FlightGDV.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.FlightGDV.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FlightGDV.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.FlightGDV.ThemeStyle.RowsStyle.Height = 24;
            this.FlightGDV.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.FlightGDV.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.FlightGDV.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.FlightGDV_CellContentClick);
            // 
            // lblcross1
            // 
            this.lblcross1.AutoSize = true;
            this.lblcross1.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcross1.ForeColor = System.Drawing.Color.Navy;
            this.lblcross1.Location = new System.Drawing.Point(997, 0);
            this.lblcross1.Name = "lblcross1";
            this.lblcross1.Size = new System.Drawing.Size(34, 34);
            this.lblcross1.TabIndex = 79;
            this.lblcross1.Text = "X";
            this.lblcross1.Click += new System.EventHandler(this.lblcross1_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Crimson;
            this.panel2.Controls.Add(this.lblcross1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1031, 31);
            this.panel2.TabIndex = 81;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Navy;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 676);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1031, 31);
            this.panel1.TabIndex = 82;
            // 
            // FDate
            // 
            this.FDate.CalendarFont = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDate.CalendarForeColor = System.Drawing.Color.Red;
            this.FDate.CalendarMonthBackground = System.Drawing.Color.Red;
            this.FDate.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText;
            this.FDate.CalendarTitleForeColor = System.Drawing.Color.Red;
            this.FDate.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDate.Location = new System.Drawing.Point(200, 171);
            this.FDate.Name = "FDate";
            this.FDate.Size = new System.Drawing.Size(291, 32);
            this.FDate.TabIndex = 83;
            // 
            // viewFlight
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1031, 707);
            this.Controls.Add(this.FDate);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.FlightGDV);
            this.Controls.Add(this.Fseatnum);
            this.Controls.Add(this.btnUpdate2);
            this.Controls.Add(this.btnViewFlightBack);
            this.Controls.Add(this.btnViewFlightReset);
            this.Controls.Add(this.btnViewFlightDelete);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lbTakeofDate);
            this.Controls.Add(this.FDstCb);
            this.Controls.Add(this.lblDestination);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.FCode);
            this.Controls.Add(this.FSrcCb);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblskyjet3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "viewFlight";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "viewFlight";
            this.Load += new System.EventHandler(this.viewFlight_Load);
            ((System.ComponentModel.ISupportInitialize)(this.FlightGDV)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblskyjet3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbTakeofDate;
        private System.Windows.Forms.ComboBox FDstCb;
        private System.Windows.Forms.Label lblDestination;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox FCode;
        private System.Windows.Forms.ComboBox FSrcCb;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnViewFlightBack;
        private System.Windows.Forms.Button btnViewFlightReset;
        private System.Windows.Forms.Button btnViewFlightDelete;
        private System.Windows.Forms.Button btnUpdate2;
        private System.Windows.Forms.TextBox Fseatnum;
        private Guna.UI2.WinForms.Guna2DataGridView FlightGDV;
        private System.Windows.Forms.Label lblcross1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DateTimePicker FDate;
    }
}