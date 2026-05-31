using System;
using System.Windows.Forms;
using ClotchingStoreApp.Data;
using ClotchingStoreApp.Services;

namespace ClotchingStoreApp.Forms;

public class RegisterForm : Form
{
    private TextBox txtFullName;
    private TextBox txtLogin;
    private TextBox txtPassword;
    private TextBox txtConfirm;
    private Button btnCreate;
    private Label lblError;

    private readonly UserRepository _userRepo = new UserRepository();

    public RegisterForm()
    {
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        this.Text = "Регистрация";
        this.Size = new System.Drawing.Size(400, 300);
        this.StartPosition = FormStartPosition.CenterScreen;

        txtFullName = new TextBox { Location = new System.Drawing.Point(30, 30), Width = 250, PlaceholderText = "ФИО" };
        txtLogin = new TextBox { Location = new System.Drawing.Point(30, 70), Width = 250, PlaceholderText = "Логин (мин. 4 символа)" };
        txtPassword = new TextBox { Location = new System.Drawing.Point(30, 110), Width = 250, PasswordChar = '*', PlaceholderText = "Пароль (мин. 6 симв.)" };
        txtConfirm = new TextBox { Location = new System.Drawing.Point(30, 150), Width = 250, PasswordChar = '*', PlaceholderText = "Подтверждение пароля" };
        btnCreate = new Button { Text = "Зарегистрироваться", Location = new System.Drawing.Point(30, 190), Width = 150 };
        btnCreate.Click += BtnCreate_Click;

        lblError = new Label { Location = new System.Drawing.Point(30, 230), AutoSize = true, ForeColor = System.Drawing.Color.Red };

        Controls.Add(txtFullName);
        Controls.Add(txtLogin);
        Controls.Add(txtPassword);
        Controls.Add(txtConfirm);
        Controls.Add(btnCreate);
        Controls.Add(lblError);
    }

    private void BtnCreate_Click(object sender, EventArgs e)
    {
        string fullName = txtFullName.Text.Trim();
        string login = txtLogin.Text.Trim();
        string password = txtPassword.Text;
        string confirm = txtConfirm.Text;

        if (string.IsNullOrWhiteSpace(fullName))
        {
            lblError.Text = "Введите ФИО.";
            return;
        }
        if (login.Length < 4)
        {
            lblError.Text = "Логин должен быть не менее 4 символов.";
            return;
        }
        if (password.Length < 6)
        {
            lblError.Text = "Пароль должен быть не менее 6 символов.";
            return;
        }
        if (password != confirm)
        {
            lblError.Text = "Пароли не совпадают.";
            return;
        }
        if (_userRepo.LoginExists(login))
        {
            lblError.Text = "Логин уже занят.";
            return;
        }

        _userRepo.CreateUser(login, password, fullName, 3);
        MessageBox.Show("Пользователь зарегистрирован! Теперь войдите.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        this.Close();
    }
}