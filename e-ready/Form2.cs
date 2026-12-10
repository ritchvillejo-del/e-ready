using store;
using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace e_ready
{
    public partial class Form2 : Form
    {
        private readonly User currentUser;

        private readonly string[] slots =
        {
            "09:00 AM",
            "10:00 AM",
            "11:00 AM",
            "01:00 PM",
            "02:00 PM",
            "03:00 PM"
        };

        private readonly System.Windows.Forms.Timer clockTimer =
            new System.Windows.Forms.Timer();

        public Form2(User user)
        {
            currentUser = user ??
                throw new ArgumentNullException(nameof(user));

            InitializeComponent();

            // Connect the profile picture click event only once.
            profilePicture.Click -= profilePicture_Click;
            profilePicture.Click += profilePicture_Click;

            LoadDepartmentName();

            PositionProfilePanel();

            Resize += (s, e) => PositionProfilePanel();

            requirements.Items.AddRange(
                Store.GetRequirements().Cast<object>().ToArray());

            timeBox.Items.AddRange(slots);

            if (timeBox.Items.Count > 0)
                timeBox.SelectedIndex = 0;

            datePicker.MinDate = DateTime.Today;

            datePicker.ValueChanged += (s, e) =>
                RefreshAvailability();

            timeBox.SelectedIndexChanged += (s, e) =>
                RefreshAvailability();

            bookButton.Click += Book;

            refreshButton.Click += (s, e) =>
            {
                RefreshGrid();
                RefreshAvailability();
                UpdateBookingState();
            };

            profileNameLabel.Click += (s, e) =>
                profilePanel.Visible = !profilePanel.Visible;

            saveProfileButton.Click += SaveProfile;

            cancelProfileButton.Click += (s, e) =>
            {
                LoadProfileFields();
                profilePanel.Visible = false;
            };

            showPasswordCheck.CheckedChanged += (s, e) =>
            {
                passwordBox.UseSystemPasswordChar =
                    !showPasswordCheck.Checked;
            };

            logoutButton.Click += logoutButton_Click;

            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, e) => UpdateClock();
            clockTimer.Start();

            LoadProfileFields();
            UpdateClock();
            RefreshGrid();
            RefreshAvailability();
            UpdateBookingState();
        }

        // =========================================================
        // PROFILE PANEL POSITION
        // =========================================================

        private void PositionProfilePanel()
        {
            if (profilePanel == null)
                return;

            int x = Math.Max(
                10,
                ClientSize.Width - profilePanel.Width - 25);

            profilePanel.Location = new Point(x, 90);

            if (profilePanel.Visible)
                profilePanel.BringToFront();
        }

        // =========================================================
        // CLOCK
        // =========================================================

        private void UpdateClock()
        {
            dateTimeLabel.Text =
                DateTime.Now.ToString(
                    "dddd, MMMM dd, yyyy   |   hh:mm:ss tt");
        }

        // =========================================================
        // APPOINTMENT HELPERS
        // =========================================================

        private string SelectedDate()
        {
            return datePicker.Value.ToString("yyyy-MM-dd");
        }

        private string SelectedTime()
        {
            return timeBox.SelectedItem?.ToString() ?? "";
        }

        // =========================================================
        // APPOINTMENT AVAILABILITY
        // =========================================================

        private void RefreshAvailability()
        {
            if (timeBox.SelectedItem == null)
            {
                availableSlotsLabel.Text =
                    "Select an appointment hour.";

                arrivalLabel.Text = "";
                return;
            }

            string date = SelectedDate();
            string time = SelectedTime();

            int available = AvailableSlotsFor(date, time);

            availableSlotsLabel.Text =
                available <= 0
                    ? "FULL - No slots available"
                    : $"Available slots: {available} / 20";

            if (!DateTime.TryParse(
                time, out DateTime appointmentTime))
            {
                arrivalLabel.Text = "";
                return;
            }

            arrivalLabel.Text =
                "Please arrive at " +
                appointmentTime.AddMinutes(-30).ToString("hh:mm tt") +
                " (30 minutes early).";

            if (datePicker.Value.Date == DateTime.Today &&
                appointmentTime.TimeOfDay <= DateTime.Now.TimeOfDay)
            {
                availableSlotsLabel.Text =
                    "PAST TIME - Choose a later slot";
            }
        }

        // =========================================================
        // BOOK APPOINTMENT
        // =========================================================

        private void Book(object sender, EventArgs e)
        {
            if (HasBookedAppointment())
            {
                MessageBox.Show(
                    "Please complete your existing appointment before booking a new one.",
                    "Appointment already booked",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                UpdateBookingState();
                return;
            }

            if (requirements.CheckedItems.Count != requirements.Items.Count ||
                !completeCheck.Checked ||
                !policyCheck.Checked)
            {
                MessageBox.Show(
                    "Please check all listed requirements and acknowledgments " +
                    "before booking.");

                return;
            }

            if (timeBox.SelectedItem == null)
            {
                MessageBox.Show("Select a time slot.");
                return;
            }

            DateTime selectedDate = datePicker.Value;

            if (selectedDate.Date < DateTime.Today)
            {
                MessageBox.Show(
                    "You cannot book an appointment in the past.");

                return;
            }

            if (selectedDate.DayOfWeek == DayOfWeek.Sunday)
            {
                MessageBox.Show(
                    "Appointments are available Monday to Saturday only.");

                return;
            }

            string time = SelectedTime();

            if (!DateTime.TryParse(
                    time, out DateTime selectedTime) ||
                (selectedDate.Date == DateTime.Today &&
                 selectedTime.TimeOfDay <= DateTime.Now.TimeOfDay))
            {
                MessageBox.Show(
                    "Please choose a future appointment time.");

                return;
            }

            // Check slot availability before asking for confirmation.
            if (AvailableSlotsFor(SelectedDate(), time) <= 0)
            {
                MessageBox.Show(
                    "This hour is fully booked. Please choose another hour.",
                    "Slot unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                RefreshAvailability();
                return;
            }
         
            Appointment appt = new Appointment
            {
                Reference = "ER-" +
                    Guid.NewGuid().ToString("N")
                        .Substring(0, 6)
                        .ToUpperInvariant(),

                Applicant = currentUser.Name,
                Username = currentUser.Username,
                Date = SelectedDate(),
                Time = time,
                Status = "BOOKED",

                RequirementsChecked =
                    requirements.CheckedItems.Count ==
                    requirements.Items.Count,

                CompleteRequirements = completeCheck.Checked,
                PolicyAcknowledged = policyCheck.Checked
            };
            // Ask for confirmation BEFORE saving the appointment.
            DialogResult confirmation = MessageBox.Show(
                      "Confirm your appointment?\n\n" +
                         "Date: " + appt.Date +
                        "\nTime: " + appt.Time +
                          "\nStatus: BOOKED\n\n" +
                       "Click OK to confirm your booking.\n\n" +
                        "Warning: Please provide complete and accurate information. " +
                          "The office reserves the right to refuse service if information is false, incomplete, or inaccurate.",
                  "Appointment Confirmation",
                         MessageBoxButtons.OKCancel,
                          MessageBoxIcon.Warning);
            if (confirmation != DialogResult.OK)
                return;
            // Store saves the appointment and sets its status to BOOKED.
            if (!Store.TryAddAppointment(appt, out string error))
            {
                MessageBox.Show(
                    error,
                    "Booking failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                RefreshGrid();
                RefreshAvailability();
                return;
            }

            // Refresh Form2's DataGridView after Store saves the appointment.
            RefreshGrid();
            RefreshAvailability();
            UpdateBookingState();

            MessageBox.Show(
                "Appointment successfully booked!\n\n" +
                "Reference: " + appt.Reference +
                "\nDate: " + appt.Date +
                "\nTime: " + appt.Time +
                "\nStatus: BOOKED\n\n" +
                "Please arrive 30 minutes early.",
                "Booking Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // =========================================================
        // APPOINTMENT HISTORY
        // =========================================================

        private void RefreshGrid()
        {
            grid.DataSource = null;

            grid.DataSource =
                Store.Data.Appointments
                    .Where(a =>
                        string.Equals(
                            (a.Username ?? "").Trim(),
                            (currentUser.Username ?? "").Trim(),
                            StringComparison.OrdinalIgnoreCase))
                    .Select(a => new
                    {
                        a.Reference,
                        a.Date,
                        a.Time,
                        a.Status,
                        a.QueueNumber
                    })
                    .ToList();
        }

        // =========================================================
        // BUTTON STATE AND SLOT AVAILABILITY
        // =========================================================

        private bool HasBookedAppointment()
        {
            return Store.Data.Appointments.Any(a =>
                string.Equals(
                    (a.Username ?? "").Trim(),
                    (currentUser.Username ?? "").Trim(),
                    StringComparison.OrdinalIgnoreCase) &&
                string.Equals(
                    (a.Status ?? "").Trim(),
                    "BOOKED",
                    StringComparison.OrdinalIgnoreCase));
        }

        private int AvailableSlotsFor(string date, string time)
        {
            // COMPLETED and NO-SHOW appointments release their slot.
            int occupied = Store.Data.Appointments.Count(a =>
                string.Equals(
                    (a.Date ?? "").Trim(),
                    date,
                    StringComparison.OrdinalIgnoreCase) &&
                string.Equals(
                    (a.Time ?? "").Trim(),
                    time,
                    StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(
                    (a.Status ?? "").Trim(),
                    "COMPLETED",
                    StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(
                    (a.Status ?? "").Trim(),
                    "NO-SHOW",
                    StringComparison.OrdinalIgnoreCase));

            return Math.Max(0, 20 - occupied);
        }

        private void UpdateBookingState()
        {
            refreshButton.Enabled = true;
            refreshButton.Text = "REFRESH APPOINTMENTS";

            bool hasBooked = HasBookedAppointment();

            bookButton.Enabled = !hasBooked;
            bookButton.Text = hasBooked
                ? "COMPLETE CURRENT APPOINTMENT FIRST"
                : "CONFIRM APPOINTMENT";
        }

        // =========================================================
        // PROFILE
        // =========================================================

        private void LoadProfileFields()
        {
            nameBox.Text = currentUser.Name;
            contactBox.Text = currentUser.Contact;
            emailBox.Text = currentUser.Email;
            usernameBox.Text = currentUser.Username;
            passwordBox.Text = currentUser.Password;

            profileNameLabel.Text =
                "Hello " + currentUser.Name + "!";

            profileInitialLabel.Text =
                string.IsNullOrWhiteSpace(currentUser.Name)
                    ? "?"
                    : currentUser.Name.Trim()
                        .Substring(0, 1)
                        .ToUpperInvariant();

            profilePicture.Invalidate();
        }

        private void SaveProfile(object sender, EventArgs e)
        {
            string name = Store.NormalizeSpaces(nameBox.Text);
            string contact = contactBox.Text.Trim();
            string email = emailBox.Text.Trim();
            string username = usernameBox.Text.Trim();
            string password = passwordBox.Text;

            if (!Store.IsValidFullName(name))
            {
                MessageBox.Show(
                    "Enter a valid full name (letters and spaces, " +
                    "2–50 characters).");

                nameBox.Focus();
                return;
            }

            if (!Store.IsValidContact(contact))
            {
                MessageBox.Show(
                    "Contact number must be 11 digits and begin with 09.");

                contactBox.Focus();
                return;
            }

            if (!Store.IsValidEmail(email))
            {
                MessageBox.Show("Enter a valid email address.");

                emailBox.Focus();
                return;
            }

            if (!Store.IsValidUsername(username))
            {
                MessageBox.Show(
                    "Username must be 5–20 lowercase letters or digits.");

                usernameBox.Focus();
                return;
            }

            if (!Store.IsValidPassword(password))
            {
                MessageBox.Show(
                    "Password must be 8–32 characters with uppercase, " +
                    "lowercase, and a number; no spaces.");

                passwordBox.Focus();
                return;
            }

            if (Store.Data.Users.Any(u =>
                !ReferenceEquals(u, currentUser) &&
                string.Equals(
                    u.Username ?? "",
                    username,
                    StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("That username is already used.");

                usernameBox.Focus();
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Account update successful.\n\n" +
                "Click OK to apply the validated changes.",
                "Successful update",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Information);

            if (answer != DialogResult.OK)
                return;

            if (!Store.UpdateApplicant(
                currentUser,
                name,
                contact,
                email,
                username,
                password,
                out string error))
            {
                MessageBox.Show(
                    error,
                    "Update failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            LoadProfileFields();

            profilePanel.Visible = false;

            RefreshGrid();
            UpdateBookingState();
        }

        // =========================================================
        // LOGOUT
        // =========================================================

        private void logoutButton_Click(object sender, EventArgs e)
        {
            clockTimer.Stop();

            new Form1().Show();

            Close();
        }

        // =========================================================
        // CLEANUP
        // =========================================================

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            clockTimer.Stop();
            clockTimer.Dispose();

            base.OnFormClosed(e);
        }

        private void LoadDepartmentName()
        {
            string department = Store.Data.DepartmentName;

            if (string.IsNullOrWhiteSpace(department))
                department = "Department of Education";

            titleLabel.Text = department + " | Applicant Appointment";
            Text = "e-READY | " + department;
        }

        // =========================================================
        // PROFILE PICTURE
        // =========================================================

        private void ProfilePicture_Paint(
            object sender,
            PaintEventArgs e)
        {
            using (var brush = new SolidBrush(Color.White))
            using (var font = new Font(
                "Segoe UI",
                16F,
                FontStyle.Bold))
            {
                string initial = profileInitialLabel.Text;

                SizeF size =
                    e.Graphics.MeasureString(initial, font);

                e.Graphics.DrawString(
                    initial,
                    font,
                    brush,
                    (profilePicture.Width - size.Width) / 2,
                    (profilePicture.Height - size.Height) / 2);
            }
        }

        private void profilePicture_Click(object sender, EventArgs e)
        {
            profilePanel.Visible = !profilePanel.Visible;

            if (profilePanel.Visible)
            {
                LoadProfileFields();
                profilePanel.BringToFront();
            }
        }
    }
}