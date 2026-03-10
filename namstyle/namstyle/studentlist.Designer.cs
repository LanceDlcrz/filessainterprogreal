namespace namstyle
{
    partial class studentlist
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
            dataGridView1 = new DataGridView();
            label1 = new Label();
            txtSearch = new TextBox();
            btnSave = new Button();
            cbSection = new ComboBox();
            cbCourse = new ComboBox();
            txtAge = new TextBox();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnSearch = new Button();
            btnRefresh = new Button();
            label7 = new Label();
            textBox1 = new TextBox();
            label8 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(9, 110);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(488, 278);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 27);
            label1.Name = "label1";
            label1.Size = new Size(185, 21);
            label1.TabIndex = 2;
            label1.Text = "STUDENT MASTER LIST";
            label1.Click += label1_Click;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(12, 75);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(212, 27);
            txtSearch.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(622, 277);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(209, 38);
            btnSave.TabIndex = 23;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // cbSection
            // 
            cbSection.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbSection.FormattingEnabled = true;
            cbSection.Location = new Point(622, 210);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(209, 28);
            cbSection.TabIndex = 22;
            // 
            // cbCourse
            // 
            cbCourse.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(622, 176);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(209, 28);
            cbCourse.TabIndex = 21;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(622, 244);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(209, 27);
            txtAge.TabIndex = 20;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(622, 143);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(209, 27);
            txtLastName.TabIndex = 19;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(622, 110);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(209, 27);
            txtFirstName.TabIndex = 18;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(570, 244);
            label6.Name = "label6";
            label6.Size = new Size(44, 21);
            label6.TabIndex = 17;
            label6.Text = "Age:";
            label6.Click += label6_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(543, 210);
            label5.Name = "label5";
            label5.Size = new Size(71, 21);
            label5.TabIndex = 16;
            label5.Text = "Section:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(548, 178);
            label4.Name = "label4";
            label4.Size = new Size(66, 21);
            label4.TabIndex = 15;
            label4.Text = "Course:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(519, 145);
            label3.Name = "label3";
            label3.Size = new Size(94, 21);
            label3.TabIndex = 14;
            label3.Text = "Last Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(517, 112);
            label2.Name = "label2";
            label2.Size = new Size(96, 21);
            label2.TabIndex = 13;
            label2.Text = "First Name:";
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(230, 74);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(118, 30);
            btnSearch.TabIndex = 24;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(379, 27);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(118, 30);
            btnRefresh.TabIndex = 25;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(582, 9);
            label7.Name = "label7";
            label7.Size = new Size(265, 21);
            label7.TabIndex = 26;
            label7.Text = "UPDATE STUDENT INFORMATION";
            label7.Click += label7_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(622, 78);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(206, 27);
            textBox1.TabIndex = 27;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(582, 80);
            label8.Name = "label8";
            label8.Size = new Size(31, 21);
            label8.TabIndex = 28;
            label8.Text = "ID:";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(622, 321);
            button1.Name = "button1";
            button1.Size = new Size(209, 38);
            button1.TabIndex = 29;
            button1.Text = "DELETE RECORD";
            button1.UseVisualStyleBackColor = true;
            // 
            // studentlist
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(868, 450);
            Controls.Add(button1);
            Controls.Add(label8);
            Controls.Add(textBox1);
            Controls.Add(label7);
            Controls.Add(btnRefresh);
            Controls.Add(btnSearch);
            Controls.Add(btnSave);
            Controls.Add(cbSection);
            Controls.Add(cbCourse);
            Controls.Add(txtAge);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtSearch);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "studentlist";
            Text = "studentlist";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private TextBox txtSearch;
        private Button btnSave;
        private ComboBox cbSection;
        private ComboBox cbCourse;
        private TextBox txtAge;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnSearch;
        private Button btnRefresh;
        private Label label7;
        private TextBox textBox1;
        private Label label8;
        private Button button1;
    }
}