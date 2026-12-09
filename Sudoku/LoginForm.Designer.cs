namespace Sudoku
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlRegister = new Panel();
            pnlLogin = new Panel();
            btnGuest = new Button();
            lblGoToRegister = new Label();
            btnLogin = new Button();
            lblForgotPass = new Label();
            txtLoginPhone = new TextBox();
            txtLoginPass = new TextBox();
            label1 = new Label();
            lblBackToLogin = new Label();
            btnRegister = new Button();
            chkAgree = new CheckBox();
            txtRegPassConfirm = new TextBox();
            txtRegPass = new TextBox();
            txtRegPhone = new TextBox();
            txtRegLogin = new TextBox();
            lable = new Label();
            pnlRegister.SuspendLayout();
            pnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlRegister
            // 
            pnlRegister.Controls.Add(lblBackToLogin);
            pnlRegister.Controls.Add(btnRegister);
            pnlRegister.Controls.Add(chkAgree);
            pnlRegister.Controls.Add(txtRegPassConfirm);
            pnlRegister.Controls.Add(txtRegPass);
            pnlRegister.Controls.Add(txtRegPhone);
            pnlRegister.Controls.Add(txtRegLogin);
            pnlRegister.Controls.Add(lable);
            pnlRegister.Dock = DockStyle.Fill;
            pnlRegister.Location = new Point(0, 0);
            pnlRegister.Name = "pnlRegister";
            pnlRegister.Size = new Size(334, 411);
            pnlRegister.TabIndex = 1;
            // 
            // pnlLogin
            // 
            pnlLogin.Controls.Add(btnGuest);
            pnlLogin.Controls.Add(lblGoToRegister);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(lblForgotPass);
            pnlLogin.Controls.Add(txtLoginPhone);
            pnlLogin.Controls.Add(txtLoginPass);
            pnlLogin.Controls.Add(label1);
            pnlLogin.Dock = DockStyle.Fill;
            pnlLogin.Location = new Point(0, 0);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(334, 411);
            pnlLogin.TabIndex = 0;
            // 
            // btnGuest
            // 
            btnGuest.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnGuest.Location = new Point(86, 306);
            btnGuest.Name = "btnGuest";
            btnGuest.Size = new Size(163, 47);
            btnGuest.TabIndex = 8;
            btnGuest.Text = "Войти как гость";
            btnGuest.UseVisualStyleBackColor = true;
            btnGuest.Click += btnGuest_Click;
            // 
            // lblGoToRegister
            // 
            lblGoToRegister.AutoSize = true;
            lblGoToRegister.Location = new Point(64, 361);
            lblGoToRegister.Name = "lblGoToRegister";
            lblGoToRegister.Size = new Size(206, 15);
            lblGoToRegister.TabIndex = 7;
            lblGoToRegister.Text = "Впервые у нас? Зарегистрироваться";
            lblGoToRegister.Click += lblGoToRegister_Click;
            // 
            // btnLogin
            // 
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnLogin.Location = new Point(86, 253);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(163, 47);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Войти";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblForgotPass
            // 
            lblForgotPass.AutoSize = true;
            lblForgotPass.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblForgotPass.Location = new Point(105, 230);
            lblForgotPass.Name = "lblForgotPass";
            lblForgotPass.Size = new Size(124, 20);
            lblForgotPass.TabIndex = 5;
            lblForgotPass.Text = "Забыли пароль?";
            // 
            // txtLoginPhone
            // 
            txtLoginPhone.BackColor = Color.White;
            txtLoginPhone.BorderStyle = BorderStyle.FixedSingle;
            txtLoginPhone.Location = new Point(54, 120);
            txtLoginPhone.Name = "txtLoginPhone";
            txtLoginPhone.PlaceholderText = "Телефон";
            txtLoginPhone.Size = new Size(226, 23);
            txtLoginPhone.TabIndex = 4;
            // 
            // txtLoginPass
            // 
            txtLoginPass.BackColor = Color.White;
            txtLoginPass.BorderStyle = BorderStyle.FixedSingle;
            txtLoginPass.Location = new Point(54, 175);
            txtLoginPass.Name = "txtLoginPass";
            txtLoginPass.PasswordChar = '*';
            txtLoginPass.PlaceholderText = "Пароль";
            txtLoginPass.Size = new Size(226, 23);
            txtLoginPass.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(54, 63);
            label1.Name = "label1";
            label1.Size = new Size(226, 25);
            label1.TabIndex = 2;
            label1.Text = "Войти в личный кабинет";
            // 
            // lblBackToLogin
            // 
            lblBackToLogin.AutoSize = true;
            lblBackToLogin.Location = new Point(97, 345);
            lblBackToLogin.Name = "lblBackToLogin";
            lblBackToLogin.Size = new Size(141, 15);
            lblBackToLogin.TabIndex = 10;
            lblBackToLogin.Text = "Уже есть аккаунт? Войти";
            lblBackToLogin.Click += lblBackToLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(106, 287);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(132, 46);
            btnRegister.TabIndex = 9;
            btnRegister.Text = "Зарегистрироваться";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // chkAgree
            // 
            chkAgree.AutoSize = true;
            chkAgree.Location = new Point(88, 251);
            chkAgree.Name = "chkAgree";
            chkAgree.Size = new Size(158, 19);
            chkAgree.TabIndex = 8;
            chkAgree.Text = "Я согласен с политикой";
            chkAgree.UseVisualStyleBackColor = true;
            // 
            // txtRegPassConfirm
            // 
            txtRegPassConfirm.Location = new Point(54, 212);
            txtRegPassConfirm.Name = "txtRegPassConfirm";
            txtRegPassConfirm.PlaceholderText = "Подтвердите пароль";
            txtRegPassConfirm.Size = new Size(243, 23);
            txtRegPassConfirm.TabIndex = 7;
            // 
            // txtRegPass
            // 
            txtRegPass.Location = new Point(54, 173);
            txtRegPass.Name = "txtRegPass";
            txtRegPass.PlaceholderText = "Пароль";
            txtRegPass.Size = new Size(243, 23);
            txtRegPass.TabIndex = 6;
            // 
            // txtRegPhone
            // 
            txtRegPhone.Location = new Point(54, 134);
            txtRegPhone.Name = "txtRegPhone";
            txtRegPhone.PlaceholderText = "Телефон";
            txtRegPhone.Size = new Size(243, 23);
            txtRegPhone.TabIndex = 5;
            // 
            // txtRegLogin
            // 
            txtRegLogin.Location = new Point(54, 95);
            txtRegLogin.Name = "txtRegLogin";
            txtRegLogin.PlaceholderText = "Логин";
            txtRegLogin.Size = new Size(243, 23);
            txtRegLogin.TabIndex = 4;
            // 
            // lable
            // 
            lable.AutoSize = true;
            lable.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lable.Location = new Point(106, 50);
            lable.Name = "lable";
            lable.Size = new Size(121, 25);
            lable.TabIndex = 3;
            lable.Text = "Регистрация";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(334, 411);
            Controls.Add(pnlLogin);
            Controls.Add(pnlRegister);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Вход";
            pnlRegister.ResumeLayout(false);
            pnlRegister.PerformLayout();
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlRegister;
        private Label lblBackToLogin;
        private Panel pnlLogin;
        private Label lblGoToRegister;
        private Button btnLogin;
        private Label lblForgotPass;
        private TextBox txtLoginPhone;
        private TextBox txtLoginPass;
        private Label label1;
        private Button btnRegister;
        private CheckBox chkAgree;
        private TextBox txtRegPassConfirm;
        private TextBox txtRegPass;
        private TextBox txtRegPhone;
        private TextBox txtRegLogin;
        private Label lable;
        private Button btnGuest;
    }
}