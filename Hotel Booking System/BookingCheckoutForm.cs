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
            UpdatePaymentPanelVisibility();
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
                txtCardHolder.Text = SessionManager.CurrentUserName;

                var dbUser = DatabaseHelper.IsConnected ? DatabaseHelper.GetUserById(SessionManager.CurrentUserId) : null;
                if (dbUser != null && !string.IsNullOrWhiteSpace(dbUser.Phone))
                {
                    txtPhone.Text = dbUser.Phone;
                }
                else
                {
                    var matchedUser = SessionManager.GetAllUsers()
                        .FirstOrDefault(u => u.Email.Equals(SessionManager.CurrentUserEmail, StringComparison.OrdinalIgnoreCase));
                    if (matchedUser != null && !string.IsNullOrWhiteSpace(matchedUser.Phone))
                    {
                        txtPhone.Text = matchedUser.Phone;
                    }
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
            lblKhqrAmount.Text = $"Amount Due: $ {total:N2}";
        }

        private void UpdatePaymentPanelVisibility()
        {
            pnlKhqrPreview.Visible = rbKHQR.Checked;
            pnlCardInputs.Visible = rbCard.Checked;
            pnlCashNote.Visible = rbCash.Checked;
            if (rbKHQR.Checked) pnlKhqrGraphic.Invalidate();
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
            UpdatePaymentPanelVisibility();
        }

        private void pnlKhqrGraphic_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int w = pnlKhqrGraphic.Width;
            int h = pnlKhqrGraphic.Height;

            // Outer border & ABA KHQR signature red top banner
            using var borderPen = new Pen(Color.FromArgb(205, 215, 230), 1.5f);
            g.DrawRectangle(borderPen, 0, 0, w - 1, h - 1);

            using var redBrush = new SolidBrush(Color.FromArgb(215, 28, 44));
            g.FillRectangle(redBrush, 1, 1, w - 2, 22);

            using var bannerFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var whiteBrush = new SolidBrush(Color.White);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("KHQR", bannerFont, whiteBrush, new RectangleF(0, 1, w, 22), sf);

            // Deterministic QR-style pattern matrix
            int gridOriginX = 15;
            int gridOriginY = 30;
            int cellSize = 6;
            int cells = 15;
            using var darkBrush = new SolidBrush(Color.FromArgb(20, 32, 52));

            int seed = (_room.Id * 31) + dtpCheckIn.Value.Day;
            for (int r = 0; r < cells; r++)
            {
                for (int c = 0; c < cells; c++)
                {
                    bool isTopLeftFinder = r < 4 && c < 4;
                    bool isTopRightFinder = r < 4 && c >= cells - 4;
                    bool isBottomLeftFinder = r >= cells - 4 && c < 4;

                    bool draw = false;
                    if (isTopLeftFinder || isTopRightFinder || isBottomLeftFinder)
                    {
                        int lr = r >= cells - 4 ? r - (cells - 4) : r;
                        int lc = c >= cells - 4 ? c - (cells - 4) : c;
                        draw = lr == 0 || lr == 3 || lc == 0 || lc == 3 || (lr == 1 && lc == 1) || (lr == 2 && lc == 2);
                    }
                    else
                    {
                        int hash = ((r * 17 + c * 29 + seed) * 13) % 7;
                        draw = hash < 3;
                    }

                    if (draw)
                    {
                        g.FillRectangle(darkBrush, gridOriginX + c * cellSize, gridOriginY + r * cellSize, cellSize - 1, cellSize - 1);
                    }
                }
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

            if (rbCard.Checked)
            {
                string digits = new string(txtCardNumber.Text.Where(char.IsDigit).ToArray());
                if (string.IsNullOrWhiteSpace(txtCardHolder.Text) || digits.Length < 12 ||
                    string.IsNullOrWhiteSpace(txtCardExpiry.Text) || txtCardCvv.Text.Trim().Length < 3)
                {
                    MessageBox.Show("Please complete the Cardholder Name, Card Number (min 12 digits), Expiry, and CVV.", "Card Details Incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCardNumber.Focus();
                    return;
                }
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

                var confirmedBooking = new BookingItem
                {
                    BookingRef = bookingRef,
                    UserId = userId,
                    RoomId = _room.Id,
                    RoomName = _room.RoomName,
                    RoomNumber = _room.RoomNumber,
                    Destination = _room.Destination,
                    GuestName = fullName,
                    GuestEmail = email,
                    GuestPhone = phone,
                    CheckInDate = dtpCheckIn.Value.Date,
                    CheckOutDate = dtpCheckOut.Value.Date,
                    TotalNights = nights,
                    AdultsCount = _adults,
                    ChildrenCount = _children,
                    RoomsCount = 1,
                    TotalAmount = total,
                    BookingStatus = "Confirmed",
                    BookingDate = DateTime.Now,
                    PaymentMethod = paymentMethod,
                    PaymentStatus = rbCash.Checked ? "Pay at Check-In" : "Paid"
                };

                using var receipt = new ReceiptForm(confirmedBooking);
                receipt.ShowDialog(this);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show($"Unable to complete reservation:\n{errorMessage}", "Booking Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
