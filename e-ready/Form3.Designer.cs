using System;
using System.Drawing;
using System.Windows.Forms;

namespace e_ready
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        private Panel staffSettingsPanel;
        private Label staffGreetingLabel;
        private PictureBox staffProfilePicture;
        private Panel profilePanel;
        private CheckBox showStaffPasswordCheck;

        private TextBox staffNameBox;
        private TextBox staffContactBox;
        private TextBox staffEmailBox;
        private TextBox staffUsernameBox;
        private TextBox staffPasswordBox;
        private TextBox departmentBox;
        private TextBox requirementBox;

        private ListBox requirementsListBox;

        private Button addRequirementButton;
        private Button removeRequirementButton;
        private Button saveStaffSettingsButton;
        private Button cancelStaffSettingsButton;

        private DataGridView grid;
        private DataGridView completedGrid;
        private DataGridView noShowGrid;

        private TextBox searchBox;

        private Label waitingLabel;
        private Label titleLabel;
        private Label completedLabel;
        private Label noShowLabel;
        private Label waitingTableLabel;
        private Label dateTimeLabel;
        private Label searchLabel;

        private Button checkInButton;
        private Button callNextButton;
        private Button completeButton;
        private Button noShowButton;
        private Button refreshButton;
        private Button logoutButton;
        private Button deleteNoShowButton;

        private Panel headerPanel;
        private Panel waitingPanel;
        private Panel completedPanel;
        private Panel noShowPanel;

        private TableLayoutPanel mainLayout;
        private TableLayoutPanel appointmentLayout;
        private TableLayoutPanel lowerLayout;

        private FlowLayoutPanel actionPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grid = new DataGridView();
            completedGrid = new DataGridView();
            noShowGrid = new DataGridView();
            searchBox = new TextBox();
            searchLabel = new Label();
            waitingLabel = new Label();
            titleLabel = new Label();
            completedLabel = new Label();
            noShowLabel = new Label();
            waitingTableLabel = new Label();
            dateTimeLabel = new Label();
            staffGreetingLabel = new Label();
            staffProfilePicture = new PictureBox();
            checkInButton = new Button();
            callNextButton = new Button();
            completeButton = new Button();
            noShowButton = new Button();
            refreshButton = new Button();
            logoutButton = new Button();
            deleteNoShowButton = new Button();
            headerPanel = new Panel();
            profilePanel = new Panel();
            waitingPanel = new Panel();
            completedPanel = new Panel();
            noShowPanel = new Panel();
            mainLayout = new TableLayoutPanel();
            appointmentLayout = new TableLayoutPanel();
            lowerLayout = new TableLayoutPanel();
            actionPanel = new FlowLayoutPanel();
            dashboardButton = new Button();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)completedGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)noShowGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)staffProfilePicture).BeginInit();
            headerPanel.SuspendLayout();
            profilePanel.SuspendLayout();
            waitingPanel.SuspendLayout();
            completedPanel.SuspendLayout();
            noShowPanel.SuspendLayout();
            mainLayout.SuspendLayout();
            appointmentLayout.SuspendLayout();
            lowerLayout.SuspendLayout();
            actionPanel.SuspendLayout();
            SuspendLayout();
            // 
            // grid
            // 
            grid.ColumnHeadersHeight = 34;
            grid.Dock = DockStyle.Fill;
            grid.Location = new Point(8, 43);
            grid.Name = "grid";
            grid.RowHeadersWidth = 62;
            grid.Size = new Size(1862, 346);
            grid.TabIndex = 0;
            // 
            // completedGrid
            // 
            completedGrid.ColumnHeadersHeight = 34;
            completedGrid.Dock = DockStyle.Fill;
            completedGrid.Location = new Point(8, 43);
            completedGrid.Name = "completedGrid";
            completedGrid.RowHeadersWidth = 62;
            completedGrid.Size = new Size(920, 227);
            completedGrid.TabIndex = 0;
            // 
            // noShowGrid
            // 
            noShowGrid.ColumnHeadersHeight = 34;
            noShowGrid.Dock = DockStyle.Fill;
            noShowGrid.Location = new Point(8, 43);
            noShowGrid.Name = "noShowGrid";
            noShowGrid.RowHeadersWidth = 62;
            noShowGrid.Size = new Size(920, 187);
            noShowGrid.TabIndex = 0;
            // 
            // searchBox
            // 
            searchBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            searchBox.Font = new Font("Arial", 12F);
            searchBox.Location = new Point(1045, 16);
            searchBox.Name = "searchBox";
            searchBox.PlaceholderText = "Search name or reference...";
            searchBox.Size = new Size(733, 35);
            searchBox.TabIndex = 2;
            searchBox.TextChanged += searchBox_TextChanged_1;
            // 
            // searchLabel
            // 
            searchLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchLabel.Font = new Font("Arial", 12F, FontStyle.Bold);
            searchLabel.ForeColor = Color.FromArgb(24, 55, 91);
            searchLabel.Location = new Point(940, 16);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(104, 35);
            searchLabel.TabIndex = 8;
            searchLabel.Text = "Search:";
            searchLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // waitingLabel
            // 
            waitingLabel.BackColor = Color.FromArgb(255, 242, 204);
            waitingLabel.BorderStyle = BorderStyle.FixedSingle;
            waitingLabel.Font = new Font("Arial", 16F, FontStyle.Bold);
            waitingLabel.ForeColor = Color.FromArgb(24, 55, 91);
            waitingLabel.Location = new Point(15, 147);
            waitingLabel.Margin = new Padding(0);
            waitingLabel.Name = "waitingLabel";
            waitingLabel.Padding = new Padding(8, 0, 0, 0);
            waitingLabel.Size = new Size(767, 72);
            waitingLabel.TabIndex = 5;
            waitingLabel.Text = "Waiting: 0";
            waitingLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Arial", 22F, FontStyle.Bold);
            titleLabel.Location = new Point(5, 0);
            titleLabel.Margin = new Padding(0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(900, 70);
            titleLabel.TabIndex = 6;
            titleLabel.Text = "Staff Queue Management";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // completedLabel
            // 
            completedLabel.Dock = DockStyle.Top;
            completedLabel.Font = new Font("Arial", 11F, FontStyle.Bold);
            completedLabel.Location = new Point(8, 8);
            completedLabel.Name = "completedLabel";
            completedLabel.Size = new Size(920, 35);
            completedLabel.TabIndex = 1;
            completedLabel.Text = "Completed";
            completedLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // noShowLabel
            // 
            noShowLabel.Dock = DockStyle.Top;
            noShowLabel.Font = new Font("Arial", 11F, FontStyle.Bold);
            noShowLabel.Location = new Point(8, 8);
            noShowLabel.Name = "noShowLabel";
            noShowLabel.Size = new Size(920, 35);
            noShowLabel.TabIndex = 2;
            noShowLabel.Text = "No-Show";
            noShowLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // waitingTableLabel
            // 
            waitingTableLabel.Dock = DockStyle.Top;
            waitingTableLabel.Font = new Font("Arial", 11F, FontStyle.Bold);
            waitingTableLabel.Location = new Point(8, 8);
            waitingTableLabel.Name = "waitingTableLabel";
            waitingTableLabel.Size = new Size(1862, 35);
            waitingTableLabel.TabIndex = 1;
            waitingTableLabel.Text = "Appointments / Waiting Queue";
            waitingTableLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dateTimeLabel
            // 
            dateTimeLabel.Font = new Font("Arial", 18F, FontStyle.Bold);
            dateTimeLabel.ForeColor = Color.FromArgb(24, 55, 91);
            dateTimeLabel.Location = new Point(862, 132);
            dateTimeLabel.Name = "dateTimeLabel";
            dateTimeLabel.Size = new Size(714, 100);
            dateTimeLabel.TabIndex = 7;
            dateTimeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // staffGreetingLabel
            // 
            staffGreetingLabel.AutoSize = true;
            staffGreetingLabel.Cursor = Cursors.Hand;
            staffGreetingLabel.Font = new Font("Arial", 26F, FontStyle.Bold);
            staffGreetingLabel.ForeColor = Color.FromArgb(24, 55, 91);
            staffGreetingLabel.Location = new Point(-2, 0);
            staffGreetingLabel.Name = "staffGreetingLabel";
            staffGreetingLabel.Size = new Size(298, 61);
            staffGreetingLabel.TabIndex = 0;
            staffGreetingLabel.Text = "Hello Staff!";
            // 
            // staffProfilePicture
            // 
            staffProfilePicture.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            staffProfilePicture.BackColor = Color.FromArgb(24, 55, 91);
            staffProfilePicture.Cursor = Cursors.Hand;
            staffProfilePicture.Location = new Point(1791, 3);
            staffProfilePicture.Name = "staffProfilePicture";
            staffProfilePicture.Size = new Size(60, 60);
            staffProfilePicture.SizeMode = PictureBoxSizeMode.Zoom;
            staffProfilePicture.TabIndex = 1;
            staffProfilePicture.TabStop = false;
            staffProfilePicture.Click += staffProfilePicture_Click;
            // 
            // checkInButton
            // 
            checkInButton.BackColor = Color.FromArgb(24, 55, 91);
            checkInButton.Cursor = Cursors.Hand;
            checkInButton.FlatAppearance.BorderSize = 0;
            checkInButton.FlatStyle = FlatStyle.Flat;
            checkInButton.Font = new Font("Arial", 11F, FontStyle.Bold);
            checkInButton.ForeColor = Color.White;
            checkInButton.Location = new Point(10, 15);
            checkInButton.Margin = new Padding(0, 5, 10, 5);
            checkInButton.Name = "checkInButton";
            checkInButton.Size = new Size(240, 50);
            checkInButton.TabIndex = 0;
            checkInButton.Text = "CHECK IN";
            checkInButton.UseVisualStyleBackColor = false;
            // 
            // callNextButton
            // 
            callNextButton.BackColor = Color.FromArgb(24, 55, 91);
            callNextButton.Cursor = Cursors.Hand;
            callNextButton.FlatAppearance.BorderSize = 0;
            callNextButton.FlatStyle = FlatStyle.Flat;
            callNextButton.Font = new Font("Arial", 11F, FontStyle.Bold);
            callNextButton.ForeColor = Color.White;
            callNextButton.Location = new Point(260, 15);
            callNextButton.Margin = new Padding(0, 5, 10, 5);
            callNextButton.Name = "callNextButton";
            callNextButton.Size = new Size(240, 50);
            callNextButton.TabIndex = 1;
            callNextButton.Text = "CALL NEXT";
            callNextButton.UseVisualStyleBackColor = false;
            // 
            // completeButton
            // 
            completeButton.BackColor = Color.FromArgb(24, 55, 91);
            completeButton.Cursor = Cursors.Hand;
            completeButton.FlatAppearance.BorderSize = 0;
            completeButton.FlatStyle = FlatStyle.Flat;
            completeButton.Font = new Font("Arial", 11F, FontStyle.Bold);
            completeButton.ForeColor = Color.White;
            completeButton.Location = new Point(510, 15);
            completeButton.Margin = new Padding(0, 5, 10, 5);
            completeButton.Name = "completeButton";
            completeButton.Size = new Size(240, 50);
            completeButton.TabIndex = 2;
            completeButton.Text = "COMPLETE";
            completeButton.UseVisualStyleBackColor = false;
            // 
            // noShowButton
            // 
            noShowButton.BackColor = Color.FromArgb(24, 55, 91);
            noShowButton.Cursor = Cursors.Hand;
            noShowButton.FlatAppearance.BorderSize = 0;
            noShowButton.FlatStyle = FlatStyle.Flat;
            noShowButton.Font = new Font("Arial", 11F, FontStyle.Bold);
            noShowButton.ForeColor = Color.White;
            noShowButton.Location = new Point(760, 15);
            noShowButton.Margin = new Padding(0, 5, 10, 5);
            noShowButton.Name = "noShowButton";
            noShowButton.Size = new Size(240, 50);
            noShowButton.TabIndex = 3;
            noShowButton.Text = "NO-SHOW";
            noShowButton.UseVisualStyleBackColor = false;
            noShowButton.Click += noShowButton_Click;
            // 
            // refreshButton
            // 
            refreshButton.BackColor = Color.White;
            refreshButton.Cursor = Cursors.Hand;
            refreshButton.FlatAppearance.BorderColor = Color.FromArgb(24, 55, 91);
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.Font = new Font("Arial", 11F, FontStyle.Bold);
            refreshButton.ForeColor = Color.FromArgb(24, 55, 91);
            refreshButton.Location = new Point(1010, 15);
            refreshButton.Margin = new Padding(0, 5, 10, 5);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(240, 50);
            refreshButton.TabIndex = 4;
            refreshButton.Text = "REFRESH";
            refreshButton.UseVisualStyleBackColor = false;
            refreshButton.Click += refreshButton_Click_1;
            // 
            // logoutButton
            // 
            logoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            logoutButton.BackColor = Color.FromArgb(190, 45, 45);
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(1750, 0);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(138, 40);
            logoutButton.TabIndex = 3;
            logoutButton.Text = "Logout";
            logoutButton.UseVisualStyleBackColor = false;
            // 
            // deleteNoShowButton
            // 
            deleteNoShowButton.BackColor = Color.FromArgb(190, 45, 45);
            deleteNoShowButton.Dock = DockStyle.Bottom;
            deleteNoShowButton.FlatAppearance.BorderSize = 0;
            deleteNoShowButton.FlatStyle = FlatStyle.Flat;
            deleteNoShowButton.ForeColor = Color.White;
            deleteNoShowButton.Location = new Point(8, 230);
            deleteNoShowButton.Name = "deleteNoShowButton";
            deleteNoShowButton.Size = new Size(920, 40);
            deleteNoShowButton.TabIndex = 1;
            deleteNoShowButton.Text = "Delete Selected No-Show";
            deleteNoShowButton.UseVisualStyleBackColor = false;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.WhiteSmoke;
            headerPanel.Controls.Add(logoutButton);
            headerPanel.Controls.Add(dateTimeLabel);
            headerPanel.Controls.Add(waitingLabel);
            headerPanel.Controls.Add(profilePanel);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(18, 18);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(15);
            headerPanel.Size = new Size(1888, 234);
            headerPanel.TabIndex = 0;
            headerPanel.Resize += headerPanel_Resize;
            // 
            // profilePanel
            // 
            profilePanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            profilePanel.BackColor = Color.Transparent;
            profilePanel.Controls.Add(staffGreetingLabel);
            profilePanel.Controls.Add(staffProfilePicture);
            profilePanel.Controls.Add(searchLabel);
            profilePanel.Controls.Add(searchBox);
            profilePanel.Location = new Point(15, 64);
            profilePanel.Name = "profilePanel";
            profilePanel.Size = new Size(1854, 61);
            profilePanel.TabIndex = 6;
            // 
            // waitingPanel
            // 
            waitingPanel.BackColor = Color.White;
            waitingPanel.Controls.Add(grid);
            waitingPanel.Controls.Add(waitingTableLabel);
            waitingPanel.Dock = DockStyle.Fill;
            waitingPanel.Location = new Point(8, 8);
            waitingPanel.Name = "waitingPanel";
            waitingPanel.Padding = new Padding(8);
            waitingPanel.Size = new Size(1878, 397);
            waitingPanel.TabIndex = 0;
            // 
            // completedPanel
            // 
            completedPanel.BackColor = Color.White;
            completedPanel.Controls.Add(completedGrid);
            completedPanel.Controls.Add(completedLabel);
            completedPanel.Dock = DockStyle.Fill;
            completedPanel.Location = new Point(3, 11);
            completedPanel.Name = "completedPanel";
            completedPanel.Padding = new Padding(8);
            completedPanel.Size = new Size(936, 278);
            completedPanel.TabIndex = 0;
            // 
            // noShowPanel
            // 
            noShowPanel.BackColor = Color.White;
            noShowPanel.Controls.Add(noShowGrid);
            noShowPanel.Controls.Add(deleteNoShowButton);
            noShowPanel.Controls.Add(noShowLabel);
            noShowPanel.Dock = DockStyle.Fill;
            noShowPanel.Location = new Point(945, 11);
            noShowPanel.Name = "noShowPanel";
            noShowPanel.Padding = new Padding(8);
            noShowPanel.Size = new Size(936, 278);
            noShowPanel.TabIndex = 1;
            // 
            // mainLayout
            // 
            mainLayout.BackColor = Color.White;
            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(headerPanel, 0, 0);
            mainLayout.Controls.Add(appointmentLayout, 0, 1);
            mainLayout.Controls.Add(actionPanel, 0, 2);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 0);
            mainLayout.Margin = new Padding(0);
            mainLayout.Name = "mainLayout";
            mainLayout.Padding = new Padding(15);
            mainLayout.RowCount = 3;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 240F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 75F));
            mainLayout.Size = new Size(1924, 1050);
            mainLayout.TabIndex = 0;
            // 
            // appointmentLayout
            // 
            appointmentLayout.ColumnCount = 1;
            appointmentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            appointmentLayout.Controls.Add(waitingPanel, 0, 0);
            appointmentLayout.Controls.Add(lowerLayout, 0, 1);
            appointmentLayout.Dock = DockStyle.Fill;
            appointmentLayout.Location = new Point(15, 255);
            appointmentLayout.Margin = new Padding(0);
            appointmentLayout.Name = "appointmentLayout";
            appointmentLayout.Padding = new Padding(5);
            appointmentLayout.RowCount = 2;
            appointmentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            appointmentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            appointmentLayout.Size = new Size(1894, 705);
            appointmentLayout.TabIndex = 1;
            // 
            // lowerLayout
            // 
            lowerLayout.ColumnCount = 2;
            lowerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            lowerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            lowerLayout.Controls.Add(completedPanel, 0, 0);
            lowerLayout.Controls.Add(noShowPanel, 1, 0);
            lowerLayout.Dock = DockStyle.Fill;
            lowerLayout.Location = new Point(5, 408);
            lowerLayout.Margin = new Padding(0);
            lowerLayout.Name = "lowerLayout";
            lowerLayout.Padding = new Padding(0, 8, 0, 0);
            lowerLayout.RowCount = 1;
            lowerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lowerLayout.Size = new Size(1884, 292);
            lowerLayout.TabIndex = 1;
            // 
            // actionPanel
            // 
            actionPanel.BackColor = Color.FromArgb(245, 247, 250);
            actionPanel.Controls.Add(checkInButton);
            actionPanel.Controls.Add(callNextButton);
            actionPanel.Controls.Add(completeButton);
            actionPanel.Controls.Add(noShowButton);
            actionPanel.Controls.Add(refreshButton);
            actionPanel.Controls.Add(dashboardButton);
            actionPanel.Dock = DockStyle.Fill;
            actionPanel.Location = new Point(15, 960);
            actionPanel.Margin = new Padding(0);
            actionPanel.Name = "actionPanel";
            actionPanel.Padding = new Padding(10);
            actionPanel.Size = new Size(1894, 75);
            actionPanel.TabIndex = 2;
            actionPanel.WrapContents = false;
            actionPanel.Resize += actionPanel_Resize;
            // 
            // dashboardButton
            // 
            dashboardButton.BackColor = Color.FromArgb(24, 55, 91);
            dashboardButton.Cursor = Cursors.Hand;
            dashboardButton.FlatAppearance.BorderSize = 0;
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.Font = new Font("Arial", 11F, FontStyle.Bold);
            dashboardButton.ForeColor = Color.White;
            dashboardButton.Location = new Point(1260, 15);
            dashboardButton.Margin = new Padding(0, 5, 10, 5);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Size = new Size(618, 50);
            dashboardButton.TabIndex = 3;
            dashboardButton.Text = "DASHBOARD";
            dashboardButton.UseVisualStyleBackColor = false;
            dashboardButton.Click += dashboardButton_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1924, 1050);
            Controls.Add(mainLayout);
            Font = new Font("Arial", 10F);
            MinimumSize = new Size(1000, 650);
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "e-READY | Staff Queue Management";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ((System.ComponentModel.ISupportInitialize)completedGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)noShowGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)staffProfilePicture).EndInit();
            headerPanel.ResumeLayout(false);
            profilePanel.ResumeLayout(false);
            profilePanel.PerformLayout();
            waitingPanel.ResumeLayout(false);
            completedPanel.ResumeLayout(false);
            noShowPanel.ResumeLayout(false);
            mainLayout.ResumeLayout(false);
            appointmentLayout.ResumeLayout(false);
            lowerLayout.ResumeLayout(false);
            actionPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void InitializeStaffSettingsComponents()
        {
            staffSettingsPanel = new Panel();

            staffNameBox = new TextBox();
            staffContactBox = new TextBox();
            staffEmailBox = new TextBox();
            staffUsernameBox = new TextBox();
            staffPasswordBox = new TextBox();
            showStaffPasswordCheck = new CheckBox();
            departmentBox = new TextBox();
            requirementBox = new TextBox();

            requirementsListBox = new ListBox();

            addRequirementButton = new Button();
            removeRequirementButton = new Button();
            saveStaffSettingsButton = new Button();
            cancelStaffSettingsButton = new Button();

            // =====================================================
            // STAFF SETTINGS PANEL
            // =====================================================

            staffSettingsPanel.BackColor = Color.White;
            staffSettingsPanel.BorderStyle =
            BorderStyle.FixedSingle;

            staffSettingsPanel.Size = new Size(380, 570);
            staffSettingsPanel.Visible = false;

            staffSettingsPanel.Name = "staffSettingsPanel";

            staffSettingsPanel.Anchor =
            AnchorStyles.Top | AnchorStyles.Right;

            staffSettingsPanel.Location = new Point(
            Math.Max(10, ClientSize.Width -
            staffSettingsPanel.Width - 20),
            headerPanel.Top + profilePanel.Bottom + 5);

            // =====================================================
            // SETTINGS LAYOUT
            // =====================================================

            FlowLayoutPanel layout = new FlowLayoutPanel();

            layout.Dock = DockStyle.Fill;
            layout.FlowDirection = FlowDirection.TopDown;
            layout.WrapContents = false;
            layout.AutoScroll = true;
            layout.Padding = new Padding(12);
            layout.Name = "staffSettingsLayout";

            staffSettingsPanel.Controls.Add(layout);

            // =====================================================
            // STAFF PROFILE TITLE
            // =====================================================

            Label profileTitle = new Label();

            profileTitle.Text = "Staff Profile";
            profileTitle.Width = 320;
            profileTitle.Height = 28;

            profileTitle.Font =
            new Font("Arial", 12F, FontStyle.Bold);

            layout.Controls.Add(profileTitle);

            // =====================================================
            // PROFILE FIELDS
            // =====================================================

            AddDesignerSettingsField(
            layout, "Full Name", staffNameBox);

            AddDesignerSettingsField(
            layout, "Contact", staffContactBox);

            AddDesignerSettingsField(
            layout, "Email", staffEmailBox);

            AddDesignerSettingsField(
            layout, "Username", staffUsernameBox);

            AddDesignerSettingsField(
            layout, "Password", staffPasswordBox);

            staffPasswordBox.UseSystemPasswordChar = true;

            showStaffPasswordCheck.Text = "Show Password";
            showStaffPasswordCheck.Name = "showStaffPasswordCheck";
            showStaffPasswordCheck.Width = 320;
            showStaffPasswordCheck.Height = 26;
            showStaffPasswordCheck.Font = new Font("Arial", 9F);
            showStaffPasswordCheck.Checked = false;

            layout.Controls.Add(showStaffPasswordCheck);

            // =====================================================
            // DEPARTMENT / OFFICE
            // =====================================================

            Label departmentLabel = new Label();

            departmentLabel.Text = "Department / Office";
            departmentLabel.Width = 320;
            departmentLabel.Height = 25;

            departmentLabel.Font =
            new Font("Arial", 10F, FontStyle.Bold);

            layout.Controls.Add(departmentLabel);

            departmentBox.Width = 320;
            departmentBox.Font = new Font("Arial", 10F);

            layout.Controls.Add(departmentBox);

            // =====================================================
            // REQUIREMENTS
            // =====================================================

            Label requirementsTitle = new Label();

            requirementsTitle.Text =
            "Appointment Requirements (maximum 20)";

            requirementsTitle.Width = 320;
            requirementsTitle.Height = 25;

            requirementsTitle.Font =
            new Font("Arial", 10F, FontStyle.Bold);

            layout.Controls.Add(requirementsTitle);

            requirementBox.Width = 320;
            requirementBox.Font = new Font("Arial", 10F);

            layout.Controls.Add(requirementBox);

            requirementsListBox.Width = 320;
            requirementsListBox.Height = 90;

            requirementsListBox.Font =
            new Font("Arial", 10F);

            layout.Controls.Add(requirementsListBox);

            // =====================================================
            // ADD REQUIREMENT BUTTON
            // =====================================================

            addRequirementButton.Text = "Add Requirement";
            addRequirementButton.Width = 320;
            addRequirementButton.Height = 35;

            addRequirementButton.BackColor =
            Color.FromArgb(40, 145, 80);

            addRequirementButton.ForeColor = Color.White;
            addRequirementButton.FlatStyle = FlatStyle.Flat;

            addRequirementButton.FlatAppearance.BorderSize = 0;

            layout.Controls.Add(addRequirementButton);

            // =====================================================
            // REMOVE REQUIREMENT BUTTON
            // =====================================================

            removeRequirementButton.Text = "Remove Selected";
            removeRequirementButton.Width = 320;
            removeRequirementButton.Height = 35;

            removeRequirementButton.BackColor =
            Color.FromArgb(220, 65, 65);

            removeRequirementButton.ForeColor = Color.White;
            removeRequirementButton.FlatStyle = FlatStyle.Flat;

            removeRequirementButton.FlatAppearance.BorderSize = 0;

            layout.Controls.Add(removeRequirementButton);

            // =====================================================
            // SAVE BUTTON
            // =====================================================

            saveStaffSettingsButton.Text = "Save Changes";
            saveStaffSettingsButton.Width = 320;
            saveStaffSettingsButton.Height = 40;

            saveStaffSettingsButton.BackColor =
            Color.FromArgb(40, 145, 80);

            saveStaffSettingsButton.ForeColor = Color.White;
            saveStaffSettingsButton.FlatStyle = FlatStyle.Flat;

            saveStaffSettingsButton.FlatAppearance.BorderSize = 0;

            layout.Controls.Add(saveStaffSettingsButton);

            // =====================================================
            // CANCEL BUTTON
            // =====================================================

            cancelStaffSettingsButton.Text = "Cancel";
            cancelStaffSettingsButton.Width = 320;
            cancelStaffSettingsButton.Height = 40;

            cancelStaffSettingsButton.BackColor =
            Color.FromArgb(220, 65, 65);

            cancelStaffSettingsButton.ForeColor = Color.White;
            cancelStaffSettingsButton.FlatStyle = FlatStyle.Flat;

            cancelStaffSettingsButton.FlatAppearance.BorderSize = 0;

            layout.Controls.Add(cancelStaffSettingsButton);

            // =====================================================
            // ADD PANEL TO FORM
            // =====================================================

            Controls.Add(staffSettingsPanel);
            staffSettingsPanel.BringToFront();

            staffSettingsPanel.Location = new Point(
            Math.Max(10, ClientSize.Width -
            staffSettingsPanel.Width - 20),
            headerPanel.Top + profilePanel.Bottom + 5);

            Resize += (s, e) =>
            {
                staffSettingsPanel.Location = new Point(
                Math.Max(10, ClientSize.Width -
                staffSettingsPanel.Width - 20),
                headerPanel.Top + profilePanel.Bottom + 5);
            };
        }

        private void AddDesignerSettingsField(
        FlowLayoutPanel layout,
        string labelText,
        TextBox textBox)
        {
            Label label = new Label();

            label.Text = labelText;
            label.Width = 320;
            label.Height = 25;

            label.Font =
            new Font("Arial", 10F, FontStyle.Bold);

            layout.Controls.Add(label);

            textBox.Width = 320;
            textBox.Font = new Font("Arial", 10F);

            layout.Controls.Add(textBox);
        }

        private void ConfigureGrid(DataGridView selectedGrid)
        {
            selectedGrid.AllowUserToAddRows = false;
            selectedGrid.AllowUserToDeleteRows = false;

            selectedGrid.AutoGenerateColumns = true;

            selectedGrid.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

            selectedGrid.ReadOnly = true;
            selectedGrid.MultiSelect = false;

            selectedGrid.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

            selectedGrid.RowHeadersWidth = 25;
            selectedGrid.ColumnHeadersHeight = 34;

            selectedGrid.BackgroundColor = Color.White;
            selectedGrid.BorderStyle = BorderStyle.FixedSingle;

            selectedGrid.EnableHeadersVisualStyles = false;

            selectedGrid.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(24, 55, 91);

            selectedGrid.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.White;

            selectedGrid.ColumnHeadersDefaultCellStyle.Font =
            new Font("Arial", 10F, FontStyle.Bold);

            selectedGrid.DefaultCellStyle.Font =
            new Font("Arial", 10F);

            selectedGrid.RowTemplate.Height = 30;
        }

        private void StyleActionButton(
        Button selectedButton,
        string buttonText,
        int buttonWidth)
        {
            selectedButton.Text = buttonText;
            selectedButton.Width = buttonWidth;
            selectedButton.Height = 50;

            selectedButton.Margin =
            new Padding(0, 5, 10, 5);

            selectedButton.BackColor =
            Color.FromArgb(24, 55, 91);

            selectedButton.ForeColor = Color.White;
            selectedButton.FlatStyle = FlatStyle.Flat;
            selectedButton.UseVisualStyleBackColor = false;

            selectedButton.FlatAppearance.BorderSize = 0;

            selectedButton.Font = new Font(
            "Arial", 11F, FontStyle.Bold);

            selectedButton.Cursor = Cursors.Hand;
        }

        #endregion

        private Button dashboardButton;
    }
}