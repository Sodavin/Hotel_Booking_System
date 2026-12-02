namespace Hotel_Booking_System
{
    partial class MyBookingsForm
    {
        private System.ComponentModel.IContainer components = null;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblTitle = new Label();
            btnClose = new Button();
            lblUserBadge = new Label();
            lblBookingCount = new Label();
            txtSearchBooking = new TextBox();
            cmbStatusFilter = new ComboBox();
            btnLookupRefresh = new Button();
            dgvBookings = new DataGridView();
            pnlGuestNotice = new Panel();
            lblGuestNotice = new Label();
            btnViewDetails = new Button();
            btnCancelBooking = new Button();
            btnCloseBottom = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).BeginInit();
            pnlGuestNotice.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(23, 45, 80);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1460, 56);
            pnlHeader.TabIndex = 0;
            pnlHeader.MouseDown += pnlHeader_MouseDown;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(310, 28);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "📅 GrandStay — My Reservations";
            lblTitle.MouseDown += pnlHeader_MouseDown;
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
            btnClose.Location = new Point(1410, 9);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(38, 38);
            btnClose.TabIndex = 0;
            btnClose.Text = "✕";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // lblUserBadge
            // 
            lblUserBadge.AutoSize = true;
            lblUserBadge.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserBadge.ForeColor = Color.FromArgb(23, 45, 80);
            lblUserBadge.Location = new Point(28, 72);
            lblUserBadge.Name = "lblUserBadge";
            lblUserBadge.Size = new Size(275, 32);
            lblUserBadge.TabIndex = 1;
            lblUserBadge.Text = "Your Active Reservations";
            // 
            // lblBookingCount
            // 
            lblBookingCount.AutoSize = true;
            lblBookingCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookingCount.ForeColor = Color.FromArgb(43, 108, 176);
            lblBookingCount.Location = new Point(30, 105);
            lblBookingCount.Name = "lblBookingCount";
            lblBookingCount.Size = new Size(180, 21);
            lblBookingCount.TabIndex = 2;
            lblBookingCount.Text = "0 reservations loaded";
            // 
            // txtSearchBooking
            // 
            txtSearchBooking.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchBooking.Location = new Point(718, 82);
            txtSearchBooking.Name = "txtSearchBooking";
            txtSearchBooking.PlaceholderText = "🔍 Search Ref # (GST-...), email, room, or destination...";
            txtSearchBooking.Size = new Size(375, 32);
            txtSearchBooking.TabIndex = 3;
            txtSearchBooking.TextChanged += FilterInputs_Changed;
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Items.AddRange(new object[] { "All Statuses", "Confirmed", "Checked In", "Checked-In", "Completed", "Cancelled" });
            cmbStatusFilter.Location = new Point(1105, 82);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(165, 32);
            cmbStatusFilter.TabIndex = 4;
            cmbStatusFilter.SelectedIndexChanged += FilterInputs_Changed;
            // 
            // btnLookupRefresh
            // 
            btnLookupRefresh.BackColor = Color.FromArgb(23, 45, 80);
            btnLookupRefresh.Cursor = Cursors.Hand;
            btnLookupRefresh.FlatAppearance.BorderSize = 0;
            btnLookupRefresh.FlatStyle = FlatStyle.Flat;
            btnLookupRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLookupRefresh.ForeColor = Color.White;
            btnLookupRefresh.Location = new Point(1282, 81);
            btnLookupRefresh.Name = "btnLookupRefresh";
            btnLookupRefresh.Size = new Size(150, 34);
            btnLookupRefresh.TabIndex = 5;
            btnLookupRefresh.Text = "🔄 Find / Refresh";
            btnLookupRefresh.UseVisualStyleBackColor = false;
            btnLookupRefresh.Click += btnLookupRefresh_Click;
            // 
            // dgvBookings
            // 
            dgvBookings.AllowUserToAddRows = false;
            dgvBookings.AllowUserToDeleteRows = false;
            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.BackgroundColor = Color.White;
            dgvBookings.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(23, 45, 80);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(35, 65, 110);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvBookings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBookings.ColumnHeadersHeight = 48;
            dgvBookings.EnableHeadersVisualStyles = false;
            dgvBookings.Location = new Point(28, 138);
            dgvBookings.MultiSelect = false;
            dgvBookings.Name = "dgvBookings";
            dgvBookings.ReadOnly = true;
            dgvBookings.RowHeadersVisible = false;
            dgvBookings.RowHeadersWidth = 51;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(225, 235, 250);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(23, 45, 80);
            dgvBookings.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvBookings.RowTemplate.Height = 40;
            dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookings.Size = new Size(1404, 456);
            dgvBookings.TabIndex = 6;
            dgvBookings.CellFormatting += dgvBookings_CellFormatting;
            dgvBookings.DoubleClick += dgvBookings_DoubleClick;
            // 
            // pnlGuestNotice
            // 
            pnlGuestNotice.BackColor = Color.FromArgb(245, 248, 253);
            pnlGuestNotice.Controls.Add(lblGuestNotice);
            pnlGuestNotice.Location = new Point(28, 616);
            pnlGuestNotice.Name = "pnlGuestNotice";
            pnlGuestNotice.Size = new Size(735, 50);
            pnlGuestNotice.TabIndex = 7;
            // 
            // lblGuestNotice
            // 
            lblGuestNotice.AutoSize = true;
            lblGuestNotice.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGuestNotice.ForeColor = Color.FromArgb(43, 108, 176);
            lblGuestNotice.Location = new Point(14, 15);
            lblGuestNotice.Name = "lblGuestNotice";
            lblGuestNotice.Size = new Size(560, 20);
            lblGuestNotice.TabIndex = 0;
            lblGuestNotice.Text = "💡 Tip: Sign in to auto-sync history, or search by Booking Ref / Email above.";
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.White;
            btnViewDetails.Cursor = Cursors.Hand;
            btnViewDetails.FlatAppearance.BorderColor = Color.FromArgb(23, 45, 80);
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewDetails.ForeColor = Color.FromArgb(23, 45, 80);
            btnViewDetails.Location = new Point(780, 616);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(210, 48);
            btnViewDetails.TabIndex = 8;
            btnViewDetails.Text = "📄 View Receipt";
            btnViewDetails.UseVisualStyleBackColor = false;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.BackColor = Color.White;
            btnCancelBooking.Cursor = Cursors.Hand;
            btnCancelBooking.FlatAppearance.BorderColor = Color.FromArgb(231, 76, 60);
            btnCancelBooking.FlatStyle = FlatStyle.Flat;
            btnCancelBooking.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelBooking.ForeColor = Color.FromArgb(192, 57, 43);
            btnCancelBooking.Location = new Point(1005, 616);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(210, 48);
            btnCancelBooking.TabIndex = 9;
            btnCancelBooking.Text = "❌ Cancel Selected";
            btnCancelBooking.UseVisualStyleBackColor = false;
            btnCancelBooking.Click += btnCancelBooking_Click;
            // 
            // btnCloseBottom
            // 
            btnCloseBottom.BackColor = Color.FromArgb(23, 45, 80);
            btnCloseBottom.Cursor = Cursors.Hand;
            btnCloseBottom.FlatAppearance.BorderSize = 0;
            btnCloseBottom.FlatStyle = FlatStyle.Flat;
            btnCloseBottom.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCloseBottom.ForeColor = Color.White;
            btnCloseBottom.Location = new Point(1230, 616);
            btnCloseBottom.Name = "btnCloseBottom";
            btnCloseBottom.Size = new Size(202, 48);
            btnCloseBottom.TabIndex = 10;
            btnCloseBottom.Text = "Done";
            btnCloseBottom.UseVisualStyleBackColor = false;
            btnCloseBottom.Click += btnClose_Click;
            // 
            // MyBookingsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1460, 690);
            Controls.Add(btnCloseBottom);
            Controls.Add(btnCancelBooking);
            Controls.Add(btnViewDetails);
            Controls.Add(pnlGuestNotice);
            Controls.Add(dgvBookings);
            Controls.Add(btnLookupRefresh);
            Controls.Add(cmbStatusFilter);
            Controls.Add(txtSearchBooking);
            Controls.Add(lblBookingCount);
            Controls.Add(lblUserBadge);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MyBookingsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "My Reservations";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).EndInit();
            pnlGuestNotice.ResumeLayout(false);
            pnlGuestNotice.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnClose;
        private Label lblUserBadge;
        private Label lblBookingCount;
        private TextBox txtSearchBooking;
        private ComboBox cmbStatusFilter;
        private Button btnLookupRefresh;
        private DataGridView dgvBookings;
        private Panel pnlGuestNotice;
        private Label lblGuestNotice;
        private Button btnViewDetails;
        private Button btnCancelBooking;
        private Button btnCloseBottom;
    }
}
