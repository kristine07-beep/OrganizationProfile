namespace OrganizationProfile
{
    partial class frmRegistration
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lblStudentNo = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtStudentNumber = new TextBox();
            txtLastName = new TextBox();
            txtAge = new TextBox();
            txtFirstName = new TextBox();
            txtContactNumber = new TextBox();
            cbGender = new ComboBox();
            dateTimePickerBirthday = new DateTimePicker();
            cbPrograms = new ComboBox();
            txtMiddleInitial = new TextBox();
            textMiddleInitial = new Label();
            btnRegister = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(272, 25);
            label1.Name = "label1";
            label1.Size = new Size(276, 45);
            label1.TabIndex = 0;
            label1.Text = "Registration";
            // 
            // lblStudentNo
            // 
            lblStudentNo.AutoSize = true;
            lblStudentNo.Location = new Point(30, 110);
            lblStudentNo.Name = "lblStudentNo";
            lblStudentNo.Size = new Size(70, 15);
            lblStudentNo.TabIndex = 1;
            lblStudentNo.Text = "Student No.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 155);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 2;
            label2.Text = "Last Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(72, 201);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 3;
            label3.Text = "Age";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(327, 107);
            label4.Name = "label4";
            label4.Size = new Size(53, 15);
            label4.TabIndex = 4;
            label4.Text = "Program";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(316, 158);
            label5.Name = "label5";
            label5.Size = new Size(64, 15);
            label5.TabIndex = 5;
            label5.Text = "First Name";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(335, 201);
            label6.Name = "label6";
            label6.Size = new Size(45, 15);
            label6.TabIndex = 6;
            label6.Text = "Gender";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(309, 248);
            label7.Name = "label7";
            label7.Size = new Size(71, 15);
            label7.TabIndex = 7;
            label7.Text = "Contact No.";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(49, 248);
            label8.Name = "label8";
            label8.Size = new Size(51, 15);
            label8.TabIndex = 8;
            label8.Text = "Birthday";
            // 
            // txtStudentNumber
            // 
            txtStudentNumber.Location = new Point(106, 107);
            txtStudentNumber.Name = "txtStudentNumber";
            txtStudentNumber.Size = new Size(182, 23);
            txtStudentNumber.TabIndex = 9;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(106, 155);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(182, 23);
            txtLastName.TabIndex = 10;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(106, 201);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(87, 23);
            txtAge.TabIndex = 11;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(386, 155);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(182, 23);
            txtFirstName.TabIndex = 13;
            // 
            // txtContactNumber
            // 
            txtContactNumber.Location = new Point(386, 245);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.Size = new Size(182, 23);
            txtContactNumber.TabIndex = 14;
            // 
            // cbGender
            // 
            cbGender.FormattingEnabled = true;
            cbGender.Location = new Point(386, 198);
            cbGender.Name = "cbGender";
            cbGender.Size = new Size(181, 23);
            cbGender.TabIndex = 15;
            // 
            // dateTimePickerBirthday
            // 
            dateTimePickerBirthday.Location = new Point(106, 240);
            dateTimePickerBirthday.Name = "dateTimePickerBirthday";
            dateTimePickerBirthday.Size = new Size(200, 23);
            dateTimePickerBirthday.TabIndex = 16;
            // 
            // cbPrograms
            // 
            cbPrograms.FormattingEnabled = true;
            cbPrograms.Location = new Point(387, 104);
            cbPrograms.Name = "cbPrograms";
            cbPrograms.Size = new Size(181, 23);
            cbPrograms.TabIndex = 17;
            // 
            // txtMiddleInitial
            // 
            txtMiddleInitial.Location = new Point(610, 152);
            txtMiddleInitial.Name = "txtMiddleInitial";
            txtMiddleInitial.Size = new Size(94, 23);
            txtMiddleInitial.TabIndex = 19;
            // 
            // textMiddleInitial
            // 
            textMiddleInitial.AutoSize = true;
            textMiddleInitial.Location = new Point(580, 158);
            textMiddleInitial.Name = "textMiddleInitial";
            textMiddleInitial.Size = new Size(24, 15);
            textMiddleInitial.TabIndex = 18;
            textMiddleInitial.Text = "M.I";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = SystemColors.ActiveCaption;
            btnRegister.Location = new Point(316, 306);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(124, 42);
            btnRegister.TabIndex = 20;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // frmRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(727, 385);
            Controls.Add(btnRegister);
            Controls.Add(txtMiddleInitial);
            Controls.Add(textMiddleInitial);
            Controls.Add(cbPrograms);
            Controls.Add(dateTimePickerBirthday);
            Controls.Add(cbGender);
            Controls.Add(txtContactNumber);
            Controls.Add(txtFirstName);
            Controls.Add(txtAge);
            Controls.Add(txtLastName);
            Controls.Add(txtStudentNumber);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblStudentNo);
            Controls.Add(label1);
            Name = "frmRegistration";
            Text = " ";
            Load += frmRegistration_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblStudentNo;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtStudentNumber;
        private TextBox txtLastName;
        private TextBox txtAge;
        private TextBox txtFirstName;
        private TextBox txtContactNumber;
        private ComboBox cbGender;
        private DateTimePicker dateTimePickerBirthday;
        private ComboBox cbPrograms;
        private TextBox txtMiddleInitial;
        private Label textMiddleInitial;
        private Button btnRegister;
    }
}
