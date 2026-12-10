using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace store
{
    public class User
    {
        public string Name { get; set; } = "";
        public string Contact { get; set; } = "";
        public string Email { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "Applicant";
        public string ProfilePicturePath { get; set; } = "";
    }

    public class Appointment
    {
        public string Reference { get; set; } = "";
        public string Applicant { get; set; } = "";
        public string Username { get; set; } = "";
        public string Date { get; set; } = "";
        public string Time { get; set; } = "";
        public string Status { get; set; } = "BOOKED";
        public bool RequirementsChecked { get; set; }
        public bool CompleteRequirements { get; set; }
        public bool PolicyAcknowledged { get; set; }
        public string QueueNumber { get; set; } = "";

        // Saved with the appointment so the one-hour check still works
        // if the application is closed and reopened.
        public DateTime? CheckedInAt { get; set; }
    }

    public class DatabaseData
    {
        public List<User> Users { get; set; } = new();
        public List<Appointment> Appointments { get; set; } = new();
        public string AdminUsername { get; set; } = "admin";
        public string AdminPassword { get; set; } = "admin123";
        public string DepartmentName { get; set; } =
            "Department of Education";

        public List<string> Requirements { get; set; } =
            new List<string>
            {
                "Valid government ID",
                "Completed application form",
                "Proof of address"
            };
    }

    public static class Store
    {
        private static readonly object Sync = new object();

        private static readonly string Folder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "EREADY");

        private static readonly string FilePath =
            Path.Combine(Folder, "database.json");

        public static DatabaseData Data = new();

        // Form3 can subscribe to this event to refresh its appointment grid.
        public static event EventHandler AppointmentsChanged;

        private static void NotifyAppointmentsChanged()
        {
            AppointmentsChanged?.Invoke(null, EventArgs.Empty);
        }

        public static string NormalizeSpaces(string value) =>
            Regex.Replace((value ?? "").Trim(), @"\s+", " ");

        public static string NormalizeName(string value) =>
            NormalizeSpaces(value).ToLowerInvariant();

        public static bool IsValidUsername(string username) =>
            !string.IsNullOrEmpty(username) &&
            username.Length >= 5 &&
            username.Length <= 20 &&
            Regex.IsMatch(username, @"^[a-z0-9]+$");

        public static bool IsValidContact(string contact) =>
            Regex.IsMatch(contact ?? "", @"^09[0-9]{9}$");

        public static bool IsValidEmail(string email) =>
            Regex.IsMatch(
                email ?? "",
                @"^[A-Za-z0-9]+(?:[._+-][A-Za-z0-9]+)*@" +
                @"[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?" +
                @"(?:\.[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?)+$");

        public static bool IsValidPassword(string password) =>
            !string.IsNullOrEmpty(password) &&
            password.Length >= 8 &&
            password.Length <= 32 &&
            !Regex.IsMatch(password, @"\s") &&
            Regex.IsMatch(password, @"[A-Z]") &&
            Regex.IsMatch(password, @"[a-z]") &&
            Regex.IsMatch(password, @"[0-9]");

        public static bool IsValidFullName(string name)
        {
            name = NormalizeSpaces(name);

            if (name.Length < 2 || name.Length > 50)
                return false;

            string[] parts = name.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            return parts.Length > 0 &&
                   parts.All(p => p.All(char.IsLetter));
        }

        public static bool UsernameExists(
            string username,
            bool includeStaff = true) =>
            Data.Users.Any(u =>
                (includeStaff ||
                 !string.Equals(
                     u.Role,
                     "Staff",
                     StringComparison.OrdinalIgnoreCase)) &&
                string.Equals(
                    u.Username ?? "",
                    username ?? "",
                    StringComparison.OrdinalIgnoreCase));

        public static bool FullNameExists(string name) =>
            Data.Users.Any(u =>
                !string.IsNullOrWhiteSpace(u.Name) &&
                NormalizeName(u.Name) == NormalizeName(name));

        public static bool ContactExists(string contact) =>
            Data.Users.Any(u =>
                !string.IsNullOrWhiteSpace(u.Contact) &&
                string.Equals(
                    u.Contact.Trim(),
                    (contact ?? "").Trim(),
                    StringComparison.Ordinal));

        public static bool EmailExists(string email) =>
            Data.Users.Any(u =>
                !string.IsNullOrWhiteSpace(u.Email) &&
                string.Equals(
                    u.Email.Trim(),
                    (email ?? "").Trim(),
                    StringComparison.OrdinalIgnoreCase));

        // =========================================================
        // LOAD DATABASE
        // =========================================================

        public static void Load()
        {
            Directory.CreateDirectory(Folder);

            if (File.Exists(FilePath))
            {
                try
                {
                    Data = JsonSerializer.Deserialize<DatabaseData>(
                        File.ReadAllText(FilePath)) ?? new();
                }
                catch
                {
                    Data = new();
                }
            }

            Data.Users ??= new List<User>();
            Data.Appointments ??= new List<Appointment>();

            if (string.IsNullOrWhiteSpace(Data.AdminUsername))
                Data.AdminUsername = "admin";

            if (string.IsNullOrWhiteSpace(Data.AdminPassword))
                Data.AdminPassword = "admin123";

            User admin = Data.Users.FirstOrDefault(u =>
                string.Equals(
                    u.Role,
                    "Staff",
                    StringComparison.OrdinalIgnoreCase));

            if (admin == null)
            {
                admin = new User
                {
                    Name = "Demo Staff",
                    Role = "Staff"
                };

                Data.Users.Add(admin);
            }

            admin.Username = Data.AdminUsername;
            admin.Password = Data.AdminPassword;
            admin.Role = "Staff";

            Save();
        }

        // =========================================================
        // SAVE DATABASE
        // =========================================================

        public static void Save()
        {
            lock (Sync)
            {
                Directory.CreateDirectory(Folder);

                File.WriteAllText(
                    FilePath,
                    JsonSerializer.Serialize(
                        Data,
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        }));
            }
        }

        // =========================================================
        // UPDATE APPLICANT PROFILE
        // =========================================================

        public static bool UpdateApplicant(
            User account,
            string name,
            string contact,
            string email,
            string username,
            string password,
            out string error)
        {
            error = "";

            if (account == null || !Data.Users.Contains(account))
            {
                error = "The account could not be found.";
                return false;
            }

            name = NormalizeSpaces(name);
            contact = (contact ?? "").Trim();
            email = (email ?? "").Trim();
            username = (username ?? "").Trim();
            password = password ?? "";

            if (!IsValidFullName(name))
            {
                error =
                    "Enter a valid full name (letters and spaces, 2–50 characters).";
                return false;
            }

            if (!IsValidContact(contact))
            {
                error =
                    "Contact number must be 11 digits and begin with 09.";
                return false;
            }

            if (!IsValidEmail(email))
            {
                error = "Enter a valid email address.";
                return false;
            }

            if (!IsValidUsername(username))
            {
                error =
                    "Username must be 5–20 lowercase letters or digits.";
                return false;
            }

            if (!IsValidPassword(password))
            {
                error =
                    "Password must be 8–32 characters with uppercase, " +
                    "lowercase, and a number; no spaces.";
                return false;
            }

            bool duplicate = Data.Users.Any(u =>
                !ReferenceEquals(u, account) &&
                string.Equals(
                    u.Username ?? "",
                    username,
                    StringComparison.OrdinalIgnoreCase));

            if (duplicate)
            {
                error = "That username is already used.";
                return false;
            }

            if (Data.Users.Any(u =>
                !ReferenceEquals(u, account) &&
                NormalizeName(u.Name) == NormalizeName(name)))
            {
                error = "That full name is already registered.";
                return false;
            }

            if (Data.Users.Any(u =>
                !ReferenceEquals(u, account) &&
                string.Equals(
                    u.Contact ?? "",
                    contact,
                    StringComparison.Ordinal)))
            {
                error = "That contact number is already registered.";
                return false;
            }

            if (Data.Users.Any(u =>
                !ReferenceEquals(u, account) &&
                string.Equals(
                    u.Email ?? "",
                    email,
                    StringComparison.OrdinalIgnoreCase)))
            {
                error = "That email address is already registered.";
                return false;
            }

            string oldName = account.Name;
            string oldContact = account.Contact;
            string oldEmail = account.Email;
            string oldUsername = account.Username;
            string oldPassword = account.Password;

            account.Name = name;
            account.Contact = contact;
            account.Email = email;
            account.Username = username;
            account.Password = password;

            try
            {
                Save();
                return true;
            }
            catch (Exception ex)
            {
                account.Name = oldName;
                account.Contact = oldContact;
                account.Email = oldEmail;
                account.Username = oldUsername;
                account.Password = oldPassword;

                error = "Could not save the account update: " + ex.Message;
                return false;
            }
        }

        // =========================================================
        // SLOT CAPACITY
        // =========================================================

        public static int BookingsInHour(string date, string time) =>
            Data.Appointments.Count(a =>
                string.Equals(a.Date, date, StringComparison.Ordinal) &&
                string.Equals(a.Time, time, StringComparison.Ordinal) &&
                (string.Equals(
                     a.Status,
                     "BOOKED",
                     StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(
                     a.Status,
                     "WAITING",
                     StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(
                     a.Status,
                     "CALLED",
                     StringComparison.OrdinalIgnoreCase)));

        public static int AvailableSlots(string date, string time) =>
            Math.Max(0, 20 - BookingsInHour(date, time));

        public static bool SlotTaken(string date, string time) =>
            AvailableSlots(date, time) <= 0;

        // =========================================================
        // ADD APPOINTMENT
        // =========================================================

        public static bool TryAddAppointment(
            Appointment appointment,
            out string error)
        {
            lock (Sync)
            {
                error = "";

                if (appointment == null)
                {
                    error = "Appointment information is missing.";
                    return false;
                }

                // NO applicant-status restriction here.
                // Applicants may book regardless of prior appointment status.
                // Only the selected date/time capacity is checked.

                if (SlotTaken(appointment.Date, appointment.Time))
                {
                    error =
                        "This hour is fully booked. Please choose another hour.";
                    return false;
                }

                // Store the status consistently as BOOKED.
                appointment.Status = "BOOKED";

                Data.Appointments.Add(appointment);

                try
                {
                    Save();
                }
                catch (Exception ex)
                {
                    Data.Appointments.Remove(appointment);

                    error =
                        "The appointment could not be saved: " + ex.Message;

                    return false;
                }

                NotifyAppointmentsChanged();
                return true;
            }
        }

        // =========================================================
        // ADMIN CREDENTIALS
        // =========================================================

        public static bool ChangeAdminCredentials(
            string username,
            string password)
        {
            username = (username ?? "").Trim();

            if (!IsValidUsername(username) ||
                !IsValidPassword(password))
                return false;

            bool duplicate = Data.Users.Any(u =>
                !string.Equals(
                    u.Role,
                    "Staff",
                    StringComparison.OrdinalIgnoreCase) &&
                string.Equals(
                    u.Username ?? "",
                    username,
                    StringComparison.OrdinalIgnoreCase));

            if (duplicate)
                return false;

            Data.AdminUsername = username;
            Data.AdminPassword = password;

            User admin = Data.Users.FirstOrDefault(u =>
                string.Equals(
                    u.Role,
                    "Staff",
                    StringComparison.OrdinalIgnoreCase));

            if (admin == null)
            {
                admin = new User
                {
                    Name = "Demo Staff",
                    Role = "Staff"
                };

                Data.Users.Add(admin);
            }

            admin.Username = username;
            admin.Password = password;
            admin.Role = "Staff";

            Save();
            return true;
        }

        // =========================================================
        // DELETE APPOINTMENT
        // =========================================================

        public static void DeleteAppointment(string reference)
        {
            Appointment appointment =
                Data.Appointments.FirstOrDefault(a =>
                    a.Reference == reference);

            if (appointment != null)
            {
                Data.Appointments.Remove(appointment);
                Save();
                NotifyAppointmentsChanged();
            }
        }

        public static User GetStaffUser()
        {
            return Data.Users.FirstOrDefault(u =>
                string.Equals(
                    (u.Role ?? "").Trim(),
                    "Staff",
                    StringComparison.OrdinalIgnoreCase));
        }

        public static List<string> GetRequirements()
        {
            if (Data.Requirements == null)
                Data.Requirements = new List<string>();

            Data.Requirements = Data.Requirements
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Select(r => r.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(20)
                .ToList();

            return Data.Requirements;
        }
    }
}