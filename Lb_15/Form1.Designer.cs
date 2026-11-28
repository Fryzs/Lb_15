namespace Lb_15
{
    partial class Form1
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
            lblField4 = new System.Windows.Forms.Label();
            lblField3 = new System.Windows.Forms.Label();
            lblField2 = new System.Windows.Forms.Label();
            lblField1 = new System.Windows.Forms.Label();
            Login = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            comboBox1 = new ComboBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            menuStrip1 = new MenuStrip();
            userToolStripMenuItem = new ToolStripMenuItem();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // Login
            // 
            Login.Location = new System.Drawing.Point(20, 36);
            Login.Name = "Login";
            Login.Size = new System.Drawing.Size(120, 30);
            Login.TabIndex = 0;
            Login.Text = "Вхід";
            Login.UseVisualStyleBackColor = true;
            Login.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dataGridView1.Location = new System.Drawing.Point(20, 188);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dataGridView1.Size = new System.Drawing.Size(805, 272);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Поле 1";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Поле 2";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Поле 3";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Поле 4";
            Column4.Name = "Column4";
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(20, 144);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(110, 30);
            button1.TabIndex = 2;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // button2
            // 
            button2.Location = new System.Drawing.Point(260, 144);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(110, 30);
            button2.TabIndex = 3;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new System.Drawing.Point(140, 144);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(110, 30);
            button3.TabIndex = 4;
            button3.Text = "Edit";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new System.Drawing.Point(20, 106);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new System.Drawing.Size(190, 23);
            comboBox1.TabIndex = 5;
            // 
            // textBox1
            // 
            textBox1.Location = new System.Drawing.Point(225, 106);
            textBox1.Name = "textBox1";
            textBox1.Size = new System.Drawing.Size(190, 23);
            textBox1.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Location = new System.Drawing.Point(430, 106);
            textBox2.Name = "textBox2";
            textBox2.Size = new System.Drawing.Size(190, 23);
            textBox2.TabIndex = 8;
            // 
            // textBox3
            // 
            textBox3.Location = new System.Drawing.Point(635, 106);
            textBox3.Name = "textBox3";
            textBox3.Size = new System.Drawing.Size(190, 23);
            textBox3.TabIndex = 9;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { userToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1064, 24);
            menuStrip1.TabIndex = 10;
            menuStrip1.Text = "menuStrip1";
            // 
            // userToolStripMenuItem
            // 
            userToolStripMenuItem.Name = "userToolStripMenuItem";
            userToolStripMenuItem.Size = new Size(42, 20);
            userToolStripMenuItem.Text = "User";
            userToolStripMenuItem.Click += userToolStripMenuItem_Click;
            // 
            // button4
            // 
            button4.Location = new System.Drawing.Point(150, 36);
            button4.Name = "button4";
            button4.Size = new System.Drawing.Size(150, 30);
            button4.TabIndex = 11;
            button4.Text = "Користувачі";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // lblField1
            // 
            lblField1.AutoSize = true;
            lblField1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblField1.Location = new System.Drawing.Point(20, 84);
            lblField1.Name = "lblField1";
            lblField1.Text = "Поле 1";
            // 
            // lblField2
            // 
            lblField2.AutoSize = true;
            lblField2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblField2.Location = new System.Drawing.Point(225, 84);
            lblField2.Name = "lblField2";
            lblField2.Text = "Поле 2";
            // 
            // lblField3
            // 
            lblField3.AutoSize = true;
            lblField3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblField3.Location = new System.Drawing.Point(430, 84);
            lblField3.Name = "lblField3";
            lblField3.Text = "Поле 3";
            // 
            // lblField4
            // 
            lblField4.AutoSize = true;
            lblField4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblField4.Location = new System.Drawing.Point(635, 84);
            lblField4.Name = "lblField4";
            lblField4.Text = "Поле 4";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(845, 480);
            Controls.Add(lblField4);
            Controls.Add(lblField3);
            Controls.Add(lblField2);
            Controls.Add(lblField1);
            Controls.Add(button4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(comboBox1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(Login);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Label lblField4;
        private System.Windows.Forms.Label lblField3;
        private System.Windows.Forms.Label lblField2;
        private System.Windows.Forms.Label lblField1;

        private Button Login;
        private DataGridView dataGridView1;
        private Button button1;
        private Button button2;
        private Button button3;
        private ComboBox comboBox1;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private MenuStrip menuStrip1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private ToolStripMenuItem userToolStripMenuItem;
        private Button button4;
    }
}
