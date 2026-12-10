using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using store;

namespace e_ready
{
    public partial class Form1 : Form
    {
        private bool registering = false;

        private readonly Color normalTextBoxColor =
            Color.FromArgb(247, 248, 250);

        private readonly Color errorTextBoxColor =
            Color.MistyRose;

        private readonly Color normalBorderColor =
            Color.FromArgb(220, 225, 230);

        private readonly Color errorBorderColor =
            Color.Red;

        public Form1()
        {
            Store.Load();
            InitializeComponent();

            passwordBox.UseSystemPasswordChar = true;

            SetupValidationTextBoxes();

            UpdateView();
        }

        private void SetupValidationTextBoxes()
        {
            TextBox[] textBoxes =
            {
                nameBox,
                contactBox,
                emailBox,
                usernameBox,
                passwordBox
            };

            foreach (TextBox textBox in textBoxes)
            {
                textBox.BackColor = normalTextBoxColor;
                textBox.BorderStyle = BorderStyle.FixedSingle;

                textBox.TextChanged +=
                    ValidationTextBox_TextChanged;
            }
        }

        private void ValidationTextBox_TextChanged(
            object sender,
            EventArgs e)
        {
            ClearValidationColors();
        }

        private void SetAllTextBoxesError()
        {
            TextBox[] textBoxes =
            {
                nameBox,
                contactBox,
                emailBox,
                usernameBox,
                passwordBox
            };

            foreach (TextBox textBox in textBoxes)
            {
                textBox.BackColor = Color.MistyRose;
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void SetLoginTextBoxesError()
        {
            usernameBox.BackColor = Color.MistyRose;
            passwordBox.BackColor = Color.MistyRose;
        }

        private void ClearValidationColors()
        {
            TextBox[] textBoxes =
            {
                nameBox,
                contactBox,
                emailBox,
                usernameBox,
                passwordBox
            };

            foreach (TextBox textBox in textBoxes)
            {
                textBox.BackColor = normalTextBoxColor;
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void UpdateView()
        {
            // Registration fields
            nameLabel.Visible = registering;
            contactLabel.Visible = registering;
            emailLabel.Visible = registering;

            nameBox.Visible = registering;
            contactBox.Visible = registering;
            emailBox.Visible = registering;

            // Show only the short labels while logging in.
            usernameLabel.Text = registering
                ? "Username (Lowercase and numbers only, no space)"
                : "Username";

            passwordLabel.Text = registering
                ? "Password (Mixture of Uppercase, Lowercase, and Special Characters)"
                : "Password";

            // Login and registration buttons
            loginButton.Visible = !registering;
            registerButton.Visible = registering;

            // Update title
            title.Text = registering
                ? "Create an Account"
                : "Login to e-READY";

            // Update switch button
            switchButton.Text = registering
                ? "Already have an account? Login"
                : "Create an applicant account";

            // Keep password visibility checkbox available
            showPasswordCheck.Visible = true;
        }

        private void loginButton_Click(
            object sender,
            EventArgs e)
        {
            ClearValidationColors();

            string username = usernameBox.Text.Trim();
            string password = passwordBox.Text;

            // Check for empty login fields first.
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                SetLoginTextBoxesError();

                MessageBox.Show(
                    "No data. Please enter your username and password.",
                    "Missing Login Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Staff login.
            if (username.Equals(
                    Store.Data.AdminUsername,
                    StringComparison.OrdinalIgnoreCase) &&
                password == Store.Data.AdminPassword)
            {
                new Form3().Show();
                Hide();
                return;
            }

            // Applicant login.
            User user = Store.Data.Users.FirstOrDefault(u =>
                string.Equals(
                    u.Role,
                    "Applicant",
                    StringComparison.OrdinalIgnoreCase) &&
                string.Equals(
                    u.Username ?? "",
                    username,
                    StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);

            if (user == null)
            {
                SetLoginTextBoxesError();

                MessageBox.Show(
                    "Invalid username or password.",
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            new Form2(user).Show();
            Hide();
        }

        private void switchButton_Click(
            object sender,
            EventArgs e)
        {
            registering = !registering;

            ClearValidationColors();

            UpdateView();
        }

        private void registerButton_Click(
            object sender,
            EventArgs e)
        {
            ClearValidationColors();

            string name =
                Store.NormalizeSpaces(nameBox.Text);

            string contact = contactBox.Text.Trim();
            string email = emailBox.Text.Trim();
            string username = usernameBox.Text.Trim();
            string password = passwordBox.Text;

            // 1. Required fields.
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(contact) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                SetAllTextBoxesError();

                MessageBox.Show(
                    "Please fill in all required fields.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // 2-3. Name validation.
            if (!Store.IsValidFullName(name))
            {
                SetAllTextBoxesError();

                MessageBox.Show(
                    "Full name must be 2-50 characters and contain letters and spaces only.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // Username validation.
            if (!Store.IsValidUsername(username))
            {
                SetAllTextBoxesError();

                MessageBox.Show(
                    "Username must be 5-20 characters, using lowercase letters and numbers only.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // Contact validation.
            if (!Store.IsValidContact(contact))
            {
                SetAllTextBoxesError();

                MessageBox.Show(
                    "Contact number must contain exactly 11 digits and start with 09.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // Email validation.
            if (!Store.IsValidEmail(email))
            {
                SetAllTextBoxesError();

                MessageBox.Show(
                    "Enter a valid email address, such as username@gmail.com.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // Password validation.
            if (!Store.IsValidPassword(password))
            {
                SetAllTextBoxesError();

                MessageBox.Show(
                    "Password must be 8-32 characters and contain uppercase, lowercase, and a number. Letters and numbers only; no spaces or symbols.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // Duplicate username check.
            if (Store.UsernameExists(username) ||
                username.Equals(
                    Store.Data.AdminUsername,
                    StringComparison.OrdinalIgnoreCase))
            {
                SetAllTextBoxesError();

                MessageBox.Show(
                    "That username is already taken.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // Duplicate full name check.
            if (Store.FullNameExists(name))
            {
                SetAllTextBoxesError();

                MessageBox.Show(
                    "An account with this full name already exists.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // Duplicate contact check.
            if (Store.ContactExists(contact))
            {
                SetAllTextBoxesError();

                MessageBox.Show(
                    "That contact number is already registered.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // Duplicate email check.
            if (Store.EmailExists(email))
            {
                SetAllTextBoxesError();

                MessageBox.Show(
                    "That email address is already registered.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // Create applicant account.
            User user = new User
            {
                Name = name,
                Contact = contact,
                Email = email,
                Username = username,
                Password = password,
                Role = "Applicant"
            };

            Store.Data.Users.Add(user);
            Store.Save();

            MessageBox.Show(
                "Account registered successfully. You may now log in.",
                "Registration Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Clear registration fields.
            nameBox.Clear();
            contactBox.Clear();
            emailBox.Clear();
            usernameBox.Clear();
            passwordBox.Clear();

            ClearValidationColors();

            registering = false;

            UpdateView();
        }

        private void showPasswordCheck_CheckedChanged(
            object sender,
            EventArgs e)
        {
            passwordBox.UseSystemPasswordChar =
                !showPasswordCheck.Checked;
        }

        private void headerTitle_Click(
            object sender,
            EventArgs e)
        {
        }

        private void headerSubtitle_Click(
            object sender,
            EventArgs e)
        {
        }

        private void welcomeTitle_Click(
            object sender,
            EventArgs e)
        {
        }

        private void welcomeFooter_Click(object sender, EventArgs e)
        {
        }

        private void usernameLabel_Click(object sender, EventArgs e)
        {
        }
    }
}