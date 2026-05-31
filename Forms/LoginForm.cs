using System;
using System.Windows.Forms;
using ClotchingStoreApp.Data;
using ClotchingStoreApp.Models;
using ClotchingStoreApp.Services;

namespace ClotchingStoreApp.Forms;

public class LoginForm : Form
{
    private TextBox txtLogin;
    private TextBox txtPassword;
    private Label lblCaptcha;
    private TextBox txtCaptchaInput;
    private Button btnLogin;
    private Button btnRegister;
    private Label lblError;

    private readonly CaptchaService _captcha = new CaptchaService();
    private readonly AuthService _authService;

    public LoginForm()
    {
        _authService = new AuthService(new UserRepository());
        InitializeComponents();
        this.Load += LoginForm_Load;
    }

    private void InitializeComponents()
    {
        this.Text = "Авторизация - Магазин одежды";
        this.Size = new System.Drawing.Size(400, 300);
        this.StartPosition = FormStartPosition.CenterScreen;

        txtLogin = new TextBox { Location = new System.Drawing.Point(30, 30), Width = 250, PlaceholderText = "Логин" };
        txtPassword = new TextBox { Location = new System.Drawing.Point(30, 70), Width = 250, PasswordChar = '*', PlaceholderText = "Пароль" };
        
        lblCaptcha = new Label { Location = new System.Drawing.Point(30, 110), AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold) };
        
        txtCaptchaInput = new TextBox { Location = new System.Drawing.Point(30, 140), Width = 150, PlaceholderText = "Введите капчу" };
        
        btnLogin = new Button { Text = "Войти", Location = new System.Drawing.Point(30, 180), Width = 100 };
        btnLogin.Click += BtnLogin_Click;

        btnRegister = new Button { Text = "Регистрация", Location = new System.Drawing.Point(150, 180), Width = 100 };
        btnRegister.Click += (s, e) => { new RegisterForm().ShowDialog(); };

        lblError = new Label { Location = new System.Drawing.Point(30, 220), AutoSize = true, ForeColor = System.Drawing.Color.Red };

        Controls.Add(txtLogin);
        Controls.Add(txtPassword);
        Controls.Add(lblCaptcha);
        Controls.Add(txtCaptchaInput);
        Controls.Add(btnLogin);
        Controls.Add(btnRegister);
        Controls.Add(lblError);
    }

    private void LoginForm_Load(object sender, EventArgs e)
    {
        lblCaptcha.Text = _captcha.Generate();
    }

    private void BtnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            if (!_captcha.Validate(txtCaptchaInput.Text))
            {
                lblCaptcha.Text = _captcha.Generate();
                txtCaptchaInput.Clear();
                lblError.Text = "Неверная CAPTCHA!";
                return;
            }

            User user = _authService.Login(txtLogin.Text.Trim(), txtPassword.Text);
            MainForm mainForm = new MainForm(user);
            mainForm.Show();
            this.Hide();
        }
        catch (Exception ex)
        {
            lblCaptcha.Text = _captcha.Generate();
            txtCaptchaInput.Clear();
            lblError.Text = ex.Message;
        }
    }
}