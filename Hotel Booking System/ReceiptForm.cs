using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Net;
using System.Runtime.InteropServices;

namespace Hotel_Booking_System
{
    public partial class ReceiptForm : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private readonly BookingItem _booking;

        public ReceiptForm(BookingItem booking)
        {
            InitializeComponent();
            _booking = booking;
            PopulateReceipt();
        }

        private void PopulateReceipt()
        {
            lblRefBadge.Text = _booking.BookingRef;
            lblBookedOn.Text = $"Issued On: {_booking.BookingDate:MMM dd, yyyy  hh:mm tt}";

            string status = string.IsNullOrWhiteSpace(_booking.BookingStatus) ? "Confirmed" : _booking.BookingStatus;
            lblStatusPill.Text = $"● {status}";
            if (status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                lblStatusPill.BackColor = Color.FromArgb(253, 237, 236);
                lblStatusPill.ForeColor = Color.FromArgb(192, 57, 43);
            }
            else if (status.Contains("Checked", StringComparison.OrdinalIgnoreCase))
            {
                lblStatusPill.BackColor = Color.FromArgb(235, 245, 255);
                lblStatusPill.ForeColor = Color.FromArgb(43, 108, 176);
            }
            else
            {
                lblStatusPill.BackColor = Color.FromArgb(232, 248, 240);
                lblStatusPill.ForeColor = Color.FromArgb(30, 132, 73);
            }
            lblStatusPill.Left = pnlRefBanner.Width - lblStatusPill.PreferredSize.Width - 18;

            string phoneDisplay = string.IsNullOrWhiteSpace(_booking.GuestPhone) ? "Not provided" : _booking.GuestPhone;
            lblGuestDetails.Text =
                $"Full Name  : {_booking.GuestName}\r\n" +
                $"Email      : {_booking.GuestEmail}\r\n" +
                $"Phone      : {phoneDisplay}";

            string roomTag = string.IsNullOrWhiteSpace(_booking.RoomNumber)
                ? _booking.RoomName
                : $"{_booking.RoomName} ({_booking.RoomNumber})";
            lblRoomHeadline.Text = roomTag;

            string nightText = _booking.TotalNights == 1 ? "1 night" : $"{_booking.TotalNights} nights";
            string guestText = $"{_booking.AdultsCount} {(_booking.AdultsCount == 1 ? "Adult" : "Adults")}" +
                               (_booking.ChildrenCount > 0 ? $", {_booking.ChildrenCount} {(_booking.ChildrenCount == 1 ? "Child" : "Children")}" : "");

            lblStayDetails.Text =
                $"Destination: 📍 {_booking.Destination}, Cambodia\r\n" +
                $"Stay Dates : {_booking.CheckInDate:ddd, MMM dd, yyyy} → {_booking.CheckOutDate:ddd, MMM dd, yyyy} ({nightText})\r\n" +
                $"Party Size : {guestText}   •   Check-In: 2:00 PM  |  Check-Out: 12:00 PM";

            decimal subtotal = Math.Round(_booking.TotalAmount / 1.10m, 2);
            decimal tax = Math.Max(0m, _booking.TotalAmount - subtotal);

            lblPayMethod.Text = $"Method: {_booking.PaymentMethod}   •   Payment Status: {_booking.PaymentStatus}";
            lblSubtotalRow.Text = $"Room Charges Subtotal ({nightText}): $ {subtotal:N2}";
            lblTaxRow.Text = $"Taxes & Resort Service Fees (10%): $ {tax:N2}";
            lblGrandTotal.Text = $"Total Amount: $ {_booking.TotalAmount:N2}";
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

        private void btnSaveInvoice_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Save GrandStay Invoice",
                Filter = "HTML Printable Invoice (*.html)|*.html|Text Receipt (*.txt)|*.txt",
                FileName = $"GrandStay_Invoice_{_booking.BookingRef}.html"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                decimal subtotal = Math.Round(_booking.TotalAmount / 1.10m, 2);
                decimal tax = Math.Max(0m, _booking.TotalAmount - subtotal);
                string nightText = _booking.TotalNights == 1 ? "1 night" : $"{_booking.TotalNights} nights";

                if (sfd.FileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    string txt =
                        $"GRANDSTAY LUXURY HOTELS — OFFICIAL RECEIPT\r\n" +
                        $"==========================================\r\n" +
                        $"Booking Ref   : {_booking.BookingRef}\r\n" +
                        $"Status        : {_booking.BookingStatus}\r\n" +
                        $"Issued On     : {_booking.BookingDate:MMM dd, yyyy hh:mm tt}\r\n\r\n" +
                        $"Guest Name    : {_booking.GuestName}\r\n" +
                        $"Email         : {_booking.GuestEmail}\r\n" +
                        $"Phone         : {_booking.GuestPhone}\r\n\r\n" +
                        $"Room          : {_booking.RoomName} ({_booking.RoomNumber})\r\n" +
                        $"Destination   : {_booking.Destination}\r\n" +
                        $"Check-In      : {_booking.CheckInDate:MMM dd, yyyy} (2:00 PM)\r\n" +
                        $"Check-Out     : {_booking.CheckOutDate:MMM dd, yyyy} (12:00 PM)\r\n" +
                        $"Duration      : {nightText}\r\n\r\n" +
                        $"Payment Method: {_booking.PaymentMethod} ({_booking.PaymentStatus})\r\n" +
                        $"Subtotal      : $ {subtotal:N2}\r\n" +
                        $"Taxes (10%)   : $ {tax:N2}\r\n" +
                        $"Total Paid    : $ {_booking.TotalAmount:N2}\r\n";

                    File.WriteAllText(sfd.FileName, txt);
                }
                else
                {
                    string eRef = WebUtility.HtmlEncode(_booking.BookingRef);
                    string eStatus = WebUtility.HtmlEncode(_booking.BookingStatus);
                    string eGuest = WebUtility.HtmlEncode(_booking.GuestName);
                    string eEmail = WebUtility.HtmlEncode(_booking.GuestEmail);
                    string ePhone = WebUtility.HtmlEncode(_booking.GuestPhone);
                    string eRoom = WebUtility.HtmlEncode($"{_booking.RoomName} ({_booking.RoomNumber})");
                    string eDest = WebUtility.HtmlEncode(_booking.Destination);
                    string ePay = WebUtility.HtmlEncode($"{_booking.PaymentMethod} ({_booking.PaymentStatus})");

                    string html = $@"<!DOCTYPE html>
<html lang='en'>
<head>
<meta charset='utf-8'/>
<title>GrandStay Invoice - {eRef}</title>
<style>
  body {{ font-family: 'Segoe UI', Arial, sans-serif; background: #f4f6fa; color: #1f2d3d; margin: 0; padding: 36px; }}
  .card {{ max-width: 720px; margin: 0 auto; background: #fff; border: 1px solid #dce4f0; border-radius: 12px; overflow: hidden; box-shadow: 0 6px 24px rgba(23,45,80,0.08); }}
  .hdr {{ background: #172d50; color: #fff; padding: 26px 32px; display: flex; justify-content: space-between; align-items: center; }}
  .hdr h1 {{ margin: 0; font-size: 22px; }}
  .ref {{ background: #23416e; color: #f4d03f; padding: 8px 14px; border-radius: 6px; font-weight: bold; }}
  .body {{ padding: 28px 32px; }}
  .grid {{ display: grid; grid-template-columns: 1fr 1fr; gap: 18px; margin-bottom: 22px; }}
  .box {{ background: #f8fafd; border: 1px solid #e2e8f2; border-radius: 8px; padding: 14px 16px; }}
  .box h3 {{ margin: 0 0 8px 0; font-size: 13px; color: #172d50; text-transform: uppercase; letter-spacing: 0.5px; }}
  table {{ width: 100%; border-collapse: collapse; margin-top: 12px; }}
  th, td {{ padding: 11px 10px; border-bottom: 1px solid #e7edf5; text-align: left; font-size: 14px; }}
  th {{ color: #5c6f88; font-weight: 600; }}
  .total {{ font-size: 18px; font-weight: bold; color: #172d50; }}
  .ftr {{ padding: 16px 32px; background: #f5f8fd; font-size: 12px; color: #64748b; text-align: center; }}
  @media print {{ body {{ background: #fff; padding: 0; }} .card {{ box-shadow: none; }} }}
</style>
</head>
<body>
<div class='card'>
  <div class='hdr'>
    <div>
      <h1>GrandStay Luxury Cambodia</h1>
      <div style='font-size:13px;opacity:0.85;margin-top:4px;'>Official Reservation Invoice • Issued {_booking.BookingDate:MMM dd, yyyy hh:mm tt}</div>
    </div>
    <div class='ref'>{eRef} ({eStatus})</div>
  </div>
  <div class='body'>
    <div class='grid'>
      <div class='box'>
        <h3>Guest Details</h3>
        <div><strong>{eGuest}</strong></div>
        <div>{eEmail}</div>
        <div>{ePhone}</div>
      </div>
      <div class='box'>
        <h3>Stay Information</h3>
        <div><strong>{eRoom}</strong></div>
        <div>{eDest}, Cambodia</div>
        <div>{_booking.CheckInDate:MMM dd, yyyy} → {_booking.CheckOutDate:MMM dd, yyyy} ({nightText})</div>
      </div>
    </div>
    <table>
      <tr><th>Description</th><th style='text-align:right;'>Amount</th></tr>
      <tr><td>Room Charges ({nightText})</td><td style='text-align:right;'>$ {subtotal:N2}</td></tr>
      <tr><td>Taxes & Resort Service Fees (10%)</td><td style='text-align:right;'>$ {tax:N2}</td></tr>
      <tr><td>Payment Method: {ePay}</td><td style='text-align:right;' class='total'>Total: $ {_booking.TotalAmount:N2}</td></tr>
    </table>
  </div>
  <div class='ftr'>Thank you for choosing GrandStay Cambodia • 24/7 Concierge: +855 23 888 999 • Check-In: 2:00 PM / Check-Out: 12:00 PM</div>
</div>
</body>
</html>";

                    File.WriteAllText(sfd.FileName, html);
                }

                var openConfirm = MessageBox.Show(
                    "Invoice saved successfully!\n\nWould you like to open it now to view or print?",
                    "Invoice Exported",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (openConfirm == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save invoice:\n{ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
