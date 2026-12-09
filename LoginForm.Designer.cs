namespace CycleCare
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblUser = new Label();
            txtUser = new TextBox();
            lblPass = new Label();
            txtPass = new TextBox();
            btnLogin = new Button();
            btnRegister = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI Semibold", 26F);
            lblTitle.ForeColor = Color.FromArgb(240, 98, 146);
            lblTitle.Location = new Point(0, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(450, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🌸 Cycle Care";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 12F);
            lblSubtitle.ForeColor = Color.FromArgb(140, 110, 122);
            lblSubtitle.Location = new Point(0, 92);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(450, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Нэвтрэх";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            lblUser.Font = new Font("Segoe UI", 11F);
            lblUser.ForeColor = Color.FromArgb(140, 110, 122);
            lblUser.Location = new Point(60, 145);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(330, 25);
            lblUser.TabIndex = 2;
            lblUser.Text = "Хэрэглэгчийн нэр";
            // 
            // txtUser
            // 
            txtUser.Font = new Font("Segoe UI", 14F);
            txtUser.Location = new Point(60, 172);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(330, 32);
            txtUser.TabIndex = 0;
            // 
            // lblPass
            // 
            lblPass.Font = new Font("Segoe UI", 11F);
            lblPass.ForeColor = Color.FromArgb(140, 110, 122);
            lblPass.Location = new Point(60, 220);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(330, 25);
            lblPass.TabIndex = 4;
            lblPass.Text = "Нууц үг";
            // 
            // txtPass
            // 
            txtPass.Font = new Font("Segoe UI", 14F);
            txtPass.Location = new Point(60, 247);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(330, 32);
            txtPass.TabIndex = 1;
            txtPass.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(240, 98, 146);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(60, 310);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(330, 50);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Нэвтрэх";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(200, 140, 165);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(60, 375);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(330, 45);
            btnRegister.TabIndex = 3;
            btnRegister.Text = "Бүртгүүлэх";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 241, 246);
            ClientSize = new Size(450, 460);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
            Controls.Add(btnRegister);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cycle Care - Нэвтрэх";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnRegister;
    }
}
