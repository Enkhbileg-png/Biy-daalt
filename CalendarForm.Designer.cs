namespace CycleCare
{
    partial class CalendarForm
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
            this.lblHelp = new System.Windows.Forms.Label();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.lblCycle = new System.Windows.Forms.Label();
            this.txtCycle = new System.Windows.Forms.TextBox();
            this.lblDays = new System.Windows.Forms.Label();
            this.txtDays = new System.Windows.Forms.TextBox();
            this.btnCalc = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(240, 98, 146);
            this.lblTitle.Location = new System.Drawing.Point(40, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "📅 Мөчлөгийн календарь";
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
            // lblHelp
            //
            this.lblHelp.AutoSize = true;
            this.lblHelp.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblHelp.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.lblHelp.Location = new System.Drawing.Point(40, 85);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Text = "Сарын тэмдэг эхэлсэн өдрөө календарь дээр дарж сонгоно уу:";
            //
            // monthCalendar1
            //
            this.monthCalendar1.CalendarDimensions = new System.Drawing.Size(2, 1);
            this.monthCalendar1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.monthCalendar1.FirstDayOfWeek = System.Windows.Forms.Day.Monday;
            this.monthCalendar1.Location = new System.Drawing.Point(40, 120);
            this.monthCalendar1.MaxSelectionCount = 1;
            this.monthCalendar1.Name = "monthCalendar1";
            //
            // lblCycle
            //
            this.lblCycle.AutoSize = true;
            this.lblCycle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCycle.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.lblCycle.Location = new System.Drawing.Point(40, 360);
            this.lblCycle.Name = "lblCycle";
            this.lblCycle.Text = "Мөчлөгийн урт (хоног):";
            //
            // txtCycle
            //
            this.txtCycle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtCycle.Location = new System.Drawing.Point(250, 357);
            this.txtCycle.Name = "txtCycle";
            this.txtCycle.Size = new System.Drawing.Size(70, 29);
            this.txtCycle.Text = "28";
            //
            // lblDays
            //
            this.lblDays.AutoSize = true;
            this.lblDays.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDays.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.lblDays.Location = new System.Drawing.Point(40, 405);
            this.lblDays.Name = "lblDays";
            this.lblDays.Text = "Сарын тэмдгийн хоног:";
            //
            // txtDays
            //
            this.txtDays.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtDays.Location = new System.Drawing.Point(250, 402);
            this.txtDays.Name = "txtDays";
            this.txtDays.Size = new System.Drawing.Size(70, 29);
            this.txtDays.Text = "5";
            //
            // btnCalc
            //
            this.btnCalc.BackColor = System.Drawing.Color.FromArgb(240, 98, 146);
            this.btnCalc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalc.FlatAppearance.BorderSize = 0;
            this.btnCalc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalc.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnCalc.ForeColor = System.Drawing.Color.White;
            this.btnCalc.Location = new System.Drawing.Point(40, 460);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(280, 60);
            this.btnCalc.Text = "🩸 Тооцоолох";
            this.btnCalc.UseVisualStyleBackColor = false;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            //
            // lblResult
            //
            this.lblResult.BackColor = System.Drawing.Color.White;
            this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(74, 44, 58);
            this.lblResult.Location = new System.Drawing.Point(360, 357);
            this.lblResult.Name = "lblResult";
            this.lblResult.Padding = new System.Windows.Forms.Padding(10);
            this.lblResult.Size = new System.Drawing.Size(500, 200);
            this.lblResult.Text = "Дараагийн сарын тэмдэг:\r\n   1. 2026.11.14  -  11.18\r\n   2. 2026.12.12  -  12.16\r\n   3. 2027.01.09  -  01.13\r\n\r\nӨндөгжилт: 2026.10.31\r\nҮржил шимт өдрүүд: 10.26 - 11.01";
            //
            // CalendarForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 241, 246);
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblHelp);
            this.Controls.Add(this.monthCalendar1);
            this.Controls.Add(this.lblCycle);
            this.Controls.Add(this.txtCycle);
            this.Controls.Add(this.lblDays);
            this.Controls.Add(this.txtDays);
            this.Controls.Add(this.btnCalc);
            this.Controls.Add(this.lblResult);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CalendarForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Мөчлөгийн календарь";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private System.Windows.Forms.Label lblCycle;
        private System.Windows.Forms.TextBox txtCycle;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.TextBox txtDays;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Label lblResult;
    }
}
