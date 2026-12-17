namespace ChudoObuv.Forms
{
    partial class LoginForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм

        /// <summary>
        /// Требуемый метод для поддержки конструктора.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.loginLabel = new System.Windows.Forms.Label();
            this.loginTextBox = new System.Windows.Forms.TextBox();
            this.loginButton = new ChudoObuv.Controls.AccentButton();
            this.guestButton = new ChudoObuv.Controls.SecondaryButton();
            this.exitButton = new ChudoObuv.Controls.SecondaryButton();
            this.loginErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.loginErrorProvider)).BeginInit();
            this.SuspendLayout();
            //
            // logoPictureBox
            //
            this.logoPictureBox.Location = new System.Drawing.Point(135, 20);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new System.Drawing.Size(150, 150);
            this.logoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoPictureBox.TabIndex = 0;
            this.logoPictureBox.TabStop = false;
            //
            // titleLabel
            //
            this.titleLabel.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(20, 176);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(380, 34);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "Чудо Обувь";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // subtitleLabel
            //
            this.subtitleLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.subtitleLabel.Location = new System.Drawing.Point(20, 210);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(380, 26);
            this.subtitleLabel.TabIndex = 2;
            this.subtitleLabel.Text = "Вход в систему заказа обуви";
            this.subtitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // loginLabel
            //
            this.loginLabel.Font = new System.Drawing.Font("Calibri", 12F);
            this.loginLabel.Location = new System.Drawing.Point(60, 252);
            this.loginLabel.Name = "loginLabel";
            this.loginLabel.Size = new System.Drawing.Size(300, 24);
            this.loginLabel.TabIndex = 3;
            this.loginLabel.Text = "Логин";
            //
            // loginTextBox
            //
            this.loginTextBox.Font = new System.Drawing.Font("Calibri", 13F);
            this.loginTextBox.Location = new System.Drawing.Point(60, 278);
            this.loginTextBox.MaxLength = 50;
            this.loginTextBox.Name = "loginTextBox";
            this.loginTextBox.Size = new System.Drawing.Size(300, 29);
            this.loginTextBox.TabIndex = 4;
            this.loginTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnLoginTextBoxKeyPress);
            //
            // loginButton
            //
            this.loginButton.Location = new System.Drawing.Point(60, 324);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(300, 40);
            this.loginButton.TabIndex = 5;
            this.loginButton.Text = "Войти";
            this.loginButton.Click += new System.EventHandler(this.OnLoginButtonClick);
            //
            // guestButton
            //
            this.guestButton.Location = new System.Drawing.Point(60, 374);
            this.guestButton.Name = "guestButton";
            this.guestButton.Size = new System.Drawing.Size(300, 40);
            this.guestButton.TabIndex = 6;
            this.guestButton.Text = "Войти как гость";
            this.guestButton.Click += new System.EventHandler(this.OnGuestButtonClick);
            //
            // exitButton
            //
            this.exitButton.Location = new System.Drawing.Point(60, 424);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(300, 40);
            this.exitButton.TabIndex = 7;
            this.exitButton.Text = "Выход";
            this.exitButton.Click += new System.EventHandler(this.OnExitButtonClick);
            //
            // loginErrorProvider
            //
            this.loginErrorProvider.ContainerControl = this;
            //
            // LoginForm
            //
            this.ClientSize = new System.Drawing.Size(420, 490);
            this.AcceptButton = this.loginButton;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Controls.Add(this.logoPictureBox);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.subtitleLabel);
            this.Controls.Add(this.loginLabel);
            this.Controls.Add(this.loginTextBox);
            this.Controls.Add(this.loginButton);
            this.Controls.Add(this.guestButton);
            this.Controls.Add(this.exitButton);
            this.Name = "LoginForm";
            this.Text = "Чудо Обувь — Авторизация";
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.loginErrorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox logoPictureBox;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label loginLabel;
        private System.Windows.Forms.TextBox loginTextBox;
        private ChudoObuv.Controls.AccentButton loginButton;
        private ChudoObuv.Controls.SecondaryButton guestButton;
        private ChudoObuv.Controls.SecondaryButton exitButton;
        private System.Windows.Forms.ErrorProvider loginErrorProvider;
    }
}
