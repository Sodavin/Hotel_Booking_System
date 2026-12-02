using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Hotel_Booking_System
{
    public partial class ProfileForm : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public ProfileForm()
        {
            InitializeComponent();
            LoadProfileData();
        }

        private void LoadProfileData()
        {
            txtFullName.Text = SessionManager.CurrentUserName;
            txtEmail.Text = SessionManager.CurrentUserEmail;
            lblAccountMeta.Text = $"Signed in as {SessionManager.CurrentUserRole}  •  {(DatabaseHelper.IsConnected ? "Live MySQL Sync" : "Offline Session")}";

            var dbUser = DatabaseHelper.IsConnected ? DatabaseHelper.GetUserById(SessionManager.CurrentUserId) : null;
            if (dbUser != null)
            {
                txtFullName.Text = dbUser.FullName;
                txtPhone.Text = dbUser.Phone;
            }
            else
            {
                var mem = SessionManager.GetAllUsers().FirstOrDefault(u => u.Email.Equals(SessionManager.CurrentUserEmail, StringComparison.OrdinalIgnoreCase));
                if (mem != null) txtPhone.Text = mem.Phone;
            }
        }

        private void pnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            bool hide = !chkShowPass.Checked;
            txtCurrPass.UseSystemPasswordChar = hide;
            txtNewPass.UseSystemPasswordChar = hide;
            txtConfirmPass.UseSystemPasswordChar = hide;
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string currPass = txtCurrPass.Text;
            string newPass = txtNewPass.Text;
            string confirmPass = txtConfirmPass.Text;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Full name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(newPass) || !string.IsNullOrWhiteSpace(currPass) || !string.IsNullOrWhiteSpace(confirmPass))
            {
                if (string.IsNullOrWhiteSpace(currPass))
                {
                    MessageBox.Show("Please enter your current password to set a new password.", "Current Password Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCurrPass.Focus();
                    return;
                }
                if (newPass.Length < 6)
                {
                    MessageBox.Show("New password must be at least 6 characters long.", "Password Too Short", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNewPass.Focus();
                    return;
                }
                if (newPass != confirmPass)
                {
                    MessageBox.Show("New password and confirmation do not match.", "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirmPass.Focus();
                    return;
                }
            }

            if (SessionManager.UpdateCurrentProfile(fullName, phone, currPass, string.IsNullOrWhiteSpace(newPass) ? null : newPass, out string err))
            {
                MessageBox.Show("Your profile settings have been saved.", "Profile Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(err, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pnlPasswordCard_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Panel pnl)
            {
                using var pen = new Pen(Color.FromArgb(215, 224, 238), 1f);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            }
        }
    }
}
