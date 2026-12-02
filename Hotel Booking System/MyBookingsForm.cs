using System.Data;
using System.Runtime.InteropServices;

namespace Hotel_Booking_System
{
    public partial class MyBookingsForm : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private DataTable dtBookings = new DataTable();
        private bool _isInitializing = true;

        public MyBookingsForm()
        {
            InitializeComponent();
            cmbStatusFilter.SelectedIndex = 0;
            _isInitializing = false;
            this.Load += MyBookingsForm_Load;
        }

        private void MyBookingsForm_Load(object? sender, EventArgs e)
        {
            LoadBookings();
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

        private void LoadBookings(string? explicitLookup = null)
        {
            DataTable loaded;

            if (SessionManager.IsLoggedIn)
            {
                lblUserBadge.Text = $"Active Reservations for {SessionManager.CurrentUserName}";
                lblUserBadge.ForeColor = Color.FromArgb(23, 45, 80);
                lblGuestNotice.Text = "✓ Synced with your GrandStay account & recent session bookings. Double-click any row to view receipt.";

                loaded = DatabaseHelper.GetBookingsForUser(
                    SessionManager.CurrentUserId,
                    SessionManager.CurrentUserEmail,
                    SessionManager.SessionBookingRefs);
            }
            else
            {
                lblUserBadge.Text = "Guest Reservations & Booking Lookup";
                lblUserBadge.ForeColor = Color.FromArgb(23, 45, 80);
                lblGuestNotice.Text = "💡 Tip: Sign in to auto-sync history, or search by your Booking Ref (GST-...) / Email above.";

                string lookupKey = !string.IsNullOrWhiteSpace(explicitLookup)
                    ? explicitLookup
                    : SessionManager.LastGuestLookup;

                loaded = DatabaseHelper.SearchGuestBookings(
                    lookupKey,
                    SessionManager.SessionBookingRefs);
            }

            if (loaded.Columns.Count == 0)
            {
                loaded.Columns.Add("BookingId", typeof(int));
                loaded.Columns.Add("Booking Ref", typeof(string));
                loaded.Columns.Add("Guest", typeof(string));
                loaded.Columns.Add("Room Name", typeof(string));
                loaded.Columns.Add("Destination", typeof(string));
                loaded.Columns.Add("Check In", typeof(string));
                loaded.Columns.Add("Check Out", typeof(string));
                loaded.Columns.Add("Nights", typeof(int));
                loaded.Columns.Add("Total ($)", typeof(decimal));
                loaded.Columns.Add("Payment", typeof(string));
                loaded.Columns.Add("Status", typeof(string));
                loaded.Columns.Add("Booked On", typeof(string));
            }

            dtBookings = loaded;
            ApplyFilters();
            FormatBookingColumns();
        }

        private void ApplyFilters()
        {
            if (dtBookings == null) return;

            var parts = new List<string>();

            string search = txtSearchBooking.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(search))
            {
                parts.Add($"([Booking Ref] LIKE '%{search}%' OR [Guest] LIKE '%{search}%' OR [Room Name] LIKE '%{search}%' OR [Destination] LIKE '%{search}%')");
            }

            if (cmbStatusFilter.SelectedIndex > 0 && cmbStatusFilter.SelectedItem != null)
            {
                string status = cmbStatusFilter.SelectedItem.ToString()!.Replace("'", "''");
                parts.Add($"[Status] = '{status}'");
            }

            dtBookings.DefaultView.RowFilter = string.Join(" AND ", parts);
            if (!ReferenceEquals(dgvBookings.DataSource, dtBookings.DefaultView))
            {
                dgvBookings.DataSource = dtBookings.DefaultView;
            }

            int count = dtBookings.DefaultView.Count;
            if (count == 0 && !SessionManager.IsLoggedIn && SessionManager.SessionBookingRefs.Count == 0 && string.IsNullOrWhiteSpace(txtSearchBooking.Text))
            {
                lblBookingCount.Text = "No reservations found yet — book a room or look up your Booking Ref / Email.";
            }
            else
            {
                lblBookingCount.Text = $"Showing {count} {(count == 1 ? "reservation" : "reservations")}";
            }
        }

        private void FormatBookingColumns()
        {
            if (dgvBookings.Columns.Count == 0) return;

            dgvBookings.SuspendLayout();
            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            if (dgvBookings.Columns["BookingId"] is DataGridViewColumn colId)
                colId.Visible = false;

            ConfigureColumn("Booking Ref", 120, 115);
            ConfigureColumn("Guest", 105, 100);
            ConfigureColumn("Room Name", 175, 140);
            ConfigureColumn("Destination", 110, 105);
            ConfigureColumn("Check In", 100, 95);
            ConfigureColumn("Check Out", 100, 95);

            if (ConfigureColumn("Nights", 70, 68) is DataGridViewColumn colNights)
                colNights.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            if (ConfigureColumn("Total ($)", 85, 85) is DataGridViewColumn colTotal)
                colTotal.DefaultCellStyle.Format = "C2";

            ConfigureColumn("Payment", 90, 90);
            ConfigureColumn("Status", 85, 85);
            ConfigureColumn("Booked On", 135, 130);

            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.ResumeLayout();
        }

        private DataGridViewColumn? ConfigureColumn(string name, float fillWeight, int minWidth)
        {
            if (dgvBookings.Columns[name] is not DataGridViewColumn col) return null;
            col.FillWeight = fillWeight;
            col.MinimumWidth = minWidth;
            return col;
        }

        private void FilterInputs_Changed(object? sender, EventArgs e)
        {
            if (_isInitializing) return;
            ApplyFilters();
        }

        private void btnLookupRefresh_Click(object sender, EventArgs e)
        {
            string input = txtSearchBooking.Text.Trim();
            if (!SessionManager.IsLoggedIn && !string.IsNullOrWhiteSpace(input))
            {
                // Query database/offline directly using Booking Ref or Email, then clear text filter so matched rows display
                LoadBookings(explicitLookup: input);
                if (dtBookings.Rows.Count > 0)
                {
                    ApplyFilters();
                }
            }
            else
            {
                LoadBookings();
            }
        }

        private void dgvBookings_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvBookings.Columns[e.ColumnIndex].Name == "Status" && e.Value != null && e.CellStyle != null)
            {
                string status = e.Value.ToString() ?? "";
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                switch (status)
                {
                    case "Confirmed":
                        e.CellStyle.ForeColor = Color.FromArgb(30, 132, 73);
                        break;
                    case "Checked In":
                    case "Checked-In":
                        e.CellStyle.ForeColor = Color.FromArgb(43, 108, 176);
                        break;
                    case "Cancelled":
                        e.CellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                        break;
                    default:
                        e.CellStyle.ForeColor = Color.FromArgb(80, 90, 105);
                        break;
                }
            }
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            ShowSelectedReceipt();
        }

        private void dgvBookings_DoubleClick(object sender, EventArgs e)
        {
            ShowSelectedReceipt();
        }

        private void ShowSelectedReceipt()
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a reservation row first to view its receipt.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dgvBookings.SelectedRows[0];
            if (row.Cells["BookingId"]?.Value != null &&
                int.TryParse(row.Cells["BookingId"].Value?.ToString(), out int bId) && bId > 0)
            {
                var detail = DatabaseHelper.GetBookingDetailsById(bId);
                if (detail != null)
                {
                    string guestLine = $"{detail.AdultsCount} {(detail.AdultsCount == 1 ? "Adult" : "Adults")}" +
                                       (detail.ChildrenCount > 0 ? $", {detail.ChildrenCount} {(detail.ChildrenCount == 1 ? "Child" : "Children")}" : "");
                    string nightText = detail.TotalNights == 1 ? "1 night" : $"{detail.TotalNights} nights";

                    MessageBox.Show(
                        $"🏨 GRANDSTAY LUXURY HOTELS — OFFICIAL RECEIPT\n" +
                        $"═════════════════════════════════════════════\n" +
                        $"Booking Reference : {detail.BookingRef}\n" +
                        $"Reservation Status: {detail.BookingStatus}\n" +
                        $"Booked On         : {detail.BookingDate:MMM dd, yyyy hh:mm tt}\n\n" +
                        $"Guest Name        : {detail.GuestName}\n" +
                        $"Email             : {detail.GuestEmail}\n" +
                        $"Phone             : {detail.GuestPhone}\n\n" +
                        $"Room              : {detail.RoomName} ({detail.RoomNumber})\n" +
                        $"Destination       : {detail.Destination}\n" +
                        $"Stay Dates        : {detail.CheckInDate:MMM dd, yyyy} → {detail.CheckOutDate:MMM dd, yyyy} ({nightText})\n" +
                        $"Party Size        : {guestLine}\n\n" +
                        $"Payment Method    : {detail.PaymentMethod} ({detail.PaymentStatus})\n" +
                        $"Total Amount Paid : $ {detail.TotalAmount:N2}\n" +
                        $"═════════════════════════════════════════════",
                        $"Receipt — {detail.BookingRef}",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }
            }

            // Grid fallback summary
            string refCode = row.Cells["Booking Ref"]?.Value?.ToString() ?? "";
            string roomName = row.Cells["Room Name"]?.Value?.ToString() ?? "";
            string dest = row.Cells["Destination"]?.Value?.ToString() ?? "";
            string checkIn = row.Cells["Check In"]?.Value?.ToString() ?? "";
            string checkOut = row.Cells["Check Out"]?.Value?.ToString() ?? "";
            string total = row.Cells["Total ($)"]?.Value?.ToString() ?? "";
            string status = row.Cells["Status"]?.Value?.ToString() ?? "";
            string bookedOn = row.Cells["Booked On"]?.Value?.ToString() ?? "";

            MessageBox.Show(
                $"Booking Reference: {refCode}\nRoom: {roomName} ({dest})\nDates: {checkIn} → {checkOut}\nTotal: ${total}\nStatus: {status}\nBooked On: {bookedOn}",
                $"Reservation Details — {refCode}",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a reservation to cancel.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dgvBookings.SelectedRows[0];
            string bookingRef = row.Cells["Booking Ref"]?.Value?.ToString() ?? "";
            string status = row.Cells["Status"]?.Value?.ToString() ?? "";

            if (status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("This booking has already been cancelled.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (status.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
                status.Contains("Checked", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"Reservations with status '{status}' cannot be cancelled online. Please contact our concierge desk.", "Cannot Cancel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you wish to cancel reservation {bookingRef}?\n\nRefund policies apply based on check-in notice.",
                "Confirm Cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (row.Cells["BookingId"]?.Value != null &&
                    int.TryParse(row.Cells["BookingId"].Value?.ToString(), out int bId) && bId > 0)
                {
                    DatabaseHelper.UpdateBookingStatus(bId, "Cancelled");
                }

                if (row.Cells["Status"] != null)
                {
                    row.Cells["Status"].Value = "Cancelled";
                }
                MessageBox.Show($"Reservation {bookingRef} has been successfully cancelled.", "Booking Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ApplyFilters();
            }
        }
    }
}
