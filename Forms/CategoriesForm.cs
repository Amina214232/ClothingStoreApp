using System;
using System.Windows.Forms;
using ClotchingStoreApp.Data;
using ClotchingStoreApp.Models;

namespace ClotchingStoreApp.Forms;

public class CategoriesForm : Form
{
    private DataGridView dgv;
    private TextBox txtSearch, txtName, txtDesc;
    private Button btnSearch, btnAdd, btnUpdate, btnDelete;
    private CategoryRepository _repo = new CategoryRepository();

    public CategoriesForm()
    {
        InitializeComponents();
        LoadData();
    }

    private void InitializeComponents()
    {
        this.Text = "Категории одежды";
        this.Size = new System.Drawing.Size(700, 500);
        this.StartPosition = FormStartPosition.CenterParent;

        dgv = new DataGridView { Location = new System.Drawing.Point(20, 80), Size = new System.Drawing.Size(640, 250), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        dgv.SelectionChanged += Dgv_SelectionChanged;

        txtSearch = new TextBox { Location = new System.Drawing.Point(20, 20), Width = 200, PlaceholderText = "Поиск..." };
        btnSearch = new Button { Text = "Найти", Location = new System.Drawing.Point(230, 18), Width = 80 };
        btnSearch.Click += (s, e) => LoadData();

        txtName = new TextBox { Location = new System.Drawing.Point(20, 350), Width = 200, PlaceholderText = "Название" };
        txtDesc = new TextBox { Location = new System.Drawing.Point(230, 350), Width = 300, PlaceholderText = "Описание" };

        btnAdd = new Button { Text = "Добавить", Location = new System.Drawing.Point(20, 390), Width = 100 };
        btnUpdate = new Button { Text = "Изменить", Location = new System.Drawing.Point(130, 390), Width = 100 };
        btnDelete = new Button { Text = "Удалить", Location = new System.Drawing.Point(240, 390), Width = 100 };

        btnAdd.Click += BtnAdd_Click;
        btnUpdate.Click += BtnUpdate_Click;
        btnDelete.Click += BtnDelete_Click;

        Controls.Add(dgv);
        Controls.Add(txtSearch);
        Controls.Add(btnSearch);
        Controls.Add(txtName);
        Controls.Add(txtDesc);
        Controls.Add(btnAdd);
        Controls.Add(btnUpdate);
        Controls.Add(btnDelete);
    }

    private void LoadData()
    {
        dgv.DataSource = null;
        var list = _repo.GetAll(txtSearch.Text);
        dgv.DataSource = list;
        if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
    }

    private void Dgv_SelectionChanged(object sender, EventArgs e)
    {
        if (dgv.CurrentRow != null && dgv.CurrentRow.DataBoundItem is Category item)
        {
            txtName.Text = item.Name;
            txtDesc.Text = item.Description;
        }
    }

    private void BtnAdd_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Введите название категории.");
            return;
        }
        _repo.Add(new Category { Name = txtName.Text.Trim(), Description = txtDesc.Text });
        ClearFields();
        LoadData();
    }

    private void BtnUpdate_Click(object sender, EventArgs e)
    {
        if (dgv.CurrentRow?.DataBoundItem is Category selected)
        {
            selected.Name = txtName.Text.Trim();
            selected.Description = txtDesc.Text;
            _repo.Update(selected);
            LoadData();
        }
        else MessageBox.Show("Выберите категорию.");
    }

    private void BtnDelete_Click(object sender, EventArgs e)
    {
        if (dgv.CurrentRow?.DataBoundItem is Category selected)
        {
            if (MessageBox.Show("Удалить категорию?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _repo.Delete(selected.Id);
                LoadData();
                ClearFields();
            }
        }
        else MessageBox.Show("Выберите категорию.");
    }

    private void ClearFields()
    {
        txtName.Clear();
        txtDesc.Clear();
    }
}