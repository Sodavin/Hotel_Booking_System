using System.Runtime.InteropServices;

namespace Hotel_Booking_System
{
    public partial class RoomsForm : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private List<RoomItem> allRooms = new List<RoomItem>();

        public RoomsForm()
        {
            InitializeComponent();
            SeedRooms();
            cmbLocationFilter.SelectedIndex = 0;
            cmbTypeFilter.SelectedIndex = 0;
            FilterRooms();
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

        private void SeedRooms()
        {
            var dbRooms = DatabaseHelper.GetRooms();
            if (dbRooms.Count > 0)
            {
                allRooms = dbRooms;
                return;
            }

            allRooms = DatabaseHelper.GetFallbackRooms();
        }

        private void FilterRooms()
        {
            string selectedLoc = cmbLocationFilter.SelectedItem?.ToString() ?? "All Locations";
            string selectedType = cmbTypeFilter.SelectedItem?.ToString() ?? "All Types";

            flpRoomsContainer.SuspendLayout();
            flpRoomsContainer.Controls.Clear();

            var filtered = allRooms.Where(r =>
                (selectedLoc == "All Locations" || r.Destination.Equals(selectedLoc, StringComparison.OrdinalIgnoreCase)) &&
                (selectedType == "All Types" || r.RoomType.Contains(selectedType, StringComparison.OrdinalIgnoreCase))
            ).ToList();

            lblResultCount.Text = $"Showing {filtered.Count} luxury accommodations";

            foreach (var room in filtered)
            {
                Panel card = CreateRoomCard(room);
                flpRoomsContainer.Controls.Add(card);
            }

            flpRoomsContainer.ResumeLayout();
        }

        private Panel CreateRoomCard(RoomItem room)
        {
            Panel card = new Panel
            {
                Size = new Size(465, 210),
                BackColor = Color.White,
                Margin = new Padding(10, 10, 10, 10)
            };

            Label lblName = new Label
            {
                Text = room.RoomName,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 45, 80),
                Location = new Point(16, 14),
                Size = new Size(430, 28)
            };

            Label lblLocType = new Label
            {
                Text = $"📍 {room.Destination}  •  🏷️ {room.RoomType} ({room.RoomNumber})",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(218, 140, 20),
                Location = new Point(16, 45),
                Size = new Size(430, 24)
            };

            string capacity = $"{room.MaxAdults} Adults{(room.MaxChildren > 0 ? $", {room.MaxChildren} Child" : "")}";
            Label lblAmenities = new Label
            {
                Text = $"✨ {room.Amenities}\n👥 {capacity}",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.DimGray,
                Location = new Point(16, 75),
                Size = new Size(430, 48)
            };

            Label lblPrice = new Label
            {
                Text = $"${room.PricePerNight:F0} / night",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 45, 80),
                Location = new Point(16, 145),
                Size = new Size(180, 35)
            };

            bool isAvail = room.Status.Equals("Available", StringComparison.OrdinalIgnoreCase);
            Button btnSelect = new Button
            {
                Text = isAvail ? "Book Room" : room.Status,
                Enabled = isAvail,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = isAvail ? Color.FromArgb(23, 45, 80) : Color.Gray,
                FlatStyle = FlatStyle.Flat,
                Cursor = isAvail ? Cursors.Hand : Cursors.Default,
                Location = new Point(310, 140),
                Size = new Size(135, 42)
            };
            btnSelect.FlatAppearance.BorderSize = 0;
            btnSelect.Click += (s, e) =>
            {
                using var checkout = new BookingCheckoutForm(room, DateTime.Today, DateTime.Today.AddDays(1), Math.Min(2, room.MaxAdults), 0);
                if (checkout.ShowDialog(this) == DialogResult.OK)
                {
                    SeedRooms();
                    FilterRooms();
                }
            };

            card.Controls.Add(lblName);
            card.Controls.Add(lblLocType);
            card.Controls.Add(lblAmenities);
            card.Controls.Add(lblPrice);
            card.Controls.Add(btnSelect);

            return card;
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterRooms();
        }
    }
}
