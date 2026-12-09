namespace CycleCare
{
    partial class SymptomsForm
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
            btnBack = new Button();
            lblQuestion = new Label();
            chkStomach = new CheckBox();
            chkBack = new CheckBox();
            chkHead = new CheckBox();
            chkNausea = new CheckBox();
            chkMood = new CheckBox();
            chkTired = new CheckBox();
            chkBreast = new CheckBox();
            chkBloat = new CheckBox();
            btnShow = new Button();
            txtTips = new TextBox();
            lblWarning = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 22F);
            lblTitle.ForeColor = Color.FromArgb(240, 98, 146);
            lblTitle.Location = new Point(40, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(428, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "💗 Шинж тэмдэг ба тусламж";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(252, 215, 228);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(74, 44, 58);
            btnBack.Location = new Point(740, 30);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 40);
            btnBack.TabIndex = 1;
            btnBack.Text = "← Буцах";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblQuestion.ForeColor = Color.FromArgb(74, 44, 58);
            lblQuestion.Location = new Point(45, 88);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(314, 25);
            lblQuestion.TabIndex = 2;
            lblQuestion.Text = "Танд ямар шинж тэмдэг байна вэ?";
            // 
            // chkStomach
            // 
            chkStomach.AutoSize = true;
            chkStomach.Cursor = Cursors.Hand;
            chkStomach.Font = new Font("Segoe UI", 13F);
            chkStomach.ForeColor = Color.FromArgb(74, 44, 58);
            chkStomach.Location = new Point(50, 130);
            chkStomach.Name = "chkStomach";
            chkStomach.Size = new Size(162, 29);
            chkStomach.TabIndex = 3;
            chkStomach.Text = "Хэвлийн өвдөлт";
            // 
            // chkBack
            // 
            chkBack.AutoSize = true;
            chkBack.Cursor = Cursors.Hand;
            chkBack.Font = new Font("Segoe UI", 13F);
            chkBack.ForeColor = Color.FromArgb(74, 44, 58);
            chkBack.Location = new Point(50, 172);
            chkBack.Name = "chkBack";
            chkBack.Size = new Size(137, 29);
            chkBack.TabIndex = 4;
            chkBack.Text = "Нуруу өвдөх";
            // 
            // chkHead
            // 
            chkHead.AutoSize = true;
            chkHead.Cursor = Cursors.Hand;
            chkHead.Font = new Font("Segoe UI", 13F);
            chkHead.ForeColor = Color.FromArgb(74, 44, 58);
            chkHead.Location = new Point(50, 214);
            chkHead.Name = "chkHead";
            chkHead.Size = new Size(143, 29);
            chkHead.TabIndex = 5;
            chkHead.Text = "Толгой өвдөх";
            // 
            // chkNausea
            // 
            chkNausea.AutoSize = true;
            chkNausea.Cursor = Cursors.Hand;
            chkNausea.Font = new Font("Segoe UI", 13F);
            chkNausea.ForeColor = Color.FromArgb(74, 44, 58);
            chkNausea.Location = new Point(50, 256);
            chkNausea.Name = "chkNausea";
            chkNausea.Size = new Size(174, 29);
            chkNausea.TabIndex = 6;
            chkNausea.Text = "Дотор муухайрах";
            // 
            // chkMood
            // 
            chkMood.AutoSize = true;
            chkMood.Cursor = Cursors.Hand;
            chkMood.Font = new Font("Segoe UI", 13F);
            chkMood.ForeColor = Color.FromArgb(74, 44, 58);
            chkMood.Location = new Point(50, 298);
            chkMood.Name = "chkMood";
            chkMood.Size = new Size(228, 29);
            chkMood.TabIndex = 7;
            chkMood.Text = "Сэтгэл түгших, уур хүрэх";
            // 
            // chkTired
            // 
            chkTired.AutoSize = true;
            chkTired.Cursor = Cursors.Hand;
            chkTired.Font = new Font("Segoe UI", 13F);
            chkTired.ForeColor = Color.FromArgb(74, 44, 58);
            chkTired.Location = new Point(50, 340);
            chkTired.Name = "chkTired";
            chkTired.Size = new Size(80, 29);
            chkTired.TabIndex = 8;
            chkTired.Text = "Ядрах";
            // 
            // chkBreast
            // 
            chkBreast.AutoSize = true;
            chkBreast.Cursor = Cursors.Hand;
            chkBreast.Font = new Font("Segoe UI", 13F);
            chkBreast.ForeColor = Color.FromArgb(74, 44, 58);
            chkBreast.Location = new Point(50, 382);
            chkBreast.Name = "chkBreast";
            chkBreast.Size = new Size(157, 29);
            chkBreast.TabIndex = 9;
            chkBreast.Text = "Хөх хүндүүрлэх";
            // 
            // chkBloat
            // 
            chkBloat.AutoSize = true;
            chkBloat.Cursor = Cursors.Hand;
            chkBloat.Font = new Font("Segoe UI", 13F);
            chkBloat.ForeColor = Color.FromArgb(74, 44, 58);
            chkBloat.Location = new Point(50, 424);
            chkBloat.Name = "chkBloat";
            chkBloat.Size = new Size(199, 29);
            chkBloat.TabIndex = 10;
            chkBloat.Text = "Хаван, дотор дүүрэх";
            // 
            // btnShow
            // 
            btnShow.BackColor = Color.FromArgb(240, 98, 146);
            btnShow.Cursor = Cursors.Hand;
            btnShow.FlatAppearance.BorderSize = 0;
            btnShow.FlatStyle = FlatStyle.Flat;
            btnShow.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnShow.ForeColor = Color.White;
            btnShow.Location = new Point(50, 485);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(290, 55);
            btnShow.TabIndex = 11;
            btnShow.Text = "Зөвлөгөө харах";
            btnShow.UseVisualStyleBackColor = false;
            btnShow.Click += btnShow_Click;
            // 
            // txtTips
            // 
            txtTips.BackColor = Color.White;
            txtTips.Font = new Font("Segoe UI", 12F);
            txtTips.ForeColor = Color.FromArgb(74, 44, 58);
            txtTips.Location = new Point(380, 90);
            txtTips.Multiline = true;
            txtTips.Name = "txtTips";
            txtTips.ReadOnly = true;
            txtTips.ScrollBars = ScrollBars.Vertical;
            txtTips.Size = new Size(480, 450);
            txtTips.TabIndex = 12;
            txtTips.Text = "Зүүн талаас шинж тэмдгээ сонгоод «Зөвлөгөө харах» товчийг дарна уу.";
            // 
            // lblWarning
            // 
            lblWarning.Font = new Font("Segoe UI", 10F);
            lblWarning.ForeColor = Color.FromArgb(140, 110, 122);
            lblWarning.Location = new Point(40, 555);
            lblWarning.Name = "lblWarning";
            lblWarning.Size = new Size(820, 40);
            lblWarning.TabIndex = 13;
            lblWarning.Text = "⚠ Тэсвэрлэхийн аргагүй өвдөлт, хэт их цус алдалт байвал эмчид хандаарай. Энэ апп нь эмнэлгийн зөвлөгөө биш.";
            // 
            // SymptomsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 241, 246);
            ClientSize = new Size(900, 610);
            Controls.Add(lblTitle);
            Controls.Add(btnBack);
            Controls.Add(lblQuestion);
            Controls.Add(chkStomach);
            Controls.Add(chkBack);
            Controls.Add(chkHead);
            Controls.Add(chkNausea);
            Controls.Add(chkMood);
            Controls.Add(chkTired);
            Controls.Add(chkBreast);
            Controls.Add(chkBloat);
            Controls.Add(btnShow);
            Controls.Add(txtTips);
            Controls.Add(lblWarning);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SymptomsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Шинж тэмдэг ба тусламж";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.CheckBox chkStomach;
        private System.Windows.Forms.CheckBox chkBack;
        private System.Windows.Forms.CheckBox chkHead;
        private System.Windows.Forms.CheckBox chkNausea;
        private System.Windows.Forms.CheckBox chkMood;
        private System.Windows.Forms.CheckBox chkTired;
        private System.Windows.Forms.CheckBox chkBreast;
        private System.Windows.Forms.CheckBox chkBloat;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.TextBox txtTips;
        private System.Windows.Forms.Label lblWarning;
    }
}
