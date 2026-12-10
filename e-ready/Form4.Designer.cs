namespace e_ready
{
    partial class Form4
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label departmentLabel;
        private System.Windows.Forms.Button backButton;

        private System.Windows.Forms.Panel filterPanel;
        private System.Windows.Forms.Label fromLabel;
        private System.Windows.Forms.DateTimePicker fromDatePicker;
        private System.Windows.Forms.Label toLabel;
        private System.Windows.Forms.DateTimePicker toDatePicker;
        private System.Windows.Forms.Button applyFilterButton;
        private System.Windows.Forms.Button allTimeButton;

        private System.Windows.Forms.TableLayoutPanel summaryLayout;
        private System.Windows.Forms.Panel completedCard;
        private System.Windows.Forms.Label completedTitleLabel;
        private System.Windows.Forms.Label completedCountLabel;

        private System.Windows.Forms.Panel periodCompletedCard;
        private System.Windows.Forms.Label periodCompletedTitleLabel;
        private System.Windows.Forms.Label periodCompletedCountLabel;

        private System.Windows.Forms.Panel noShowCard;
        private System.Windows.Forms.Label noShowTitleLabel;
        private System.Windows.Forms.Label noShowCountLabel;

        private System.Windows.Forms.Panel usersCard;
        private System.Windows.Forms.Label usersTitleLabel;
        private System.Windows.Forms.Label usersCountLabel;

        private System.Windows.Forms.Panel appointmentsCard;
        private System.Windows.Forms.Label appointmentsTitleLabel;
        private System.Windows.Forms.Label appointmentsCountLabel;

        private System.Windows.Forms.Panel bookedCard;
        private System.Windows.Forms.Label bookedTitleLabel;
        private System.Windows.Forms.Label bookedCountLabel;

        private System.Windows.Forms.Label rangeSummaryLabel;
        private System.Windows.Forms.TabControl appointmentTabs;
        private System.Windows.Forms.TabPage completedTab;
        private System.Windows.Forms.TabPage noShowTab;
        private System.Windows.Forms.DataGridView completedGrid;
        private System.Windows.Forms.DataGridView noShowGrid;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            headerPanel = new System.Windows.Forms.Panel();
            titleLabel = new System.Windows.Forms.Label();
            departmentLabel = new System.Windows.Forms.Label();
            backButton = new System.Windows.Forms.Button();

            filterPanel = new System.Windows.Forms.Panel();
            fromLabel = new System.Windows.Forms.Label();
            fromDatePicker = new System.Windows.Forms.DateTimePicker();
            toLabel = new System.Windows.Forms.Label();
            toDatePicker = new System.Windows.Forms.DateTimePicker();
            applyFilterButton = new System.Windows.Forms.Button();
            allTimeButton = new System.Windows.Forms.Button();

            summaryLayout = new System.Windows.Forms.TableLayoutPanel();

            completedCard = new System.Windows.Forms.Panel();
            completedTitleLabel = new System.Windows.Forms.Label();
            completedCountLabel = new System.Windows.Forms.Label();

            periodCompletedCard = new System.Windows.Forms.Panel();
            periodCompletedTitleLabel = new System.Windows.Forms.Label();
            periodCompletedCountLabel = new System.Windows.Forms.Label();

            noShowCard = new System.Windows.Forms.Panel();
            noShowTitleLabel = new System.Windows.Forms.Label();
            noShowCountLabel = new System.Windows.Forms.Label();

            usersCard = new System.Windows.Forms.Panel();
            usersTitleLabel = new System.Windows.Forms.Label();
            usersCountLabel = new System.Windows.Forms.Label();

            appointmentsCard = new System.Windows.Forms.Panel();
            appointmentsTitleLabel = new System.Windows.Forms.Label();
            appointmentsCountLabel = new System.Windows.Forms.Label();

            bookedCard = new System.Windows.Forms.Panel();
            bookedTitleLabel = new System.Windows.Forms.Label();
            bookedCountLabel = new System.Windows.Forms.Label();

            rangeSummaryLabel = new System.Windows.Forms.Label();
            appointmentTabs = new System.Windows.Forms.TabControl();
            completedTab = new System.Windows.Forms.TabPage();
            completedGrid = new System.Windows.Forms.DataGridView();
            noShowTab = new System.Windows.Forms.TabPage();
            noShowGrid = new System.Windows.Forms.DataGridView();

            headerPanel.SuspendLayout();
            filterPanel.SuspendLayout();
            summaryLayout.SuspendLayout();
            completedCard.SuspendLayout();
            periodCompletedCard.SuspendLayout();
            noShowCard.SuspendLayout();
            usersCard.SuspendLayout();
            appointmentsCard.SuspendLayout();
            bookedCard.SuspendLayout();
            appointmentTabs.SuspendLayout();
            completedTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)completedGrid).BeginInit();
            noShowTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)noShowGrid).BeginInit();
            SuspendLayout();

            // headerPanel
            headerPanel.BackColor = System.Drawing.Color.FromArgb(31, 50, 75);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(departmentLabel);
            headerPanel.Controls.Add(backButton);
            headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new System.Drawing.Size(1898, 134);
            headerPanel.TabIndex = 4;

            // titleLabel
            titleLabel.AutoSize = true;
            titleLabel.Font = new System.Drawing.Font(
                "Arial", 20F, System.Drawing.FontStyle.Bold);
            titleLabel.ForeColor = System.Drawing.Color.White;
            titleLabel.Location = new System.Drawing.Point(30, 19);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new System.Drawing.Size(226, 46);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Dashboard";

            // departmentLabel
            departmentLabel.AutoSize = true;
            departmentLabel.Font = new System.Drawing.Font("Arial", 9F);
            departmentLabel.ForeColor = System.Drawing.Color.Gainsboro;
            departmentLabel.Location = new System.Drawing.Point(35, 84);
            departmentLabel.Name = "departmentLabel";
            departmentLabel.Size = new System.Drawing.Size(185, 21);
            departmentLabel.TabIndex = 1;
            departmentLabel.Text = "Appointment overview";

            // backButton
            backButton.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;
            backButton.BackColor = System.Drawing.Color.FromArgb(52, 73, 99);
            backButton.FlatAppearance.BorderSize = 0;
            backButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            backButton.Font = new System.Drawing.Font(
                "Arial", 9F, System.Drawing.FontStyle.Bold);
            backButton.ForeColor = System.Drawing.Color.White;
            backButton.Location = new System.Drawing.Point(1747, 19);
            backButton.Name = "backButton";
            backButton.Size = new System.Drawing.Size(138, 46);
            backButton.TabIndex = 2;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = false;
            backButton.Click +=
                new System.EventHandler(backButton_Click);

            // filterPanel
            filterPanel.BackColor = System.Drawing.Color.White;
            filterPanel.Controls.Add(fromLabel);
            filterPanel.Controls.Add(fromDatePicker);
            filterPanel.Controls.Add(toLabel);
            filterPanel.Controls.Add(toDatePicker);
            filterPanel.Controls.Add(applyFilterButton);
            filterPanel.Controls.Add(allTimeButton);
            filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            filterPanel.Name = "filterPanel";
            filterPanel.Padding =
                new System.Windows.Forms.Padding(25, 19, 25, 19);
            filterPanel.Size = new System.Drawing.Size(1898, 122);
            filterPanel.TabIndex = 3;

            // fromLabel
            fromLabel.AutoSize = true;
            fromLabel.Font = new System.Drawing.Font(
                "Arial", 9F, System.Drawing.FontStyle.Bold);
            fromLabel.Location = new System.Drawing.Point(28, 45);
            fromLabel.Name = "fromLabel";
            fromLabel.Size = new System.Drawing.Size(56, 21);
            fromLabel.TabIndex = 0;
            fromLabel.Text = "From";

            // fromDatePicker
            fromDatePicker.Format =
                System.Windows.Forms.DateTimePickerFormat.Short;
            fromDatePicker.Location = new System.Drawing.Point(90, 39);
            fromDatePicker.Name = "fromDatePicker";
            fromDatePicker.Size = new System.Drawing.Size(186, 31);
            fromDatePicker.TabIndex = 1;

            // toLabel
            toLabel.AutoSize = true;
            toLabel.Font = new System.Drawing.Font(
                "Arial", 9F, System.Drawing.FontStyle.Bold);
            toLabel.Location = new System.Drawing.Point(306, 45);
            toLabel.Name = "toLabel";
            toLabel.Size = new System.Drawing.Size(31, 21);
            toLabel.TabIndex = 2;
            toLabel.Text = "To";

            // toDatePicker
            toDatePicker.Format =
                System.Windows.Forms.DateTimePickerFormat.Short;
            toDatePicker.Location = new System.Drawing.Point(344, 39);
            toDatePicker.Name = "toDatePicker";
            toDatePicker.Size = new System.Drawing.Size(186, 31);
            toDatePicker.TabIndex = 3;

            // applyFilterButton
            applyFilterButton.BackColor =
                System.Drawing.Color.FromArgb(31, 50, 75);
            applyFilterButton.FlatAppearance.BorderSize = 0;
            applyFilterButton.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            applyFilterButton.Font = new System.Drawing.Font(
                "Arial", 9F, System.Drawing.FontStyle.Bold);
            applyFilterButton.ForeColor = System.Drawing.Color.White;
            applyFilterButton.Location = new System.Drawing.Point(556, 31);
            applyFilterButton.Name = "applyFilterButton";
            applyFilterButton.Size = new System.Drawing.Size(138, 53);
            applyFilterButton.TabIndex = 4;
            applyFilterButton.Text = "Apply";
            applyFilterButton.UseVisualStyleBackColor = false;
            applyFilterButton.Click +=
                new System.EventHandler(applyFilterButton_Click);

            // allTimeButton
            allTimeButton.BackColor =
                System.Drawing.Color.FromArgb(235, 239, 244);
            allTimeButton.FlatAppearance.BorderSize = 0;
            allTimeButton.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            allTimeButton.Font = new System.Drawing.Font(
                "Arial", 9F, System.Drawing.FontStyle.Bold);
            allTimeButton.ForeColor =
                System.Drawing.Color.FromArgb(31, 50, 75);
            allTimeButton.Location = new System.Drawing.Point(706, 31);
            allTimeButton.Name = "allTimeButton";
            allTimeButton.Size = new System.Drawing.Size(138, 53);
            allTimeButton.TabIndex = 5;
            allTimeButton.Text = "All time";
            allTimeButton.UseVisualStyleBackColor = false;
            allTimeButton.Click +=
                new System.EventHandler(allTimeButton_Click);

            // summaryLayout
            summaryLayout.ColumnCount = 3;
            summaryLayout.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent, 33.333F));
            summaryLayout.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent, 33.333F));
            summaryLayout.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent, 33.334F));
            summaryLayout.Controls.Add(completedCard, 0, 0);
            summaryLayout.Controls.Add(periodCompletedCard, 1, 0);
            summaryLayout.Controls.Add(noShowCard, 2, 0);
            summaryLayout.Controls.Add(usersCard, 0, 1);
            summaryLayout.Controls.Add(appointmentsCard, 1, 1);
            summaryLayout.Controls.Add(bookedCard, 2, 1);
            summaryLayout.Dock = System.Windows.Forms.DockStyle.Top;
            summaryLayout.Name = "summaryLayout";
            summaryLayout.Padding =
                new System.Windows.Forms.Padding(20, 22, 20, 12);
            summaryLayout.RowCount = 2;
            summaryLayout.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Percent, 50F));
            summaryLayout.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Percent, 50F));
            summaryLayout.Size = new System.Drawing.Size(1898, 338);
            summaryLayout.TabIndex = 2;

            // completedCard
            ConfigureCard(completedCard, "completedCard");
            completedCard.Controls.Add(completedTitleLabel);
            completedCard.Controls.Add(completedCountLabel);
            ConfigureCardTitle(
                completedTitleLabel,
                "Completed appointments");
            ConfigureCardCount(completedCountLabel, "0");

            // periodCompletedCard
            ConfigureCard(periodCompletedCard, "periodCompletedCard");
            periodCompletedCard.Controls.Add(periodCompletedTitleLabel);
            periodCompletedCard.Controls.Add(periodCompletedCountLabel);
            ConfigureCardTitle(
                periodCompletedTitleLabel,
                "Completed in selected period");
            ConfigureCardCount(periodCompletedCountLabel, "0");

            // noShowCard
            ConfigureCard(noShowCard, "noShowCard");
            noShowCard.Controls.Add(noShowTitleLabel);
            noShowCard.Controls.Add(noShowCountLabel);
            ConfigureCardTitle(
                noShowTitleLabel,
                "No-shows and no-marks");
            ConfigureCardCount(noShowCountLabel, "0");

            // usersCard
            ConfigureCard(usersCard, "usersCard");
            usersCard.Controls.Add(usersTitleLabel);
            usersCard.Controls.Add(usersCountLabel);
            ConfigureCardTitle(usersTitleLabel, "Registered applicants");
            ConfigureCardCount(usersCountLabel, "0");

            // appointmentsCard
            ConfigureCard(appointmentsCard, "appointmentsCard");
            appointmentsCard.Controls.Add(appointmentsTitleLabel);
            appointmentsCard.Controls.Add(appointmentsCountLabel);
            ConfigureCardTitle(
                appointmentsTitleLabel,
                "Appointments in period");
            ConfigureCardCount(appointmentsCountLabel, "0");

            // bookedCard
            ConfigureCard(bookedCard, "bookedCard");
            bookedCard.Controls.Add(bookedTitleLabel);
            bookedCard.Controls.Add(bookedCountLabel);
            ConfigureCardTitle(bookedTitleLabel, "Currently booked");
            ConfigureCardCount(bookedCountLabel, "0");

            // rangeSummaryLabel
            rangeSummaryLabel.Dock = System.Windows.Forms.DockStyle.Top;
            rangeSummaryLabel.Font = new System.Drawing.Font(
                "Arial", 10F, System.Drawing.FontStyle.Bold);
            rangeSummaryLabel.ForeColor =
                System.Drawing.Color.FromArgb(31, 50, 75);
            rangeSummaryLabel.Name = "rangeSummaryLabel";
            rangeSummaryLabel.Padding =
                new System.Windows.Forms.Padding(28, 9, 0, 0);
            rangeSummaryLabel.Size = new System.Drawing.Size(1898, 53);
            rangeSummaryLabel.TabIndex = 1;
            rangeSummaryLabel.Text = "Appointments";

            // appointmentTabs
            appointmentTabs.Controls.Add(completedTab);
            appointmentTabs.Controls.Add(noShowTab);
            appointmentTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            appointmentTabs.Font = new System.Drawing.Font("Arial", 9F);
            appointmentTabs.Name = "appointmentTabs";
            appointmentTabs.Padding = new System.Drawing.Point(12, 5);
            appointmentTabs.SelectedIndex = 0;
            appointmentTabs.TabIndex = 0;

            // completedTab
            completedTab.Controls.Add(completedGrid);
            completedTab.Name = "completedTab";
            completedTab.Padding =
                new System.Windows.Forms.Padding(15, 19, 15, 19);
            completedTab.TabIndex = 0;
            completedTab.Text = "Completed";

            // completedGrid
            ConfigureGrid(completedGrid, "completedGrid");
            completedGrid.Dock = System.Windows.Forms.DockStyle.Fill;

            // noShowTab
            noShowTab.Controls.Add(noShowGrid);
            noShowTab.Name = "noShowTab";
            noShowTab.Padding =
                new System.Windows.Forms.Padding(15, 19, 15, 19);
            noShowTab.TabIndex = 1;
            noShowTab.Text = "No-shows / No-marks";

            // noShowGrid
            ConfigureGrid(noShowGrid, "noShowGrid");
            noShowGrid.Dock = System.Windows.Forms.DockStyle.Fill;

            // Add docked controls in order.
            Controls.Add(appointmentTabs);
            Controls.Add(rangeSummaryLabel);
            Controls.Add(summaryLayout);
            Controls.Add(filterPanel);
            Controls.Add(headerPanel);

            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ClientSize = new System.Drawing.Size(1898, 1050);
            MinimumSize = new System.Drawing.Size(1120, 984);
            Name = "Form4";
            StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Dashboard";

            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            filterPanel.ResumeLayout(false);
            filterPanel.PerformLayout();
            summaryLayout.ResumeLayout(false);
            completedCard.ResumeLayout(false);
            completedCard.PerformLayout();
            periodCompletedCard.ResumeLayout(false);
            periodCompletedCard.PerformLayout();
            noShowCard.ResumeLayout(false);
            noShowCard.PerformLayout();
            usersCard.ResumeLayout(false);
            usersCard.PerformLayout();
            appointmentsCard.ResumeLayout(false);
            appointmentsCard.PerformLayout();
            bookedCard.ResumeLayout(false);
            bookedCard.PerformLayout();
            appointmentTabs.ResumeLayout(false);
            completedTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)completedGrid).EndInit();
            noShowTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)noShowGrid).EndInit();
            ResumeLayout(false);
        }

        private void ConfigureCard(
            System.Windows.Forms.Panel card,
            string controlName)
        {
            card.BackColor = System.Drawing.Color.White;
            card.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            card.Dock = System.Windows.Forms.DockStyle.Fill;
            card.Margin = new System.Windows.Forms.Padding(7);
            card.Name = controlName;
        }

        private void ConfigureCardTitle(
            System.Windows.Forms.Label label,
            string text)
        {
            label.AutoSize = true;
            label.Font = new System.Drawing.Font(
                "Arial", 9F, System.Drawing.FontStyle.Bold);
            label.ForeColor =
                System.Drawing.Color.FromArgb(95, 108, 122);
            label.Location = new System.Drawing.Point(16, 15);
            label.Name = text + "TitleLabel";
            label.Text = text;
        }

        private void ConfigureCardCount(
            System.Windows.Forms.Label label,
            string text)
        {
            label.AutoSize = true;
            label.Font = new System.Drawing.Font(
                "Arial", 25F, System.Drawing.FontStyle.Bold);
            label.ForeColor =
                System.Drawing.Color.FromArgb(31, 50, 75);
            label.Location = new System.Drawing.Point(15, 42);
            label.Text = text;
        }

        private void ConfigureGrid(
            System.Windows.Forms.DataGridView selectedGrid,
            string controlName)
        {
            selectedGrid.AllowUserToAddRows = false;
            selectedGrid.AllowUserToDeleteRows = false;
            selectedGrid.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            selectedGrid.BackgroundColor = System.Drawing.Color.White;
            selectedGrid.BorderStyle =
                System.Windows.Forms.BorderStyle.None;
            selectedGrid.ColumnHeadersHeight = 38;
            selectedGrid.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font(
                    "Arial", 9F, System.Drawing.FontStyle.Bold);
            selectedGrid.DefaultCellStyle.Font =
                new System.Drawing.Font("Arial", 9F);
            selectedGrid.MultiSelect = false;
            selectedGrid.Name = controlName;
            selectedGrid.ReadOnly = true;
            selectedGrid.RowHeadersVisible = false;
            selectedGrid.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        }
    }
}