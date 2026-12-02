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
            pnlPaymentDetails = new Panel();
            pnlKhqrPreview = new Panel();
            pnlKhqrGraphic = new Panel();
            lblKhqrTitle = new Label();
            lblKhqrMerchant = new Label();
            lblKhqrAmount = new Label();
            lblKhqrSub = new Label();
            pnlCardInputs = new Panel();
            lblCardNumber = new Label();
            txtCardNumber = new TextBox();
            lblCardExpiry = new Label();
            txtCardExpiry = new TextBox();
            lblCardCvv = new Label();
            txtCardCvv = new TextBox();
            lblCardHolder = new Label();
            txtCardHolder = new TextBox();
            pnlCashNote = new Panel();
            lblCashTitle = new Label();
            lblCashDesc = new Label();
            btnCancel = new Button();
            btnConfirmBooking = new Button();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlRoomSummary.SuspendLayout();
            pnlPriceCard.SuspendLayout();
            pnlPaymentDetails.SuspendLayout();
            pnlKhqrPreview.SuspendLayout();
            pnlCardInputs.SuspendLayout();
            pnlCashNote.SuspendLayout();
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
            pnlBody.Controls.Add(pnlPaymentDetails);
            pnlBody.Controls.Add(btnCancel);
            pnlBody.Controls.Add(btnConfirmBooking);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 58);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(820, 762);
            pnlBody.TabIndex = 1;
            // 
            // pnlRoomSummary
            // 
            pnlRoomSummary.BackColor = Color.FromArgb(245, 248, 253);
            pnlRoomSummary.Controls.Add(lblRoomBadge);
            pnlRoomSummary.Controls.Add(lblRoomTitle);
            pnlRoomSummary.Controls.Add(lblRoomMeta);
            pnlRoomSummary.Controls.Add(lblRoomAmenities);
            pnlRoomSummary.Location = new Point(28, 18);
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
            lblRoomBadge.Location = new Point(16, 12);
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
            lblRoomTitle.Location = new Point(16, 42);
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
            lblRoomMeta.Location = new Point(16, 74);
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
            lblRoomAmenities.Location = new Point(16, 94);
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
            lblCheckIn.Location = new Point(28, 150);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(118, 21);
            lblCheckIn.TabIndex = 1;
            lblCheckIn.Text = "Check-In Date:";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpCheckIn.Format = DateTimePickerFormat.Short;
            dtpCheckIn.Location = new Point(28, 174);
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
            lblCheckOut.Location = new Point(256, 150);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(131, 21);
            lblCheckOut.TabIndex = 3;
            lblCheckOut.Text = "Check-Out Date:";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpCheckOut.Format = DateTimePickerFormat.Short;
            dtpCheckOut.Location = new Point(256, 174);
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
            lblGuestTitle.Location = new Point(28, 220);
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
            lblFullName.Location = new Point(28, 252);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(99, 21);
            lblFullName.TabIndex = 6;
            lblFullName.Text = "Full Name: *";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullName.Location = new Point(28, 276);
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
            lblEmail.Location = new Point(28, 318);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(129, 21);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email Address: *";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(28, 342);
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
            lblPhone.Location = new Point(28, 384);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(134, 21);
            lblPhone.TabIndex = 10;
            lblPhone.Text = "Phone Number: *";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhone.Location = new Point(28, 408);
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
            pnlPriceCard.Location = new Point(494, 150);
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
            lblPaymentHeader.Location = new Point(28, 454);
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
            rbKHQR.Location = new Point(28, 486);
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
            rbCard.Location = new Point(230, 486);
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
            rbCash.Location = new Point(450, 486);
            rbCash.Name = "rbCash";
            rbCash.Size = new Size(150, 27);
            rbCash.TabIndex = 16;
            rbCash.Text = "🏨 Pay at Hotel";
            rbCash.UseVisualStyleBackColor = true;
            rbCash.CheckedChanged += PaymentMethod_CheckedChanged;
            // 
            // pnlPaymentDetails
            // 
            pnlPaymentDetails.BackColor = Color.FromArgb(245, 248, 253);
            pnlPaymentDetails.Controls.Add(pnlKhqrPreview);
            pnlPaymentDetails.Controls.Add(pnlCardInputs);
            pnlPaymentDetails.Controls.Add(pnlCashNote);
            pnlPaymentDetails.Location = new Point(28, 524);
            pnlPaymentDetails.Name = "pnlPaymentDetails";
            pnlPaymentDetails.Size = new Size(764, 152);
            pnlPaymentDetails.TabIndex = 17;
            pnlPaymentDetails.Paint += pnlCardBorder_Paint;
            // 
            // pnlKhqrPreview
            // 
            pnlKhqrPreview.BackColor = Color.Transparent;
            pnlKhqrPreview.Controls.Add(pnlKhqrGraphic);
            pnlKhqrPreview.Controls.Add(lblKhqrTitle);
            pnlKhqrPreview.Controls.Add(lblKhqrMerchant);
            pnlKhqrPreview.Controls.Add(lblKhqrAmount);
            pnlKhqrPreview.Controls.Add(lblKhqrSub);
            pnlKhqrPreview.Dock = DockStyle.Fill;
            pnlKhqrPreview.Location = new Point(0, 0);
            pnlKhqrPreview.Name = "pnlKhqrPreview";
            pnlKhqrPreview.Size = new Size(764, 152);
            pnlKhqrPreview.TabIndex = 0;
            // 
            // pnlKhqrGraphic
            // 
            pnlKhqrGraphic.BackColor = Color.White;
            pnlKhqrGraphic.Location = new Point(18, 12);
            pnlKhqrGraphic.Name = "pnlKhqrGraphic";
            pnlKhqrGraphic.Size = new Size(122, 128);
            pnlKhqrGraphic.TabIndex = 0;
            pnlKhqrGraphic.Paint += pnlKhqrGraphic_Paint;
            // 
            // lblKhqrTitle
            // 
            lblKhqrTitle.AutoSize = true;
            lblKhqrTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKhqrTitle.ForeColor = Color.FromArgb(23, 45, 80);
            lblKhqrTitle.Location = new Point(160, 16);
            lblKhqrTitle.Name = "lblKhqrTitle";
            lblKhqrTitle.Size = new Size(340, 25);
            lblKhqrTitle.TabIndex = 1;
            lblKhqrTitle.Text = "Scan with ABA Mobile or Bakong KHQR";
            // 
            // lblKhqrMerchant
            // 
            lblKhqrMerchant.AutoSize = true;
            lblKhqrMerchant.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblKhqrMerchant.ForeColor = Color.DimGray;
            lblKhqrMerchant.Location = new Point(160, 48);
            lblKhqrMerchant.Name = "lblKhqrMerchant";
            lblKhqrMerchant.Size = new Size(310, 21);
            lblKhqrMerchant.TabIndex = 2;
            lblKhqrMerchant.Text = "Merchant: GRANDSTAY CAMBODIA LUXURY";
            // 
            // lblKhqrAmount
            // 
            lblKhqrAmount.AutoSize = true;
            lblKhqrAmount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKhqrAmount.ForeColor = Color.FromArgb(192, 30, 46);
            lblKhqrAmount.Location = new Point(160, 76);
            lblKhqrAmount.Name = "lblKhqrAmount";
            lblKhqrAmount.Size = new Size(210, 28);
            lblKhqrAmount.TabIndex = 3;
            lblKhqrAmount.Text = "Amount Due: $ 203.50";
            // 
            // lblKhqrSub
            // 
            lblKhqrSub.AutoSize = true;
            lblKhqrSub.Font = new Font("Segoe UI", 8.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblKhqrSub.ForeColor = Color.FromArgb(43, 108, 176);
            lblKhqrSub.Location = new Point(160, 112);
            lblKhqrSub.Name = "lblKhqrSub";
            lblKhqrSub.Size = new Size(460, 20);
            lblKhqrSub.TabIndex = 4;
            lblKhqrSub.Text = "✓ Official receipt & confirmation code issued immediately after confirmation.";
            // 
            // pnlCardInputs
            // 
            pnlCardInputs.BackColor = Color.Transparent;
            pnlCardInputs.Controls.Add(lblCardHolder);
            pnlCardInputs.Controls.Add(txtCardHolder);
            pnlCardInputs.Controls.Add(lblCardNumber);
            pnlCardInputs.Controls.Add(txtCardNumber);
            pnlCardInputs.Controls.Add(lblCardExpiry);
            pnlCardInputs.Controls.Add(txtCardExpiry);
            pnlCardInputs.Controls.Add(lblCardCvv);
            pnlCardInputs.Controls.Add(txtCardCvv);
            pnlCardInputs.Dock = DockStyle.Fill;
            pnlCardInputs.Location = new Point(0, 0);
            pnlCardInputs.Name = "pnlCardInputs";
            pnlCardInputs.Size = new Size(764, 152);
            pnlCardInputs.TabIndex = 1;
            pnlCardInputs.Visible = false;
            // 
            // lblCardHolder
            // 
            lblCardHolder.AutoSize = true;
            lblCardHolder.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardHolder.ForeColor = Color.FromArgb(23, 45, 80);
            lblCardHolder.Location = new Point(20, 14);
            lblCardHolder.Name = "lblCardHolder";
            lblCardHolder.Size = new Size(145, 20);
            lblCardHolder.TabIndex = 0;
            lblCardHolder.Text = "Cardholder Name: *";
            // 
            // txtCardHolder
            // 
            txtCardHolder.Font = new Font("Segoe UI", 9.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCardHolder.Location = new Point(20, 38);
            txtCardHolder.Name = "txtCardHolder";
            txtCardHolder.PlaceholderText = "Name on card";
            txtCardHolder.Size = new Size(340, 29);
            txtCardHolder.TabIndex = 1;
            // 
            // lblCardNumber
            // 
            lblCardNumber.AutoSize = true;
            lblCardNumber.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardNumber.ForeColor = Color.FromArgb(23, 45, 80);
            lblCardNumber.Location = new Point(20, 78);
            lblCardNumber.Name = "lblCardNumber";
            lblCardNumber.Size = new Size(125, 20);
            lblCardNumber.TabIndex = 2;
            lblCardNumber.Text = "Card Number: *";
            // 
            // txtCardNumber
            // 
            txtCardNumber.Font = new Font("Segoe UI", 9.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCardNumber.Location = new Point(20, 102);
            txtCardNumber.MaxLength = 19;
            txtCardNumber.Name = "txtCardNumber";
            txtCardNumber.PlaceholderText = "4242 4242 4242 4242";
            txtCardNumber.Size = new Size(340, 29);
            txtCardNumber.TabIndex = 3;
            // 
            // lblCardExpiry
            // 
            lblCardExpiry.AutoSize = true;
            lblCardExpiry.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardExpiry.ForeColor = Color.FromArgb(23, 45, 80);
            lblCardExpiry.Location = new Point(390, 78);
            lblCardExpiry.Name = "lblCardExpiry";
            lblCardExpiry.Size = new Size(125, 20);
            lblCardExpiry.TabIndex = 4;
            lblCardExpiry.Text = "Expiry (MM/YY): *";
            // 
            // txtCardExpiry
            // 
            txtCardExpiry.Font = new Font("Segoe UI", 9.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCardExpiry.Location = new Point(390, 102);
            txtCardExpiry.MaxLength = 5;
            txtCardExpiry.Name = "txtCardExpiry";
            txtCardExpiry.PlaceholderText = "12/28";
            txtCardExpiry.Size = new Size(165, 29);
            txtCardExpiry.TabIndex = 5;
            // 
            // lblCardCvv
            // 
            lblCardCvv.AutoSize = true;
            lblCardCvv.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardCvv.ForeColor = Color.FromArgb(23, 45, 80);
            lblCardCvv.Location = new Point(575, 78);
            lblCardCvv.Name = "lblCardCvv";
            lblCardCvv.Size = new Size(55, 20);
            lblCardCvv.TabIndex = 6;
            lblCardCvv.Text = "CVV: *";
            // 
            // txtCardCvv
            // 
            txtCardCvv.Font = new Font("Segoe UI", 9.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCardCvv.Location = new Point(575, 102);
            txtCardCvv.MaxLength = 4;
            txtCardCvv.Name = "txtCardCvv";
            txtCardCvv.PlaceholderText = "123";
            txtCardCvv.Size = new Size(165, 29);
            txtCardCvv.TabIndex = 7;
            txtCardCvv.UseSystemPasswordChar = true;
            // 
            // pnlCashNote
            // 
            pnlCashNote.BackColor = Color.Transparent;
            pnlCashNote.Controls.Add(lblCashTitle);
            pnlCashNote.Controls.Add(lblCashDesc);
            pnlCashNote.Dock = DockStyle.Fill;
            pnlCashNote.Location = new Point(0, 0);
            pnlCashNote.Name = "pnlCashNote";
            pnlCashNote.Size = new Size(764, 152);
            pnlCashNote.TabIndex = 2;
            pnlCashNote.Visible = false;
            // 
            // lblCashTitle
            // 
            lblCashTitle.AutoSize = true;
            lblCashTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCashTitle.ForeColor = Color.FromArgb(23, 45, 80);
            lblCashTitle.Location = new Point(22, 26);
            lblCashTitle.Name = "lblCashTitle";
            lblCashTitle.Size = new Size(275, 25);
            lblCashTitle.TabIndex = 0;
            lblCashTitle.Text = "🏨 Pay on Arrival at Front Desk";
            // 
            // lblCashDesc
            // 
            lblCashDesc.Font = new Font("Segoe UI", 9.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCashDesc.ForeColor = Color.DimGray;
            lblCashDesc.Location = new Point(22, 62);
            lblCashDesc.Name = "lblCashDesc";
            lblCashDesc.Size = new Size(710, 62);
            lblCashDesc.TabIndex = 1;
            lblCashDesc.Text = "Reserve your suite now with zero upfront charge. Settle in USD, KHR, or Card at check-in.\r\nFree cancellation or modification up to 24 hours prior to arrival.";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 225);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.FromArgb(100, 115, 135);
            btnCancel.Location = new Point(428, 696);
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
            btnConfirmBooking.Location = new Point(584, 696);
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
            ClientSize = new Size(820, 820);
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
            pnlPaymentDetails.ResumeLayout(false);
            pnlKhqrPreview.ResumeLayout(false);
            pnlKhqrPreview.PerformLayout();
            pnlCardInputs.ResumeLayout(false);
            pnlCardInputs.PerformLayout();
            pnlCashNote.ResumeLayout(false);
            pnlCashNote.PerformLayout();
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
        private Panel pnlPaymentDetails;
        private Panel pnlKhqrPreview;
        private Panel pnlKhqrGraphic;
        private Label lblKhqrTitle;
        private Label lblKhqrMerchant;
        private Label lblKhqrAmount;
        private Label lblKhqrSub;
        private Panel pnlCardInputs;
        private Label lblCardHolder;
        private TextBox txtCardHolder;
        private Label lblCardNumber;
        private TextBox txtCardNumber;
        private Label lblCardExpiry;
        private TextBox txtCardExpiry;
        private Label lblCardCvv;
        private TextBox txtCardCvv;
        private Panel pnlCashNote;
        private Label lblCashTitle;
        private Label lblCashDesc;
        private Button btnCancel;
        private Button btnConfirmBooking;
    }
}
