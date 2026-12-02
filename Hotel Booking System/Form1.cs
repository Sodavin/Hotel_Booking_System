using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Hotel_Booking_System
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private int adults = 1;
        private int children = 0;

        // Dynamic panel3 views (Welcome Hub vs Live Search Results)
        private Panel pnlWelcomeView = null!;
        private Panel pnlWelcomeHeader = null!;
        private Panel pnlWelcomeBody = null!;
        private TableLayoutPanel tlpGuideRow = null!;
        private Label lblFeaturedTitle = null!;
        private TableLayoutPanel tlpDestGrid = null!;
        private Panel pnlQuickCta = null!;
        private Label lblPerksTitle = null!;
        private TableLayoutPanel tlpPerksRow = null!;
        private Panel pnlHotelInfoStrip = null!;

        private Panel pnlResultsView = null!;
        private Panel pnlResultsHeader = null!;
        private Label lblResultsTitle = null!;
        private Label lblResultsSubtitle = null!;
        private ComboBox cmbTypeFilter = null!;
        private ComboBox cmbSortResults = null!;
        private Button btnBackOverview = null!;
        private FlowLayoutPanel flpSearchResults = null!;
        private Label lblDbStatus = null!;

        private List<RoomItem> _currentResults = new List<RoomItem>();
        private DateTime _lastSearchCheckIn = DateTime.Today;
        private DateTime _lastSearchCheckOut = DateTime.Today.AddDays(1);
        private int _lastSearchNights = 1;
        private string _lastSearchDestination = "All Destinations";

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.WindowState = FormWindowState.Maximized;

            cmbDestination.Items.Clear();
            cmbDestination.Items.Add("All Destinations");
            cmbDestination.Items.Add("Phnom Penh");
            cmbDestination.Items.Add("Siem Reap");
            cmbDestination.Items.Add("Sihanoukville");
            cmbDestination.Items.Add("Kampot");
            cmbDestination.Items.Add("Battambang");
            cmbDestination.Items.Add("Kep");
            cmbDestination.SelectedIndex = 0;

            // Configure custom calendar (starts with no dates selected)
            customCalendar.DatesChanged += (s, e) => UpdateDateDisplay();
            customCalendar.CloseRequested += (s, e) => customCalendar.Visible = false;
            UpdateDateDisplay();
            UpdateCounts();

            // Subscribe to session authentication changes
            SessionManager.OnSessionChanged += UpdateUserSessionUI;
            if (lblUserGreeting != null)
            {
                lblUserGreeting.Cursor = Cursors.Hand;
                lblUserGreeting.Click += lblUserGreeting_Click;
            }
            UpdateUserSessionUI();

            // Initialize live DB connection indicator pill in top title bar
            InitializeDbStatusIndicator();

            // Initialize panel3 informative welcome & search result views
            InitializePanel3Views();
            ShowWelcomeDashboard();

            this.Resize += (s, e) => PerformResponsiveLayout();
            this.Click += (s, e) => ClosePopups();
            pictureBox1.Click += (s, e) => ClosePopups();
            panel3.Click += (s, e) => ClosePopups();
            panel2.Click += (s, e) => ClosePopups();

            PerformResponsiveLayout();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PerformResponsiveLayout();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && this.WindowState != FormWindowState.Maximized)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void panel4_Paint(object sender, PaintEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void cmbDestination_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void panel1_Paint_1(object sender, PaintEventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void pictureBox4_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void pictureBox5_Click(object sender, EventArgs e) { }

        private void pictureBox_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox_max_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }

        private void pictureBox_min_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pictureBox_min_MouseEnter(object sender, EventArgs e)
        {
            if (sender is PictureBox pic)
            {
                pic.BackColor = Color.LightGray;
            }
        }

        private void pictureBox_min_MouseLeave(object sender, EventArgs e)
        {
            if (sender is PictureBox pic)
            {
                pic.BackColor = Color.Transparent;
            }
        }

        private void cmbDestination_Enter(object sender, EventArgs e)
        {
            if (cmbDestination.Text == "Select Location")
            {
                cmbDestination.Text = "";
            }
        }

        private void cmbDestination_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbDestination.Text))
            {
                cmbDestination.SelectedIndex = 0;
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            ApplyRoundedCorners(panel2, 20);
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            using var pen = new Pen(Color.FromArgb(220, 228, 240), 1.5f);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.DrawRectangle(pen, 0, 0, panel3.Width - 1, panel3.Height - 1);
        }

        private void UpdateDateDisplay()
        {
            if (customCalendar == null || lblDateDisplay == null || lblStayDuration == null) return;

            DateTime? inDate = customCalendar.HasCheckIn ? customCalendar.CheckInDate : (DateTime?)null;
            DateTime? outDate = customCalendar.HasRange ? customCalendar.CheckOutDate : (DateTime?)null;

            if (inDate.HasValue && outDate.HasValue)
            {
                lblDateDisplay.Text = $"{inDate.Value:ddd, MMM dd} → {outDate.Value:ddd, MMM dd}";
                int nights = customCalendar.TotalNights;
                string nightText = nights == 1 ? "1 night" : $"{nights} nights";
                string dayText = (nights + 1) == 1 ? "1 day" : $"{nights + 1} days";
                lblStayDuration.Text = $"🌙 {nightText} stay ({dayText})";
            }
            else if (inDate.HasValue)
            {
                lblDateDisplay.Text = $"{inDate.Value:ddd, MMM dd} → Select check-out";
                lblStayDuration.Text = "🌙 Pick a check-out date";
            }
            else
            {
                lblDateDisplay.Text = "Select check-in date";
                lblStayDuration.Text = "🌙 Pick your dates";
            }
        }

        private void pnlDateCard_Click(object sender, EventArgs e)
        {
            if (pnlPopup != null) pnlPopup.Visible = false;
            if (customCalendar == null) return;

            customCalendar.Visible = !customCalendar.Visible;
            if (customCalendar.Visible)
            {
                UpdateCalendarPosition();
                customCalendar.BringToFront();
            }
        }

        private void pnlGuestCard_Click(object sender, EventArgs e)
        {
            if (customCalendar != null) customCalendar.Visible = false;
            if (pnlPopup == null) return;

            pnlPopup.Visible = !pnlPopup.Visible;
            if (pnlPopup.Visible)
            {
                UpdatePopupPosition();
                pnlPopup.BringToFront();
            }
        }

        private void ClosePopups()
        {
            if (pnlPopup != null && pnlPopup.Visible)
            {
                pnlPopup.Visible = false;
            }
            if (customCalendar != null && customCalendar.Visible)
            {
                customCalendar.Visible = false;
            }
        }

        private void UpdateCalendarPosition()
        {
            if (panel2 != null && pnlDateCard != null && customCalendar != null)
            {
                customCalendar.Left = panel2.Left + pnlDateCard.Left;
                customCalendar.Top = panel2.Bottom + 4;
                customCalendar.BringToFront();
            }
        }

        private void UpdatePopupPosition()
        {
            if (panel2 != null && pnlGuestCard != null && pnlPopup != null)
            {
                pnlPopup.Left = panel2.Left + pnlGuestCard.Left;
                pnlPopup.Top = panel2.Bottom + 4;
                pnlPopup.BringToFront();
            }
        }

        private void pnlDestCard_Paint(object sender, PaintEventArgs e)
        {
            ApplyRoundedCorners(pnlDestCard, 14);
        }

        private void pnlDateCard_Paint(object sender, PaintEventArgs e)
        {
            ApplyRoundedCorners(pnlDateCard, 14);
        }

        private void pnlGuestCard_Paint(object sender, PaintEventArgs e)
        {
            ApplyRoundedCorners(pnlGuestCard, 14);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ExecuteRoomSearch();
        }

        private void panel4_Paint_1(object sender, PaintEventArgs e)
        {
            ApplyRoundedCorners(pnlPopup, 16);
        }

        private void btnGuestsDone_Click(object sender, EventArgs e)
        {
            if (pnlPopup != null)
            {
                pnlPopup.Visible = false;
            }
        }

        // Adult Steppers
        private void picPlusAdult_Click(object sender, EventArgs e)
        {
            adults++;
            UpdateCounts();
        }

        private void picMinusAdult_Click(object sender, EventArgs e)
        {
            if (adults > 1)
            {
                adults--;
                UpdateCounts();
            }
        }

        // Children Steppers
        private void picPlusChild_Click(object sender, EventArgs e)
        {
            children++;
            UpdateCounts();
        }

        private void picMinusChild_Click(object sender, EventArgs e)
        {
            if (children > 0)
            {
                children--;
                UpdateCounts();
            }
        }

        // Refresh UI Labels and Top Trigger Display
        private void UpdateCounts()
        {
            if (lblAdultCount != null) lblAdultCount.Text = adults.ToString();
            if (lblChildCount != null) lblChildCount.Text = children.ToString();

            string adultText = adults == 1 ? "1 Adult" : $"{adults} Adults";
            string childText = children == 0 ? "" : (children == 1 ? ", 1 Child" : $", {children} Children");
            if (label5 != null) label5.Text = adultText + childText;

            int totalGuests = adults + children;
            if (lblGuestSub != null)
            {
                lblGuestSub.Text = children > 0 ? $"{totalGuests} Guests total" : "All ages (18+ / 0-17)";
            }
        }

        #region Panel3 Informative Welcome Hub & Live Search Results

        private void InitializePanel3Views()
        {
            panel3.Controls.Clear();
            panel3.BackColor = Color.White;

            BuildWelcomeView();
            BuildResultsView();

            panel3.Controls.Add(pnlResultsView);
            panel3.Controls.Add(pnlWelcomeView);
        }

        private void BuildWelcomeView()
        {
            pnlWelcomeView = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Visible = true
            };

            // Top Luxury Hero Header (Enlarged for Home)
            pnlWelcomeHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 138,
                BackColor = Color.FromArgb(245, 248, 253),
                Padding = new Padding(28, 18, 28, 14)
            };
            pnlWelcomeHeader.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(225, 232, 242), 1.5f);
                e.Graphics.DrawLine(pen, 0, pnlWelcomeHeader.Height - 1, pnlWelcomeHeader.Width, pnlWelcomeHeader.Height - 1);
            };

            Label lblHeroTitle = new Label
            {
                Text = "✨ Discover GrandStay Luxury Cambodia",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 45, 80),
                Location = new Point(28, 16),
                AutoSize = true,
                UseMnemonic = false
            };

            Label lblHeroSub = new Label
            {
                Text = "Handpicked riverfront suites, Angkor heritage villas, and oceanfront retreats across 6 Cambodian provinces.",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(90, 105, 125),
                Location = new Point(30, 62),
                AutoSize = true,
                UseMnemonic = false
            };

            Label lblTrustBar = new Label
            {
                Text = "✓ Best Rate Guarantee    •    ⚡ Instant Room Availability    •    📱 ABA KHQR & Card Checkout    •    🛎️ 24/7 Concierge",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 108, 176),
                Location = new Point(30, 96),
                AutoSize = true,
                UseMnemonic = false
            };

            pnlWelcomeHeader.Controls.Add(lblHeroTitle);
            pnlWelcomeHeader.Controls.Add(lblHeroSub);
            pnlWelcomeHeader.Controls.Add(lblTrustBar);

            // Scrollable Body inside Welcome View
            pnlWelcomeBody = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true,
                Padding = new Padding(28, 18, 28, 20)
            };

            // 1. 3-Step Quick Guide Row (TableLayoutPanel guarantees 1 clean row)
            tlpGuideRow = new TableLayoutPanel
            {
                Location = new Point(28, 18),
                Size = new Size(980, 118),
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            tlpGuideRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            tlpGuideRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            tlpGuideRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334f));
            tlpGuideRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            tlpGuideRow.Controls.Add(CreateGuideStepCard("1. Destination & Dates", "Pick a province or browse all stays with your dates."), 0, 0);
            tlpGuideRow.Controls.Add(CreateGuideStepCard("2. Guest Capacity", "Set adults & children above to match room capacity."), 1, 0);
            tlpGuideRow.Controls.Add(CreateGuideStepCard("3. Book & Confirm", "Reserve instantly via ABA KHQR, Card, or Pay at Hotel.", isLastCol: true), 2, 0);

            // 2. Section Heading
            lblFeaturedTitle = new Label
            {
                Text = "🌍 Featured Destinations — Click any province to search available rooms",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 45, 80),
                Location = new Point(28, 152),
                AutoSize = true,
                UseMnemonic = false
            };

            // 3. 6 Interactive Destination Cards Grid (3 cols x 2 rows)
            tlpDestGrid = new TableLayoutPanel
            {
                Location = new Point(28, 190),
                Size = new Size(980, 290),
                ColumnCount = 3,
                RowCount = 2,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            tlpDestGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            tlpDestGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            tlpDestGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334f));
            tlpDestGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tlpDestGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            PopulateDestinationCards();

            // 4. Quick Action Callout
            pnlQuickCta = new Panel
            {
                Location = new Point(28, 496),
                Size = new Size(980, 68),
                BackColor = Color.FromArgb(245, 248, 253)
            };
            pnlQuickCta.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(220, 230, 242), 1f);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlQuickCta.Width - 1, pnlQuickCta.Height - 1);
            };

            Label lblCtaText = new Label
            {
                Text = "Not sure where to travel yet? Compare all available luxury rooms across Cambodia.",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(55, 70, 90),
                Location = new Point(18, 21),
                AutoSize = true,
                UseMnemonic = false
            };

            Button btnBrowseAll = new Button
            {
                Text = "🔍 View All Available Rooms",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(23, 45, 80),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                AutoSize = true,
                MinimumSize = new Size(280, 44),
                Padding = new Padding(18, 6, 18, 6),
                UseMnemonic = false
            };
            btnBrowseAll.FlatAppearance.BorderSize = 0;
            btnBrowseAll.Location = new Point(pnlQuickCta.Width - btnBrowseAll.PreferredSize.Width - 18, 12);
            btnBrowseAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowseAll.Click += (s, e) =>
            {
                cmbDestination.SelectedIndex = 0;
                ExecuteRoomSearch();
            };

            pnlQuickCta.Controls.Add(lblCtaText);
            pnlQuickCta.Controls.Add(btnBrowseAll);
            pnlQuickCta.Tag = "QuickCta";

            // 5. Informative Bottom Section: Guest Perks & Resort Info
            lblPerksTitle = new Label
            {
                Text = "💎 Included Guest Privileges & Hotel Information",
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 45, 80),
                Location = new Point(28, 580),
                AutoSize = true,
                UseMnemonic = false
            };

            tlpPerksRow = new TableLayoutPanel
            {
                Location = new Point(28, 616),
                Size = new Size(980, 114),
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            tlpPerksRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            tlpPerksRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            tlpPerksRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334f));
            tlpPerksRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            tlpPerksRow.Controls.Add(CreateGuideStepCard("🥐 Complimentary Breakfast", "Daily Khmer & international breakfast included in all suites.", isAccent: true), 0, 0);
            tlpPerksRow.Controls.Add(CreateGuideStepCard("🔄 Free 24h Cancellation", "Modify or cancel reservations anytime 24 hours prior.", isAccent: true), 1, 0);
            tlpPerksRow.Controls.Add(CreateGuideStepCard("📶 Resort Wi-Fi & Pool", "Dedicated fiber Wi-Fi, infinity pool & spa access included.", isAccent: true, isLastCol: true), 2, 0);

            pnlHotelInfoStrip = new Panel
            {
                Location = new Point(28, 744),
                Size = new Size(980, 56),
                BackColor = Color.FromArgb(23, 45, 80)
            };

            Label lblInfoStrip = new Label
            {
                Text = "🕒 Check-In: 2:00 PM  •  Check-Out: 12:00 PM     |     💳 ABA KHQR, Visa/Mastercard & Cash     |     📞 24/7 Concierge: +855 23 888 999",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false
            };
            pnlHotelInfoStrip.Controls.Add(lblInfoStrip);

            pnlWelcomeBody.Controls.Add(tlpGuideRow);
            pnlWelcomeBody.Controls.Add(lblFeaturedTitle);
            pnlWelcomeBody.Controls.Add(tlpDestGrid);
            pnlWelcomeBody.Controls.Add(pnlQuickCta);
            pnlWelcomeBody.Controls.Add(lblPerksTitle);
            pnlWelcomeBody.Controls.Add(tlpPerksRow);
            pnlWelcomeBody.Controls.Add(pnlHotelInfoStrip);

            pnlWelcomeView.Controls.Add(pnlWelcomeBody);
            pnlWelcomeView.Controls.Add(pnlWelcomeHeader);
        }

        private Panel CreateGuideStepCard(string title, string description, bool isAccent = false, bool isLastCol = false)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = isAccent ? Color.FromArgb(250, 251, 255) : Color.FromArgb(248, 250, 254),
                Margin = new Padding(0, 0, isLastCol ? 0 : 14, 0),
                Padding = new Padding(16, 12, 16, 12)
            };
            card.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(220, 230, 242), 1.5f);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 45, 80),
                Dock = DockStyle.Top,
                Height = 32,
                UseMnemonic = false
            };

            Label lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 9.8F, FontStyle.Regular),
                ForeColor = Color.FromArgb(80, 92, 110),
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 4, 0, 0),
                UseMnemonic = false
            };

            card.Controls.Add(lblDesc);
            card.Controls.Add(lblTitle);
            return card;
        }

        private void PopulateDestinationCards()
        {
            tlpDestGrid.Controls.Clear();

            var allRooms = DatabaseHelper.GetRooms();
            if (allRooms.Count == 0) allRooms = DatabaseHelper.GetFallbackRooms();

            var destinations = new[]
            {
                ("Phnom Penh", "🏙️ Phnom Penh", "Riverfront Capital & Royal Palace"),
                ("Siem Reap", "🏛️ Siem Reap", "Angkor Temples & Garden Villas"),
                ("Sihanoukville", "🏖️ Sihanoukville", "Turquoise Coast & Sunset Beaches"),
                ("Kampot", "⛰️ Kampot", "Bokor Mountain & Riverside Calm"),
                ("Battambang", "🏡 Battambang", "Colonial Charm & Countryside"),
                ("Kep", "🌊 Kep", "Oceanfront Villas & Crab Market")
            };

            for (int i = 0; i < destinations.Length; i++)
            {
                var (destKey, destLabel, tagline) = destinations[i];
                var matching = allRooms
                    .Where(r => r.Destination.Equals(destKey, StringComparison.OrdinalIgnoreCase) &&
                                r.Status.Equals("Available", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                decimal minPrice = matching.Count > 0 ? matching.Min(r => r.PricePerNight) : 95m;
                string infoText = matching.Count > 0
                    ? $"{matching.Count} {(matching.Count == 1 ? "room" : "rooms")}  •  From ${minPrice:F0}/night"
                    : $"Luxury Suites  •  From ${minPrice:F0}/night";

                Panel card = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.White,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0, 0, (i % 3 == 2) ? 0 : 14, 12)
                };
                card.Paint += (s, e) =>
                {
                    using var pen = new Pen(Color.FromArgb(215, 224, 238), 1.5f);
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                    using var barBrush = new SolidBrush(Color.FromArgb(23, 45, 80));
                    e.Graphics.FillRectangle(barBrush, 0, 0, 6, card.Height);
                };

                Label lblName = new Label
                {
                    Text = destLabel,
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(23, 45, 80),
                    Location = new Point(16, 12),
                    Size = new Size(270, 36),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Cursor = Cursors.Hand,
                    UseMnemonic = false
                };

                Label lblTag = new Label
                {
                    Text = tagline,
                    Font = new Font("Segoe UI", 9.8F, FontStyle.Regular),
                    ForeColor = Color.DimGray,
                    Location = new Point(16, 48),
                    Size = new Size(270, 28),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    Cursor = Cursors.Hand,
                    UseMnemonic = false
                };

                Label lblMeta = new Label
                {
                    Text = infoText,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(43, 108, 176),
                    Location = new Point(16, card.Height - 38),
                    Size = new Size(175, 28),
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                    Cursor = Cursors.Hand,
                    UseMnemonic = false
                };

                Label lblGo = new Label
                {
                    Text = "Explore →",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(212, 150, 13),
                    Location = new Point(195, card.Height - 38),
                    Size = new Size(92, 28),
                    TextAlign = ContentAlignment.MiddleRight,
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                    Cursor = Cursors.Hand,
                    UseMnemonic = false
                };

                void TriggerProvinceSearch(object? sender, EventArgs e)
                {
                    ClosePopups();
                    cmbDestination.Text = destKey;
                    ExecuteRoomSearch();
                }

                void OnCardHoverEnter(object? sender, EventArgs e) => card.BackColor = Color.FromArgb(243, 247, 255);
                void OnCardHoverLeave(object? sender, EventArgs e) => card.BackColor = Color.White;

                card.Click += TriggerProvinceSearch;
                card.MouseEnter += OnCardHoverEnter;
                card.MouseLeave += OnCardHoverLeave;

                foreach (Control child in new Control[] { lblName, lblTag, lblMeta, lblGo })
                {
                    child.Click += TriggerProvinceSearch;
                    child.MouseEnter += OnCardHoverEnter;
                    child.MouseLeave += OnCardHoverLeave;
                    card.Controls.Add(child);
                }

                tlpDestGrid.Controls.Add(card, i % 3, i / 3);
            }
        }

        private void BuildResultsView()
        {
            pnlResultsView = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Visible = false
            };

            // Top Results Header Bar
            pnlResultsHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 86,
                BackColor = Color.FromArgb(245, 248, 253),
                Padding = new Padding(24, 12, 24, 10)
            };
            pnlResultsHeader.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(225, 232, 242), 1.5f);
                e.Graphics.DrawLine(pen, 0, pnlResultsHeader.Height - 1, pnlResultsHeader.Width, pnlResultsHeader.Height - 1);
            };

            lblResultsTitle = new Label
            {
                Text = "Available Rooms",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 45, 80),
                Location = new Point(22, 12),
                Size = new Size(420, 30),
                AutoEllipsis = true,
                UseMnemonic = false
            };

            lblResultsSubtitle = new Label
            {
                Text = "Select a suite below to continue to booking.",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(43, 108, 176),
                Location = new Point(22, 46),
                Size = new Size(420, 24),
                AutoEllipsis = true,
                UseMnemonic = false
            };

            btnBackOverview = new Button
            {
                Text = "← Overview",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 45, 80),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Size = new Size(126, 36),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(pnlResultsHeader.Width - 148, 24)
            };
            btnBackOverview.FlatAppearance.BorderColor = Color.FromArgb(200, 212, 228);
            btnBackOverview.Click += (s, e) => ShowWelcomeDashboard();

            cmbSortResults = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Size = new Size(255, 34),
                DropDownWidth = 265,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(pnlResultsHeader.Width - 415, 25)
            };
            cmbSortResults.Items.AddRange(new object[]
            {
                "Sort: Price Low → High",
                "Sort: Price High → Low",
                "Sort: Capacity High → Low"
            });
            cmbSortResults.SelectedIndex = 0;
            cmbSortResults.SelectedIndexChanged += (s, e) => RenderSearchResultCards();

            cmbTypeFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Size = new Size(165, 34),
                DropDownWidth = 175,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(pnlResultsHeader.Width - 592, 25)
            };
            cmbTypeFilter.Items.AddRange(new object[]
            {
                "All Room Types",
                "Standard",
                "Deluxe",
                "Suite",
                "Executive",
                "Presidential",
                "Villa"
            });
            cmbTypeFilter.SelectedIndex = 0;
            cmbTypeFilter.SelectedIndexChanged += (s, e) => RenderSearchResultCards();

            pnlResultsHeader.Controls.Add(lblResultsTitle);
            pnlResultsHeader.Controls.Add(lblResultsSubtitle);
            pnlResultsHeader.Controls.Add(cmbTypeFilter);
            pnlResultsHeader.Controls.Add(cmbSortResults);
            pnlResultsHeader.Controls.Add(btnBackOverview);

            // Scrollable Results List
            flpSearchResults = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(22, 16, 22, 20)
            };

            pnlResultsView.Controls.Add(flpSearchResults);
            pnlResultsView.Controls.Add(pnlResultsHeader);
        }

        private void ShowWelcomeDashboard()
        {
            if (pnlWelcomeView == null || pnlResultsView == null) return;
            PopulateDestinationCards();
            pnlResultsView.Visible = false;
            pnlWelcomeView.Visible = true;
            ResizePanel3Contents();
        }

        private void ExecuteRoomSearch()
        {
            ClosePopups();

            string rawDest = cmbDestination.Text.Trim();
            bool isAllDest = string.IsNullOrWhiteSpace(rawDest)
                || rawDest.Equals("Select Location", StringComparison.OrdinalIgnoreCase)
                || rawDest.Equals("All Destinations", StringComparison.OrdinalIgnoreCase);

            _lastSearchDestination = isAllDest ? "All Destinations" : rawDest;

            DateTime? queryIn = null;
            DateTime? queryOut = null;

            if (customCalendar != null && customCalendar.HasRange)
            {
                _lastSearchCheckIn = customCalendar.CheckInDate;
                _lastSearchCheckOut = customCalendar.CheckOutDate;
                _lastSearchNights = customCalendar.TotalNights;
                queryIn = _lastSearchCheckIn;
                queryOut = _lastSearchCheckOut;
            }
            else if (customCalendar != null && customCalendar.HasCheckIn)
            {
                _lastSearchCheckIn = customCalendar.CheckInDate;
                _lastSearchCheckOut = customCalendar.CheckInDate.AddDays(1);
                _lastSearchNights = 1;
                queryIn = _lastSearchCheckIn;
                queryOut = _lastSearchCheckOut;
            }
            else
            {
                _lastSearchCheckIn = DateTime.Today;
                _lastSearchCheckOut = DateTime.Today.AddDays(1);
                _lastSearchNights = 1;
            }

            _currentResults = DatabaseHelper.SearchAvailableRooms(
                isAllDest ? "" : _lastSearchDestination,
                queryIn,
                queryOut,
                adults,
                children);

            pnlWelcomeView.Visible = false;
            pnlResultsView.Visible = true;

            RenderSearchResultCards();
            ResizePanel3Contents();
        }

        private void RenderSearchResultCards()
        {
            if (flpSearchResults == null) return;

            string selectedType = cmbTypeFilter?.SelectedItem?.ToString() ?? "All Room Types";
            var sorted = new List<RoomItem>(_currentResults);

            if (!string.IsNullOrEmpty(selectedType) && selectedType != "All Room Types")
            {
                sorted = sorted
                    .Where(r => r.RoomType.Equals(selectedType, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            switch (cmbSortResults.SelectedIndex)
            {
                case 1:
                    sorted = sorted.OrderByDescending(r => r.PricePerNight).ToList();
                    break;
                case 2:
                    sorted = sorted.OrderByDescending(r => r.MaxAdults + r.MaxChildren).ThenBy(r => r.PricePerNight).ToList();
                    break;
                default:
                    sorted = sorted.OrderBy(r => r.PricePerNight).ToList();
                    break;
            }

            string locHeader = _lastSearchDestination == "All Destinations"
                ? "Across Cambodia"
                : $"in {_lastSearchDestination}";

            lblResultsTitle.Text = $"🛏️ {sorted.Count} Available {(sorted.Count == 1 ? "Room" : "Rooms")} {locHeader}";

            string guestLabel = adults == 1 ? "1 Adult" : $"{adults} Adults";
            if (children > 0) guestLabel += children == 1 ? ", 1 Child" : $", {children} Children";
            string nightLabel = _lastSearchNights == 1 ? "1 night" : $"{_lastSearchNights} nights";
            string dateLabel = customCalendar != null && (customCalendar.HasRange || customCalendar.HasCheckIn)
                ? $"{_lastSearchCheckIn:ddd, MMM dd} → {_lastSearchCheckOut:ddd, MMM dd} ({nightLabel})"
                : $"Flexible Dates (Default: {_lastSearchCheckIn:MMM dd} → {_lastSearchCheckOut:MMM dd}, 1 night)";

            lblResultsSubtitle.Text = $"📅 {dateLabel}   •   👥 {guestLabel}";

            flpSearchResults.SuspendLayout();
            flpSearchResults.Controls.Clear();

            int cardWidth = Math.Max(520, panel3.ClientSize.Width - 68);

            if (sorted.Count == 0)
            {
                Panel emptyCard = new Panel
                {
                    Size = new Size(cardWidth, 230),
                    BackColor = Color.FromArgb(248, 250, 254),
                    Margin = new Padding(0, 8, 0, 12)
                };
                emptyCard.Paint += (s, e) =>
                {
                    using var pen = new Pen(Color.FromArgb(215, 224, 238), 1.5f);
                    e.Graphics.DrawRectangle(pen, 0, 0, emptyCard.Width - 1, emptyCard.Height - 1);
                };

                Label lblEmptyTitle = new Label
                {
                    Text = "😔 No rooms matched those exact filters",
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(23, 45, 80),
                    Location = new Point(28, 36),
                    AutoSize = true
                };

                Label lblEmptyDesc = new Label
                {
                    Text = $"No available rooms were found {locHeader} matching {guestLabel} on your selected dates.\nTry choosing 'All Destinations' or adjusting guest capacity.",
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                    ForeColor = Color.DimGray,
                    Location = new Point(28, 76),
                    Size = new Size(cardWidth - 56, 52)
                };

                Button btnResetSearch = new Button
                {
                    Text = "🔍 Show All Available Rooms",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(23, 45, 80),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Location = new Point(28, 146),
                    Size = new Size(245, 44)
                };
                btnResetSearch.FlatAppearance.BorderSize = 0;
                btnResetSearch.Click += (s, e) =>
                {
                    cmbDestination.SelectedIndex = 0;
                    if (cmbTypeFilter != null) cmbTypeFilter.SelectedIndex = 0;
                    adults = 1;
                    children = 0;
                    UpdateCounts();
                    ExecuteRoomSearch();
                };

                emptyCard.Controls.Add(lblEmptyTitle);
                emptyCard.Controls.Add(lblEmptyDesc);
                emptyCard.Controls.Add(btnResetSearch);
                flpSearchResults.Controls.Add(emptyCard);
            }
            else
            {
                foreach (var room in sorted)
                {
                    flpSearchResults.Controls.Add(CreateSearchRoomCard(room, cardWidth));
                }
            }

            flpSearchResults.ResumeLayout();
        }

        private Panel CreateSearchRoomCard(RoomItem room, int cardWidth)
        {
            Panel card = new Panel
            {
                Size = new Size(cardWidth, 166),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 14)
            };
            card.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(215, 224, 238), 1.5f);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                using var barBrush = new SolidBrush(Color.FromArgb(23, 45, 80));
                e.Graphics.FillRectangle(barBrush, 0, 0, 6, card.Height);
            };

            // Right Pricing & Action Column
            Panel pnlRightCol = new Panel
            {
                Dock = DockStyle.Right,
                Width = 230,
                BackColor = Color.FromArgb(249, 251, 254),
                Padding = new Padding(14)
            };
            pnlRightCol.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(230, 236, 245), 1f);
                e.Graphics.DrawLine(pen, 0, 14, 0, pnlRightCol.Height - 14);
            };

            FlowLayoutPanel flpPriceRow = new FlowLayoutPanel
            {
                Location = new Point(14, 16),
                Size = new Size(204, 38),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };

            Label lblPrice = new Label
            {
                Text = $"${room.PricePerNight:F0}",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 45, 80),
                AutoSize = true,
                Margin = new Padding(0),
                UseMnemonic = false
            };

            Label lblPerNight = new Label
            {
                Text = " / night",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.DimGray,
                AutoSize = true,
                Padding = new Padding(2, 9, 0, 0),
                Margin = new Padding(0),
                UseMnemonic = false
            };

            flpPriceRow.Controls.Add(lblPrice);
            flpPriceRow.Controls.Add(lblPerNight);

            decimal stayTotal = room.PricePerNight * _lastSearchNights;
            string nightWord = _lastSearchNights == 1 ? "1 night" : $"{_lastSearchNights} nights";
            Label lblEstTotal = new Label
            {
                Text = $"${stayTotal:N0} est. ({nightWord})",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 108, 176),
                Location = new Point(16, 60),
                Size = new Size(198, 22),
                UseMnemonic = false
            };

            Button btnBookNow = new Button
            {
                Text = "Book Now →",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(23, 45, 80),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = new Point(16, 104),
                Size = new Size(196, 42)
            };
            btnBookNow.FlatAppearance.BorderSize = 0;
            btnBookNow.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 65, 110);
            btnBookNow.Click += (s, e) =>
            {
                using var checkout = new BookingCheckoutForm(
                    room,
                    _lastSearchCheckIn,
                    _lastSearchCheckOut,
                    adults,
                    children);
                if (checkout.ShowDialog(this) == DialogResult.OK)
                {
                    ExecuteRoomSearch();
                }
            };

            pnlRightCol.Controls.Add(flpPriceRow);
            pnlRightCol.Controls.Add(lblEstTotal);
            pnlRightCol.Controls.Add(btnBookNow);

            // Left Info Section (Dock Fill so child controls anchor/resize cleanly)
            Panel pnlLeftInfo = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(12, 12, 14, 12)
            };

            int infoWidth = Math.Max(280, cardWidth - 250);

            Label lblCode = new Label
            {
                Text = room.RoomNumber,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(244, 208, 63),
                BackColor = Color.FromArgb(23, 45, 80),
                Location = new Point(20, 16),
                AutoSize = true,
                Padding = new Padding(8, 3, 8, 3)
            };

            Label lblLocationTag = new Label
            {
                Text = $"📍 {room.Destination}   •   🏷️ {room.RoomType}",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(212, 140, 15),
                Location = new Point(108, 18),
                Size = new Size(Math.Max(200, infoWidth - 210), 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblAvailBadge = new Label
            {
                Text = "● Available",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 132, 73),
                BackColor = Color.FromArgb(232, 248, 240),
                Location = new Point(Math.Max(310, infoWidth - 95), 16),
                AutoSize = true,
                Padding = new Padding(7, 3, 7, 3),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblRoomTitle = new Label
            {
                Text = room.RoomName,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 45, 80),
                Location = new Point(20, 48),
                Size = new Size(infoWidth, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            string capText = $"👥 Up to {room.MaxAdults} {(room.MaxAdults == 1 ? "Adult" : "Adults")}";
            if (room.MaxChildren > 0)
            {
                capText += $", {room.MaxChildren} {(room.MaxChildren == 1 ? "Child" : "Children")}";
            }

            Label lblMetaSpecs = new Label
            {
                Text = $"{capText}    |    ✨ {room.Amenities}",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(65, 80, 100),
                Location = new Point(20, 84),
                Size = new Size(infoWidth, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                UseMnemonic = false
            };

            Label lblDesc = new Label
            {
                Text = string.IsNullOrWhiteSpace(room.Description)
                    ? $"Experience a serene luxury stay in {room.Destination} with full GrandStay hospitality."
                    : room.Description,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.DimGray,
                Location = new Point(20, 112),
                Size = new Size(infoWidth, 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                UseMnemonic = false
            };

            pnlLeftInfo.Controls.Add(lblCode);
            pnlLeftInfo.Controls.Add(lblLocationTag);
            pnlLeftInfo.Controls.Add(lblAvailBadge);
            pnlLeftInfo.Controls.Add(lblRoomTitle);
            pnlLeftInfo.Controls.Add(lblMetaSpecs);
            pnlLeftInfo.Controls.Add(lblDesc);

            // Dock.Fill must be added BEFORE Dock.Right in WinForms docking order
            card.Controls.Add(pnlLeftInfo);
            card.Controls.Add(pnlRightCol);

            return card;
        }

        private void ResizePanel3Contents()
        {
            if (panel3 == null || panel3.ClientSize.Width <= 100) return;

            int innerWidth = Math.Max(520, panel3.ClientSize.Width - 56);

            if (pnlWelcomeView != null && pnlWelcomeView.Visible)
            {
                int availH = pnlWelcomeBody != null ? Math.Max(580, pnlWelcomeBody.ClientSize.Height) : 640;

                int guideH = Math.Clamp((int)(availH * 0.175), 114, 150);
                int destH = Math.Clamp((int)(availH * 0.425), 280, 380);
                int ctaH = Math.Clamp((int)(availH * 0.095), 64, 76);
                int perksH = Math.Clamp((int)(availH * 0.165), 110, 145);
                int infoH = Math.Clamp((int)(availH * 0.08), 54, 66);

                if (tlpGuideRow != null)
                {
                    tlpGuideRow.Location = new Point(28, 18);
                    tlpGuideRow.Size = new Size(innerWidth, guideH);
                }

                if (lblFeaturedTitle != null && tlpGuideRow != null)
                {
                    lblFeaturedTitle.Location = new Point(28, tlpGuideRow.Bottom + 16);
                }

                if (tlpDestGrid != null && lblFeaturedTitle != null)
                {
                    tlpDestGrid.Location = new Point(28, lblFeaturedTitle.Bottom + 10);
                    tlpDestGrid.Size = new Size(innerWidth, destH);
                }

                if (pnlQuickCta != null && tlpDestGrid != null)
                {
                    pnlQuickCta.Location = new Point(28, tlpDestGrid.Bottom + 12);
                    pnlQuickCta.Size = new Size(innerWidth, ctaH);
                    foreach (Control c in pnlQuickCta.Controls)
                    {
                        if (c is Button btn)
                        {
                            btn.Top = Math.Max(8, (ctaH - btn.Height) / 2);
                            btn.Left = innerWidth - btn.Width - 18;
                        }
                        else if (c is Label lbl)
                        {
                            lbl.Top = Math.Max(10, (ctaH - lbl.Height) / 2);
                        }
                    }
                }

                if (lblPerksTitle != null && pnlQuickCta != null)
                {
                    lblPerksTitle.Location = new Point(28, pnlQuickCta.Bottom + 18);
                }

                if (tlpPerksRow != null && lblPerksTitle != null)
                {
                    tlpPerksRow.Location = new Point(28, lblPerksTitle.Bottom + 10);
                    tlpPerksRow.Size = new Size(innerWidth, perksH);
                }

                if (pnlHotelInfoStrip != null && tlpPerksRow != null)
                {
                    pnlHotelInfoStrip.Location = new Point(28, tlpPerksRow.Bottom + 14);
                    pnlHotelInfoStrip.Size = new Size(innerWidth, infoH);
                }
            }

            if (pnlResultsView != null && pnlResultsView.Visible && flpSearchResults != null)
            {
                if (pnlResultsHeader != null && lblResultsTitle != null && lblResultsSubtitle != null)
                {
                    int textW = Math.Max(200, pnlResultsHeader.Width - 620);
                    lblResultsTitle.Width = textW;
                    lblResultsSubtitle.Width = textW;
                }

                int cardWidth = Math.Max(520, panel3.ClientSize.Width - 68);
                foreach (Control c in flpSearchResults.Controls)
                {
                    c.Width = cardWidth;
                }
            }
        }

        private void InitializeDbStatusIndicator()
        {
            lblDbStatus = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Padding = new Padding(10, 4, 10, 4),
                Cursor = Cursors.Hand,
                Top = 7,
                UseMnemonic = false
            };
            lblDbStatus.Click += (s, e) =>
            {
                if (!DatabaseHelper.IsConnected)
                {
                    DatabaseHelper.InitializeDatabase();
                    RefreshDbStatusIndicator();
                    PopulateDestinationCards();
                }

                string msg = DatabaseHelper.IsConnected
                    ? $"MySQL Database is ONLINE.\n\nServer: {DatabaseHelper.ServerHost}\nPort: {DatabaseHelper.ActivePort}\nDatabase: {DatabaseHelper.DatabaseName}"
                    : $"MySQL Database is currently OFFLINE (Demo Mode).\n\nEnsure MySQL/XAMPP is running on port 3307 or 3306, then click this badge again to reconnect.";

                MessageBox.Show(msg, "Database Connection Status", MessageBoxButtons.OK,
                    DatabaseHelper.IsConnected ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            };
            this.Controls.Add(lblDbStatus);
            lblDbStatus.BringToFront();
            RefreshDbStatusIndicator();
        }

        private void RefreshDbStatusIndicator()
        {
            if (lblDbStatus == null) return;
            if (DatabaseHelper.IsConnected)
            {
                lblDbStatus.Text = $"● DB Online ({DatabaseHelper.DatabaseName}:{DatabaseHelper.ActivePort})";
                lblDbStatus.ForeColor = Color.FromArgb(22, 130, 70);
                lblDbStatus.BackColor = Color.FromArgb(232, 248, 240);
            }
            else
            {
                lblDbStatus.Text = "● Offline Demo Mode (Click to Retry)";
                lblDbStatus.ForeColor = Color.FromArgb(165, 95, 10);
                lblDbStatus.BackColor = Color.FromArgb(254, 243, 215);
            }
            PositionDbStatusPill();
        }

        private void PositionDbStatusPill()
        {
            if (lblDbStatus == null || pictureBox_min == null) return;
            lblDbStatus.Left = Math.Max(380, pictureBox_min.Left - lblDbStatus.Width - 18);
            lblDbStatus.Top = 6;
        }

        private void lblUserGreeting_Click(object? sender, EventArgs e)
        {
            if (!SessionManager.IsLoggedIn) return;
            using var profileForm = new ProfileForm();
            profileForm.ShowDialog(this);
        }

        #endregion

        #region Navigation & Authentication Event Handlers

        private void UpdateUserSessionUI()
        {
            if (SessionManager.IsLoggedIn)
            {
                btnSignIn.Visible = false;
                pnlUserSession.Visible = true;
                lblUserGreeting.Text = $"👤 {SessionManager.CurrentUserName}";

                if (SessionManager.CurrentUserRole == "Admin")
                {
                    btnAdminPortal.Visible = true;
                    btnAdminPortal.Text = "📊 Open Dashboard";
                }
                else
                {
                    btnAdminPortal.Visible = false;
                }
            }
            else
            {
                btnAdminPortal.Text = "🔒 Admin Portal";
                btnAdminPortal.Visible = true;
                btnSignIn.Visible = true;
                pnlUserSession.Visible = false;
            }

            CenterNavbarControls();
        }

        private void PerformResponsiveLayout()
        {
            if (this.ClientSize.Width <= 0 || this.ClientSize.Height <= 0) return;

            this.SuspendLayout();

            // 1. Maintain clean placement for top title bar controls
            int topBtnY = 3;
            pictureBox_close.Location = new Point(this.ClientSize.Width - 46, topBtnY);
            pictureBox_max.Location = new Point(this.ClientSize.Width - 90, topBtnY);
            pictureBox_min.Location = new Point(this.ClientSize.Width - 134, topBtnY);
            PositionDbStatusPill();

            // 2. Adjust Navbar panel1 width and vertically center navigation items
            panel1.Location = new Point(0, 43);
            panel1.Width = this.ClientSize.Width;
            panel1.Height = 74;
            CenterNavbarControls();

            // 3. Center Search Container (panel2) horizontally
            int searchTop = panel1.Bottom + 22;
            panel2.Top = searchTop;
            panel2.Size = new Size(1475, 146);
            if (this.ClientSize.Width >= panel2.Width + 40)
            {
                panel2.Left = (this.ClientSize.Width - panel2.Width) / 2;
            }
            else
            {
                panel2.Left = Math.Max(10, (this.ClientSize.Width - panel2.Width) / 2);
            }
            ApplyRoundedCorners(panel2, 20);

            // 4. Update dropdown / calendar position if open
            if (pnlPopup != null && pnlPopup.Visible) UpdatePopupPosition();
            if (customCalendar != null && customCalendar.Visible) UpdateCalendarPosition();

            // 5. Main content area: pictureBox1 (Hero Visual) & panel3 (Room Cards Container)
            int contentTop = panel2.Bottom + 22;
            int contentHeight = Math.Max(260, this.ClientSize.Height - contentTop - 25);
            int marginX = 30;
            int gap = 20;
            int availableWidth = this.ClientSize.Width - (marginX * 2);

            if (availableWidth > 650)
            {
                // Responsive side-by-side layout
                int picWidth = Math.Clamp((int)(availableWidth * 0.42), 420, 840);
                int panel3Width = availableWidth - picWidth - gap;

                pictureBox1.Location = new Point(marginX, contentTop);
                pictureBox1.Size = new Size(picWidth, contentHeight);
                pictureBox1.Visible = true;

                panel3.Location = new Point(pictureBox1.Right + gap, contentTop);
                panel3.Size = new Size(panel3Width, contentHeight);
            }
            else
            {
                // Narrow screen fallback
                panel3.Location = new Point(marginX, contentTop);
                panel3.Size = new Size(availableWidth, contentHeight);
            }

            ApplyRoundedCorners(panel3, 20);
            ResizePanel3Contents();

            this.ResumeLayout();
        }

        private void CenterNavbarControls()
        {
            if (panel1 == null) return;
            int h = panel1.ClientSize.Height;

            if (pictureBox6 != null)
            {
                pictureBox6.Top = Math.Max(0, (h - pictureBox6.Height) / 2);
            }

            if (flpNavLeft != null)
            {
                flpNavLeft.Top = Math.Max(0, (h - flpNavLeft.Height) / 2);
            }

            if (flpNavRight != null)
            {
                flpNavRight.Top = Math.Max(0, (h - flpNavRight.Height) / 2);
                flpNavRight.Left = Math.Max(flpNavLeft != null ? flpNavLeft.Right + 15 : 0, panel1.ClientSize.Width - flpNavRight.Width - 25);
            }
        }

        private void btnNavHome_Click(object sender, EventArgs e)
        {
            ShowWelcomeDashboard();
        }

        private void btnNavRooms_Click(object sender, EventArgs e)
        {
            using var roomsForm = new RoomsForm();
            roomsForm.ShowDialog(this);
        }

        private void btnNavMyBookings_Click(object sender, EventArgs e)
        {
            using var bookingsForm = new MyBookingsForm();
            bookingsForm.ShowDialog(this);
        }

        private void btnNavAbout_Click(object sender, EventArgs e)
        {
            using var aboutForm = new AboutForm();
            aboutForm.ShowDialog(this);
        }

        private void btnNavContact_Click(object sender, EventArgs e)
        {
            using var contactForm = new ContactForm();
            contactForm.ShowDialog(this);
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            using var authForm = new AuthForm(initialTab: 0);
            authForm.ShowDialog(this);
        }

        private void btnAdminPortal_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "The Admin Dashboard is currently under further development and temporarily unavailable.\n\nPlease check back in a future update.",
                "Under Further Development",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to sign out?",
                "Sign Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SessionManager.Logout();
            }
        }

        #endregion
    }
}
