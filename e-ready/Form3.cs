using e_ready;
using store;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace e_ready
{
    public partial class Form3 : Form
    {
        private readonly System.Windows.Forms.Timer dateTimeTimer =
            new System.Windows.Forms.Timer();

        public Form3()
        {
            InitializeComponent();

            dateTimeLabel.TextAlign = ContentAlignment.MiddleRight;

            staffProfilePicture.Paint += StaffProfilePicture_Paint;

            dateTimeTimer.Interval = 1000;
            dateTimeTimer.Tick += (s, e) =>
            {
                dateTimeLabel.Text =
                    DateTime.Now.ToString("MMM dd, yyyy  hh:mm:ss tt");

                ProcessAutomaticAppointments();
            };

            dateTimeLabel.Text =
                DateTime.Now.ToString("MMM dd, yyyy  hh:mm:ss tt");

            dateTimeTimer.Start();

            // Keep the profile-toggle settings panel.
            InitializeStaffSettingsComponents();

            // Queue actions.
            checkInButton.Click += CheckIn;
            callNextButton.Click += CallNext;
            completeButton.Click += Complete;
            noShowButton.Click += NoShow;
            refreshButton.Click += refreshButton_Click;
            deleteNoShowButton.Click += DeleteNoShow;

            // Logout.
            logoutButton.Click += Logout;

            // Profile settings toggle.
            staffProfilePicture.Click += ToggleStaffSettings;
            staffGreetingLabel.Click += ToggleStaffSettings;

            // Profile settings actions.
            addRequirementButton.Click += AddRequirement;
            removeRequirementButton.Click += RemoveRequirement;
            saveStaffSettingsButton.Click += SaveStaffSettings;

            cancelStaffSettingsButton.Click += (s, e) =>
            {
                LoadStaffSettings();
                staffSettingsPanel.Visible = false;
            };

            // Show or hide staff password.
            showStaffPasswordCheck.CheckedChanged += (s, e) =>
            {
                staffPasswordBox.UseSystemPasswordChar =
                    !showStaffPasswordCheck.Checked;
            };

            // Refresh when appointments change.
            Store.AppointmentsChanged += Store_AppointmentsChanged;

            // Unsubscribe when Form3 closes.
            FormClosed += (s, e) =>
            {
                Store.AppointmentsChanged -= Store_AppointmentsChanged;
                dateTimeTimer.Stop();
                dateTimeTimer.Dispose();
            };

            SetupGrid(grid);
            SetupGrid(completedGrid);
            SetupGrid(noShowGrid);

            LoadStaffSettings();
            RefreshGrid();
        }

        private void StaffProfilePicture_Paint(
            object sender,
            PaintEventArgs e)
        {
            var staff = Store.GetStaffUser();
            string staffName = staff?.Name?.Trim() ?? "";

            if (staffName.Length == 0)
                return;

            string initial = staffName.Substring(0, 1).ToUpper();

            using (Font font = new Font(
                "Arial",
                24F,
                FontStyle.Bold,
                GraphicsUnit.Point))
            using (Brush brush = new SolidBrush(Color.White))
            {
                StringFormat format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                e.Graphics.DrawString(
                    initial,
                    font,
                    brush,
                    staffProfilePicture.ClientRectangle,
                    format);
            }
        }

        private void ToggleStaffSettings(object sender, EventArgs e)
        {
            staffSettingsPanel.Visible =
                !staffSettingsPanel.Visible;

            if (staffSettingsPanel.Visible)
            {
                LoadStaffSettings();
                staffSettingsPanel.BringToFront();
            }
        }

        private void SetupGrid(DataGridView selectedGrid)
        {
            selectedGrid.AutoGenerateColumns = true;
            selectedGrid.ReadOnly = true;
            selectedGrid.AllowUserToAddRows = false;
            selectedGrid.AllowUserToDeleteRows = false;

            selectedGrid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            selectedGrid.MultiSelect = false;

            selectedGrid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Store_AppointmentsChanged(
            object sender,
            EventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(RefreshGrid));
                return;
            }

            RefreshGrid();
        }

        private void SearchBox_TextChanged(
            object sender,
            EventArgs e)
        {
            RefreshGrid();
        }

        private Appointment SelectedAppointment(
            DataGridView selectedGrid)
        {
            if (selectedGrid.CurrentRow == null ||
                !selectedGrid.Columns.Contains("Reference") ||
                selectedGrid.CurrentRow.Cells["Reference"].Value == null)
            {
                return null;
            }

            string reference =
                selectedGrid.CurrentRow.Cells["Reference"]
                    .Value.ToString();

            return Store.Data.Appointments.FirstOrDefault(
                a => a.Reference == reference);
        }

        private Appointment SelectedWaitingAppointment()
        {
            return SelectedAppointment(grid);
        }

        private DateTime? GetScheduledDateTime(Appointment appointment)
        {
            if (appointment == null ||
                !DateTime.TryParse(appointment.Date, out DateTime date) ||
                !DateTime.TryParse(appointment.Time, out DateTime time))
            {
                return null;
            }

            return date.Date + time.TimeOfDay;
        }

        private void ProcessAutomaticAppointments()
        {
            DateTime now = DateTime.Now;
            bool changed = false;

            foreach (Appointment appointment in Store.Data.Appointments)
            {
                bool isQueued =
                    string.Equals(
                        appointment.Status,
                        "Waiting",
                        StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(
                        appointment.Status,
                        "Called",
                        StringComparison.OrdinalIgnoreCase);

                if (isQueued &&
                    appointment.CheckedInAt.HasValue &&
                    now >= appointment.CheckedInAt.Value.AddHours(1))
                {
                    appointment.Status = "No-mark";
                    changed = true;
                    continue;
                }

                if (!string.Equals(
                        appointment.Status,
                        "Booked",
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                DateTime? scheduled = GetScheduledDateTime(appointment);

                if (!scheduled.HasValue || now < scheduled.Value)
                    continue;

                // Automatic check-in uses the same requirements as manual check-in.
                if (!appointment.CompleteRequirements ||
                    !appointment.PolicyAcknowledged)
                {
                    continue;
                }

                appointment.Status = "Waiting";
                appointment.CheckedInAt = now;

                int queueNumber =
                    Store.Data.Appointments.Count(
                        x => !string.IsNullOrEmpty(x.QueueNumber)) + 1;

                appointment.QueueNumber =
                    "Q-" + queueNumber.ToString("000");

                changed = true;
            }

            if (changed)
            {
                Store.Save();
                RefreshGrid();
            }
        }

        private void CheckIn(object sender, EventArgs e)
        {
            Appointment a = SelectedWaitingAppointment();

            if (a == null)
            {
                MessageBox.Show(
                    "Select an appointment in the Appointments / Waiting table.");
                return;
            }

            if (!string.Equals(
                    a.Status,
                    "Booked",
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Only booked appointments can be checked in.");
                return;
            }

            if (!a.CompleteRequirements ||
                !a.PolicyAcknowledged)
            {
                MessageBox.Show(
                    "Applicant has not acknowledged the requirements and verification policy.");
                return;
            }

            a.Status = "Waiting";
            a.CheckedInAt = DateTime.Now;

            int queueNumber =
                Store.Data.Appointments.Count(
                    x => !string.IsNullOrEmpty(x.QueueNumber)) + 1;

            a.QueueNumber =
                "Q-" + queueNumber.ToString("000");

            Store.Save();
            RefreshGrid();

            MessageBox.Show(
                "Applicant checked in. Queue number: " +
                a.QueueNumber);
        }

        private void CallNext(object sender, EventArgs e)
        {
            Appointment next = Store.Data.Appointments
                .Where(a => a.Status == "Waiting")
                .OrderBy(a => a.Date)
                .ThenBy(a => DateTime.Parse(a.Time))
                .FirstOrDefault();

            if (next == null)
            {
                MessageBox.Show("No applicants are waiting.");
                return;
            }

            next.Status = "Called";

            Store.Save();
            RefreshGrid();

            MessageBox.Show(
                "Now calling " + next.QueueNumber +
                " - " + next.Applicant);
        }

        private void Complete(object sender, EventArgs e)
        {
            Appointment a = SelectedWaitingAppointment();

            if (a == null)
            {
                MessageBox.Show(
                    "Select an appointment in the Appointments / Waiting table.");
                return;
            }

            if (a.Status != "Called" &&
                a.Status != "Waiting")
            {
                MessageBox.Show(
                    "Check in or call this applicant before completing.");
                return;
            }

            a.Status = "Completed";

            Store.Save();
            RefreshGrid();

            MessageBox.Show(
                "Transaction marked as completed.");
        }

        private void NoShow(object sender, EventArgs e)
        {
            Appointment a = SelectedWaitingAppointment();

            if (a == null)
            {
                MessageBox.Show(
                    "Select an appointment in the Appointments / Waiting table.");
                return;
            }

            if (a.Status == "Completed")
            {
                MessageBox.Show(
                    "Completed transactions cannot be marked as no-show.");
                return;
            }

            a.Status = "No-Show";

            Store.Save();
            RefreshGrid();

            MessageBox.Show(
                "Appointment marked as no-show.");
        }

        private void DeleteNoShow(object sender, EventArgs e)
        {
            Appointment a = SelectedAppointment(noShowGrid);

            if (a == null)
            {
                MessageBox.Show(
                    "Select a no-show appointment first.");
                return;
            }

            if (a.Status != "No-Show" &&
                a.Status != "No-mark")
            {
                MessageBox.Show(
                    "Only no-show or no-mark appointments can be deleted.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Permanently delete appointment " +
                a.Reference + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            Store.DeleteAppointment(a.Reference);
            RefreshGrid();

            MessageBox.Show(
                "No-show appointment deleted.");
        }

        private void Logout(object sender, EventArgs e)
        {
            new Form1().Show();
            Close();
        }

        private void RefreshGrid()
        {
            string search =
                (searchBox.Text ?? "").Trim().ToLower();

            var appointments = Store.Data.Appointments
                .Where(a =>
                    (a.Applicant ?? "").ToLower().Contains(search) ||
                    (a.Reference ?? "").ToLower().Contains(search))
                .ToList();

            // Waiting table includes Booked, Waiting, and Called.
            var waiting = appointments
                .Where(a =>
                    string.Equals(
                        a.Status,
                        "Booked",
                        StringComparison.OrdinalIgnoreCase) ||
                    a.Status == "Waiting" ||
                    a.Status == "Called")
                .Select(a => new
                {
                    a.Reference,
                    a.Applicant,
                    a.Date,
                    a.Time,
                    a.Status,
                    a.QueueNumber,
                    Requirements = a.CompleteRequirements
                        ? "Acknowledged"
                        : "Not acknowledged"
                })
                .ToList();

            var completed = appointments
                .Where(a => a.Status == "Completed")
                .Select(a => new
                {
                    a.Reference,
                    a.Applicant,
                    a.Date,
                    a.Time,
                    a.Status,
                    a.QueueNumber
                })
                .ToList();

            var noShows = appointments
                .Where(a =>
                    a.Status == "No-Show" ||
                    a.Status == "No-mark")
                .Select(a => new
                {
                    a.Reference,
                    a.Applicant,
                    a.Date,
                    a.Time,
                    a.Status,
                    a.QueueNumber
                })
                .ToList();

            grid.DataSource = null;
            completedGrid.DataSource = null;
            noShowGrid.DataSource = null;

            grid.DataSource = waiting;
            completedGrid.DataSource = completed;
            noShowGrid.DataSource = noShows;

            ApplyConditionalFormatting(grid);
            ApplyConditionalFormatting(completedGrid);
            ApplyConditionalFormatting(noShowGrid);

            waitingLabel.Text = "Waiting: " +
                Store.Data.Appointments.Count(
                    a => a.Status == "Waiting");
        }

        private void ApplyConditionalFormatting(
            DataGridView selectedGrid)
        {
            foreach (DataGridViewRow row in selectedGrid.Rows)
            {
                if (!selectedGrid.Columns.Contains("Status") ||
                    row.Cells["Status"].Value == null)
                {
                    continue;
                }

                string status =
                    row.Cells["Status"].Value.ToString();

                if (status == "Waiting")
                {
                    row.DefaultCellStyle.BackColor =
                        Color.LightYellow;
                }
                else if (status == "Called")
                {
                    row.DefaultCellStyle.BackColor =
                        Color.LightBlue;
                }
                else if (status == "Completed")
                {
                    row.DefaultCellStyle.BackColor =
                        Color.LightGreen;
                }
                else if (status == "No-Show" ||
                         status == "No-mark")
                {
                    row.DefaultCellStyle.BackColor =
                        Color.LightCoral;
                }
                else if (string.Equals(
                    status,
                    "Booked",
                    StringComparison.OrdinalIgnoreCase))
                {
                    row.DefaultCellStyle.BackColor =
                        Color.White;
                }
            }
        }

        private void refreshButton_Click(
            object sender,
            EventArgs e)
        {
            RefreshGrid();
        }

        // Keep these Designer event handlers.
        private void noShowButton_Click(
            object sender,
            EventArgs e)
        {
        }

        private void refreshButton_Click_1(
            object sender,
            EventArgs e)
        {
        }

        private void button1_Click(
            object sender,
            EventArgs e)
        {
            new Form1().Show();
            Close();
        }

        private void SaveStaffSettings(
            object sender,
            EventArgs e)
        {
            var staff = Store.GetStaffUser();

            if (staff == null)
            {
                MessageBox.Show(
                    "Staff account was not found.");
                return;
            }

            string name = Store.NormalizeSpaces(staffNameBox.Text);
            string contact = staffContactBox.Text.Trim();
            string email = staffEmailBox.Text.Trim();
            string username = staffUsernameBox.Text.Trim();
            string password = staffPasswordBox.Text;
            string department = departmentBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(contact) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(department))
            {
                MessageBox.Show(
                    "Please complete all staff settings fields.");
                return;
            }

            if (!Store.IsValidFullName(name))
            {
                MessageBox.Show(
                    "Full name must be 2-50 characters and contain letters and spaces only.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (!Store.IsValidUsername(username))
            {
                MessageBox.Show(
                    "Username must be 5-20 characters, using lowercase letters and numbers only.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (!Store.IsValidContact(contact))
            {
                MessageBox.Show(
                    "Contact number must contain exactly 11 digits and start with 09.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (!Store.IsValidEmail(email))
            {
                MessageBox.Show(
                    "Enter a valid email address, such as username@gmail.com.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (!Store.IsValidPassword(password))
            {
                MessageBox.Show(
                    "Password must be 8-32 characters and contain uppercase, lowercase, and a number. Letters and numbers only; no spaces or symbols.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (Store.UsernameExists(username) &&
                !string.Equals(
                    username,
                    staff.Username,
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "That username is already taken.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (Store.FullNameExists(name) &&
                !string.Equals(
                    name,
                    staff.Name,
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "An account with this full name already exists.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (Store.ContactExists(contact) &&
                !string.Equals(
                    contact,
                    staff.Contact,
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "That contact number is already registered.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (Store.EmailExists(email) &&
                !string.Equals(
                    email,
                    staff.Email,
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "That email address is already registered.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (requirementsListBox.Items.Count == 0)
            {
                MessageBox.Show(
                    "Please keep at least one appointment requirement.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Save these staff settings?",
                "Confirm Changes",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);

            if (result != DialogResult.OK)
                return;

            staff.Name = name;
            staff.Contact = contact;
            staff.Email = email;
            staff.Username = username;
            staff.Password = password;

            Store.Data.AdminUsername = username;
            Store.Data.AdminPassword = password;
            Store.Data.DepartmentName = department;

            Store.Data.Requirements = requirementsListBox.Items
                .Cast<string>()
                .Select(r => r.Trim())
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(20)
                .ToList();

            Store.Save();

            staffGreetingLabel.Text =
                "Hello " + staff.Name + "!";

            staffProfilePicture.Invalidate();
            staffSettingsPanel.Visible = false;

            MessageBox.Show(
                "Staff settings saved.");
        }

        private void LoadStaffSettings()
        {
            var staff = Store.GetStaffUser();

            if (staff == null)
            {
                MessageBox.Show(
                    "Staff account was not found.");
                return;
            }

            staffNameBox.Text = staff.Name ?? "";
            staffContactBox.Text = staff.Contact ?? "";
            staffEmailBox.Text = staff.Email ?? "";
            staffUsernameBox.Text = staff.Username ?? "";
            staffPasswordBox.Text = staff.Password ?? "";

            departmentBox.Text =
                Store.Data.DepartmentName ?? "";

            requirementsListBox.Items.Clear();

            foreach (string requirement in Store.GetRequirements())
            {
                requirementsListBox.Items.Add(requirement);
            }

            staffGreetingLabel.Text =
                "Hello " + staff.Name + "!";

            staffProfilePicture.Invalidate();
        }

        private void RemoveRequirement(
            object sender,
            EventArgs e)
        {
            if (requirementsListBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a requirement to remove.");
                return;
            }

            requirementsListBox.Items.Remove(
                requirementsListBox.SelectedItem);
        }

        private void actionPanel_Resize(
            object sender,
            EventArgs e)
        {
            actionPanel.WrapContents = false;
        }

        private void AddRequirement(
            object sender,
            EventArgs e)
        {
            string requirement =
                Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter the new appointment requirement:",
                    "Add Requirement",
                    "");

            requirement = requirement.Trim();

            if (string.IsNullOrWhiteSpace(requirement))
                return;

            if (requirementsListBox.Items.Count >= 20)
            {
                MessageBox.Show(
                    "You can add a maximum of 20 requirements.");
                return;
            }

            foreach (string item in requirementsListBox.Items)
            {
                if (string.Equals(
                    item,
                    requirement,
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "This requirement already exists.");
                    return;
                }
            }

            requirementsListBox.Items.Add(requirement);
        }

        private void headerPanel_Resize(
            object sender,
            EventArgs e)
        {
            if (headerPanel == null)
                return;

            if (searchBox != null)
            {
                searchBox.Width = Math.Max(
                    150,
                    headerPanel.ClientSize.Width - 330);
            }

            if (dateTimeLabel != null && logoutButton != null)
            {
                dateTimeLabel.Left =
                    headerPanel.ClientSize.Width -
                    logoutButton.Width - 850;

                dateTimeLabel.TextAlign =
                    ContentAlignment.MiddleRight;
            }

            if (logoutButton != null)
            {
                logoutButton.Left =
                    headerPanel.ClientSize.Width -
                    logoutButton.Width - 25;
            }
        }

        private void searchBox_TextChanged_1(
            object sender,
            EventArgs e)
        {
            RefreshGrid();
        }

        private void staffProfilePicture_Click(
            object sender,
            EventArgs e)
        {
        }

        private void dashboardButton_Click(object sender, EventArgs e)
        {
            new Form4().Show();
            Close();
        }
    }
}