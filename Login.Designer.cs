namespace Assignment_4._2
{
    partial class Login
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
            splitContainer1 = new SplitContainer();
            tableLayoutPanel1 = new TableLayoutPanel();
            UserNameLabel = new Label();
            PasswordLabel = new Label();
            UsernameTextBox = new TextBox();
            LogInBtn = new Button();
            PasswordTextBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(tableLayoutPanel1);
            splitContainer1.Size = new Size(260, 303);
            splitContainer1.SplitterDistance = 38;
            splitContainer1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.Controls.Add(UserNameLabel, 0, 0);
            tableLayoutPanel1.Controls.Add(PasswordLabel, 0, 2);
            tableLayoutPanel1.Controls.Add(UsernameTextBox, 0, 1);
            tableLayoutPanel1.Controls.Add(LogInBtn, 0, 4);
            tableLayoutPanel1.Controls.Add(PasswordTextBox, 0, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.Size = new Size(260, 261);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // UserNameLabel
            // 
            UserNameLabel.Anchor = AnchorStyles.Top;
            UserNameLabel.AutoSize = true;
            UserNameLabel.Location = new Point(55, 0);
            UserNameLabel.Name = "UserNameLabel";
            UserNameLabel.Size = new Size(150, 32);
            UserNameLabel.TabIndex = 0;
            UserNameLabel.Text = "User Name";
            // 
            // PasswordLabel
            // 
            PasswordLabel.Anchor = AnchorStyles.Top;
            PasswordLabel.AutoSize = true;
            PasswordLabel.Location = new Point(64, 76);
            PasswordLabel.Name = "PasswordLabel";
            PasswordLabel.Size = new Size(132, 32);
            PasswordLabel.TabIndex = 1;
            PasswordLabel.Text = "Password";
            // 
            // UsernameTextBox
            // 
            UsernameTextBox.Anchor = AnchorStyles.Top;
            UsernameTextBox.Location = new Point(55, 35);
            UsernameTextBox.Name = "UsernameTextBox";
            UsernameTextBox.Size = new Size(150, 38);
            UsernameTextBox.TabIndex = 2;
            UsernameTextBox.Text = "Username";
            // 
            // LogInBtn
            // 
            LogInBtn.Anchor = AnchorStyles.Top;
            LogInBtn.AutoSize = true;
            LogInBtn.Location = new Point(80, 155);
            LogInBtn.Name = "LogInBtn";
            LogInBtn.Size = new Size(100, 42);
            LogInBtn.TabIndex = 3;
            LogInBtn.Text = "Log In";
            LogInBtn.UseVisualStyleBackColor = true;
            LogInBtn.Click += LogInBtn_Click;
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Anchor = AnchorStyles.Top;
            PasswordTextBox.Location = new Point(55, 111);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.Size = new Size(150, 38);
            PasswordTextBox.TabIndex = 4;
            PasswordTextBox.Text = "Password";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(16F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(260, 303);
            Controls.Add(splitContainer1);
            Font = new Font("Arial", 20F);
            Margin = new Padding(7, 6, 7, 6);
            Name = "Login";
            Text = "Login";
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private TableLayoutPanel tableLayoutPanel1;
        private Label UserNameLabel;
        private Label PasswordLabel;
        private TextBox UsernameTextBox;
        private Button LogInBtn;
        private TextBox PasswordTextBox;
    }
}
