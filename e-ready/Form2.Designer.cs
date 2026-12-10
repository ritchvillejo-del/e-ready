using System;
using System.Drawing;
using System.Windows.Forms;

namespace e_ready
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        private CheckedListBox requirements;
        private CheckBox completeCheck;
        private CheckBox policyCheck;
        private CheckBox showPasswordCheck;

        private DateTimePicker datePicker;
        private ComboBox timeBox;
        private DataGridView grid;

        private Button bookButton;
        private Button refreshButton;
        private Button logoutButton;
        private Button saveProfileButton;
        private Button cancelProfileButton;

        private Label titleLabel;
        private Label requirementsLabel;
        private Label dateLabel;
        private Label timeLabel;
        private Label availableSlotsLabel;
        private Label arrivalLabel;
        private Label dateTimeLabel;

        private Label profileNameLabel;
        private Label profileInitialLabel;

        private Label profileSettingsTitle;
        private Label nameLabel;
        private Label contactLabel;
        private Label emailLabel;
        private Label usernameLabel;
        private Label passwordLabel;

        private PictureBox profilePicture;
        private Panel profilePanel;

        private TextBox nameBox;
        private TextBox contactBox;
        private TextBox emailBox;
        private TextBox usernameBox;
        private TextBox passwordBox;

        private TableLayoutPanel mainLayout;
        private TableLayoutPanel headerLayout;
        private TableLayoutPanel contentLayout;
        private TableLayoutPanel bookingLayout;
        private TableLayoutPanel detailsLayout;
        private TableLayoutPanel buttonLayout;
        private TableLayoutPanel profileLayout;

        private FlowLayoutPanel profileButtons;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            requirements = new CheckedListBox();
            completeCheck = new CheckBox();
            policyCheck = new CheckBox();
            showPasswordCheck = new CheckBox();
            datePicker = new DateTimePicker();
            timeBox = new ComboBox();
            grid = new DataGridView();
            bookButton = new Button();
            refreshButton = new Button();
            logoutButton = new Button();
            saveProfileButton = new Button();
            cancelProfileButton = new Button();
            titleLabel = new Label();
            requirementsLabel = new Label();
            dateLabel = new Label();
            timeLabel = new Label();
            availableSlotsLabel = new Label();
            arrivalLabel = new Label();
            dateTimeLabel = new Label();
            profileNameLabel = new Label();
            profileInitialLabel = new Label();
            profileSettingsTitle = new Label();
            nameLabel = new Label();
            contactLabel = new Label();
            emailLabel = new Label();
            usernameLabel = new Label();
            passwordLabel = new Label();
            profilePicture = new PictureBox();
            profilePanel = new Panel();
            profileLayout = new TableLayoutPanel();
            nameBox = new TextBox();
            contactBox = new TextBox();
            emailBox = new TextBox();
            usernameBox = new TextBox();
            passwordBox = new TextBox();
            profileButtons = new FlowLayoutPanel();
            mainLayout = new TableLayoutPanel();
            headerLayout = new TableLayoutPanel();
            contentLayout = new TableLayoutPanel();
            bookingLayout = new TableLayoutPanel();
            detailsLayout = new TableLayoutPanel();
            buttonLayout = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)profilePicture).BeginInit();
            profilePanel.SuspendLayout();
            profileLayout.SuspendLayout();
            profileButtons.SuspendLayout();
            mainLayout.SuspendLayout();
            headerLayout.SuspendLayout();
            contentLayout.SuspendLayout();
            bookingLayout.SuspendLayout();
            detailsLayout.SuspendLayout();
            buttonLayout.SuspendLayout();
            SuspendLayout();
            // 
            // requirements
            // 
            requirements.BackColor = Color.FromArgb(248, 251, 255);
            requirements.BorderStyle = BorderStyle.FixedSingle;
            requirements.CheckOnClick = true;
            requirements.Dock = DockStyle.Fill;
            requirements.Font = new Font("Arial", 12F, FontStyle.Bold);
            requirements.ForeColor = Color.FromArgb(24, 55, 91);
            requirements.IntegralHeight = false;
            requirements.Location = new Point(12, 55);
            requirements.Margin = new Padding(0, 5, 0, 8);
            requirements.Name = "requirements";
            requirements.Size = new Size(1194, 145);
            requirements.TabIndex = 1;
            // 
            // completeCheck
            // 
            completeCheck.BackColor = Color.FromArgb(239, 246, 255);
            completeCheck.Dock = DockStyle.Fill;
            completeCheck.Font = new Font("Arial", 11F, FontStyle.Bold);
            completeCheck.ForeColor = Color.FromArgb(24, 55, 91);
            completeCheck.Location = new Point(12, 208);
            completeCheck.Margin = new Padding(0);
            completeCheck.Name = "completeCheck";
            completeCheck.Size = new Size(1194, 40);
            completeCheck.TabIndex = 2;
            completeCheck.Text = "I confirm that I have prepared the required documents.";
            completeCheck.UseVisualStyleBackColor = false;
            // 
            // policyCheck
            // 
            policyCheck.BackColor = Color.FromArgb(239, 246, 255);
            policyCheck.Dock = DockStyle.Fill;
            policyCheck.Font = new Font("Arial", 10.5F, FontStyle.Bold);
            policyCheck.ForeColor = Color.FromArgb(24, 55, 91);
            policyCheck.Location = new Point(12, 248);
            policyCheck.Margin = new Padding(0);
            policyCheck.Name = "policyCheck";
            policyCheck.Size = new Size(1194, 40);
            policyCheck.TabIndex = 3;
            policyCheck.Text = "I acknowledge personal data handling under the Data Privacy Act (RA 10173).";
            policyCheck.UseVisualStyleBackColor = false;
            // 
            // showPasswordCheck
            // 
            showPasswordCheck.Dock = DockStyle.Fill;
            showPasswordCheck.Font = new Font("Arial", 10F);
            showPasswordCheck.Location = new Point(107, 258);
            showPasswordCheck.Margin = new Padding(2, 0, 2, 0);
            showPasswordCheck.Name = "showPasswordCheck";
            showPasswordCheck.Size = new Size(221, 35);
            showPasswordCheck.TabIndex = 11;
            showPasswordCheck.Text = "Show password";
            // 
            // datePicker
            // 
            datePicker.Dock = DockStyle.Fill;
            datePicker.Font = new Font("Arial", 13F);
            datePicker.Location = new Point(12, 293);
            datePicker.Margin = new Padding(0, 5, 0, 0);
            datePicker.Name = "datePicker";
            datePicker.Size = new Size(1194, 37);
            datePicker.TabIndex = 4;
            // 
            // timeBox
            // 
            timeBox.BackColor = Color.White;
            timeBox.Dock = DockStyle.Fill;
            timeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            timeBox.Font = new Font("Arial", 13F);
            timeBox.Location = new Point(18, 168);
            timeBox.Name = "timeBox";
            timeBox.Size = new Size(618, 39);
            timeBox.TabIndex = 4;
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 55, 91);
            dataGridViewCellStyle1.Font = new Font("Arial", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grid.ColumnHeadersHeight = 40;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Arial", 10F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle = dataGridViewCellStyle2;
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.Location = new Point(23, 443);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersWidth = 62;
            grid.RowTemplate.Height = 35;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(1878, 499);
            grid.TabIndex = 2;
            // 
            // bookButton
            // 
            bookButton.BackColor = Color.FromArgb(24, 55, 91);
            bookButton.Dock = DockStyle.Fill;
            bookButton.FlatAppearance.BorderSize = 0;
            bookButton.FlatStyle = FlatStyle.Flat;
            bookButton.Font = new Font("Arial", 12F, FontStyle.Bold);
            bookButton.ForeColor = Color.White;
            bookButton.Location = new Point(0, 5);
            bookButton.Margin = new Padding(0, 5, 10, 5);
            bookButton.Name = "bookButton";
            bookButton.Size = new Size(929, 69);
            bookButton.TabIndex = 0;
            bookButton.Text = "CONFIRM APPOINTMENT";
            bookButton.UseVisualStyleBackColor = false;
            // 
            // refreshButton
            // 
            refreshButton.BackColor = Color.White;
            refreshButton.Dock = DockStyle.Fill;
            refreshButton.FlatAppearance.BorderColor = Color.FromArgb(24, 55, 91);
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.Font = new Font("Arial", 11F, FontStyle.Bold);
            refreshButton.ForeColor = Color.FromArgb(24, 55, 91);
            refreshButton.Location = new Point(949, 5);
            refreshButton.Margin = new Padding(10, 5, 0, 5);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(929, 69);
            refreshButton.TabIndex = 1;
            refreshButton.Text = "REFRESH APPOINTMENTS";
            refreshButton.UseVisualStyleBackColor = false;
            // 
            // logoutButton
            // 
            logoutButton.BackColor = Color.FromArgb(220, 53, 69);
            logoutButton.Cursor = Cursors.Hand;
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.Font = new Font("Arial", 8.5F, FontStyle.Bold);
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(18, 23);
            logoutButton.Margin = new Padding(3, 8, 0, 0);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(621, 26);
            logoutButton.TabIndex = 5;
            logoutButton.Text = "Logout";
            logoutButton.UseVisualStyleBackColor = false;
            // 
            // saveProfileButton
            // 
            saveProfileButton.BackColor = Color.FromArgb(24, 55, 91);
            saveProfileButton.Cursor = Cursors.Hand;
            saveProfileButton.FlatAppearance.BorderSize = 0;
            saveProfileButton.FlatStyle = FlatStyle.Flat;
            saveProfileButton.Font = new Font("Arial", 10F, FontStyle.Bold);
            saveProfileButton.ForeColor = Color.White;
            saveProfileButton.Location = new Point(180, 10);
            saveProfileButton.Margin = new Padding(5);
            saveProfileButton.Name = "saveProfileButton";
            saveProfileButton.Size = new Size(145, 38);
            saveProfileButton.TabIndex = 0;
            saveProfileButton.Text = "Save Changes";
            saveProfileButton.UseVisualStyleBackColor = false;
            // 
            // cancelProfileButton
            // 
            cancelProfileButton.BackColor = Color.FromArgb(230, 235, 242);
            cancelProfileButton.Cursor = Cursors.Hand;
            cancelProfileButton.FlatAppearance.BorderSize = 0;
            cancelProfileButton.FlatStyle = FlatStyle.Flat;
            cancelProfileButton.Font = new Font("Arial", 10F, FontStyle.Bold);
            cancelProfileButton.ForeColor = Color.FromArgb(24, 55, 91);
            cancelProfileButton.Location = new Point(25, 10);
            cancelProfileButton.Margin = new Padding(5);
            cancelProfileButton.Name = "cancelProfileButton";
            cancelProfileButton.Size = new Size(145, 38);
            cancelProfileButton.TabIndex = 1;
            cancelProfileButton.Text = "Cancel";
            cancelProfileButton.UseVisualStyleBackColor = false;
            // 
            // titleLabel
            // 
            titleLabel.Dock = DockStyle.Fill;
            titleLabel.Font = new Font("Arial", 22F, FontStyle.Bold);
            titleLabel.Location = new Point(0, 0);
            titleLabel.Margin = new Padding(0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(1645, 70);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Applicant Appointment";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // requirementsLabel
            // 
            requirementsLabel.BackColor = Color.FromArgb(219, 234, 254);
            requirementsLabel.Dock = DockStyle.Fill;
            requirementsLabel.Font = new Font("Arial", 13F, FontStyle.Bold);
            requirementsLabel.ForeColor = Color.FromArgb(24, 55, 91);
            requirementsLabel.Location = new Point(15, 12);
            requirementsLabel.Name = "requirementsLabel";
            requirementsLabel.Size = new Size(1188, 38);
            requirementsLabel.TabIndex = 0;
            requirementsLabel.Text = "REQUIRED DOCUMENTS — CHECK ALL THAT APPLY:";
            requirementsLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dateLabel
            // 
            dateLabel.Location = new Point(0, 0);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(100, 23);
            dateLabel.TabIndex = 0;
            // 
            // timeLabel
            // 
            timeLabel.Dock = DockStyle.Fill;
            timeLabel.Font = new Font("Arial", 10F, FontStyle.Bold);
            timeLabel.Location = new Point(18, 127);
            timeLabel.Name = "timeLabel";
            timeLabel.Size = new Size(618, 38);
            timeLabel.TabIndex = 3;
            timeLabel.Text = "Available appointment hour:";
            timeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // availableSlotsLabel
            // 
            availableSlotsLabel.Dock = DockStyle.Fill;
            availableSlotsLabel.Font = new Font("Arial", 14F, FontStyle.Bold);
            availableSlotsLabel.Location = new Point(18, 49);
            availableSlotsLabel.Name = "availableSlotsLabel";
            availableSlotsLabel.Size = new Size(618, 40);
            availableSlotsLabel.TabIndex = 1;
            availableSlotsLabel.Text = "Available Slots";
            availableSlotsLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // arrivalLabel
            // 
            arrivalLabel.Dock = DockStyle.Fill;
            arrivalLabel.Font = new Font("Arial", 10F);
            arrivalLabel.Location = new Point(18, 89);
            arrivalLabel.Name = "arrivalLabel";
            arrivalLabel.Size = new Size(618, 38);
            arrivalLabel.TabIndex = 2;
            arrivalLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dateTimeLabel
            // 
            dateTimeLabel.Dock = DockStyle.Fill;
            dateTimeLabel.Font = new Font("Arial", 10F, FontStyle.Bold);
            dateTimeLabel.ForeColor = Color.FromArgb(24, 55, 91);
            dateTimeLabel.Location = new Point(18, 210);
            dateTimeLabel.Name = "dateTimeLabel";
            dateTimeLabel.Size = new Size(618, 119);
            dateTimeLabel.TabIndex = 0;
            dateTimeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // profileNameLabel
            // 
            profileNameLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            profileNameLabel.AutoSize = true;
            profileNameLabel.Cursor = Cursors.Hand;
            profileNameLabel.Font = new Font("Arial", 11F, FontStyle.Bold);
            profileNameLabel.ForeColor = Color.FromArgb(24, 55, 91);
            profileNameLabel.Location = new Point(1653, 0);
            profileNameLabel.Margin = new Padding(8, 0, 10, 0);
            profileNameLabel.Name = "profileNameLabel";
            profileNameLabel.Size = new Size(163, 70);
            profileNameLabel.TabIndex = 1;
            profileNameLabel.Text = "Hello Applicant";
            profileNameLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // profileInitialLabel
            // 
            profileInitialLabel.Location = new Point(0, 0);
            profileInitialLabel.Name = "profileInitialLabel";
            profileInitialLabel.Size = new Size(100, 23);
            profileInitialLabel.TabIndex = 0;
            profileInitialLabel.Visible = false;
            // 
            // profileSettingsTitle
            // 
            profileLayout.SetColumnSpan(profileSettingsTitle, 2);
            profileSettingsTitle.Dock = DockStyle.Fill;
            profileSettingsTitle.Font = new Font("Arial", 14F, FontStyle.Bold);
            profileSettingsTitle.Location = new Point(3, 0);
            profileSettingsTitle.Name = "profileSettingsTitle";
            profileSettingsTitle.Size = new Size(324, 43);
            profileSettingsTitle.TabIndex = 0;
            profileSettingsTitle.Text = "Personal settings";
            profileSettingsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nameLabel
            // 
            nameLabel.Dock = DockStyle.Fill;
            nameLabel.Font = new Font("Arial", 10F);
            nameLabel.Location = new Point(3, 43);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(99, 43);
            nameLabel.TabIndex = 1;
            nameLabel.Text = "Full name";
            nameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // contactLabel
            // 
            contactLabel.Dock = DockStyle.Fill;
            contactLabel.Font = new Font("Arial", 10F);
            contactLabel.Location = new Point(3, 86);
            contactLabel.Name = "contactLabel";
            contactLabel.Size = new Size(99, 43);
            contactLabel.TabIndex = 3;
            contactLabel.Text = "Contact";
            contactLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // emailLabel
            // 
            emailLabel.Dock = DockStyle.Fill;
            emailLabel.Font = new Font("Arial", 10F);
            emailLabel.Location = new Point(3, 129);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(99, 43);
            emailLabel.TabIndex = 5;
            emailLabel.Text = "Email";
            emailLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // usernameLabel
            // 
            usernameLabel.Dock = DockStyle.Fill;
            usernameLabel.Font = new Font("Arial", 10F);
            usernameLabel.Location = new Point(3, 172);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(99, 43);
            usernameLabel.TabIndex = 7;
            usernameLabel.Text = "Username";
            usernameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // passwordLabel
            // 
            passwordLabel.Dock = DockStyle.Fill;
            passwordLabel.Font = new Font("Arial", 10F);
            passwordLabel.Location = new Point(3, 215);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(99, 43);
            passwordLabel.TabIndex = 9;
            passwordLabel.Text = "Password";
            passwordLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // profilePicture
            // 
            profilePicture.BackColor = Color.FromArgb(24, 55, 91);
            profilePicture.Cursor = Cursors.Hand;
            profilePicture.Dock = DockStyle.Fill;
            profilePicture.Location = new Point(1830, 4);
            profilePicture.Margin = new Padding(4);
            profilePicture.Name = "profilePicture";
            profilePicture.Size = new Size(50, 62);
            profilePicture.TabIndex = 2;
            profilePicture.TabStop = false;
            profilePicture.Click += profilePicture_Click;
            profilePicture.Paint += ProfilePicture_Paint;
            // 
            // profilePanel
            // 
            profilePanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            profilePanel.BackColor = Color.White;
            profilePanel.BorderStyle = BorderStyle.FixedSingle;
            profilePanel.Controls.Add(profileLayout);
            profilePanel.Location = new Point(824, 0);
            profilePanel.Name = "profilePanel";
            profilePanel.Padding = new Padding(14);
            profilePanel.Size = new Size(360, 430);
            profilePanel.TabIndex = 1;
            profilePanel.Visible = false;
            // 
            // profileLayout
            // 
            profileLayout.ColumnCount = 2;
            profileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));
            profileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            profileLayout.Controls.Add(profileSettingsTitle, 0, 0);
            profileLayout.Controls.Add(nameLabel, 0, 1);
            profileLayout.Controls.Add(nameBox, 1, 1);
            profileLayout.Controls.Add(contactLabel, 0, 2);
            profileLayout.Controls.Add(contactBox, 1, 2);
            profileLayout.Controls.Add(emailLabel, 0, 3);
            profileLayout.Controls.Add(emailBox, 1, 3);
            profileLayout.Controls.Add(usernameLabel, 0, 4);
            profileLayout.Controls.Add(usernameBox, 1, 4);
            profileLayout.Controls.Add(passwordLabel, 0, 5);
            profileLayout.Controls.Add(passwordBox, 1, 5);
            profileLayout.Controls.Add(showPasswordCheck, 1, 6);
            profileLayout.Controls.Add(profileButtons, 0, 7);
            profileLayout.Dock = DockStyle.Fill;
            profileLayout.Location = new Point(14, 14);
            profileLayout.Margin = new Padding(0);
            profileLayout.Name = "profileLayout";
            profileLayout.RowCount = 8;
            profileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            profileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            profileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            profileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            profileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            profileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            profileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            profileLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            profileLayout.Size = new Size(330, 400);
            profileLayout.TabIndex = 0;
            // 
            // nameBox
            // 
            nameBox.Dock = DockStyle.Fill;
            nameBox.Font = new Font("Arial", 10F);
            nameBox.Location = new Point(107, 49);
            nameBox.Margin = new Padding(2, 6, 2, 6);
            nameBox.Name = "nameBox";
            nameBox.Size = new Size(221, 30);
            nameBox.TabIndex = 2;
            // 
            // contactBox
            // 
            contactBox.Dock = DockStyle.Fill;
            contactBox.Font = new Font("Arial", 10F);
            contactBox.Location = new Point(107, 92);
            contactBox.Margin = new Padding(2, 6, 2, 6);
            contactBox.Name = "contactBox";
            contactBox.Size = new Size(221, 30);
            contactBox.TabIndex = 4;
            // 
            // emailBox
            // 
            emailBox.Dock = DockStyle.Fill;
            emailBox.Font = new Font("Arial", 10F);
            emailBox.Location = new Point(107, 135);
            emailBox.Margin = new Padding(2, 6, 2, 6);
            emailBox.Name = "emailBox";
            emailBox.Size = new Size(221, 30);
            emailBox.TabIndex = 6;
            // 
            // usernameBox
            // 
            usernameBox.Dock = DockStyle.Fill;
            usernameBox.Font = new Font("Arial", 10F);
            usernameBox.Location = new Point(107, 178);
            usernameBox.Margin = new Padding(2, 6, 2, 6);
            usernameBox.Name = "usernameBox";
            usernameBox.Size = new Size(221, 30);
            usernameBox.TabIndex = 8;
            // 
            // passwordBox
            // 
            passwordBox.Dock = DockStyle.Fill;
            passwordBox.Font = new Font("Arial", 10F);
            passwordBox.Location = new Point(107, 221);
            passwordBox.Margin = new Padding(2, 6, 2, 6);
            passwordBox.Name = "passwordBox";
            passwordBox.Size = new Size(221, 30);
            passwordBox.TabIndex = 10;
            passwordBox.UseSystemPasswordChar = true;
            // 
            // profileButtons
            // 
            profileButtons.BackColor = Color.Transparent;
            profileLayout.SetColumnSpan(profileButtons, 2);
            profileButtons.Controls.Add(saveProfileButton);
            profileButtons.Controls.Add(cancelProfileButton);
            profileButtons.Dock = DockStyle.Fill;
            profileButtons.FlowDirection = FlowDirection.RightToLeft;
            profileButtons.Location = new Point(0, 301);
            profileButtons.Margin = new Padding(0, 8, 0, 0);
            profileButtons.Name = "profileButtons";
            profileButtons.Padding = new Padding(0, 5, 0, 0);
            profileButtons.Size = new Size(330, 99);
            profileButtons.TabIndex = 12;
            profileButtons.WrapContents = false;
            // 
            // mainLayout
            // 
            mainLayout.BackColor = Color.FromArgb(240, 244, 249);
            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(headerLayout, 0, 0);
            mainLayout.Controls.Add(contentLayout, 0, 1);
            mainLayout.Controls.Add(grid, 0, 2);
            mainLayout.Controls.Add(buttonLayout, 0, 3);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 0);
            mainLayout.Name = "mainLayout";
            mainLayout.Padding = new Padding(20);
            mainLayout.RowCount = 4;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 350F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            mainLayout.Size = new Size(1924, 1050);
            mainLayout.TabIndex = 0;
            // 
            // headerLayout
            // 
            headerLayout.ColumnCount = 3;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerLayout.ColumnStyles.Add(new ColumnStyle());
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 58F));
            headerLayout.Controls.Add(titleLabel, 0, 0);
            headerLayout.Controls.Add(profilePicture, 2, 0);
            headerLayout.Controls.Add(profileNameLabel, 1, 0);
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.Location = new Point(20, 20);
            headerLayout.Margin = new Padding(0);
            headerLayout.Name = "headerLayout";
            headerLayout.RowCount = 1;
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerLayout.Size = new Size(1884, 70);
            headerLayout.TabIndex = 0;
            // 
            // contentLayout
            // 
            contentLayout.ColumnCount = 2;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            contentLayout.Controls.Add(bookingLayout, 0, 0);
            contentLayout.Controls.Add(detailsLayout, 1, 0);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Location = new Point(20, 90);
            contentLayout.Margin = new Padding(0);
            contentLayout.Name = "contentLayout";
            contentLayout.RowCount = 1;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentLayout.Size = new Size(1884, 350);
            contentLayout.TabIndex = 1;
            // 
            // bookingLayout
            // 
            bookingLayout.BackColor = Color.White;
            bookingLayout.ColumnCount = 1;
            bookingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bookingLayout.Controls.Add(requirementsLabel, 0, 0);
            bookingLayout.Controls.Add(requirements, 0, 1);
            bookingLayout.Controls.Add(completeCheck, 0, 2);
            bookingLayout.Controls.Add(policyCheck, 0, 3);
            bookingLayout.Controls.Add(datePicker, 0, 4);
            bookingLayout.Dock = DockStyle.Fill;
            bookingLayout.Location = new Point(3, 3);
            bookingLayout.Name = "bookingLayout";
            bookingLayout.Padding = new Padding(12);
            bookingLayout.RowCount = 5;
            bookingLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            bookingLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 158F));
            bookingLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            bookingLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            bookingLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            bookingLayout.Size = new Size(1218, 344);
            bookingLayout.TabIndex = 0;
            // 
            // detailsLayout
            // 
            detailsLayout.BackColor = Color.White;
            detailsLayout.ColumnCount = 1;
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            detailsLayout.Controls.Add(arrivalLabel, 0, 2);
            detailsLayout.Controls.Add(timeLabel, 0, 3);
            detailsLayout.Controls.Add(timeBox, 0, 4);
            detailsLayout.Controls.Add(dateTimeLabel, 0, 5);
            detailsLayout.Controls.Add(availableSlotsLabel, 0, 1);
            detailsLayout.Controls.Add(logoutButton, 0, 0);
            detailsLayout.Dock = DockStyle.Fill;
            detailsLayout.Location = new Point(1227, 3);
            detailsLayout.Name = "detailsLayout";
            detailsLayout.Padding = new Padding(15);
            detailsLayout.RowCount = 6;
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            detailsLayout.Size = new Size(654, 344);
            detailsLayout.TabIndex = 1;
            // 
            // buttonLayout
            // 
            buttonLayout.ColumnCount = 2;
            buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttonLayout.Controls.Add(bookButton, 0, 0);
            buttonLayout.Controls.Add(refreshButton, 1, 0);
            buttonLayout.Dock = DockStyle.Fill;
            buttonLayout.Location = new Point(23, 948);
            buttonLayout.Name = "buttonLayout";
            buttonLayout.RowCount = 1;
            buttonLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            buttonLayout.Size = new Size(1878, 79);
            buttonLayout.TabIndex = 3;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 249);
            ClientSize = new Size(1924, 1050);
            Controls.Add(mainLayout);
            Controls.Add(profilePanel);
            Font = new Font("Arial", 10F);
            MinimumSize = new Size(1100, 760);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "e-READY | Applicant Appointment";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ((System.ComponentModel.ISupportInitialize)profilePicture).EndInit();
            profilePanel.ResumeLayout(false);
            profileLayout.ResumeLayout(false);
            profileLayout.PerformLayout();
            profileButtons.ResumeLayout(false);
            mainLayout.ResumeLayout(false);
            headerLayout.ResumeLayout(false);
            headerLayout.PerformLayout();
            contentLayout.ResumeLayout(false);
            bookingLayout.ResumeLayout(false);
            detailsLayout.ResumeLayout(false);
            buttonLayout.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}