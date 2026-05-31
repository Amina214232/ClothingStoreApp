using System;
using System.Windows.Forms;
using ClotchingStoreApp.Models;

namespace ClotchingStoreApp.Forms;

public class MainForm : Form
{
    private readonly User _currentUser;
    private MenuStrip menuStrip;
    private ToolStripMenuItem fileMenu, adminMenu, catalogMenu, helpMenu;
    private ToolStripMenuItem categoriesItem, brandsItem, clothesItem;
    private ToolStripMenuItem usersItem, attemptsItem;
    private Label lblWelcome;

    public MainForm(User user)
    {
        _currentUser = user;
        InitializeComponents();
        ApplyRolePermissions();
        this.FormClosed += (s, e) => Application.Exit();
    }

    private void InitializeComponents()
    {
        this.Text = $"Магазин одежды - Добро пожаловать, {_currentUser.FullName} ({_currentUser.RoleName})";
        this.Size = new System.Drawing.Size(900, 600);
        this.StartPosition = FormStartPosition.CenterScreen;

        menuStrip = new MenuStrip();
        fileMenu = new ToolStripMenuItem("Файл");
        var exitItem = new ToolStripMenuItem("Выход");
        exitItem.Click += (s, e) => Application.Exit();
        fileMenu.DropDownItems.Add(exitItem);

        catalogMenu = new ToolStripMenuItem("Каталог");
        categoriesItem = new ToolStripMenuItem("Категории");
        brandsItem = new ToolStripMenuItem("Бренды");
        clothesItem = new ToolStripMenuItem("Товары");
        categoriesItem.Click += (s, e) => OpenForm(new CategoriesForm());
        brandsItem.Click += (s, e) => OpenForm(new BrandsForm());
        clothesItem.Click += (s, e) => OpenForm(new ClothesForm(_currentUser));
        catalogMenu.DropDownItems.Add(categoriesItem);
        catalogMenu.DropDownItems.Add(brandsItem);
        catalogMenu.DropDownItems.Add(clothesItem);

        adminMenu = new ToolStripMenuItem("Администрирование");
        usersItem = new ToolStripMenuItem("Управление пользователями");
        attemptsItem = new ToolStripMenuItem("Журнал входов");
        usersItem.Click += (s, e) => OpenForm(new UsersManagementForm());
        attemptsItem.Click += (s, e) => OpenForm(new LoginAttemptsForm());
        adminMenu.DropDownItems.Add(usersItem);
        adminMenu.DropDownItems.Add(attemptsItem);

        helpMenu = new ToolStripMenuItem("Справка");
        var aboutItem = new ToolStripMenuItem("О программе");
        aboutItem.Click += (s, e) => MessageBox.Show("Магазин одежды v1.0\nРазработано для учебной практики", "О программе");
        helpMenu.DropDownItems.Add(aboutItem);

        menuStrip.Items.Add(fileMenu);
        menuStrip.Items.Add(catalogMenu);
        menuStrip.Items.Add(adminMenu);
        menuStrip.Items.Add(helpMenu);

        lblWelcome = new Label
        {
            Text = $"Вы вошли как {_currentUser.FullName} (роль: {_currentUser.RoleName})",
            Location = new System.Drawing.Point(20, 50),
            AutoSize = true,
            Font = new System.Drawing.Font("Segoe UI", 12)
        };

        Controls.Add(menuStrip);
        Controls.Add(lblWelcome);
        this.MainMenuStrip = menuStrip;
    }

    private void ApplyRolePermissions()
    {
        if (_currentUser.RoleName != "admin")
        {
            adminMenu.Visible = false;
        }

        if (_currentUser.RoleName == "user")
        {
            categoriesItem.Visible = false;
            brandsItem.Visible = false;
        }
    }

    private void OpenForm(Form form)
    {
        form.ShowDialog();
    }
}