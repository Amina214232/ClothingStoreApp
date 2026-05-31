using System;
using System.Windows.Forms;
using ClotchingStoreApp.Data;
using ClotchingStoreApp.Models;

namespace ClotchingStoreApp.Forms;

public class ClothesForm : Form
{
    private DataGridView dgv;
    private TextBox txtSearch;
    private Button btnSearch;
    private TextBox txtName, txtPrice, txtSize, txtQuantity, txtDesc;
    private ComboBox cbCategory, cbBrand;
    private Button btnAdd, btnUpdate, btnDelete;
    private ClothingRepository _clothesRepo = new ClothingRepository();
    private CategoryRepository _catRepo = new CategoryRepository();
    private BrandRepository _brandRepo = new BrandRepository();
    private readonly User _currentUser;

    public ClothesForm(User currentUser)
    {
        _currentUser = currentUser;
        InitializeComponents();
        LoadData();
        LoadComboBoxes();
        ApplyPermissions();
    }

    private void InitializeComponents()
    {
        this.Text = "Товары (одежда)";
        this.Size = new System.Drawing.Size(900, 600);
        this.StartPosition = FormStartPosition.CenterParent;

        dgv = new DataGridView { Location = new System.Drawing.Point(20, 80), Size = new System.Drawing.Size(840, 300), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        dgv.SelectionChanged += Dgv_SelectionChanged;

        txtSearch = new TextBox { Location = new System.Drawing.Point(20, 20), Width = 200, PlaceholderText = "Поиск..." };
        btnSearch = new Button { Text = "Найти", Location = new System.Drawing.Point(230, 18), Width = 80 };
        btnSearch.Click += (s, e) => LoadData();

        txtName = new TextBox { Location = new System.Drawing.Point(20, 400), Width = 200, PlaceholderText = "Название товара" };
        cbCategory = new ComboBox { Location = new System.Drawing.Point(230, 400), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
        cbBrand = new ComboBox { Location = new System.Drawing.Point(390, 400), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
        txtPrice = new TextBox { Location = new System.Drawing.Point(550, 400), Width = 100, PlaceholderText = "Цена" };
        txtSize = new TextBox { Location = new System.Drawing.Point(660, 400), Width = 80, PlaceholderText = "Размер" };
        txtQuantity = new TextBox { Location = new System.Drawing.Point(750, 400), Width = 80, PlaceholderText = "Кол-во" };
        txtDesc = new TextBox { Location = new System.Drawing.Point(20, 440), Width = 400, PlaceholderText = "Описание" };

        btnAdd = new Button { Text = "Добавить", Location = new System.Drawing.Point(20, 480), Width = 100 };
        btnUpdate = new Button { Text = "Изменить", Location = new System.Drawing.Point(130, 480), Width = 100 };
        btnDelete = new Button { Text = "Удалить", Location = new System.Drawing.Point(240, 480), Width = 100 };

        btnAdd.Click += BtnAdd_Click;
        btnUpdate.Click += BtnUpdate_Click;
        btnDelete.Click += BtnDelete_Click;

        Controls.Add(dgv);
        Controls.Add(txtSearch);
        Controls.Add(btnSearch);
        Controls.Add(txtName);
        Controls.Add(cbCategory);
        Controls.Add(cbBrand);
        Controls.Add(txtPrice);
        Controls.Add(txtSize);
        Controls.Add(txtQuantity);
        Controls.Add(txtDesc);
        Controls.Add(btnAdd);
        Controls.Add(btnUpdate);
        Controls.Add(btnDelete);
    }

    private void LoadComboBoxes()
    {
        var categories = _catRepo.GetAll();
        cbCategory.DataSource = categories;
        cbCategory.DisplayMember = "Name";
        cbCategory.ValueMember = "Id";

        var brands = _brandRepo.GetAll();
        cbBrand.DataSource = brands;
        cbBrand.DisplayMember = "Name";
        cbBrand.ValueMember = "Id";
    }

    private void LoadData()
    {
        dgv.DataSource = null;
        var list = _clothesRepo.GetAll(txtSearch.Text);
        dgv.DataSource = list;
        if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
        if (dgv.Columns.Contains("CategoryId")) dgv.Columns["CategoryId"].Visible = false;
        if (dgv.Columns.Contains("BrandId")) dgv.Columns["BrandId"].Visible = false;
    }

    private void Dgv_SelectionChanged(object sender, EventArgs e)
    {
        if (dgv.CurrentRow?.DataBoundItem is Clothing item)
        {
            txtName.Text = item.Name;
            cbCategory.SelectedValue = item.CategoryId;
            cbBrand.SelectedValue = item.BrandId;
            txtPrice.Text = item.Price.ToString();
            txtSize.Text = item.Size;
            txtQuantity.Text = item.Quantity.ToString();
            txtDesc.Text = item.Description;
        }
    }

    private void ApplyPermissions()
    {
        if (_currentUser.RoleName == "user")
        {
            btnAdd.Enabled = false;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            txtName.ReadOnly = true;
            cbCategory.Enabled = false;
            cbBrand.Enabled = false;
            txtPrice.ReadOnly = true;
            txtSize.ReadOnly = true;
            txtQuantity.ReadOnly = true;
            txtDesc.ReadOnly = true;
        }
    }

    private void BtnAdd_Click(object sender, EventArgs e)
    {
        if (!ValidateInput()) return;
        var clothing = new Clothing
        {
            Name = txtName.Text.Trim(),
            CategoryId = (int)cbCategory.SelectedValue,
            BrandId = (int)cbBrand.SelectedValue,
            Price = decimal.Parse(txtPrice.Text),
            Size = txtSize.Text,
            Quantity = int.Parse(txtQuantity.Text),
            Description = txtDesc.Text
        };
        _clothesRepo.Add(clothing);
        ClearFields();
        LoadData();
    }

    private void BtnUpdate_Click(object sender, EventArgs e)
    {
        if (dgv.CurrentRow?.DataBoundItem is Clothing selected)
        {
            if (!ValidateInput()) return;
            selected.Name = txtName.Text.Trim();
            selected.CategoryId = (int)cbCategory.SelectedValue;
            selected.BrandId = (int)cbBrand.SelectedValue;
            selected.Price = decimal.Parse(txtPrice.Text);
            selected.Size = txtSize.Text;
            selected.Quantity = int.Parse(txtQuantity.Text);
            selected.Description = txtDesc.Text;
            _clothesRepo.Update(selected);
            LoadData();
        }
        else MessageBox.Show("Выберите товар.");
    }

    private void BtnDelete_Click(object sender, EventArgs e)
    {
        if (dgv.CurrentRow?.DataBoundItem is Clothing selected)
        {
            if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _clothesRepo.Delete(selected.Id);
                LoadData();
                ClearFields();
            }
        }
        else MessageBox.Show("Выберите товар.");
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Введите название товара.");
            return false;
        }
        if (!decimal.TryParse(txtPrice.Text, out _))
        {
            MessageBox.Show("Некорректная цена.");
            return false;
        }
        if (!int.TryParse(txtQuantity.Text, out _))
        {
            MessageBox.Show("Некорректное количество.");
            return false;
        }
        return true;
    }

    private void ClearFields()
    {
        txtName.Clear();
        txtPrice.Clear();
        txtSize.Clear();
        txtQuantity.Clear();
        txtDesc.Clear();
        if (cbCategory.Items.Count > 0) cbCategory.SelectedIndex = 0;
        if (cbBrand.Items.Count > 0) cbBrand.SelectedIndex = 0;
    }
}