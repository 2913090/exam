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
            loginTabControl = new TabControl();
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
            accountsTabControl = new TabControl();
            withoutAccountPage = new TabPage();
            exitButton = new Button();
            dataGridView2 = new DataGridView();
            userPage = new TabPage();
            adminPage = new TabPage();
            dataGridView1 = new DataGridView();
            loginTabControl.SuspendLayout();
            loginPage.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            productsPage.SuspendLayout();
            accountsTabControl.SuspendLayout();
            withoutAccountPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            adminPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // loginTabControl
            // 
            loginTabControl.Controls.Add(loginPage);
            loginTabControl.Controls.Add(productsPage);
            loginTabControl.Dock = DockStyle.Fill;
            loginTabControl.Location = new Point(0, 0);
            loginTabControl.Margin = new Padding(2);
            loginTabControl.Name = "loginTabControl";
            loginTabControl.SelectedIndex = 0;
            loginTabControl.Size = new Size(712, 389);
            loginTabControl.TabIndex = 0;
            loginTabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            // 
            // loginPage
            // 
            loginPage.Controls.Add(tableLayoutPanel1);
            loginPage.Location = new Point(4, 24);
            loginPage.Margin = new Padding(2);
            loginPage.Name = "loginPage";
            loginPage.Padding = new Padding(2);
            loginPage.Size = new Size(704, 361);
            loginPage.TabIndex = 0;
            loginPage.Text = "loginPage";
            loginPage.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 88.46154F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.5384617F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 179F));
            tableLayoutPanel1.Controls.Add(signInButton, 0, 3);
            tableLayoutPanel1.Controls.Add(userNameLabel, 0, 1);
            tableLayoutPanel1.Controls.Add(passwordLabel, 0, 2);
            tableLayoutPanel1.Controls.Add(userNameTextBox, 2, 1);
            tableLayoutPanel1.Controls.Add(passwordTextBox, 2, 2);
            tableLayoutPanel1.Controls.Add(WithoutAccountButton, 2, 3);
            tableLayoutPanel1.Controls.Add(loginButton, 3, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(2, 2);
            tableLayoutPanel1.Margin = new Padding(2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 11.23967F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 28.0991745F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 38.5123978F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5619831F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 9.421488F));
            tableLayoutPanel1.Size = new Size(700, 357);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // signInButton
            // 
            signInButton.Dock = DockStyle.Right;
            signInButton.Location = new Point(187, 279);
            signInButton.Margin = new Padding(2);
            signInButton.Name = "signInButton";
            signInButton.Size = new Size(123, 40);
            signInButton.TabIndex = 0;
            signInButton.Text = "Войти в аккаунт";
            signInButton.UseVisualStyleBackColor = true;
            signInButton.Click += signInButton_Click;
            // 
            // userNameLabel
            // 
            userNameLabel.AutoSize = true;
            userNameLabel.Dock = DockStyle.Right;
            userNameLabel.Location = new Point(201, 40);
            userNameLabel.Margin = new Padding(2, 0, 2, 0);
            userNameLabel.Name = "userNameLabel";
            userNameLabel.Size = new Size(109, 100);
            userNameLabel.TabIndex = 2;
            userNameLabel.Text = "Имя пользователя";
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Dock = DockStyle.Right;
            passwordLabel.Location = new Point(261, 140);
            passwordLabel.Margin = new Padding(2, 0, 2, 0);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(49, 137);
            passwordLabel.TabIndex = 3;
            passwordLabel.Text = "Пароль";
            // 
            // userNameTextBox
            // 
            userNameTextBox.Dock = DockStyle.Left;
            userNameTextBox.Location = new Point(354, 42);
            userNameTextBox.Margin = new Padding(2);
            userNameTextBox.Name = "userNameTextBox";
            userNameTextBox.Size = new Size(106, 23);
            userNameTextBox.TabIndex = 4;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Dock = DockStyle.Left;
            passwordTextBox.Location = new Point(354, 142);
            passwordTextBox.Margin = new Padding(2);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(106, 23);
            passwordTextBox.TabIndex = 5;
            // 
            // WithoutAccountButton
            // 
            WithoutAccountButton.Dock = DockStyle.Left;
            WithoutAccountButton.Location = new Point(354, 279);
            WithoutAccountButton.Margin = new Padding(2);
            WithoutAccountButton.Name = "WithoutAccountButton";
            WithoutAccountButton.Size = new Size(129, 40);
            WithoutAccountButton.TabIndex = 6;
            WithoutAccountButton.Text = "Продолжить без аккаунта";
            WithoutAccountButton.UseVisualStyleBackColor = true;
            WithoutAccountButton.Click += WithoutAccountButton_Click;
            // 
            // loginButton
            // 
            loginButton.Dock = DockStyle.Left;
            loginButton.Location = new Point(522, 279);
            loginButton.Margin = new Padding(2);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(148, 40);
            loginButton.TabIndex = 7;
            loginButton.Text = "Зарегистрироваться";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // productsPage
            // 
            productsPage.Controls.Add(accountsTabControl);
            productsPage.Location = new Point(4, 24);
            productsPage.Margin = new Padding(2);
            productsPage.Name = "productsPage";
            productsPage.Size = new Size(704, 361);
            productsPage.TabIndex = 2;
            productsPage.Text = "productsPage";
            productsPage.UseVisualStyleBackColor = true;
            // 
            // accountsTabControl
            // 
            accountsTabControl.Controls.Add(withoutAccountPage);
            accountsTabControl.Controls.Add(userPage);
            accountsTabControl.Controls.Add(adminPage);
            accountsTabControl.Dock = DockStyle.Fill;
            accountsTabControl.Location = new Point(0, 0);
            accountsTabControl.Name = "accountsTabControl";
            accountsTabControl.SelectedIndex = 0;
            accountsTabControl.Size = new Size(704, 361);
            accountsTabControl.TabIndex = 0;
            // 
            // withoutAccountPage
            // 
            withoutAccountPage.Controls.Add(exitButton);
            withoutAccountPage.Controls.Add(dataGridView2);
            withoutAccountPage.Location = new Point(4, 24);
            withoutAccountPage.Name = "withoutAccountPage";
            withoutAccountPage.Size = new Size(696, 333);
            withoutAccountPage.TabIndex = 3;
            withoutAccountPage.Text = "Без аккаунта";
            withoutAccountPage.UseVisualStyleBackColor = true;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(553, 271);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(139, 58);
            exitButton.TabIndex = 1;
            exitButton.Text = "Назад";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(4, 3);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(255, 326);
            dataGridView2.TabIndex = 0;
            // 
            // userPage
            // 
            userPage.Location = new Point(4, 24);
            userPage.Name = "userPage";
            userPage.Padding = new Padding(3);
            userPage.Size = new Size(696, 333);
            userPage.TabIndex = 1;
            userPage.Text = "Аккаунт";
            userPage.UseVisualStyleBackColor = true;
            // 
            // adminPage
            // 
            adminPage.Controls.Add(dataGridView1);
            adminPage.Location = new Point(4, 24);
            adminPage.Name = "adminPage";
            adminPage.Size = new Size(696, 333);
            adminPage.TabIndex = 2;
            adminPage.Text = "Управление менеджерами";
            adminPage.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(4, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(240, 326);
            dataGridView1.TabIndex = 0;
            // 
            // AuthorizationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(712, 389);
            Controls.Add(loginTabControl);
            Margin = new Padding(2);
            MaximumSize = new Size(728, 428);
            MinimumSize = new Size(728, 428);
            Name = "AuthorizationForm";
            Text = "Exam";
            loginTabControl.ResumeLayout(false);
            loginPage.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            productsPage.ResumeLayout(false);
            accountsTabControl.ResumeLayout(false);
            withoutAccountPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            adminPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl loginTabControl;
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
        private TabControl accountsTabControl;
        private TabPage userPage;
        private TabPage adminPage;
        private DataGridView dataGridView1;
        private TabPage withoutAccountPage;
        private Button exitButton;
        private DataGridView dataGridView2;
    }
}