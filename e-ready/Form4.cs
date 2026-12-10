using store;
using System;
using System.Linq;
using System.Windows.Forms;

namespace e_ready
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();

            departmentLabel.Text =
                Store.Data.DepartmentName ?? "Appointment overview";

            DateTime today = DateTime.Today;
            fromDatePicker.Value =
                new DateTime(today.Year, today.Month, 1);
            toDatePicker.Value = today;

            Store.AppointmentsChanged += Store_AppointmentsChanged;

            FormClosed += (s, e) =>
            {
                Store.AppointmentsChanged -= Store_AppointmentsChanged;
            };

            RefreshDashboard();
        }

        private void Store_AppointmentsChanged(
            object sender,
            EventArgs e)
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(RefreshDashboard));
                return;
            }

            RefreshDashboard();
        }

        private bool TryGetAppointmentDate(
            Appointment appointment,
            out DateTime appointmentDate)
        {
            return DateTime.TryParse(
                appointment.Date,
                out appointmentDate);
        }

        private bool IsWithinSelectedRange(Appointment appointment)
        {
            if (!TryGetAppointmentDate(
                    appointment,
                    out DateTime date))
            {
                return false;
            }

            DateTime from = fromDatePicker.Value.Date;
            DateTime through = toDatePicker.Value.Date;

            return date.Date >= from && date.Date <= through;
        }

        private void RefreshDashboard()
        {
            if (Store.Data == null)
                return;

            Store.Data.Appointments ??=
                new System.Collections.Generic.List<Appointment>();

            Store.Data.Users ??=
                new System.Collections.Generic.List<User>();

            DateTime from = fromDatePicker.Value.Date;
            DateTime through = toDatePicker.Value.Date;

            if (from > through)
            {
                rangeSummaryLabel.Text =
                    "Start date must be on or before the end date.";

                completedCountLabel.Text = "0";
                periodCompletedCountLabel.Text = "0";
                noShowCountLabel.Text = "0";
                usersCountLabel.Text = "0";
                appointmentsCountLabel.Text = "0";
                bookedCountLabel.Text = "0";

                completedGrid.DataSource = null;
                noShowGrid.DataSource = null;
                return;
            }

            var allAppointments = Store.Data.Appointments;

            var completedAllTime = allAppointments
                .Where(a => StatusIs(a, "Completed"))
                .ToList();

            var completedInRange = completedAllTime
                .Where(IsWithinSelectedRange)
                .ToList();

            var noShowsInRange = allAppointments
                .Where(a =>
                    StatusIs(a, "No-Show") ||
                    StatusIs(a, "No-mark"))
                .Where(IsWithinSelectedRange)
                .ToList();

            var appointmentsInRange = allAppointments
                .Where(IsWithinSelectedRange)
                .ToList();

            int registeredApplicants = Store.Data.Users.Count(u =>
                !string.Equals(
                    (u.Role ?? "").Trim(),
                    "Staff",
                    StringComparison.OrdinalIgnoreCase));

            int currentlyBooked = allAppointments.Count(a =>
                StatusIs(a, "Booked"));

            completedCountLabel.Text =
                completedAllTime.Count.ToString();

            periodCompletedCountLabel.Text =
                completedInRange.Count.ToString();

            noShowCountLabel.Text =
                noShowsInRange.Count.ToString();

            usersCountLabel.Text =
                registeredApplicants.ToString();

            appointmentsCountLabel.Text =
                appointmentsInRange.Count.ToString();

            bookedCountLabel.Text =
                currentlyBooked.ToString();

            rangeSummaryLabel.Text =
                "Appointments from " +
                from.ToString("MMMM d, yyyy") +
                " to " +
                through.ToString("MMMM d, yyyy");

            completedGrid.DataSource = completedInRange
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

            noShowGrid.DataSource = noShowsInRange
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
        }

        private bool StatusIs(
            Appointment appointment,
            string status)
        {
            return string.Equals(
                appointment.Status,
                status,
                StringComparison.OrdinalIgnoreCase);
        }

        private void applyFilterButton_Click(
            object sender,
            EventArgs e)
        {
            RefreshDashboard();
        }

        private void allTimeButton_Click(
            object sender,
            EventArgs e)
        {
            fromDatePicker.Value = new DateTime(1900, 1, 1);
            toDatePicker.Value = DateTime.Today;
            RefreshDashboard();
        }

        private void backButton_Click(
            object sender,
            EventArgs e)
        {
            new Form3().Show();
            Close();
        }
    }
}