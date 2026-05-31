using System;
using System.Windows.Forms;
using ClotchingStoreApp.Data;

namespace ClotchingStoreApp.Forms;

public class LoginAttemptsForm : Form
{
    private DataGridView dgv;
    private Button btnRefresh;
    private LoginAttemptRepository _repo = new LoginAttemptRepository();

    public LoginAttemptsForm()
    {
        InitializeComponents();
        LoadData();
    }

    private void InitializeComponents()
    {
        this.Text = "Журнал попыток входа";
        this.Size = new System.Drawing.Size(800, 500);
        this.StartPosition = FormStartPosition.CenterParent;

        dgv = new DataGridView { Location = new System.Drawing.Point(20, 20), Size = new System.Drawing.Size(740, 400), ReadOnly = true };
        btnRefresh = new Button { Text = "Обновить", Location = new System.Drawing.Point(20, 430), Width = 100 };
        btnRefresh.Click += (s, e) => LoadData();

        Controls.Add(dgv);
        Controls.Add(btnRefresh);
    }

    private void LoadData()
    {
        dgv.DataSource = null;
        var attempts = _repo.GetAll();
        dgv.DataSource = attempts;
        if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
    }
}