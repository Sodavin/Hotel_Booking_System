using System.ComponentModel;

namespace Hotel_Booking_System
{
    partial class ReceiptForm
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
            pnlRefBanner = new Panel();
            lblRefBadge = new Label();
            lblStatusPill = new Label();
            lblBookedOn = new Label();
            pnlGuestSection = new Panel();
            lblGuestSectionTitle = new Label();
            lblGuestDetails = new Label();
            pnlStaySection = new Panel();
            lblStaySectionTitle = new Label();
            lblRoomHeadline = new Label();
            lblStayDetails = new Label();
            pnlBillSection = new Panel();
            lblBillTitle = new Label();
            lblPayMethod = new Label();
            lblSubtotalRow = new Label();
            lblTaxRow = new Label();
            lblGrandTotal = new Label();
            btnSaveInvoice = new Button();
            btnDone = new Button();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlRefBanner.SuspendLayout();
            pnlGuestSection.SuspendLayout();
            pnlStaySection.SuspendLayout();
            pnlBillSection.SuspendLayout();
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
            pnlHeader.Size = new Size(740, 58);
            pnlHeader.TabIndex = 0;
            pnlHeader.MouseDown += pnlHeader_MouseDown;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(24, 15);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(340, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "🧾 Official Reservation Receipt";
            lblHeaderTitle.UseMnemonic = false;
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
            btnClose.Location = new Point(688, 9);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(40, 40);
            btnClose.TabIndex = 1;
            btnClose.Text = "✕";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.White;
            pnlBody.Controls.Add(pnlRefBanner);
            pnlBody.Controls.Add(pnlGuestSection);
            pnlBody.Controls.Add(pnlStaySection);
            pnlBody.Controls.Add(pnlBillSection);
            pnlBody.Controls.Add(btnSaveInvoice);
            pnlBody.Controls.Add(btnDone);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 58);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(740, 772);
            pnlBody.TabIndex = 1;
            // 
            // pnlRefBanner
            // 
            pnlRefBanner.BackColor = Color.FromArgb(245, 248, 253);
            pnlRefBanner.Controls.Add(lblRefBadge);
            pnlRefBanner.Controls.Add(lblStatusPill);
            pnlRefBanner.Controls.Add(lblBookedOn);
            pnlRefBanner.Location = new Point(26, 20);
            pnlRefBanner.Name = "pnlRefBanner";
            pnlRefBanner.Size = new Size(688, 92);
            pnlRefBanner.TabIndex = 0;
            pnlRefBanner.Paint += pnlCardBorder_Paint;
            // 
            // lblRefBadge
            // 
            lblRefBadge.AutoSize = true;
            lblRefBadge.BackColor = Color.FromArgb(23, 45, 80);
            lblRefBadge.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRefBadge.ForeColor = Color.FromArgb(244, 208, 63);
            lblRefBadge.Location = new Point(18, 14);
            lblRefBadge.Name = "lblRefBadge";
            lblRefBadge.Padding = new Padding(10, 4, 10, 4);
            lblRefBadge.Size = new Size(160, 33);
            lblRefBadge.TabIndex = 0;
            lblRefBadge.Text = "GST-2026-0000";
            lblRefBadge.UseMnemonic = false;
            // 
            // lblStatusPill
            // 
            lblStatusPill.AutoSize = true;
            lblStatusPill.BackColor = Color.FromArgb(232, 248, 240);
            lblStatusPill.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatusPill.ForeColor = Color.FromArgb(30, 132, 73);
            lblStatusPill.Location = new Point(548, 16);
            lblStatusPill.Name = "lblStatusPill";
            lblStatusPill.Padding = new Padding(10, 4, 10, 4);
            lblStatusPill.Size = new Size(118, 29);
            lblStatusPill.TabIndex = 1;
            lblStatusPill.Text = "● Confirmed";
            lblStatusPill.UseMnemonic = false;
            // 
            // lblBookedOn
            // 
            lblBookedOn.AutoSize = true;
            lblBookedOn.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBookedOn.ForeColor = Color.DimGray;
            lblBookedOn.Location = new Point(18, 58);
            lblBookedOn.Name = "lblBookedOn";
            lblBookedOn.Size = new Size(250, 21);
            lblBookedOn.TabIndex = 2;
            lblBookedOn.Text = "Issued On: Dec 02, 2026 10:15 PM";
            lblBookedOn.UseMnemonic = false;
            // 
            // pnlGuestSection
            // 
            pnlGuestSection.BackColor = Color.White;
            pnlGuestSection.Controls.Add(lblGuestSectionTitle);
            pnlGuestSection.Controls.Add(lblGuestDetails);
            pnlGuestSection.Location = new Point(26, 128);
            pnlGuestSection.Name = "pnlGuestSection";
            pnlGuestSection.Size = new Size(688, 152);
            pnlGuestSection.TabIndex = 1;
            pnlGuestSection.Paint += pnlCardBorder_Paint;
            // 
            // lblGuestSectionTitle
            // 
            lblGuestSectionTitle.AutoSize = true;
            lblGuestSectionTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGuestSectionTitle.ForeColor = Color.FromArgb(23, 45, 80);
            lblGuestSectionTitle.Location = new Point(18, 14);
            lblGuestSectionTitle.Name = "lblGuestSectionTitle";
            lblGuestSectionTitle.Size = new Size(195, 24);
            lblGuestSectionTitle.TabIndex = 0;
            lblGuestSectionTitle.Text = "👤 Guest Information";
            lblGuestSectionTitle.UseMnemonic = false;
            // 
            // lblGuestDetails
            // 
            lblGuestDetails.AutoSize = true;
            lblGuestDetails.Font = new Font("Segoe UI", 9.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGuestDetails.ForeColor = Color.FromArgb(55, 70, 90);
            lblGuestDetails.Location = new Point(18, 46);
            lblGuestDetails.MaximumSize = new Size(650, 0);
            lblGuestDetails.Name = "lblGuestDetails";
            lblGuestDetails.Size = new Size(120, 66);
            lblGuestDetails.TabIndex = 1;
            lblGuestDetails.Text = "Name: -\r\nEmail: -\r\nPhone: -";
            lblGuestDetails.UseMnemonic = false;
            // 
            // pnlStaySection
            // 
            pnlStaySection.BackColor = Color.White;
            pnlStaySection.Controls.Add(lblStaySectionTitle);
            pnlStaySection.Controls.Add(lblRoomHeadline);
            pnlStaySection.Controls.Add(lblStayDetails);
            pnlStaySection.Location = new Point(26, 296);
            pnlStaySection.Name = "pnlStaySection";
            pnlStaySection.Size = new Size(688, 186);
            pnlStaySection.TabIndex = 2;
            pnlStaySection.Paint += pnlCardBorder_Paint;
            // 
            // lblStaySectionTitle
            // 
            lblStaySectionTitle.AutoSize = true;
            lblStaySectionTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStaySectionTitle.ForeColor = Color.FromArgb(23, 45, 80);
            lblStaySectionTitle.Location = new Point(18, 14);
            lblStaySectionTitle.Name = "lblStaySectionTitle";
            lblStaySectionTitle.Size = new Size(240, 24);
            lblStaySectionTitle.TabIndex = 0;
            lblStaySectionTitle.Text = "🛏️ Accommodation & Stay";
            lblStaySectionTitle.UseMnemonic = false;
            // 
            // lblRoomHeadline
            // 
            lblRoomHeadline.AutoSize = true;
            lblRoomHeadline.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoomHeadline.ForeColor = Color.FromArgb(43, 108, 176);
            lblRoomHeadline.Location = new Point(18, 46);
            lblRoomHeadline.MaximumSize = new Size(650, 0);
            lblRoomHeadline.Name = "lblRoomHeadline";
            lblRoomHeadline.Size = new Size(340, 26);
            lblRoomHeadline.TabIndex = 1;
            lblRoomHeadline.Text = "Premier Mekong Riverview Suite (PP-101)";
            lblRoomHeadline.UseMnemonic = false;
            // 
            // lblStayDetails
            // 
            lblStayDetails.AutoSize = true;
            lblStayDetails.Font = new Font("Segoe UI", 9.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStayDetails.ForeColor = Color.FromArgb(55, 70, 90);
            lblStayDetails.Location = new Point(18, 82);
            lblStayDetails.MaximumSize = new Size(650, 0);
            lblStayDetails.Name = "lblStayDetails";
            lblStayDetails.Size = new Size(120, 66);
            lblStayDetails.TabIndex = 2;
            lblStayDetails.Text = "Location: -\r\nDates: -\r\nParty Size: -";
            lblStayDetails.UseMnemonic = false;
            // 
            // pnlBillSection
            // 
            pnlBillSection.BackColor = Color.FromArgb(248, 250, 254);
            pnlBillSection.Controls.Add(lblBillTitle);
            pnlBillSection.Controls.Add(lblPayMethod);
            pnlBillSection.Controls.Add(lblSubtotalRow);
            pnlBillSection.Controls.Add(lblTaxRow);
            pnlBillSection.Controls.Add(lblGrandTotal);
            pnlBillSection.Location = new Point(26, 498);
            pnlBillSection.Name = "pnlBillSection";
            pnlBillSection.Size = new Size(688, 190);
            pnlBillSection.TabIndex = 3;
            pnlBillSection.Paint += pnlCardBorder_Paint;
            // 
            // lblBillTitle
            // 
            lblBillTitle.AutoSize = true;
            lblBillTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBillTitle.ForeColor = Color.FromArgb(23, 45, 80);
            lblBillTitle.Location = new Point(18, 14);
            lblBillTitle.Name = "lblBillTitle";
            lblBillTitle.Size = new Size(195, 24);
            lblBillTitle.TabIndex = 0;
            lblBillTitle.Text = "💳 Payment Breakdown";
            lblBillTitle.UseMnemonic = false;
            // 
            // lblPayMethod
            // 
            lblPayMethod.AutoSize = true;
            lblPayMethod.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayMethod.ForeColor = Color.FromArgb(43, 108, 176);
            lblPayMethod.Location = new Point(18, 46);
            lblPayMethod.Name = "lblPayMethod";
            lblPayMethod.Size = new Size(260, 21);
            lblPayMethod.TabIndex = 1;
            lblPayMethod.Text = "Method: ABA KHQR  •  Status: Paid";
            lblPayMethod.UseMnemonic = false;
            // 
            // lblSubtotalRow
            // 
            lblSubtotalRow.AutoSize = true;
            lblSubtotalRow.Font = new Font("Segoe UI", 9.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtotalRow.ForeColor = Color.FromArgb(55, 70, 90);
            lblSubtotalRow.Location = new Point(18, 78);
            lblSubtotalRow.Name = "lblSubtotalRow";
            lblSubtotalRow.Size = new Size(240, 22);
            lblSubtotalRow.TabIndex = 2;
            lblSubtotalRow.Text = "Room Charges Subtotal: $ 0.00";
            lblSubtotalRow.UseMnemonic = false;
            // 
            // lblTaxRow
            // 
            lblTaxRow.AutoSize = true;
            lblTaxRow.Font = new Font("Segoe UI", 9.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTaxRow.ForeColor = Color.DimGray;
            lblTaxRow.Location = new Point(18, 106);
            lblTaxRow.Name = "lblTaxRow";
            lblTaxRow.Size = new Size(240, 22);
            lblTaxRow.TabIndex = 3;
            lblTaxRow.Text = "Taxes & Service Fees (10%): $ 0.00";
            lblTaxRow.UseMnemonic = false;
            // 
            // lblGrandTotal
            // 
            lblGrandTotal.AutoSize = true;
            lblGrandTotal.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGrandTotal.ForeColor = Color.FromArgb(23, 45, 80);
            lblGrandTotal.Location = new Point(18, 142);
            lblGrandTotal.Name = "lblGrandTotal";
            lblGrandTotal.Size = new Size(240, 32);
            lblGrandTotal.TabIndex = 4;
            lblGrandTotal.Text = "Total Amount: $ 0.00";
            lblGrandTotal.UseMnemonic = false;
            // 
            // btnSaveInvoice
            // 
            btnSaveInvoice.BackColor = Color.White;
            btnSaveInvoice.Cursor = Cursors.Hand;
            btnSaveInvoice.FlatAppearance.BorderColor = Color.FromArgb(23, 45, 80);
            btnSaveInvoice.FlatStyle = FlatStyle.Flat;
            btnSaveInvoice.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveInvoice.ForeColor = Color.FromArgb(23, 45, 80);
            btnSaveInvoice.Location = new Point(26, 706);
            btnSaveInvoice.Name = "btnSaveInvoice";
            btnSaveInvoice.Size = new Size(260, 46);
            btnSaveInvoice.TabIndex = 4;
            btnSaveInvoice.Text = "🖨️ Save / Print Invoice";
            btnSaveInvoice.UseVisualStyleBackColor = false;
            btnSaveInvoice.Click += btnSaveInvoice_Click;
            // 
            // btnDone
            // 
            btnDone.BackColor = Color.FromArgb(23, 45, 80);
            btnDone.Cursor = Cursors.Hand;
            btnDone.FlatAppearance.BorderSize = 0;
            btnDone.FlatStyle = FlatStyle.Flat;
            btnDone.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDone.ForeColor = Color.White;
            btnDone.Location = new Point(534, 706);
            btnDone.Name = "btnDone";
            btnDone.Size = new Size(180, 46);
            btnDone.TabIndex = 5;
            btnDone.Text = "Done";
            btnDone.UseVisualStyleBackColor = false;
            btnDone.Click += btnClose_Click;
            // 
            // ReceiptForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(215, 225, 238);
            ClientSize = new Size(740, 830);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ReceiptForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reservation Receipt";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlRefBanner.ResumeLayout(false);
            pnlRefBanner.PerformLayout();
            pnlGuestSection.ResumeLayout(false);
            pnlGuestSection.PerformLayout();
            pnlStaySection.ResumeLayout(false);
            pnlStaySection.PerformLayout();
            pnlBillSection.ResumeLayout(false);
            pnlBillSection.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Button btnClose;
        private Panel pnlBody;
        private Panel pnlRefBanner;
        private Label lblRefBadge;
        private Label lblStatusPill;
        private Label lblBookedOn;
        private Panel pnlGuestSection;
        private Label lblGuestSectionTitle;
        private Label lblGuestDetails;
        private Panel pnlStaySection;
        private Label lblStaySectionTitle;
        private Label lblRoomHeadline;
        private Label lblStayDetails;
        private Panel pnlBillSection;
        private Label lblBillTitle;
        private Label lblPayMethod;
        private Label lblSubtotalRow;
        private Label lblTaxRow;
        private Label lblGrandTotal;
        private Button btnSaveInvoice;
        private Button btnDone;
    }
}
