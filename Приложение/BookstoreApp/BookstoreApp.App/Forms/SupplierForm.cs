using System.Data;
using System.Text.RegularExpressions;
using BookstoreApp.Shared.Models;
using BookstoreApp.Shared.DataAccess;

namespace BookstoreApp.Forms;

public class SupplierForm : Form
{
    private DataGridView dgvSuppliers;
    private TextBox txtName, txtPhone, txtEmail, txtAddress;
    private Button btnAdd, btnEdit, btnDelete, btnRefresh;
    private SupplierRepository _repo = new();
    private ErrorProvider _ep = new();
    private ToolTip _tip = new();
    private int _selectedId;

    public SupplierForm()
    {
        InitializeComponent();
        LoadData();
        AttachValidation();
        SetupToolTips();
    }

    private void AttachValidation()
    {
        txtName.TextChanged += (s, e) => ValidateName();
        txtEmail.TextChanged += (s, e) => ValidateEmail();
        txtPhone.TextChanged += (s, e) => ValidatePhone();

        txtPhone.KeyPress += (s, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '+')
                e.Handled = true;
        };
    }

    private void SetupToolTips()
    {
        _tip.SetToolTip(txtName, "Название поставщика, минимум 2 символа");
        _tip.SetToolTip(txtPhone, "Формат: +71234567890, от 10 до 15 цифр (необязательно)");
        _tip.SetToolTip(txtEmail, "Например: user@example.com (необязательно)");
    }

    private void ValidateName()
    {
        var v = txtName.Text.Trim();
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtName, "Введите название поставщика.");
        else if (v.Length < 2)
            _ep.SetError(txtName, "Название должно содержать минимум 2 символа.");
        else
            _ep.SetError(txtName, "");
    }

    private void ValidateEmail()
    {
        var v = txtEmail.Text.Trim();
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtEmail, "");
        else if (!Regex.IsMatch(v, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            _ep.SetError(txtEmail, "Введите корректный Email, например: user@example.com");
        else
            _ep.SetError(txtEmail, "");
    }

    private void ValidatePhone()
    {
        var v = txtPhone.Text.Trim();
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtPhone, "");
        else if (!Regex.IsMatch(v, @"^\+?\d{10,15}$"))
            _ep.SetError(txtPhone, "Телефон должен содержать от 10 до 15 цифр (международный формат).");
        else
            _ep.SetError(txtPhone, "");
    }

    private void InitializeComponent()
    {
        Text = "Поставщики";

        dgvSuppliers = new DataGridView
        {
            Location = new Point(10, 10),
            Size = new Size(960, 300),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        dgvSuppliers.SelectionChanged += DgvSuppliers_SelectionChanged;

        int y = 320;
        int lblX = 10;
        int txtX = 140;
        int txtW = 200;
        int rowH = 30;

        var lblName = new Label { Text = "Название *", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtName = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblPhone = new Label { Text = "Телефон", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtPhone = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblEmail = new Label { Text = "Email", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtEmail = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblAddress = new Label { Text = "Адрес", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtAddress = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        btnAdd = new Button { Text = "Добавить", Location = new Point(10, y), Size = new Size(100, 35), BackColor = Color.LightGreen, FlatStyle = FlatStyle.Flat };
        btnAdd.Click += BtnAdd_Click;

        btnEdit = new Button { Text = "Изменить", Location = new Point(120, y), Size = new Size(100, 35), BackColor = Color.LightSteelBlue, FlatStyle = FlatStyle.Flat };
        btnEdit.Click += BtnEdit_Click;

        btnDelete = new Button { Text = "Удалить", Location = new Point(230, y), Size = new Size(100, 35), BackColor = Color.IndianRed, FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
        btnDelete.Click += BtnDelete_Click;

        btnRefresh = new Button { Text = "Обновить", Location = new Point(340, y), Size = new Size(100, 35), FlatStyle = FlatStyle.Flat };
        btnRefresh.Click += BtnRefresh_Click;

        Controls.AddRange(new Control[] {
            dgvSuppliers,
            lblName, txtName, lblPhone, txtPhone,
            lblEmail, txtEmail, lblAddress, txtAddress,
            btnAdd, btnEdit, btnDelete, btnRefresh
        });
    }

    private void LoadData()
    {
        try
        {
            var dt = _repo.GetAll();
            dgvSuppliers.DataSource = dt;
            if (dt.Columns.Contains("SupplierId")) dgvSuppliers.Columns["SupplierId"]!.HeaderText = "ID";
            if (dt.Columns.Contains("Name")) dgvSuppliers.Columns["Name"]!.HeaderText = "Название";
            if (dt.Columns.Contains("Phone")) dgvSuppliers.Columns["Phone"]!.HeaderText = "Телефон";
            if (dt.Columns.Contains("Email")) dgvSuppliers.Columns["Email"]!.HeaderText = "Email";
            if (dt.Columns.Contains("Address")) dgvSuppliers.Columns["Address"]!.HeaderText = "Адрес";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvSuppliers_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvSuppliers.SelectedRows.Count == 0) return;
        var row = dgvSuppliers.SelectedRows[0];
        if (row.Cells["SupplierId"].Value == null) return;
        _selectedId = Convert.ToInt32(row.Cells["SupplierId"].Value);
        txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
        txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
        txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
        txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
    }

    private bool ValidateFields()
    {
        ValidateName();
        ValidateEmail();
        ValidatePhone();
        bool ok = string.IsNullOrWhiteSpace(_ep.GetError(txtName))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtEmail))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtPhone));
        if (!ok) MessageBox.Show("Проверьте правильность заполнения полей.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return ok;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (!ValidateFields()) return;
        try
        {
            var supplier = new Supplier
            {
                Name = txtName.Text.Trim(),
                Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim()
            };
            _repo.Insert(supplier);
            LoadData();
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (_selectedId == 0) { MessageBox.Show("Выберите поставщика.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (!ValidateFields()) return;
        try
        {
            var supplier = new Supplier
            {
                SupplierId = _selectedId,
                Name = txtName.Text.Trim(),
                Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim()
            };
            _repo.Update(supplier);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedId == 0) { MessageBox.Show("Выберите поставщика.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (MessageBox.Show("Удалить выбранного поставщика?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _repo.Delete(_selectedId);
            LoadData();
            _selectedId = 0;
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        LoadData();
    }

    private void ClearFields()
    {
        txtName.Clear(); txtPhone.Clear(); txtEmail.Clear(); txtAddress.Clear();
        _selectedId = 0;
    }
}
