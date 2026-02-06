namespace exam
{
    partial class AuthorizationForm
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
            tabControl = new TabControl();
            loginPage = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            signInButton = new Button();
            userNameLabel = new Label();
            passwordLabel = new Label();
            userNameTextBox = new TextBox();
            passwordTextBox = new TextBox();
            WithoutAccountButton = new Button();
            loginButton = new Button();
            productsPage = new TabPage();
            tabControl.SuspendLayout();
            loginPage.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(loginPage);
            tabControl.Controls.Add(productsPage);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1017, 649);
            tabControl.TabIndex = 0;
            tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            // 
            // loginPage
            // 
            loginPage.Controls.Add(tableLayoutPanel1);
            loginPage.Location = new Point(4, 34);
            loginPage.Name = "loginPage";
            loginPage.Padding = new Padding(3);
            loginPage.Size = new Size(1009, 611);
            loginPage.TabIndex = 0;
            loginPage.Text = "loginPage";
            loginPage.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 88.46154F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.5384617F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 255F));
            tableLayoutPanel1.Controls.Add(signInButton, 0, 3);
            tableLayoutPanel1.Controls.Add(userNameLabel, 0, 1);
            tableLayoutPanel1.Controls.Add(passwordLabel, 0, 2);
            tableLayoutPanel1.Controls.Add(userNameTextBox, 2, 1);
            tableLayoutPanel1.Controls.Add(passwordTextBox, 2, 2);
            tableLayoutPanel1.Controls.Add(WithoutAccountButton, 2, 3);
            tableLayoutPanel1.Controls.Add(loginButton, 3, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 11.23967F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 28.0991745F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 38.5123978F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5619831F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 9.421488F));
            tableLayoutPanel1.Size = new Size(1003, 605);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // signInButton
            // 
            signInButton.Dock = DockStyle.Right;
            signInButton.Location = new Point(270, 474);
            signInButton.Name = "signInButton";
            signInButton.Size = new Size(176, 70);
            signInButton.TabIndex = 0;
            signInButton.Text = "Войти в аккаунт";
            signInButton.UseVisualStyleBackColor = true;
            signInButton.Click += signInButton_Click;
            // 
            // userNameLabel
            // 
            userNameLabel.AutoSize = true;
            userNameLabel.Dock = DockStyle.Right;
            userNameLabel.Location = new Point(283, 68);
            userNameLabel.Name = "userNameLabel";
            userNameLabel.Size = new Size(163, 170);
            userNameLabel.TabIndex = 2;
            userNameLabel.Text = "Имя пользователя";
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Dock = DockStyle.Right;
            passwordLabel.Location = new Point(372, 238);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(74, 233);
            passwordLabel.TabIndex = 3;
            passwordLabel.Text = "Пароль";
            // 
            // userNameTextBox
            // 
            userNameTextBox.Dock = DockStyle.Left;
            userNameTextBox.Location = new Point(510, 71);
            userNameTextBox.Name = "userNameTextBox";
            userNameTextBox.Size = new Size(150, 31);
            userNameTextBox.TabIndex = 4;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Dock = DockStyle.Left;
            passwordTextBox.Location = new Point(510, 241);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(150, 31);
            passwordTextBox.TabIndex = 5;
            // 
            // WithoutAccountButton
            // 
            WithoutAccountButton.Dock = DockStyle.Left;
            WithoutAccountButton.Location = new Point(510, 474);
            WithoutAccountButton.Name = "WithoutAccountButton";
            WithoutAccountButton.Size = new Size(184, 70);
            WithoutAccountButton.TabIndex = 6;
            WithoutAccountButton.Text = "Продолжить без аккаунта";
            WithoutAccountButton.UseVisualStyleBackColor = true;
            WithoutAccountButton.Click += WithoutAccountButton_Click;
            // 
            // loginButton
            // 
            loginButton.Dock = DockStyle.Left;
            loginButton.Location = new Point(750, 474);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(212, 70);
            loginButton.TabIndex = 7;
            loginButton.Text = "Зарегистрироваться";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // productsPage
            // 
            productsPage.Location = new Point(4, 34);
            productsPage.Name = "productsPage";
            productsPage.Size = new Size(1009, 611);
            productsPage.TabIndex = 2;
            productsPage.Text = "productsPage";
            productsPage.UseVisualStyleBackColor = true;
            // 
            // AuthorizationForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1017, 649);
            Controls.Add(tabControl);
            Name = "AuthorizationForm";
            Text = "AuthorizationForm";
            tabControl.ResumeLayout(false);
            loginPage.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl;
        private TabPage loginPage;
        private TableLayoutPanel tableLayoutPanel1;
        private Button signInButton;
        private Label userNameLabel;
        private Label passwordLabel;
        private TextBox userNameTextBox;
        private TextBox passwordTextBox;
        private Button WithoutAccountButton;
        private Button loginButton;
        private TabPage productsPage;
    }
}