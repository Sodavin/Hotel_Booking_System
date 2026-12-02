using System.ComponentModel;

namespace Hotel_Booking_System
{
    partial class ProfileForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            btnClose = new Button();
            pnlBody = new Panel();
            lblAccountMeta = new Label();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            pnlPasswordCard = new Panel();
            lblPassTitle = new Label();
            lblCurrPass = new Label();
            txtCurrPass = new TextBox();
            lblNewPass = new Label();
            txtNewPass = new TextBox();
            lblConfirmPass = new Label();
            txtConfirmPass = new TextBox();
            chkShowPass = new CheckBox();
            btnCancel = new Button();
            btnSaveProfile = new Button();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlPasswordCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(23, 45, 80);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(540, 56);
            pnlHeader.TabIndex = 0;
            pnlHeader.MouseDown += pnlHeader_MouseDown;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(22, 14);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(210, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "👤 My Profile & Security";
            lblHeaderTitle.MouseDown += pnlHeader_MouseDown;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.Transparent;
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 76, 60);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(490, 8);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(38, 38);
            btnClose.TabIndex = 1;
            btnClose.Text = "✕";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.White;
            pnlBody.Controls.Add(lblAccountMeta);
            pnlBody.Controls.Add(lblFullName);
            pnlBody.Controls.Add(txtFullName);
            pnlBody.Controls.Add(lblEmail);
            pnlBody.Controls.Add(txtEmail);
            pnlBody.Controls.Add(lblPhone);
            pnlBody.Controls.Add(txtPhone);
            pnlBody.Controls.Add(pnlPasswordCard);
            pnlBody.Controls.Add(btnCancel);
            pnlBody.Controls.Add(btnSaveProfile);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 56);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(540, 564);
            pnlBody.TabIndex = 1;
            // 
            // lblAccountMeta
            // 
            lblAccountMeta.AutoSize = true;
            lblAccountMeta.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccountMeta.ForeColor = Color.FromArgb(43, 108, 176);
            lblAccountMeta.Location = new Point(28, 18);
            lblAccountMeta.Name = "lblAccountMeta";
            lblAccountMeta.Size = new Size(210, 21);
            lblAccountMeta.TabIndex = 0;
            lblAccountMeta.Text = "Account Role: Customer";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.FromArgb(23, 45, 80);
            lblFullName.Location = new Point(28, 52);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(99, 21);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Full Name: *";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullName.Location = new Point(28, 76);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(484, 30);
            txtFullName.TabIndex = 2;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.FromArgb(23, 45, 80);
            lblEmail.Location = new Point(28, 118);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(125, 21);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email Address:";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(245, 247, 250);
            txtEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(28, 142);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(484, 30);
            txtEmail.TabIndex = 4;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhone.ForeColor = Color.FromArgb(23, 45, 80);
            lblPhone.Location = new Point(28, 184);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(125, 21);
            lblPhone.TabIndex = 5;
            lblPhone.Text = "Phone Number:";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhone.Location = new Point(28, 208);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "e.g. +855 12 345 678";
            txtPhone.Size = new Size(484, 30);
            txtPhone.TabIndex = 6;
            // 
            // pnlPasswordCard
            // 
            pnlPasswordCard.BackColor = Color.FromArgb(248, 250, 254);
            pnlPasswordCard.Controls.Add(lblPassTitle);
            pnlPasswordCard.Controls.Add(lblCurrPass);
            pnlPasswordCard.Controls.Add(txtCurrPass);
            pnlPasswordCard.Controls.Add(lblNewPass);
            pnlPasswordCard.Controls.Add(txtNewPass);
            pnlPasswordCard.Controls.Add(lblConfirmPass);
            pnlPasswordCard.Controls.Add(txtConfirmPass);
            pnlPasswordCard.Controls.Add(chkShowPass);
            pnlPasswordCard.Location = new Point(28, 256);
            pnlPasswordCard.Name = "pnlPasswordCard";
            pnlPasswordCard.Size = new Size(484, 226);
            pnlPasswordCard.TabIndex = 7;
            pnlPasswordCard.Paint += pnlPasswordCard_Paint;
            // 
            // lblPassTitle
            // 
            lblPassTitle.AutoSize = true;
            lblPassTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassTitle.ForeColor = Color.FromArgb(23, 45, 80);
            lblPassTitle.Location = new Point(16, 12);
            lblPassTitle.Name = "lblPassTitle";
            lblPassTitle.Size = new Size(275, 23);
            lblPassTitle.TabIndex = 0;
            lblPassTitle.Text = "🔒 Change Password (Optional)";
            // 
            // lblCurrPass
            // 
            lblCurrPass.AutoSize = true;
            lblCurrPass.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrPass.ForeColor = Color.DimGray;
            lblCurrPass.Location = new Point(16, 44);
            lblCurrPass.Name = "lblCurrPass";
            lblCurrPass.Size = new Size(135, 20);
            lblCurrPass.TabIndex = 1;
            lblCurrPass.Text = "Current Password:";
            // 
            // txtCurrPass
            // 
            txtCurrPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCurrPass.Location = new Point(16, 66);
            txtCurrPass.Name = "txtCurrPass";
            txtCurrPass.Size = new Size(452, 29);
            txtCurrPass.TabIndex = 2;
            txtCurrPass.UseSystemPasswordChar = true;
            // 
            // lblNewPass
            // 
            lblNewPass.AutoSize = true;
            lblNewPass.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNewPass.ForeColor = Color.DimGray;
            lblNewPass.Location = new Point(16, 104);
            lblNewPass.Name = "lblNewPass";
            lblNewPass.Size = new Size(115, 20);
            lblNewPass.TabIndex = 3;
            lblNewPass.Text = "New Password:";
            // 
            // txtNewPass
            // 
            txtNewPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNewPass.Location = new Point(16, 126);
            txtNewPass.Name = "txtNewPass";
            txtNewPass.PlaceholderText = "Min. 6 characters";
            txtNewPass.Size = new Size(216, 29);
            txtNewPass.TabIndex = 4;
            txtNewPass.UseSystemPasswordChar = true;
            // 
            // lblConfirmPass
            // 
            lblConfirmPass.AutoSize = true;
            lblConfirmPass.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirmPass.ForeColor = Color.DimGray;
            lblConfirmPass.Location = new Point(252, 104);
            lblConfirmPass.Name = "lblConfirmPass";
            lblConfirmPass.Size = new Size(135, 20);
            lblConfirmPass.TabIndex = 5;
            lblConfirmPass.Text = "Confirm Password:";
            // 
            // txtConfirmPass
            // 
            txtConfirmPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPass.Location = new Point(252, 126);
            txtConfirmPass.Name = "txtConfirmPass";
            txtConfirmPass.Size = new Size(216, 29);
            txtConfirmPass.TabIndex = 6;
            txtConfirmPass.UseSystemPasswordChar = true;
            // 
            // chkShowPass
            // 
            chkShowPass.AutoSize = true;
            chkShowPass.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowPass.ForeColor = Color.DimGray;
            chkShowPass.Location = new Point(16, 174);
            chkShowPass.Name = "chkShowPass";
            chkShowPass.Size = new Size(135, 24);
            chkShowPass.TabIndex = 7;
            chkShowPass.Text = "Show passwords";
            chkShowPass.UseVisualStyleBackColor = true;
            chkShowPass.CheckedChanged += chkShowPass_CheckedChanged;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 225);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.FromArgb(100, 115, 135);
            btnCancel.Location = new Point(214, 498);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(135, 44);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnClose_Click;
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.BackColor = Color.FromArgb(23, 45, 80);
            btnSaveProfile.Cursor = Cursors.Hand;
            btnSaveProfile.FlatAppearance.BorderSize = 0;
            btnSaveProfile.FlatStyle = FlatStyle.Flat;
            btnSaveProfile.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveProfile.ForeColor = Color.White;
            btnSaveProfile.Location = new Point(362, 498);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Size = new Size(150, 44);
            btnSaveProfile.TabIndex = 9;
            btnSaveProfile.Text = "💾 Save Changes";
            btnSaveProfile.UseVisualStyleBackColor = false;
            btnSaveProfile.Click += btnSaveProfile_Click;
            // 
            // ProfileForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(215, 225, 238);
            ClientSize = new Size(540, 620);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ProfileForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "My Profile";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlPasswordCard.ResumeLayout(false);
            pnlPasswordCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Button btnClose;
        private Panel pnlBody;
        private Label lblAccountMeta;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPhone;
        private TextBox txtPhone;
        private Panel pnlPasswordCard;
        private Label lblPassTitle;
        private Label lblCurrPass;
        private TextBox txtCurrPass;
        private Label lblNewPass;
        private TextBox txtNewPass;
        private Label lblConfirmPass;
        private TextBox txtConfirmPass;
        private CheckBox chkShowPass;
        private Button btnCancel;
        private Button btnSaveProfile;
    }
}
