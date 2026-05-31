using System;
using System.Windows.Forms;
using ClotchingStoreApp.Data;
using ClotchingStoreApp.Models;

namespace ClotchingStoreApp.Forms;

public class UsersManagementForm : Form
{
    private DataGridView dgv;
    private ComboBox cbRoles;
    private Button btnSetRole, btnToggleActive;
    private UserRepository _userRepo = new UserRepository();
    private RoleRepository _roleRepo = new RoleRepository();

    public UsersManagementForm()
    {
        InitializeComponents();
        LoadUsers();
        LoadRoles();
    }

    private void InitializeComponents()
    {
        this.Text = "Управление пользователями";
        this.Size = new System.Drawing.Size(700, 500);
        this.StartPosition = FormStartPosition.CenterParent;

        dgv = new DataGridView { Location = new System.Drawing.Point(20, 20), Size = new System.Drawing.Size(640, 300), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        cbRoles = new ComboBox { Location = new System.Drawing.Point(20, 340), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
        btnSetRole = new Button { Text = "Сменить роль", Location = new System.Drawing.Point(180, 338), Width = 120 };
        btnToggleActive = new Button { Text = "Заблокировать/Активировать", Location = new System.Drawing.Point(310, 338), Width = 180 };

        btnSetRole.Click += BtnSetRole_Click;
        btnToggleActive.Click += BtnToggleActive_Click;

        Controls.Add(dgv);
        Controls.Add(cbRoles);
        Controls.Add(btnSetRole);
        Controls.Add(btnToggleActive);
    }

    private void LoadUsers()
    {
        var users = _userRepo.GetAllUsers();
        dgv.DataSource = users;
        if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
        if (dgv.Columns.Contains("PasswordHash")) dgv.Columns["PasswordHash"].Visible = false;
        if (dgv.Columns.Contains("PasswordSalt")) dgv.Columns["PasswordSalt"].Visible = false;
        if (dgv.Columns.Contains("CreatedAt")) dgv.Columns["CreatedAt"].Visible = false;
    }

    private void LoadRoles()
    {
        var roles = _roleRepo.GetAll();
        cbRoles.DataSource = roles;
        cbRoles.DisplayMember = "Name";
        cbRoles.ValueMember = "Id";
    }

    private void BtnSetRole_Click(object sender, EventArgs e)
    {
        if (dgv.CurrentRow?.DataBoundItem is User selected)
        {
            int newRoleId = (int)cbRoles.SelectedValue;
            _userRepo.UpdateUserRole(selected.Id, newRoleId);
            LoadUsers();
            MessageBox.Show("Роль изменена.");
        }
        else MessageBox.Show("Выберите пользователя.");
    }

    private void BtnToggleActive_Click(object sender, EventArgs e)
    {
        if (dgv.CurrentRow?.DataBoundItem is User selected)
        {
            bool newStatus = !selected.IsActive;
            _userRepo.SetUserActive(selected.Id, newStatus);
            LoadUsers();
            MessageBox.Show(newStatus ? "Пользователь активирован." : "Пользователь заблокирован.");
        }
        else MessageBox.Show("Выберите пользователя.");
    }
}