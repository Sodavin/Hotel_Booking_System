using System.ComponentModel;

namespace Hotel_Booking_System
{
    partial class BookingCheckoutForm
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
            pnlRoomSummary = new Panel();
            lblRoomBadge = new Label();
            lblRoomTitle = new Label();
            lblRoomMeta = new Label();
            lblRoomAmenities = new Label();
            lblCheckIn = new Label();
            dtpCheckIn = new DateTimePicker();
            lblCheckOut = new Label();
            dtpCheckOut = new DateTimePicker();
            lblGuestTitle = new Label();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            pnlPriceCard = new Panel();
            lblPriceHeader = new Label();
            lblBreakdownNights = new Label();
            lblBreakdownSubtotal = new Label();
            lblBreakdownTax = new Label();
            lblGrandTotal = new Label();
            lblPaymentHeader = new Label();
            rbKHQR = new RadioButton();
            rbCard = new RadioButton();
            rbCash = new RadioButton();
            pnlPaymentHint = new Panel();
            lblPaymentHint = new Label();
            btnCancel = new Button();
            btnConfirmBooking = new Button();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlRoomSummary.SuspendLayout();
            pnlPriceCard.SuspendLayout();
            pnlPaymentHint.SuspendLayout();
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
            pnlHeader.Size = new Size(820, 58);
            pnlHeader.TabIndex = 0;
            pnlHeader.MouseDown += pnlHeader_MouseDown;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(24, 15);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(275, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "🏨 Complete Your Reservation";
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
            btnClose.Location = new Point(766, 9);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(42, 40);
            btnClose.TabIndex = 1;
            btnClose.Text = "✕";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.White;
            pnlBody.Controls.Add(pnlRoomSummary);
            pnlBody.Controls.Add(lblCheckIn);
            pnlBody.Controls.Add(dtpCheckIn);
            pnlBody.Controls.Add(lblCheckOut);
            pnlBody.Controls.Add(dtpCheckOut);
            pnlBody.Controls.Add(lblGuestTitle);
            pnlBody.Controls.Add(lblFullName);
            pnlBody.Controls.Add(txtFullName);
            pnlBody.Controls.Add(lblEmail);
            pnlBody.Controls.Add(txtEmail);
            pnlBody.Controls.Add(lblPhone);
            pnlBody.Controls.Add(txtPhone);
            pnlBody.Controls.Add(pnlPriceCard);
            pnlBody.Controls.Add(lblPaymentHeader);
            pnlBody.Controls.Add(rbKHQR);
            pnlBody.Controls.Add(rbCard);
            pnlBody.Controls.Add(rbCash);
            pnlBody.Controls.Add(pnlPaymentHint);
            pnlBody.Controls.Add(btnCancel);
            pnlBody.Controls.Add(btnConfirmBooking);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 58);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(820, 672);
            pnlBody.TabIndex = 1;
            // 
            // pnlRoomSummary
            // 
            pnlRoomSummary.BackColor = Color.FromArgb(245, 248, 253);
            pnlRoomSummary.Controls.Add(lblRoomBadge);
            pnlRoomSummary.Controls.Add(lblRoomTitle);
            pnlRoomSummary.Controls.Add(lblRoomMeta);
            pnlRoomSummary.Controls.Add(lblRoomAmenities);
            pnlRoomSummary.Location = new Point(28, 20);
            pnlRoomSummary.Name = "pnlRoomSummary";
            pnlRoomSummary.Size = new Size(764, 118);
            pnlRoomSummary.TabIndex = 0;
            pnlRoomSummary.Paint += pnlCardBorder_Paint;
            // 
            // lblRoomBadge
            // 
            lblRoomBadge.AutoSize = true;
            lblRoomBadge.BackColor = Color.FromArgb(23, 45, 80);
            lblRoomBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoomBadge.ForeColor = Color.FromArgb(244, 208, 63);
            lblRoomBadge.Location = new Point(16, 14);
            lblRoomBadge.Name = "lblRoomBadge";
            lblRoomBadge.Padding = new Padding(8, 3, 8, 3);
            lblRoomBadge.Size = new Size(125, 25);
            lblRoomBadge.TabIndex = 0;
            lblRoomBadge.Text = "PP-101 • SUITE";
            // 
            // lblRoomTitle
            // 
            lblRoomTitle.AutoSize = true;
            lblRoomTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoomTitle.ForeColor = Color.FromArgb(23, 45, 80);
            lblRoomTitle.Location = new Point(16, 44);
            lblRoomTitle.Name = "lblRoomTitle";
            lblRoomTitle.Size = new Size(340, 30);
            lblRoomTitle.TabIndex = 1;
            lblRoomTitle.Text = "Premier Mekong Riverview Suite";
            // 
            // lblRoomMeta
            // 
            lblRoomMeta.AutoSize = true;
            lblRoomMeta.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoomMeta.ForeColor = Color.FromArgb(43, 108, 176);
            lblRoomMeta.Location = new Point(16, 76);
            lblRoomMeta.Name = "lblRoomMeta";
            lblRoomMeta.Size = new Size(250, 21);
            lblRoomMeta.TabIndex = 2;
            lblRoomMeta.Text = "📍 Phnom Penh  •  👥 1 Adult";
            // 
            // lblRoomAmenities
            // 
            lblRoomAmenities.AutoSize = true;
            lblRoomAmenities.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRoomAmenities.ForeColor = Color.DimGray;
            lblRoomAmenities.Location = new Point(16, 95);
            lblRoomAmenities.Name = "lblRoomAmenities";
            lblRoomAmenities.Size = new Size(350, 20);
            lblRoomAmenities.TabIndex = 3;
            lblRoomAmenities.Text = "✨ WiFi, Pool, AC, Balcony, River View";
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCheckIn.ForeColor = Color.FromArgb(23, 45, 80);
            lblCheckIn.Location = new Point(28, 154);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(118, 21);
            lblCheckIn.TabIndex = 1;
            lblCheckIn.Text = "Check-In Date:";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpCheckIn.Format = DateTimePickerFormat.Short;
            dtpCheckIn.Location = new Point(28, 178);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(210, 30);
            dtpCheckIn.TabIndex = 2;
            dtpCheckIn.ValueChanged += dtpDates_ValueChanged;
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCheckOut.ForeColor = Color.FromArgb(23, 45, 80);
            lblCheckOut.Location = new Point(256, 154);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(131, 21);
            lblCheckOut.TabIndex = 3;
            lblCheckOut.Text = "Check-Out Date:";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpCheckOut.Format = DateTimePickerFormat.Short;
            dtpCheckOut.Location = new Point(256, 178);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(210, 30);
            dtpCheckOut.TabIndex = 4;
            dtpCheckOut.ValueChanged += dtpDates_ValueChanged;
            // 
            // lblGuestTitle
            // 
            lblGuestTitle.AutoSize = true;
            lblGuestTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGuestTitle.ForeColor = Color.FromArgb(23, 45, 80);
            lblGuestTitle.Location = new Point(28, 224);
            lblGuestTitle.Name = "lblGuestTitle";
            lblGuestTitle.Size = new Size(165, 25);
            lblGuestTitle.TabIndex = 5;
            lblGuestTitle.Text = "Guest Information";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.FromArgb(60, 75, 95);
            lblFullName.Location = new Point(28, 256);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(99, 21);
            lblFullName.TabIndex = 6;
            lblFullName.Text = "Full Name: *";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullName.Location = new Point(28, 280);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "e.g. Sokha Vann";
            txtFullName.Size = new Size(438, 30);
            txtFullName.TabIndex = 7;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.FromArgb(60, 75, 95);
            lblEmail.Location = new Point(28, 322);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(129, 21);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email Address: *";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(28, 346);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "e.g. guest@example.com";
            txtEmail.Size = new Size(438, 30);
            txtEmail.TabIndex = 9;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhone.ForeColor = Color.FromArgb(60, 75, 95);
            lblPhone.Location = new Point(28, 388);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(134, 21);
            lblPhone.TabIndex = 10;
            lblPhone.Text = "Phone Number: *";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhone.Location = new Point(28, 412);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "e.g. +855 12 345 678";
            txtPhone.Size = new Size(438, 30);
            txtPhone.TabIndex = 11;
            // 
            // pnlPriceCard
            // 
            pnlPriceCard.BackColor = Color.FromArgb(248, 250, 253);
            pnlPriceCard.Controls.Add(lblPriceHeader);
            pnlPriceCard.Controls.Add(lblBreakdownNights);
            pnlPriceCard.Controls.Add(lblBreakdownSubtotal);
            pnlPriceCard.Controls.Add(lblBreakdownTax);
            pnlPriceCard.Controls.Add(lblGrandTotal);
            pnlPriceCard.Location = new Point(494, 154);
            pnlPriceCard.Name = "pnlPriceCard";
            pnlPriceCard.Size = new Size(298, 224);
            pnlPriceCard.TabIndex = 12;
            pnlPriceCard.Paint += pnlCardBorder_Paint;
            // 
            // lblPriceHeader
            // 
            lblPriceHeader.AutoSize = true;
            lblPriceHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPriceHeader.ForeColor = Color.FromArgb(23, 45, 80);
            lblPriceHeader.Location = new Point(18, 16);
            lblPriceHeader.Name = "lblPriceHeader";
            lblPriceHeader.Size = new Size(140, 25);
            lblPriceHeader.TabIndex = 0;
            lblPriceHeader.Text = "Price Summary";
            // 
            // lblBreakdownNights
            // 
            lblBreakdownNights.AutoSize = true;
            lblBreakdownNights.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBreakdownNights.ForeColor = Color.DimGray;
            lblBreakdownNights.Location = new Point(18, 54);
            lblBreakdownNights.Name = "lblBreakdownNights";
            lblBreakdownNights.Size = new Size(195, 21);
            lblBreakdownNights.TabIndex = 1;
            lblBreakdownNights.Text = "$185.00 × 1 night";
            // 
            // lblBreakdownSubtotal
            // 
            lblBreakdownSubtotal.AutoSize = true;
            lblBreakdownSubtotal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBreakdownSubtotal.ForeColor = Color.FromArgb(23, 45, 80);
            lblBreakdownSubtotal.Location = new Point(18, 84);
            lblBreakdownSubtotal.Name = "lblBreakdownSubtotal";
            lblBreakdownSubtotal.Size = new Size(165, 21);
            lblBreakdownSubtotal.TabIndex = 2;
            lblBreakdownSubtotal.Text = "Room Subtotal: $185.00";
            // 
            // lblBreakdownTax
            // 
            lblBreakdownTax.AutoSize = true;
            lblBreakdownTax.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBreakdownTax.ForeColor = Color.DimGray;
            lblBreakdownTax.Location = new Point(18, 114);
            lblBreakdownTax.Name = "lblBreakdownTax";
            lblBreakdownTax.Size = new Size(210, 21);
            lblBreakdownTax.TabIndex = 3;
            lblBreakdownTax.Text = "Taxes & Fees (10%): $18.50";
            // 
            // lblGrandTotal
            // 
            lblGrandTotal.AutoSize = true;
            lblGrandTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGrandTotal.ForeColor = Color.FromArgb(23, 45, 80);
            lblGrandTotal.Location = new Point(18, 162);
            lblGrandTotal.Name = "lblGrandTotal";
            lblGrandTotal.Size = new Size(185, 32);
            lblGrandTotal.TabIndex = 4;
            lblGrandTotal.Text = "Total: $203.50";
            // 
            // lblPaymentHeader
            // 
            lblPaymentHeader.AutoSize = true;
            lblPaymentHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentHeader.ForeColor = Color.FromArgb(23, 45, 80);
            lblPaymentHeader.Location = new Point(28, 460);
            lblPaymentHeader.Name = "lblPaymentHeader";
            lblPaymentHeader.Size = new Size(155, 25);
            lblPaymentHeader.TabIndex = 13;
            lblPaymentHeader.Text = "Payment Method";
            // 
            // rbKHQR
            // 
            rbKHQR.AutoSize = true;
            rbKHQR.Checked = true;
            rbKHQR.Cursor = Cursors.Hand;
            rbKHQR.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbKHQR.ForeColor = Color.FromArgb(23, 45, 80);
            rbKHQR.Location = new Point(28, 494);
            rbKHQR.Name = "rbKHQR";
            rbKHQR.Size = new Size(165, 27);
            rbKHQR.TabIndex = 14;
            rbKHQR.TabStop = true;
            rbKHQR.Text = "📱 ABA Pay / KHQR";
            rbKHQR.UseVisualStyleBackColor = true;
            rbKHQR.CheckedChanged += PaymentMethod_CheckedChanged;
            // 
            // rbCard
            // 
            rbCard.AutoSize = true;
            rbCard.Cursor = Cursors.Hand;
            rbCard.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbCard.ForeColor = Color.FromArgb(23, 45, 80);
            rbCard.Location = new Point(230, 494);
            rbCard.Name = "rbCard";
            rbCard.Size = new Size(192, 27);
            rbCard.TabIndex = 15;
            rbCard.Text = "💳 Credit / Debit Card";
            rbCard.UseVisualStyleBackColor = true;
            rbCard.CheckedChanged += PaymentMethod_CheckedChanged;
            // 
            // rbCash
            // 
            rbCash.AutoSize = true;
            rbCash.Cursor = Cursors.Hand;
            rbCash.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbCash.ForeColor = Color.FromArgb(23, 45, 80);
            rbCash.Location = new Point(450, 494);
            rbCash.Name = "rbCash";
            rbCash.Size = new Size(150, 27);
            rbCash.TabIndex = 16;
            rbCash.Text = "🏨 Pay at Hotel";
            rbCash.UseVisualStyleBackColor = true;
            rbCash.CheckedChanged += PaymentMethod_CheckedChanged;
            // 
            // pnlPaymentHint
            // 
            pnlPaymentHint.BackColor = Color.FromArgb(242, 247, 255);
            pnlPaymentHint.Controls.Add(lblPaymentHint);
            pnlPaymentHint.Location = new Point(28, 530);
            pnlPaymentHint.Name = "pnlPaymentHint";
            pnlPaymentHint.Size = new Size(764, 52);
            pnlPaymentHint.TabIndex = 17;
            pnlPaymentHint.Paint += pnlCardBorder_Paint;
            // 
            // lblPaymentHint
            // 
            lblPaymentHint.AutoSize = true;
            lblPaymentHint.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPaymentHint.ForeColor = Color.FromArgb(23, 45, 80);
            lblPaymentHint.Location = new Point(14, 15);
            lblPaymentHint.Name = "lblPaymentHint";
            lblPaymentHint.Size = new Size(680, 21);
            lblPaymentHint.TabIndex = 0;
            lblPaymentHint.Text = "📲 Instant KHQR verification: A confirmation receipt & QR reference will be generated immediately.";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 225);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.FromArgb(100, 115, 135);
            btnCancel.Location = new Point(428, 602);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(140, 46);
            btnCancel.TabIndex = 18;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnConfirmBooking
            // 
            btnConfirmBooking.BackColor = Color.FromArgb(23, 45, 80);
            btnConfirmBooking.Cursor = Cursors.Hand;
            btnConfirmBooking.FlatAppearance.BorderSize = 0;
            btnConfirmBooking.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 65, 110);
            btnConfirmBooking.FlatStyle = FlatStyle.Flat;
            btnConfirmBooking.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirmBooking.ForeColor = Color.White;
            btnConfirmBooking.Location = new Point(584, 602);
            btnConfirmBooking.Name = "btnConfirmBooking";
            btnConfirmBooking.Size = new Size(208, 46);
            btnConfirmBooking.TabIndex = 19;
            btnConfirmBooking.Text = "✓ Confirm & Book Now";
            btnConfirmBooking.UseVisualStyleBackColor = false;
            btnConfirmBooking.Click += btnConfirmBooking_Click;
            // 
            // BookingCheckoutForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(215, 225, 238);
            ClientSize = new Size(820, 730);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "BookingCheckoutForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Complete Your Reservation";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlRoomSummary.ResumeLayout(false);
            pnlRoomSummary.PerformLayout();
            pnlPriceCard.ResumeLayout(false);
            pnlPriceCard.PerformLayout();
            pnlPaymentHint.ResumeLayout(false);
            pnlPaymentHint.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Button btnClose;
        private Panel pnlBody;
        private Panel pnlRoomSummary;
        private Label lblRoomBadge;
        private Label lblRoomTitle;
        private Label lblRoomMeta;
        private Label lblRoomAmenities;
        private Label lblCheckIn;
        private DateTimePicker dtpCheckIn;
        private Label lblCheckOut;
        private DateTimePicker dtpCheckOut;
        private Label lblGuestTitle;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPhone;
        private TextBox txtPhone;
        private Panel pnlPriceCard;
        private Label lblPriceHeader;
        private Label lblBreakdownNights;
        private Label lblBreakdownSubtotal;
        private Label lblBreakdownTax;
        private Label lblGrandTotal;
        private Label lblPaymentHeader;
        private RadioButton rbKHQR;
        private RadioButton rbCard;
        private RadioButton rbCash;
        private Panel pnlPaymentHint;
        private Label lblPaymentHint;
        private Button btnCancel;
        private Button btnConfirmBooking;
    }
}
