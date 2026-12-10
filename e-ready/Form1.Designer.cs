namespace e_ready
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            mainLayout = new TableLayoutPanel();
            headerPanel = new Panel();
            headerTitle = new Label();
            headerSubtitle = new Label();
            contentLayout = new TableLayoutPanel();
            welcomePanel = new Panel();
            welcomeTitle = new Label();
            welcomeDescription = new Label();
            label1 = new Label();
            welcomeFooter = new Label();
            cardPanel = new Panel();
            cardLayout = new TableLayoutPanel();
            title = new Label();
            usernameLabel = new Label();
            usernameBox = new TextBox();
            passwordLabel = new Label();
            passwordBox = new TextBox();
            showPasswordCheck = new CheckBox();
            nameLabel = new Label();
            nameBox = new TextBox();
            contactLabel = new Label();
            contactBox = new TextBox();
            emailLabel = new Label();
            emailBox = new TextBox();
            loginButton = new Button();
            registerButton = new Button();
            switchButton = new Button();
            mainLayout.SuspendLayout();
            headerPanel.SuspendLayout();
            contentLayout.SuspendLayout();
            welcomePanel.SuspendLayout();
            cardPanel.SuspendLayout();
            cardLayout.SuspendLayout();
            SuspendLayout();
            // 
            // mainLayout
            // 
            mainLayout.BackColor = Color.FromArgb(240, 242, 245);
            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(headerPanel, 0, 0);
            mainLayout.Controls.Add(contentLayout, 0, 1);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 0);
            mainLayout.Margin = new Padding(0);
            mainLayout.Name = "mainLayout";
            mainLayout.RowCount = 2;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.Size = new Size(1924, 1050);
            mainLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.Navy;
            headerPanel.Controls.Add(headerTitle);
            headerPanel.Controls.Add(headerSubtitle);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(3, 3);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(35, 0, 35, 0);
            headerPanel.Size = new Size(1918, 76);
            headerPanel.TabIndex = 0;
            // 
            // headerTitle
            // 
            headerTitle.AutoSize = true;
            headerTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            headerTitle.ForeColor = Color.White;
            headerTitle.Location = new Point(30, 0);
            headerTitle.Name = "headerTitle";
            headerTitle.Size = new Size(249, 70);
            headerTitle.TabIndex = 0;
            headerTitle.Text = "e-READY";
            headerTitle.Click += headerTitle_Click;
            // 
            // headerSubtitle
            // 
            headerSubtitle.AutoSize = true;
            headerSubtitle.Font = new Font("Segoe UI", 10F);
            headerSubtitle.ForeColor = Color.FromArgb(225, 240, 255);
            headerSubtitle.Location = new Point(285, 33);
            headerSubtitle.Name = "headerSubtitle";
            headerSubtitle.Size = new Size(184, 28);
            headerSubtitle.TabIndex = 1;
            headerSubtitle.Text = "APPLICANT PORTAL";
            headerSubtitle.Click += headerSubtitle_Click;
            // 
            // contentLayout
            // 
            contentLayout.BackColor = Color.FromArgb(240, 242, 245);
            contentLayout.ColumnCount = 2;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            contentLayout.Controls.Add(welcomePanel, 0, 0);
            contentLayout.Controls.Add(cardPanel, 1, 0);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Location = new Point(0, 82);
            contentLayout.Margin = new Padding(0);
            contentLayout.Name = "contentLayout";
            contentLayout.Padding = new Padding(30, 25, 30, 25);
            contentLayout.RowCount = 1;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentLayout.Size = new Size(1924, 968);
            contentLayout.TabIndex = 1;
            // 
            // welcomePanel
            // 
            welcomePanel.BackColor = Color.FromArgb(240, 242, 245);
            welcomePanel.Controls.Add(welcomeTitle);
            welcomePanel.Controls.Add(welcomeDescription);
            welcomePanel.Controls.Add(label1);
            welcomePanel.Controls.Add(welcomeFooter);
            welcomePanel.Dock = DockStyle.Fill;
            welcomePanel.Location = new Point(33, 28);
            welcomePanel.Name = "welcomePanel";
            welcomePanel.Padding = new Padding(30, 0, 30, 0);
            welcomePanel.Size = new Size(1019, 912);
            welcomePanel.TabIndex = 0;
            // 
            // welcomeTitle
            // 
            welcomeTitle.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            welcomeTitle.ForeColor = Color.FromArgb(24, 55, 91);
            welcomeTitle.Location = new Point(145, 94);
            welcomeTitle.Name = "welcomeTitle";
            welcomeTitle.Size = new Size(699, 83);
            welcomeTitle.TabIndex = 0;
            welcomeTitle.Text = "Welcome to e-READY";
            welcomeTitle.Click += welcomeTitle_Click;
            // 
            // welcomeDescription
            // 
            welcomeDescription.Font = new Font("Segoe UI", 16F);
            welcomeDescription.ForeColor = Color.FromArgb(65, 70, 75);
            welcomeDescription.Location = new Point(145, 273);
            welcomeDescription.Name = "welcomeDescription";
            welcomeDescription.Size = new Size(586, 286);
            welcomeDescription.TabIndex = 1;
            welcomeDescription.Text = "Your convenient online applicant portal.\r\n\r\nAccess your account, manage your application, and stay connected with e-READY.";
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.FromArgb(110, 115, 120);
            label1.Location = new Point(274, 866);
            label1.Name = "label1";
            label1.Size = new Size(520, 35);
            label1.TabIndex = 2;
            label1.Text = "Copyright @ 2026. All Rights Reserved.";
            label1.Click += welcomeFooter_Click;
            // 
            // welcomeFooter
            // 
            welcomeFooter.Font = new Font("Segoe UI", 10F);
            welcomeFooter.ForeColor = Color.FromArgb(110, 115, 120);
            welcomeFooter.Location = new Point(145, 597);
            welcomeFooter.Name = "welcomeFooter";
            welcomeFooter.Size = new Size(520, 35);
            welcomeFooter.TabIndex = 2;
            welcomeFooter.Text = "Secure access • Simple application management";
            welcomeFooter.Click += welcomeFooter_Click;
            // 
            // cardPanel
            // 
            cardPanel.BackColor = Color.White;
            cardPanel.Controls.Add(cardLayout);
            cardPanel.Dock = DockStyle.Fill;
            cardPanel.Location = new Point(1058, 28);
            cardPanel.Name = "cardPanel";
            cardPanel.Padding = new Padding(35, 30, 35, 30);
            cardPanel.Size = new Size(833, 912);
            cardPanel.TabIndex = 1;
            // 
            // cardLayout
            // 
            cardLayout.BackColor = Color.White;
            cardLayout.ColumnCount = 1;
            cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardLayout.Controls.Add(title, 0, 0);
            cardLayout.Controls.Add(usernameLabel, 0, 1);
            cardLayout.Controls.Add(usernameBox, 0, 2);
            cardLayout.Controls.Add(passwordLabel, 0, 3);
            cardLayout.Controls.Add(passwordBox, 0, 4);
            cardLayout.Controls.Add(showPasswordCheck, 0, 5);
            cardLayout.Controls.Add(nameLabel, 0, 6);
            cardLayout.Controls.Add(nameBox, 0, 7);
            cardLayout.Controls.Add(contactLabel, 0, 8);
            cardLayout.Controls.Add(contactBox, 0, 9);
            cardLayout.Controls.Add(emailLabel, 0, 10);
            cardLayout.Controls.Add(emailBox, 0, 11);
            cardLayout.Controls.Add(loginButton, 0, 12);
            cardLayout.Controls.Add(registerButton, 0, 12);
            cardLayout.Controls.Add(switchButton, 0, 13);
            cardLayout.Dock = DockStyle.Fill;
            cardLayout.Location = new Point(35, 30);
            cardLayout.Margin = new Padding(0);
            cardLayout.Name = "cardLayout";
            cardLayout.RowCount = 15;
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            cardLayout.Size = new Size(763, 852);
            cardLayout.TabIndex = 0;
            // 
            // title
            // 
            title.Dock = DockStyle.Fill;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(24, 55, 91);
            title.Location = new Point(0, 0);
            title.Margin = new Padding(0);
            title.Name = "title";
            title.Size = new Size(763, 55);
            title.TabIndex = 0;
            title.Text = "Login to e-READY";
            title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // usernameLabel
            // 
            usernameLabel.Dock = DockStyle.Fill;
            usernameLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            usernameLabel.ForeColor = Color.FromArgb(55, 60, 65);
            usernameLabel.Location = new Point(0, 55);
            usernameLabel.Margin = new Padding(0, 0, 0, 4);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(763, 28);
            usernameLabel.TabIndex = 1;
            usernameLabel.Text = "Username (Lowercase and numbers only, no space)";
            usernameLabel.TextAlign = ContentAlignment.BottomLeft;
            usernameLabel.Click += usernameLabel_Click;
            // 
            // usernameBox
            // 
            usernameBox.BackColor = Color.FromArgb(247, 248, 250);
            usernameBox.BorderStyle = BorderStyle.FixedSingle;
            usernameBox.Dock = DockStyle.Fill;
            usernameBox.Font = new Font("Segoe UI", 12F);
            usernameBox.Location = new Point(0, 87);
            usernameBox.Margin = new Padding(0, 0, 0, 5);
            usernameBox.Name = "usernameBox";
            usernameBox.Size = new Size(763, 39);
            usernameBox.TabIndex = 0;
            // 
            // passwordLabel
            // 
            passwordLabel.Dock = DockStyle.Fill;
            passwordLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            passwordLabel.ForeColor = Color.FromArgb(55, 60, 65);
            passwordLabel.Location = new Point(0, 129);
            passwordLabel.Margin = new Padding(0, 0, 0, 4);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(763, 28);
            passwordLabel.TabIndex = 2;
            passwordLabel.Text = "Password (Mixture of Uppercase, Lowercase, and Special Characters, no space)";
            passwordLabel.TextAlign = ContentAlignment.BottomLeft;
            // 
            // passwordBox
            // 
            passwordBox.BackColor = Color.FromArgb(247, 248, 250);
            passwordBox.BorderStyle = BorderStyle.FixedSingle;
            passwordBox.Dock = DockStyle.Fill;
            passwordBox.Font = new Font("Segoe UI", 12F);
            passwordBox.Location = new Point(0, 161);
            passwordBox.Margin = new Padding(0, 0, 0, 5);
            passwordBox.Name = "passwordBox";
            passwordBox.Size = new Size(763, 39);
            passwordBox.TabIndex = 1;
            passwordBox.UseSystemPasswordChar = true;
            // 
            // showPasswordCheck
            // 
            showPasswordCheck.Dock = DockStyle.Fill;
            showPasswordCheck.Font = new Font("Segoe UI", 9F);
            showPasswordCheck.ForeColor = Color.FromArgb(80, 85, 90);
            showPasswordCheck.Location = new Point(0, 203);
            showPasswordCheck.Margin = new Padding(0, 0, 0, 3);
            showPasswordCheck.Name = "showPasswordCheck";
            showPasswordCheck.Size = new Size(763, 27);
            showPasswordCheck.TabIndex = 2;
            showPasswordCheck.Text = "Show password";
            showPasswordCheck.CheckedChanged += showPasswordCheck_CheckedChanged;
            // 
            // nameLabel
            // 
            nameLabel.Dock = DockStyle.Fill;
            nameLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            nameLabel.ForeColor = Color.FromArgb(55, 60, 65);
            nameLabel.Location = new Point(0, 233);
            nameLabel.Margin = new Padding(0, 0, 0, 4);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(763, 28);
            nameLabel.TabIndex = 3;
            nameLabel.Text = "Full Name (e.g. Juan A. dela Cruz)";
            nameLabel.TextAlign = ContentAlignment.BottomLeft;
            // 
            // nameBox
            // 
            nameBox.BackColor = Color.FromArgb(247, 248, 250);
            nameBox.BorderStyle = BorderStyle.FixedSingle;
            nameBox.Dock = DockStyle.Fill;
            nameBox.Font = new Font("Segoe UI", 12F);
            nameBox.Location = new Point(0, 265);
            nameBox.Margin = new Padding(0, 0, 0, 5);
            nameBox.Name = "nameBox";
            nameBox.Size = new Size(763, 39);
            nameBox.TabIndex = 3;
            // 
            // contactLabel
            // 
            contactLabel.Dock = DockStyle.Fill;
            contactLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            contactLabel.ForeColor = Color.FromArgb(55, 60, 65);
            contactLabel.Location = new Point(0, 307);
            contactLabel.Margin = new Padding(0, 0, 0, 4);
            contactLabel.Name = "contactLabel";
            contactLabel.Size = new Size(763, 28);
            contactLabel.TabIndex = 4;
            contactLabel.Text = "Contact Number (e.g. 09123456789)";
            contactLabel.TextAlign = ContentAlignment.BottomLeft;
            // 
            // contactBox
            // 
            contactBox.BackColor = Color.FromArgb(247, 248, 250);
            contactBox.BorderStyle = BorderStyle.FixedSingle;
            contactBox.Dock = DockStyle.Fill;
            contactBox.Font = new Font("Segoe UI", 12F);
            contactBox.Location = new Point(0, 339);
            contactBox.Margin = new Padding(0, 0, 0, 5);
            contactBox.Name = "contactBox";
            contactBox.Size = new Size(763, 39);
            contactBox.TabIndex = 4;
            // 
            // emailLabel
            // 
            emailLabel.Dock = DockStyle.Fill;
            emailLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            emailLabel.ForeColor = Color.FromArgb(55, 60, 65);
            emailLabel.Location = new Point(0, 381);
            emailLabel.Margin = new Padding(0, 0, 0, 4);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(763, 28);
            emailLabel.TabIndex = 5;
            emailLabel.Text = "Email Address (address@domain.com)";
            emailLabel.TextAlign = ContentAlignment.BottomLeft;
            // 
            // emailBox
            // 
            emailBox.BackColor = Color.FromArgb(247, 248, 250);
            emailBox.BorderStyle = BorderStyle.FixedSingle;
            emailBox.Dock = DockStyle.Fill;
            emailBox.Font = new Font("Segoe UI", 12F);
            emailBox.Location = new Point(0, 413);
            emailBox.Margin = new Padding(0, 0, 0, 5);
            emailBox.Name = "emailBox";
            emailBox.Size = new Size(763, 39);
            emailBox.TabIndex = 5;
            // 
            // loginButton
            // 
            loginButton.BackColor = Color.FromArgb(24, 55, 91);
            loginButton.Dock = DockStyle.Fill;
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            loginButton.ForeColor = Color.White;
            loginButton.Location = new Point(0, 518);
            loginButton.Margin = new Padding(0, 8, 0, 5);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(763, 42);
            loginButton.TabIndex = 6;
            loginButton.Text = "Log In";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += loginButton_Click;
            // 
            // registerButton
            // 
            registerButton.BackColor = Color.FromArgb(66, 183, 42);
            registerButton.Dock = DockStyle.Fill;
            registerButton.FlatAppearance.BorderSize = 0;
            registerButton.FlatStyle = FlatStyle.Flat;
            registerButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            registerButton.ForeColor = Color.White;
            registerButton.Location = new Point(0, 463);
            registerButton.Margin = new Padding(0, 8, 0, 5);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(763, 42);
            registerButton.TabIndex = 7;
            registerButton.Text = "Create Account";
            registerButton.UseVisualStyleBackColor = false;
            registerButton.Click += registerButton_Click;
            // 
            // switchButton
            // 
            switchButton.BackColor = Color.White;
            switchButton.Dock = DockStyle.Fill;
            switchButton.FlatAppearance.BorderSize = 0;
            switchButton.FlatStyle = FlatStyle.Flat;
            switchButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            switchButton.ForeColor = Color.Black;
            switchButton.Location = new Point(0, 573);
            switchButton.Margin = new Padding(0, 8, 0, 5);
            switchButton.Name = "switchButton";
            switchButton.Size = new Size(763, 274);
            switchButton.TabIndex = 8;
            switchButton.Text = "Create an applicant account";
            switchButton.UseVisualStyleBackColor = false;
            switchButton.Click += switchButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(1924, 1050);
            Controls.Add(mainLayout);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(900, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "e-READY | Login";
            WindowState = FormWindowState.Maximized;
            mainLayout.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            contentLayout.ResumeLayout(false);
            welcomePanel.ResumeLayout(false);
            cardPanel.ResumeLayout(false);
            cardLayout.ResumeLayout(false);
            cardLayout.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        // Main layout
        private TableLayoutPanel mainLayout;
        private Panel headerPanel;
        private TableLayoutPanel contentLayout;
        private Panel welcomePanel;
        private Panel cardPanel;
        private TableLayoutPanel cardLayout;

        // Header controls
        private Label headerTitle;
        private Label headerSubtitle;

        // Welcome panel controls
        private Label welcomeTitle;
        private Label welcomeDescription;
        private Label welcomeFooter;

        // Textboxes
        private TextBox nameBox;
        private TextBox contactBox;
        private TextBox emailBox;
        private TextBox usernameBox;
        private TextBox passwordBox;

        // Buttons
        private Button loginButton;
        private Button registerButton;
        private Button switchButton;

        // Labels
        private Label usernameLabel;
        private Label passwordLabel;
        private Label nameLabel;
        private Label contactLabel;
        private Label emailLabel;
        private Label title;

        // Checkbox
        private CheckBox showPasswordCheck;
        private Label label1;
    }
}