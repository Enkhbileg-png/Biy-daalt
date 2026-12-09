namespace CycleCare
{
    partial class DiaryForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblMood = new System.Windows.Forms.Label();
            this.rdoHappy = new System.Windows.Forms.RadioButton();
            this.rdoNormal = new System.Windows.Forms.RadioButton();
            this.rdoSad = new System.Windows.Forms.RadioButton();
            this.rdoAngry = new System.Windows.Forms.RadioButton();
            this.rdoTired = new System.Windows.Forms.RadioButton();
            this.lblNote = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDeleteLast = new System.Windows.Forms.Button();
            this.btnDeleteAll = new System.Windows.Forms.Button();
            this.lblHistory = new System.Windows.Forms.Label();
            this.txtHistory = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(240, 98, 146);
            this.lblTitle.Location = new System.Drawing.Point(40, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "📔 Өдрийн тэмдэглэл";
            //
            // btnBack
            //
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(252, 215, 228);
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.btnBack.Location = new System.Drawing.Point(740, 30);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(120, 40);
            this.btnBack.Text = "← Буцах";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            //
            // lblDate
            //
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.lblDate.Location = new System.Drawing.Point(45, 88);
            this.lblDate.Name = "lblDate";
            this.lblDate.Text = "Өнөөдөр: 2026.10.27";
            //
            // lblMood
            //
            this.lblMood.AutoSize = true;
            this.lblMood.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblMood.ForeColor = System.Drawing.Color.FromArgb(140, 110, 122);
            this.lblMood.Location = new System.Drawing.Point(45, 130);
            this.lblMood.Name = "lblMood";
            this.lblMood.Text = "Өнөөдөр сэтгэл санаа ямар байна?";
            //
            // rdoHappy
            //
            this.rdoHappy.AutoSize = true;
            this.rdoHappy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoHappy.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.rdoHappy.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.rdoHappy.Location = new System.Drawing.Point(50, 165);
            this.rdoHappy.Name = "rdoHappy";
            this.rdoHappy.Text = "😊 Сайхан";
            //
            // rdoNormal
            //
            this.rdoNormal.AutoSize = true;
            this.rdoNormal.Checked = true;
            this.rdoNormal.TabStop = true;
            this.rdoNormal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoNormal.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.rdoNormal.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.rdoNormal.Location = new System.Drawing.Point(50, 200);
            this.rdoNormal.Name = "rdoNormal";
            this.rdoNormal.Text = "😐 Хэвийн";
            //
            // rdoSad
            //
            this.rdoSad.AutoSize = true;
            this.rdoSad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoSad.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.rdoSad.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.rdoSad.Location = new System.Drawing.Point(50, 235);
            this.rdoSad.Name = "rdoSad";
            this.rdoSad.Text = "😢 Гунигтай";
            //
            // rdoAngry
            //
            this.rdoAngry.AutoSize = true;
            this.rdoAngry.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoAngry.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.rdoAngry.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.rdoAngry.Location = new System.Drawing.Point(50, 270);
            this.rdoAngry.Name = "rdoAngry";
            this.rdoAngry.Text = "😠 Ууртай";
            //
            // rdoTired
            //
            this.rdoTired.AutoSize = true;
            this.rdoTired.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTired.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.rdoTired.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.rdoTired.Location = new System.Drawing.Point(50, 305);
            this.rdoTired.Name = "rdoTired";
            this.rdoTired.Text = "😴 Ядарсан";
            //
            // lblNote
            //
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(140, 110, 122);
            this.lblNote.Location = new System.Drawing.Point(45, 345);
            this.lblNote.Name = "lblNote";
            this.lblNote.Text = "Өнөөдрийн тэмдэглэл:";
            //
            // txtNote
            //
            this.txtNote.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtNote.Location = new System.Drawing.Point(50, 375);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNote.Size = new System.Drawing.Size(320, 105);
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(240, 98, 146);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(50, 495);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(320, 55);
            this.btnSave.Text = "💾 Хадгалах";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // lblHistory
            //
            this.lblHistory.AutoSize = true;
            this.lblHistory.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHistory.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.lblHistory.Location = new System.Drawing.Point(405, 88);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Text = "Өмнөх тэмдэглэлүүд";
            //
            // txtHistory
            //
            this.txtHistory.BackColor = System.Drawing.Color.White;
            this.txtHistory.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtHistory.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.txtHistory.Location = new System.Drawing.Point(405, 125);
            this.txtHistory.Multiline = true;
            this.txtHistory.Name = "txtHistory";
            this.txtHistory.ReadOnly = true;
            this.txtHistory.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHistory.Size = new System.Drawing.Size(455, 355);
            this.txtHistory.Text = "2026.10.26   😊 Сайхан\r\nӨнөөдөр сайхан өдөр байлаа.\r\n\r\n";
            //
            // btnDeleteLast
            //
            this.btnDeleteLast.BackColor = System.Drawing.Color.FromArgb(252, 215, 228);
            this.btnDeleteLast.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteLast.FlatAppearance.BorderSize = 0;
            this.btnDeleteLast.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteLast.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDeleteLast.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.btnDeleteLast.Location = new System.Drawing.Point(405, 495);
            this.btnDeleteLast.Name = "btnDeleteLast";
            this.btnDeleteLast.Size = new System.Drawing.Size(220, 55);
            this.btnDeleteLast.Text = "↩ Сүүлийнхийг устгах";
            this.btnDeleteLast.UseVisualStyleBackColor = false;
            this.btnDeleteLast.Click += new System.EventHandler(this.btnDeleteLast_Click);
            //
            // btnDeleteAll
            //
            this.btnDeleteAll.BackColor = System.Drawing.Color.FromArgb(252, 215, 228);
            this.btnDeleteAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteAll.FlatAppearance.BorderSize = 0;
            this.btnDeleteAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteAll.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDeleteAll.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.btnDeleteAll.Location = new System.Drawing.Point(640, 495);
            this.btnDeleteAll.Name = "btnDeleteAll";
            this.btnDeleteAll.Size = new System.Drawing.Size(220, 55);
            this.btnDeleteAll.Text = "🗑 Бүгдийг устгах";
            this.btnDeleteAll.UseVisualStyleBackColor = false;
            this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
            //
            // DiaryForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 241, 246);
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblMood);
            this.Controls.Add(this.rdoHappy);
            this.Controls.Add(this.rdoNormal);
            this.Controls.Add(this.rdoSad);
            this.Controls.Add(this.rdoAngry);
            this.Controls.Add(this.rdoTired);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.txtNote);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnDeleteLast);
            this.Controls.Add(this.btnDeleteAll);
            this.Controls.Add(this.lblHistory);
            this.Controls.Add(this.txtHistory);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "DiaryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Өдрийн тэмдэглэл";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblMood;
        private System.Windows.Forms.RadioButton rdoHappy;
        private System.Windows.Forms.RadioButton rdoNormal;
        private System.Windows.Forms.RadioButton rdoSad;
        private System.Windows.Forms.RadioButton rdoAngry;
        private System.Windows.Forms.RadioButton rdoTired;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDeleteLast;
        private System.Windows.Forms.Button btnDeleteAll;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.TextBox txtHistory;
    }
}
