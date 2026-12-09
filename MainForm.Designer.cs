namespace CycleCare
{
    partial class MainForm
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnCalendar = new Button();
            btnSymptoms = new Button();
            btnDiary = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI Semibold", 30F);
            lblTitle.ForeColor = Color.FromArgb(240, 98, 146);
            lblTitle.Location = new Point(0, 40);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(900, 70);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🌸 Cycle Care";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 14F);
            lblSubtitle.ForeColor = Color.FromArgb(140, 110, 122);
            lblSubtitle.Location = new Point(0, 112);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(900, 35);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Таны мөчлөг, таны эрүүл мэнд";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCalendar
            // 
            btnCalendar.BackColor = Color.FromArgb(240, 98, 146);
            btnCalendar.Cursor = Cursors.Hand;
            btnCalendar.FlatAppearance.BorderSize = 0;
            btnCalendar.FlatStyle = FlatStyle.Flat;
            btnCalendar.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnCalendar.ForeColor = Color.White;
            btnCalendar.Location = new Point(150, 170);
            btnCalendar.Name = "btnCalendar";
            btnCalendar.Size = new Size(600, 70);
            btnCalendar.TabIndex = 2;
            btnCalendar.Text = "📅  Мөчлөгийн календарь";
            btnCalendar.UseVisualStyleBackColor = false;
            btnCalendar.Click += btnCalendar_Click;
            // 
            // btnSymptoms
            // 
            btnSymptoms.BackColor = Color.FromArgb(240, 98, 146);
            btnSymptoms.Cursor = Cursors.Hand;
            btnSymptoms.FlatAppearance.BorderSize = 0;
            btnSymptoms.FlatStyle = FlatStyle.Flat;
            btnSymptoms.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnSymptoms.ForeColor = Color.White;
            btnSymptoms.Location = new Point(150, 250);
            btnSymptoms.Name = "btnSymptoms";
            btnSymptoms.Size = new Size(600, 70);
            btnSymptoms.TabIndex = 3;
            btnSymptoms.Text = " 💟Шинж тэмдэг ба тусламж";
            btnSymptoms.UseVisualStyleBackColor = false;
            btnSymptoms.Click += btnSymptoms_Click;
            // 
            // btnDiary
            // 
            btnDiary.BackColor = Color.FromArgb(240, 98, 146);
            btnDiary.Cursor = Cursors.Hand;
            btnDiary.FlatAppearance.BorderSize = 0;
            btnDiary.FlatStyle = FlatStyle.Flat;
            btnDiary.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnDiary.ForeColor = Color.White;
            btnDiary.Location = new Point(150, 330);
            btnDiary.Name = "btnDiary";
            btnDiary.Size = new Size(600, 70);
            btnDiary.TabIndex = 4;
            btnDiary.Text = "📔  Өдрийн тэмдэглэл";
            btnDiary.UseVisualStyleBackColor = false;
            btnDiary.Click += btnDiary_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(252, 215, 228);
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnExit.ForeColor = Color.FromArgb(74, 44, 58);
            btnExit.Location = new Point(150, 434);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(600, 55);
            btnExit.TabIndex = 6;
            btnExit.Text = "Гарах";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 241, 246);
            ClientSize = new Size(900, 580);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(btnCalendar);
            Controls.Add(btnSymptoms);
            Controls.Add(btnDiary);
            Controls.Add(btnExit);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cycle Care";
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnCalendar;
        private System.Windows.Forms.Button btnSymptoms;
        private System.Windows.Forms.Button btnDiary;
        private System.Windows.Forms.Button btnExit;
    }
}
