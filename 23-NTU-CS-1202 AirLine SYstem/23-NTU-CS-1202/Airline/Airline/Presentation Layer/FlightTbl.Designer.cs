namespace Airline.Presentation_Layer
{
    partial class FlightTbl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FlightTbl));
            this.lblskyjet3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Fsrc = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDestination = new System.Windows.Forms.Label();
            this.FDest = new System.Windows.Forms.ComboBox();
            this.lbTakeofDate = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.FSeatNum = new System.Windows.Forms.TextBox();
            this.btnRecordNewBack = new System.Windows.Forms.Button();
            this.btnRecordNewReset2 = new System.Windows.Forms.Button();
            this.btnRecordNewlogin = new System.Windows.Forms.Button();
            this.btnRecordNewiInViewFlight = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.FDate = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblskyjet3
            // 
            this.lblskyjet3.AutoSize = true;
            this.lblskyjet3.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblskyjet3.ForeColor = System.Drawing.Color.Red;
            this.lblskyjet3.Location = new System.Drawing.Point(361, 17);
            this.lblskyjet3.Name = "lblskyjet3";
            this.lblskyjet3.Size = new System.Drawing.Size(195, 34);
            this.lblskyjet3.TabIndex = 5;
            this.lblskyjet3.Text = "SkyJet Airline";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(326, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(259, 34);
            this.label1.TabIndex = 6;
            this.label1.Text = "Record New Flight";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(12, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 27);
            this.label2.TabIndex = 7;
            this.label2.Text = "Flight Code";
            // 
            // Fsrc
            // 
            this.Fsrc.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Fsrc.ForeColor = System.Drawing.Color.Red;
            this.Fsrc.FormattingEnabled = true;
            this.Fsrc.Items.AddRange(new object[] {
            "Faisalabad",
            "Islamabad",
            "Lahore",
            "Karachi",
            "Multan"});
            this.Fsrc.Location = new System.Drawing.Point(187, 215);
            this.Fsrc.Name = "Fsrc";
            this.Fsrc.Size = new System.Drawing.Size(294, 31);
            this.Fsrc.TabIndex = 8;
            this.Fsrc.SelectedIndexChanged += new System.EventHandler(this.Fsrc_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Navy;
            this.label3.Location = new System.Drawing.Point(12, 215);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 27);
            this.label3.TabIndex = 10;
            this.label3.Text = "Source";
            // 
            // lblDestination
            // 
            this.lblDestination.AutoSize = true;
            this.lblDestination.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestination.ForeColor = System.Drawing.Color.Navy;
            this.lblDestination.Location = new System.Drawing.Point(12, 280);
            this.lblDestination.Name = "lblDestination";
            this.lblDestination.Size = new System.Drawing.Size(137, 27);
            this.lblDestination.TabIndex = 11;
            this.lblDestination.Text = "Destination";
            // 
            // FDest
            // 
            this.FDest.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDest.ForeColor = System.Drawing.Color.Red;
            this.FDest.FormattingEnabled = true;
            this.FDest.Items.AddRange(new object[] {
            "Dubai",
            "America",
            "Switzerland",
            "Saudi Arabia",
            "Iran",
            "Turkey "});
            this.FDest.Location = new System.Drawing.Point(187, 280);
            this.FDest.Name = "FDest";
            this.FDest.Size = new System.Drawing.Size(294, 31);
            this.FDest.TabIndex = 12;
            this.FDest.SelectedIndexChanged += new System.EventHandler(this.cmbDestination_SelectedIndexChanged);
            // 
            // lbTakeofDate
            // 
            this.lbTakeofDate.AutoSize = true;
            this.lbTakeofDate.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTakeofDate.ForeColor = System.Drawing.Color.Navy;
            this.lbTakeofDate.Location = new System.Drawing.Point(12, 345);
            this.lbTakeofDate.Name = "lbTakeofDate";
            this.lbTakeofDate.Size = new System.Drawing.Size(139, 27);
            this.lbTakeofDate.TabIndex = 13;
            this.lbTakeofDate.Text = "TakeofDate";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Navy;
            this.label6.Location = new System.Drawing.Point(12, 422);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(157, 27);
            this.label6.TabIndex = 15;
            this.label6.Text = "Num of Seats";
            // 
            // FSeatNum
            // 
            this.FSeatNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FSeatNum.ForeColor = System.Drawing.Color.Red;
            this.FSeatNum.Location = new System.Drawing.Point(187, 419);
            this.FSeatNum.Name = "FSeatNum";
            this.FSeatNum.Size = new System.Drawing.Size(294, 30);
            this.FSeatNum.TabIndex = 16;
            // 
            // btnRecordNewBack
            // 
            this.btnRecordNewBack.BackColor = System.Drawing.Color.Navy;
            this.btnRecordNewBack.FlatAppearance.BorderSize = 0;
            this.btnRecordNewBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordNewBack.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecordNewBack.ForeColor = System.Drawing.Color.White;
            this.btnRecordNewBack.Location = new System.Drawing.Point(643, 479);
            this.btnRecordNewBack.Name = "btnRecordNewBack";
            this.btnRecordNewBack.Size = new System.Drawing.Size(147, 58);
            this.btnRecordNewBack.TabIndex = 19;
            this.btnRecordNewBack.Text = "Back";
            this.btnRecordNewBack.UseVisualStyleBackColor = false;
            this.btnRecordNewBack.Click += new System.EventHandler(this.btnRecordNewBack_Click);
            // 
            // btnRecordNewReset2
            // 
            this.btnRecordNewReset2.BackColor = System.Drawing.Color.Navy;
            this.btnRecordNewReset2.FlatAppearance.BorderSize = 0;
            this.btnRecordNewReset2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordNewReset2.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecordNewReset2.ForeColor = System.Drawing.Color.White;
            this.btnRecordNewReset2.Location = new System.Drawing.Point(478, 479);
            this.btnRecordNewReset2.Name = "btnRecordNewReset2";
            this.btnRecordNewReset2.Size = new System.Drawing.Size(147, 58);
            this.btnRecordNewReset2.TabIndex = 18;
            this.btnRecordNewReset2.Text = "Reset";
            this.btnRecordNewReset2.UseVisualStyleBackColor = false;
            this.btnRecordNewReset2.Click += new System.EventHandler(this.btnRecordNewReset2_Click);
            // 
            // btnRecordNewlogin
            // 
            this.btnRecordNewlogin.BackColor = System.Drawing.Color.Navy;
            this.btnRecordNewlogin.FlatAppearance.BorderSize = 0;
            this.btnRecordNewlogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordNewlogin.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecordNewlogin.ForeColor = System.Drawing.Color.White;
            this.btnRecordNewlogin.Location = new System.Drawing.Point(315, 479);
            this.btnRecordNewlogin.Name = "btnRecordNewlogin";
            this.btnRecordNewlogin.Size = new System.Drawing.Size(147, 58);
            this.btnRecordNewlogin.TabIndex = 17;
            this.btnRecordNewlogin.Text = "Record";
            this.btnRecordNewlogin.UseVisualStyleBackColor = false;
            this.btnRecordNewlogin.Click += new System.EventHandler(this.btnRecordNewlogin_Click);
            // 
            // btnRecordNewiInViewFlight
            // 
            this.btnRecordNewiInViewFlight.BackColor = System.Drawing.Color.Navy;
            this.btnRecordNewiInViewFlight.FlatAppearance.BorderSize = 0;
            this.btnRecordNewiInViewFlight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordNewiInViewFlight.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecordNewiInViewFlight.ForeColor = System.Drawing.Color.White;
            this.btnRecordNewiInViewFlight.Location = new System.Drawing.Point(442, 553);
            this.btnRecordNewiInViewFlight.Name = "btnRecordNewiInViewFlight";
            this.btnRecordNewiInViewFlight.Size = new System.Drawing.Size(201, 58);
            this.btnRecordNewiInViewFlight.TabIndex = 20;
            this.btnRecordNewiInViewFlight.Text = "View Flights";
            this.btnRecordNewiInViewFlight.UseVisualStyleBackColor = false;
            this.btnRecordNewiInViewFlight.Click += new System.EventHandler(this.btnRecordNewiInViewFlight_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(507, 117);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(450, 332);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 21;
            this.pictureBox1.TabStop = false;
            // 
            // FDate
            // 
            this.FDate.CalendarFont = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDate.CalendarForeColor = System.Drawing.Color.Red;
            this.FDate.CalendarMonthBackground = System.Drawing.Color.Red;
            this.FDate.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText;
            this.FDate.CalendarTitleForeColor = System.Drawing.Color.Red;
            this.FDate.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDate.Location = new System.Drawing.Point(187, 341);
            this.FDate.Name = "FDate";
            this.FDate.Size = new System.Drawing.Size(294, 32);
            this.FDate.TabIndex = 22;
            // 
            // FlightTbl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(990, 623);
            this.Controls.Add(this.FDate);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnRecordNewiInViewFlight);
            this.Controls.Add(this.btnRecordNewBack);
            this.Controls.Add(this.btnRecordNewReset2);
            this.Controls.Add(this.btnRecordNewlogin);
            this.Controls.Add(this.FSeatNum);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lbTakeofDate);
            this.Controls.Add(this.FDest);
            this.Controls.Add(this.lblDestination);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Fsrc);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblskyjet3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FlightTbl";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FlightTbl";
            this.Load += new System.EventHandler(this.FlightTbl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblskyjet3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox Fsrc;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblDestination;
        private System.Windows.Forms.ComboBox FDest;
        private System.Windows.Forms.Label lbTakeofDate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox FSeatNum;
        private System.Windows.Forms.Button btnRecordNewBack;
        private System.Windows.Forms.Button btnRecordNewReset2;
        private System.Windows.Forms.Button btnRecordNewlogin;
        private System.Windows.Forms.Button btnRecordNewiInViewFlight;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DateTimePicker FDate;
    }
}