using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Hotel_Booking_System
{
    public partial class BookingCheckoutForm : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private readonly RoomItem _room;
        private readonly int _adults;
        private readonly int _children;
        private bool _updatingDates = false;

        public string CreatedBookingRef { get; private set; } = "";

        public BookingCheckoutForm(RoomItem room, DateTime checkIn, DateTime checkOut, int adults, int children)
        {
            InitializeComponent();
            _room = room;
            _adults = Math.Max(1, adults);
            _children = Math.Max(0, children);

            _updatingDates = true;
            DateTime safeIn = checkIn.Date < DateTime.Today ? DateTime.Today : checkIn.Date;
            DateTime safeOut = checkOut.Date <= safeIn ? safeIn.AddDays(1) : checkOut.Date;

            dtpCheckIn.MinDate = DateTime.Today;
            dtpCheckIn.Value = safeIn;
            dtpCheckOut.MinDate = safeIn.AddDays(1);
            dtpCheckOut.Value = safeOut;
            _updatingDates = false;

            PopulateRoomAndGuestInfo();
            UpdatePriceSummary();
        }

        private void PopulateRoomAndGuestInfo()
        {
            lblRoomBadge.Text = $"{_room.RoomNumber}  •  {_room.RoomType.ToUpperInvariant()}";
            lblRoomTitle.Text = _room.RoomName;

            string guestLabel = _adults == 1 ? "1 Adult" : $"{_adults} Adults";
            if (_children > 0)
            {
                guestLabel += _children == 1 ? ", 1 Child" : $", {_children} Children";
            }
            lblRoomMeta.Text = $"📍 {_room.Destination}   •   👥 {guestLabel}";
            lblRoomAmenities.Text = string.IsNullOrWhiteSpace(_room.Amenities)
                ? "✨ Luxury Stay Package Included"
                : $"✨ {_room.Amenities}";

            if (SessionManager.IsLoggedIn)
            {
                txtFullName.Text = SessionManager.CurrentUserName;
                txtEmail.Text = SessionManager.CurrentUserEmail;
                var matchedUser = SessionManager.GetAllUsers()
                    .FirstOrDefault(u => u.Email.Equals(SessionManager.CurrentUserEmail, StringComparison.OrdinalIgnoreCase));
                if (matchedUser != null && !string.IsNullOrWhiteSpace(matchedUser.Phone))
                {
                    txtPhone.Text = matchedUser.Phone;
                }
            }
        }

        private (int nights, decimal subtotal, decimal tax, decimal total) CalculateTotals()
        {
            int nights = Math.Max(1, (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days);
            decimal subtotal = _room.PricePerNight * nights;
            decimal tax = Math.Round(subtotal * 0.10m, 2);
            decimal total = subtotal + tax;
            return (nights, subtotal, tax, total);
        }

        private void UpdatePriceSummary()
        {
            var (nights, subtotal, tax, total) = CalculateTotals();
            string nightLabel = nights == 1 ? "1 night" : $"{nights} nights";

            lblBreakdownNights.Text = $"$ {_room.PricePerNight:N2} × {nightLabel}";
            lblBreakdownSubtotal.Text = $"Room Subtotal: $ {subtotal:N2}";
            lblBreakdownTax.Text = $"Taxes & Fees (10%): $ {tax:N2}";
            lblGrandTotal.Text = $"Total: $ {total:N2}";
        }

        private void dtpDates_ValueChanged(object sender, EventArgs e)
        {
            if (_updatingDates) return;
            _updatingDates = true;

            dtpCheckOut.MinDate = dtpCheckIn.Value.Date.AddDays(1);
            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
            {
                dtpCheckOut.Value = dtpCheckIn.Value.Date.AddDays(1);
            }

            _updatingDates = false;
            UpdatePriceSummary();
        }

        private void PaymentMethod_CheckedChanged(object sender, EventArgs e)
        {
            if (rbKHQR.Checked)
            {
                lblPaymentHint.Text = "📲 Instant KHQR verification: An official booking confirmation & payment reference will be issued immediately.";
            }
            else if (rbCard.Checked)
            {
                lblPaymentHint.Text = "💳 Visa / Mastercard accepted: Securely processed with zero hidden foreign transaction fees.";
            }
            else
            {
                lblPaymentHint.Text = "🏨 Pay at Check-In: Reserve your suite now with free cancellation up to 24 hours before arrival.";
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
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnConfirmBooking_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Please enter the primary guest's full name.", "Guest Name Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            {
                MessageBox.Show("Please enter a valid email address for your booking confirmation.", "Valid Email Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Please enter a contact phone number.", "Phone Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            string paymentMethod = rbKHQR.Checked ? "ABA KHQR" : (rbCard.Checked ? "Credit Card" : "Pay at Hotel");
            var (nights, _, _, total) = CalculateTotals();
            int? userId = SessionManager.IsLoggedIn ? SessionManager.CurrentUserId : null;

            bool success = DatabaseHelper.CreateBooking(
                userId,
                _room.Id,
                fullName,
                email,
                phone,
                dtpCheckIn.Value.Date,
                dtpCheckOut.Value.Date,
                nights,
                _adults,
                _children,
                1,
                total,
                paymentMethod,
                out string bookingRef,
                out string errorMessage);

            if (success)
            {
                CreatedBookingRef = bookingRef;
                SessionManager.TrackSessionBooking(bookingRef, email);
                string nightLabel = nights == 1 ? "1 night" : $"{nights} nights";
                MessageBox.Show(
                    $"🎉 Reservation Confirmed!\n\n" +
                    $"Booking Ref: {bookingRef}\n" +
                    $"Room: {_room.RoomName} ({_room.RoomNumber})\n" +
                    $"Destination: {_room.Destination}\n" +
                    $"Dates: {dtpCheckIn.Value:MMM dd, yyyy} → {dtpCheckOut.Value:MMM dd, yyyy} ({nightLabel})\n" +
                    $"Payment Method: {paymentMethod}\n" +
                    $"Total Paid: $ {total:N2}\n\n" +
                    $"You can view or manage your stay anytime under 'My Bookings'.",
                    "GrandStay Booking Receipt",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show($"Unable to complete reservation:\n{errorMessage}", "Booking Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pnlCardBorder_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Panel pnl)
            {
                using var pen = new Pen(Color.FromArgb(215, 224, 238), 1.5f);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            }
        }
    }
}
