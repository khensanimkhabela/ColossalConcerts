namespace ColossalConcerts
{
    partial class Booking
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bookingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblOutputMessage = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblCost = new System.Windows.Forms.Label();
            this.cmbConcert = new System.Windows.Forms.ComboBox();
            this.nudNumPeople = new System.Windows.Forms.NumericUpDown();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdbDbn = new System.Windows.Forms.RadioButton();
            this.rdbCPT = new System.Windows.Forms.RadioButton();
            this.rdbJoburg = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rdbSeated = new System.Windows.Forms.RadioButton();
            this.rdbGeneral = new System.Windows.Forms.RadioButton();
            this.rdbGoldCircle = new System.Windows.Forms.RadioButton();
            this.ckbProgramme = new System.Windows.Forms.CheckBox();
            this.ckbLimo = new System.Windows.Forms.CheckBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumPeople)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.bookingToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1038, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clearToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(54, 29);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // clearToolStripMenuItem
            // 
            this.clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            this.clearToolStripMenuItem.Size = new System.Drawing.Size(153, 34);
            this.clearToolStripMenuItem.Text = "Clear";
            this.clearToolStripMenuItem.Click += new System.EventHandler(this.clearToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(153, 34);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // bookingToolStripMenuItem
            // 
            this.bookingToolStripMenuItem.Name = "bookingToolStripMenuItem";
            this.bookingToolStripMenuItem.Size = new System.Drawing.Size(94, 29);
            this.bookingToolStripMenuItem.Text = "Booking";
            this.bookingToolStripMenuItem.Click += new System.EventHandler(this.bookingToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(33, 128);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "CONCERT ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Sans", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(238, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(330, 32);
            this.label2.TabIndex = 2;
            this.label2.Text = "COLOSSAL CONCERTS";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(33, 175);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(172, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "NUMBER OF PEOPLE";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(33, 218);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "DATE";
            // 
            // lblOutputMessage
            // 
            this.lblOutputMessage.AutoSize = true;
            this.lblOutputMessage.Location = new System.Drawing.Point(33, 370);
            this.lblOutputMessage.Name = "lblOutputMessage";
            this.lblOutputMessage.Size = new System.Drawing.Size(64, 20);
            this.lblOutputMessage.TabIndex = 5;
            this.lblOutputMessage.Text = "XXXXX";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(33, 406);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(214, 20);
            this.label6.TabIndex = 6;
            this.label6.Text = "THE TOTAL COST WILL BE ";
            // 
            // lblCost
            // 
            this.lblCost.AutoSize = true;
            this.lblCost.Location = new System.Drawing.Point(253, 406);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(40, 20);
            this.lblCost.TabIndex = 7;
            this.lblCost.Text = "0.00";
            // 
            // cmbConcert
            // 
            this.cmbConcert.FormattingEnabled = true;
            this.cmbConcert.Location = new System.Drawing.Point(244, 119);
            this.cmbConcert.Name = "cmbConcert";
            this.cmbConcert.Size = new System.Drawing.Size(152, 28);
            this.cmbConcert.TabIndex = 8;
            // 
            // nudNumPeople
            // 
            this.nudNumPeople.Location = new System.Drawing.Point(244, 175);
            this.nudNumPeople.Name = "nudNumPeople";
            this.nudNumPeople.Size = new System.Drawing.Size(152, 26);
            this.nudNumPeople.TabIndex = 9;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(244, 218);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(304, 26);
            this.dateTimePicker1.TabIndex = 10;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbDbn);
            this.groupBox1.Controls.Add(this.rdbCPT);
            this.groupBox1.Controls.Add(this.rdbJoburg);
            this.groupBox1.Location = new System.Drawing.Point(610, 119);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(189, 149);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "CITY";
            // 
            // rdbDbn
            // 
            this.rdbDbn.AutoSize = true;
            this.rdbDbn.Location = new System.Drawing.Point(7, 95);
            this.rdbDbn.Name = "rdbDbn";
            this.rdbDbn.Size = new System.Drawing.Size(103, 24);
            this.rdbDbn.TabIndex = 2;
            this.rdbDbn.TabStop = true;
            this.rdbDbn.Text = "DURBAN";
            this.rdbDbn.UseVisualStyleBackColor = true;
            this.rdbDbn.CheckedChanged += new System.EventHandler(this.rdbDbn_CheckedChanged);
            // 
            // rdbCPT
            // 
            this.rdbCPT.AutoSize = true;
            this.rdbCPT.Location = new System.Drawing.Point(7, 58);
            this.rdbCPT.Name = "rdbCPT";
            this.rdbCPT.Size = new System.Drawing.Size(128, 24);
            this.rdbCPT.TabIndex = 1;
            this.rdbCPT.TabStop = true;
            this.rdbCPT.Text = "CAPE TOWN";
            this.rdbCPT.UseVisualStyleBackColor = true;
            // 
            // rdbJoburg
            // 
            this.rdbJoburg.AutoSize = true;
            this.rdbJoburg.Location = new System.Drawing.Point(7, 26);
            this.rdbJoburg.Name = "rdbJoburg";
            this.rdbJoburg.Size = new System.Drawing.Size(169, 24);
            this.rdbJoburg.TabIndex = 0;
            this.rdbJoburg.TabStop = true;
            this.rdbJoburg.Text = "JOHANNESBURG";
            this.rdbJoburg.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rdbSeated);
            this.groupBox2.Controls.Add(this.rdbGeneral);
            this.groupBox2.Controls.Add(this.rdbGoldCircle);
            this.groupBox2.Location = new System.Drawing.Point(826, 128);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 140);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "SEATING";
            // 
            // rdbSeated
            // 
            this.rdbSeated.AutoSize = true;
            this.rdbSeated.Location = new System.Drawing.Point(7, 86);
            this.rdbSeated.Name = "rdbSeated";
            this.rdbSeated.Size = new System.Drawing.Size(99, 24);
            this.rdbSeated.TabIndex = 2;
            this.rdbSeated.TabStop = true;
            this.rdbSeated.Text = "SEATED";
            this.rdbSeated.UseVisualStyleBackColor = true;
            // 
            // rdbGeneral
            // 
            this.rdbGeneral.AutoSize = true;
            this.rdbGeneral.Location = new System.Drawing.Point(7, 56);
            this.rdbGeneral.Name = "rdbGeneral";
            this.rdbGeneral.Size = new System.Drawing.Size(187, 24);
            this.rdbGeneral.TabIndex = 1;
            this.rdbGeneral.TabStop = true;
            this.rdbGeneral.Text = "GENERAL SEATING";
            this.rdbGeneral.UseVisualStyleBackColor = true;
            // 
            // rdbGoldCircle
            // 
            this.rdbGoldCircle.AutoSize = true;
            this.rdbGoldCircle.Location = new System.Drawing.Point(7, 26);
            this.rdbGoldCircle.Name = "rdbGoldCircle";
            this.rdbGoldCircle.Size = new System.Drawing.Size(165, 24);
            this.rdbGoldCircle.TabIndex = 0;
            this.rdbGoldCircle.TabStop = true;
            this.rdbGoldCircle.Text = "GOLDEN CIRCLE";
            this.rdbGoldCircle.UseVisualStyleBackColor = true;
            // 
            // ckbProgramme
            // 
            this.ckbProgramme.AutoSize = true;
            this.ckbProgramme.Location = new System.Drawing.Point(610, 294);
            this.ckbProgramme.Name = "ckbProgramme";
            this.ckbProgramme.Size = new System.Drawing.Size(151, 24);
            this.ckbProgramme.TabIndex = 13;
            this.ckbProgramme.Text = "PROGRAMME?";
            this.ckbProgramme.UseVisualStyleBackColor = true;
            // 
            // ckbLimo
            // 
            this.ckbLimo.AutoSize = true;
            this.ckbLimo.Location = new System.Drawing.Point(610, 324);
            this.ckbLimo.Name = "ckbLimo";
            this.ckbLimo.Size = new System.Drawing.Size(251, 24);
            this.ckbLimo.TabIndex = 14;
            this.ckbLimo.Text = "LIMO AND DRINK SERVICE?";
            this.ckbLimo.UseVisualStyleBackColor = true;
            // 
            // Booking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1038, 450);
            this.Controls.Add(this.ckbLimo);
            this.Controls.Add(this.ckbProgramme);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.nudNumPeople);
            this.Controls.Add(this.cmbConcert);
            this.Controls.Add(this.lblCost);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblOutputMessage);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Booking";
            this.Text = "BOOKING";
            this.Load += new System.EventHandler(this.Booking_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumPeople)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bookingToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblOutputMessage;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.ComboBox cmbConcert;
        private System.Windows.Forms.NumericUpDown nudNumPeople;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdbDbn;
        private System.Windows.Forms.RadioButton rdbCPT;
        private System.Windows.Forms.RadioButton rdbJoburg;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rdbSeated;
        private System.Windows.Forms.RadioButton rdbGeneral;
        private System.Windows.Forms.RadioButton rdbGoldCircle;
        private System.Windows.Forms.CheckBox ckbProgramme;
        private System.Windows.Forms.CheckBox ckbLimo;
    }
}