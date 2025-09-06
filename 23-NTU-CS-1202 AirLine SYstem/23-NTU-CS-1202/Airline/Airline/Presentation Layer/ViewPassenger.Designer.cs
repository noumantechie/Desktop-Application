namespace Airline.Presentation_Layer
{
    partial class ViewPassenger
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
            this.PaddTb = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.PpassTb = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.PnameTb = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.PidTb = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.gendcb = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.natcb = new System.Windows.Forms.ComboBox();
            this.PphoneTb = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnRecordPassenger = new System.Windows.Forms.Button();
            this.btnDeleteRecordPassenger = new System.Windows.Forms.Button();
            this.btnResetRecordPassenger = new System.Windows.Forms.Button();
            this.btnBackRecordPassenger = new System.Windows.Forms.Button();
            this.PassengerGDV = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblcross1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.PassengerGDV)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(383, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(240, 34);
            this.label1.TabIndex = 12;
            this.label1.Text = "View Passengers";
            // 
            // lblskyjet3
            // 
            this.lblskyjet3.AutoSize = true;
            this.lblskyjet3.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblskyjet3.ForeColor = System.Drawing.Color.Red;
            this.lblskyjet3.Location = new System.Drawing.Point(390, 41);
            this.lblskyjet3.Name = "lblskyjet3";
            this.lblskyjet3.Size = new System.Drawing.Size(195, 34);
            this.lblskyjet3.TabIndex = 11;
            this.lblskyjet3.Text = "SkyJet Airline";
            // 
            // PaddTb
            // 
            this.PaddTb.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PaddTb.ForeColor = System.Drawing.Color.Red;
            this.PaddTb.Location = new System.Drawing.Point(721, 169);
            this.PaddTb.Name = "PaddTb";
            this.PaddTb.Size = new System.Drawing.Size(289, 32);
            this.PaddTb.TabIndex = 35;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Navy;
            this.label5.Location = new System.Drawing.Point(602, 164);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 27);
            this.label5.TabIndex = 34;
            this.label5.Text = "Address";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // PpassTb
            // 
            this.PpassTb.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PpassTb.ForeColor = System.Drawing.Color.Red;
            this.PpassTb.Location = new System.Drawing.Point(296, 170);
            this.PpassTb.Name = "PpassTb";
            this.PpassTb.Size = new System.Drawing.Size(289, 32);
            this.PpassTb.TabIndex = 33;
            this.PpassTb.TextChanged += new System.EventHandler(this.txtRecordPassengerNumber_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Navy;
            this.label4.Location = new System.Drawing.Point(53, 170);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 27);
            this.label4.TabIndex = 32;
            this.label4.Text = "Passport ";
            // 
            // PnameTb
            // 
            this.PnameTb.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PnameTb.ForeColor = System.Drawing.Color.Red;
            this.PnameTb.Location = new System.Drawing.Point(721, 123);
            this.PnameTb.Name = "PnameTb";
            this.PnameTb.Size = new System.Drawing.Size(289, 32);
            this.PnameTb.TabIndex = 31;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Navy;
            this.label3.Location = new System.Drawing.Point(602, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 27);
            this.label3.TabIndex = 30;
            this.label3.Text = "Name";
            // 
            // PidTb
            // 
            this.PidTb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PidTb.ForeColor = System.Drawing.Color.Red;
            this.PidTb.Location = new System.Drawing.Point(296, 128);
            this.PidTb.Name = "PidTb";
            this.PidTb.Size = new System.Drawing.Size(289, 30);
            this.PidTb.TabIndex = 29;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(53, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(153, 27);
            this.label2.TabIndex = 28;
            this.label2.Text = "Passenger Id";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Navy;
            this.label8.Location = new System.Drawing.Point(600, 210);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(97, 27);
            this.label8.TabIndex = 39;
            this.label8.Text = "Gender";
            // 
            // gendcb
            // 
            this.gendcb.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gendcb.ForeColor = System.Drawing.Color.Red;
            this.gendcb.FormattingEnabled = true;
            this.gendcb.Items.AddRange(new object[] {
            "MALE",
            "FEMALE"});
            this.gendcb.Location = new System.Drawing.Point(721, 206);
            this.gendcb.Name = "gendcb";
            this.gendcb.Size = new System.Drawing.Size(289, 31);
            this.gendcb.TabIndex = 38;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Navy;
            this.label7.Location = new System.Drawing.Point(53, 210);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(133, 27);
            this.label7.TabIndex = 37;
            this.label7.Text = "Nationality";
            // 
            // natcb
            // 
            this.natcb.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.natcb.ForeColor = System.Drawing.Color.Red;
            this.natcb.FormattingEnabled = true;
            this.natcb.Items.AddRange(new object[] {
            "Pakistan",
            "France.",
            "Germany.",
            "Iceland.",
            "Denmark.",
            "Netherlands.",
            "Norway.",
            "Sweden."});
            this.natcb.Location = new System.Drawing.Point(297, 210);
            this.natcb.Name = "natcb";
            this.natcb.Size = new System.Drawing.Size(288, 31);
            this.natcb.TabIndex = 36;
            // 
            // PphoneTb
            // 
            this.PphoneTb.Location = new System.Drawing.Point(532, 275);
            this.PphoneTb.Name = "PphoneTb";
            this.PphoneTb.Size = new System.Drawing.Size(289, 22);
            this.PphoneTb.TabIndex = 41;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Navy;
            this.label6.Location = new System.Drawing.Point(380, 269);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 27);
            this.label6.TabIndex = 40;
            this.label6.Text = "Phone";
            // 
            // btnRecordPassenger
            // 
            this.btnRecordPassenger.BackColor = System.Drawing.Color.Navy;
            this.btnRecordPassenger.FlatAppearance.BorderSize = 0;
            this.btnRecordPassenger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordPassenger.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecordPassenger.ForeColor = System.Drawing.Color.White;
            this.btnRecordPassenger.Location = new System.Drawing.Point(260, 339);
            this.btnRecordPassenger.Name = "btnRecordPassenger";
            this.btnRecordPassenger.Size = new System.Drawing.Size(144, 54);
            this.btnRecordPassenger.TabIndex = 46;
            this.btnRecordPassenger.Text = "Update";
            this.btnRecordPassenger.UseVisualStyleBackColor = false;
            this.btnRecordPassenger.Click += new System.EventHandler(this.btnRecordPassenger_Click);
            // 
            // btnDeleteRecordPassenger
            // 
            this.btnDeleteRecordPassenger.BackColor = System.Drawing.Color.Navy;
            this.btnDeleteRecordPassenger.FlatAppearance.BorderSize = 0;
            this.btnDeleteRecordPassenger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteRecordPassenger.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteRecordPassenger.ForeColor = System.Drawing.Color.White;
            this.btnDeleteRecordPassenger.Location = new System.Drawing.Point(410, 338);
            this.btnDeleteRecordPassenger.Name = "btnDeleteRecordPassenger";
            this.btnDeleteRecordPassenger.Size = new System.Drawing.Size(144, 54);
            this.btnDeleteRecordPassenger.TabIndex = 47;
            this.btnDeleteRecordPassenger.Text = "Delete";
            this.btnDeleteRecordPassenger.UseVisualStyleBackColor = false;
            this.btnDeleteRecordPassenger.Click += new System.EventHandler(this.btnDeleteRecordPassenger_Click);
            // 
            // btnResetRecordPassenger
            // 
            this.btnResetRecordPassenger.BackColor = System.Drawing.Color.Navy;
            this.btnResetRecordPassenger.FlatAppearance.BorderSize = 0;
            this.btnResetRecordPassenger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetRecordPassenger.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetRecordPassenger.ForeColor = System.Drawing.Color.White;
            this.btnResetRecordPassenger.Location = new System.Drawing.Point(560, 338);
            this.btnResetRecordPassenger.Name = "btnResetRecordPassenger";
            this.btnResetRecordPassenger.Size = new System.Drawing.Size(144, 54);
            this.btnResetRecordPassenger.TabIndex = 48;
            this.btnResetRecordPassenger.Text = "Reset";
            this.btnResetRecordPassenger.UseVisualStyleBackColor = false;
            this.btnResetRecordPassenger.Click += new System.EventHandler(this.btnResetRecordPassenger_Click);
            // 
            // btnBackRecordPassenger
            // 
            this.btnBackRecordPassenger.BackColor = System.Drawing.Color.Navy;
            this.btnBackRecordPassenger.FlatAppearance.BorderSize = 0;
            this.btnBackRecordPassenger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackRecordPassenger.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackRecordPassenger.ForeColor = System.Drawing.Color.White;
            this.btnBackRecordPassenger.Location = new System.Drawing.Point(710, 339);
            this.btnBackRecordPassenger.Name = "btnBackRecordPassenger";
            this.btnBackRecordPassenger.Size = new System.Drawing.Size(144, 54);
            this.btnBackRecordPassenger.TabIndex = 49;
            this.btnBackRecordPassenger.Text = "Back";
            this.btnBackRecordPassenger.UseVisualStyleBackColor = false;
            this.btnBackRecordPassenger.Click += new System.EventHandler(this.btnBackRecordPassenger_Click);
            // 
            // PassengerGDV
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.PassengerGDV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.PassengerGDV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.PassengerGDV.ColumnHeadersHeight = 30;
            this.PassengerGDV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.PassengerGDV.DefaultCellStyle = dataGridViewCellStyle3;
            this.PassengerGDV.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.PassengerGDV.Location = new System.Drawing.Point(24, 413);
            this.PassengerGDV.Name = "PassengerGDV";
            this.PassengerGDV.RowHeadersVisible = false;
            this.PassengerGDV.RowHeadersWidth = 51;
            this.PassengerGDV.RowTemplate.Height = 24;
            this.PassengerGDV.Size = new System.Drawing.Size(986, 232);
            this.PassengerGDV.TabIndex = 76;
            this.PassengerGDV.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.PassengerGDV.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.PassengerGDV.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.PassengerGDV.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.PassengerGDV.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.PassengerGDV.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.PassengerGDV.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.PassengerGDV.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.Navy;
            this.PassengerGDV.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.PassengerGDV.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PassengerGDV.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.PassengerGDV.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.PassengerGDV.ThemeStyle.HeaderStyle.Height = 30;
            this.PassengerGDV.ThemeStyle.ReadOnly = false;
            this.PassengerGDV.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.PassengerGDV.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.PassengerGDV.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PassengerGDV.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.PassengerGDV.ThemeStyle.RowsStyle.Height = 24;
            this.PassengerGDV.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.PassengerGDV.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.PassengerGDV.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.PassengerGDV_CellContentClick);
            // 
            // lblcross1
            // 
            this.lblcross1.AutoSize = true;
            this.lblcross1.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcross1.ForeColor = System.Drawing.Color.Navy;
            this.lblcross1.Location = new System.Drawing.Point(997, 0);
            this.lblcross1.Name = "lblcross1";
            this.lblcross1.Size = new System.Drawing.Size(34, 34);
            this.lblcross1.TabIndex = 78;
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
            this.panel2.TabIndex = 80;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Navy;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 676);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1031, 31);
            this.panel1.TabIndex = 81;
            // 
            // ViewPassenger
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1031, 707);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.PassengerGDV);
            this.Controls.Add(this.btnBackRecordPassenger);
            this.Controls.Add(this.btnResetRecordPassenger);
            this.Controls.Add(this.btnDeleteRecordPassenger);
            this.Controls.Add(this.btnRecordPassenger);
            this.Controls.Add(this.PphoneTb);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.gendcb);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.natcb);
            this.Controls.Add(this.PaddTb);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.PpassTb);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.PnameTb);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.PidTb);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblskyjet3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ViewPassenger";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ViewPassenger";
            this.Load += new System.EventHandler(this.ViewPassenger_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PassengerGDV)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblskyjet3;
        private System.Windows.Forms.TextBox PaddTb;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox PpassTb;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox PnameTb;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox PidTb;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox gendcb;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox natcb;
        private System.Windows.Forms.TextBox PphoneTb;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnRecordPassenger;
        private System.Windows.Forms.Button btnDeleteRecordPassenger;
        private System.Windows.Forms.Button btnResetRecordPassenger;
        private System.Windows.Forms.Button btnBackRecordPassenger;
        private Guna.UI2.WinForms.Guna2DataGridView PassengerGDV;
        private System.Windows.Forms.Label lblcross1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
    }
}