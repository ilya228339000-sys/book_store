using System.Data;
using System.Text.RegularExpressions;
using BookstoreApp.Shared.Models;
using BookstoreApp.Shared.DataAccess;

namespace BookstoreApp.Forms;

public class ClientForm : Form
{
    private DataGridView dgvClients;
    private TextBox txtSearchClients;
    private TextBox txtFullName, txtPhone, txtEmail, txtAddress;
    private MaskedTextBox txtPassword;
    private Button btnAdd, btnEdit, btnDelete, btnRefresh;
    private ClientRepository _repo = new();
    private ErrorProvider _ep = new();
    private ToolTip _tip = new();
    private int _selectedId;
    private DataTable _clientsTable;

    public ClientForm()
    {
        InitializeComponent();
        LoadData();
        AttachValidation();
        SetupToolTips();
    }

    private void AttachValidation()
    {
        txtFullName.TextChanged += (s, e) => ValidateFullName();
        txtEmail.TextChanged += (s, e) => ValidateEmail();
        txtPhone.TextChanged += (s, e) => ValidatePhone();
        txtPassword.TextChanged += (s, e) => ValidatePassword();

        txtFullName.KeyPress += (s, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '-')
                e.Handled = true;
        };
        txtPhone.KeyPress += (s, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '+')
                e.Handled = true;
        };
    }

    private void SetupToolTips()
    {
        _tip.SetToolTip(txtFullName, "ФИО, минимум 3 символа");
        _tip.SetToolTip(txtPhone, "Формат: +71234567890, от 10 до 15 цифр (необязательно)");
        _tip.SetToolTip(txtEmail, "Например: user@example.com (необязательно)");
        _tip.SetToolTip(txtPassword, "Пароль ровно 8 символов");
    }

    private void ValidateFullName()
    {
        var v = txtFullName.Text.Trim();
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtFullName, "Введите ФИО.");
        else if (v.Length < 3)
            _ep.SetError(txtFullName, "ФИО должно содержать минимум 3 символа.");
        else
            _ep.SetError(txtFullName, "");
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

    private void ValidatePassword()
    {
        if (string.IsNullOrWhiteSpace(txtPassword.Text))
            _ep.SetError(txtPassword, "Введите пароль.");
        else if (txtPassword.Text.Length != 8)
            _ep.SetError(txtPassword, "Пароль должен быть ровно 8 символов.");
        else
            _ep.SetError(txtPassword, "");
    }

    private void InitializeComponent()
    {
        Text = "Клиенты";

        txtSearchClients = new TextBox
        {
            Location = new Point(10, 10),
            Size = new Size(300, 25),
            ForeColor = Color.Gray,
            Text = "Поиск клиентов..."
        };
        txtSearchClients.Enter += (s, e) => { if (txtSearchClients.Text == "Поиск клиентов...") { txtSearchClients.Text = ""; txtSearchClients.ForeColor = Color.Black; } };
        txtSearchClients.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearchClients.Text)) { txtSearchClients.Text = "Поиск клиентов..."; txtSearchClients.ForeColor = Color.Gray; } };
        txtSearchClients.TextChanged += (s, e) => FilterClients();

        dgvClients = new DataGridView
        {
            Location = new Point(10, 42),
            Size = new Size(960, 270),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        dgvClients.SelectionChanged += DgvClients_SelectionChanged;

        int y = 320;
        int lblX = 10;
        int txtX = 140;
        int txtW = 200;
        int rowH = 30;

        var lblFullName = new Label { Text = "ФИО", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtFullName = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblPhone = new Label { Text = "Телефон", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtPhone = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblEmail = new Label { Text = "Email", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtEmail = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblAddress = new Label { Text = "Адрес доставки", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtAddress = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblPassword = new Label { Text = "Пароль", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtPassword = new MaskedTextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25), UseSystemPasswordChar = true };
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
            txtSearchClients, dgvClients,
            lblFullName, txtFullName, lblPhone, txtPhone, lblEmail, txtEmail,
            lblAddress, txtAddress, lblPassword, txtPassword,
            btnAdd, btnEdit, btnDelete, btnRefresh
        });
    }

    private void FilterClients()
    {
        if (_clientsTable == null) return;
        var text = txtSearchClients.Text.Trim();
        if (text == "" || text == "Поиск клиентов...")
            _clientsTable.DefaultView.RowFilter = "";
        else
            _clientsTable.DefaultView.RowFilter = $"FullName LIKE '%{text.Replace("'", "''")}%' OR Email LIKE '%{text.Replace("'", "''")}%' OR Phone LIKE '%{text.Replace("'", "''")}%'";
    }

    private void LoadData()
    {
        try
        {
            _clientsTable = _repo.GetAll();
            dgvClients.DataSource = _clientsTable;
            if (_clientsTable.Columns.Contains("ClientId")) dgvClients.Columns["ClientId"]!.HeaderText = "ID";
            if (_clientsTable.Columns.Contains("FullName")) dgvClients.Columns["FullName"]!.HeaderText = "ФИО";
            if (_clientsTable.Columns.Contains("Phone")) dgvClients.Columns["Phone"]!.HeaderText = "Телефон";
            if (_clientsTable.Columns.Contains("Email")) dgvClients.Columns["Email"]!.HeaderText = "Email";
            if (_clientsTable.Columns.Contains("DeliveryAddress")) dgvClients.Columns["DeliveryAddress"]!.HeaderText = "Адрес доставки";
            if (_clientsTable.Columns.Contains("Password")) dgvClients.Columns["Password"]!.Visible = false;
            FilterClients();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvClients_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvClients.SelectedRows.Count == 0) return;
        var row = dgvClients.SelectedRows[0];
        if (row.Cells["ClientId"].Value == null) return;
        _selectedId = Convert.ToInt32(row.Cells["ClientId"].Value);
        txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
        txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
        txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
        txtAddress.Text = row.Cells["DeliveryAddress"].Value?.ToString() ?? "";
        txtPassword.Clear();
    }

    private bool ValidateFields(bool isEdit)
    {
        ValidateFullName();
        ValidateEmail();
        if (!isEdit) ValidatePassword();
        ValidatePhone();
        bool ok = string.IsNullOrWhiteSpace(_ep.GetError(txtFullName))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtEmail))
               && (isEdit || string.IsNullOrWhiteSpace(_ep.GetError(txtPassword)))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtPhone));
        if (!ok) MessageBox.Show("Проверьте правильность заполнения полей.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return ok;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (!ValidateFields(false)) return;
        try
        {
            var password = txtPassword.Text;
            var client = new Client
            {
                FullName = txtFullName.Text.Trim(),
                Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                DeliveryAddress = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim(),
                Password = BCrypt.Net.BCrypt.HashPassword(password)
            };
            _repo.Insert(client);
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
        if (_selectedId == 0) { MessageBox.Show("Выберите клиента.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (!ValidateFields(true)) return;
        try
        {
            var password = txtPassword.Text;
            var client = new Client
            {
                ClientId = _selectedId,
                FullName = txtFullName.Text.Trim(),
                Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                DeliveryAddress = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim(),
                Password = string.IsNullOrEmpty(password) ? GetExistingPassword(_selectedId) : BCrypt.Net.BCrypt.HashPassword(password)
            };
            _repo.Update(client);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private string GetExistingPassword(int clientId)
    {
        var dt = _repo.GetById(clientId);
        if (dt.Rows.Count > 0)
            return dt.Rows[0]["Password"]?.ToString() ?? "";
        return "";
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedId == 0) { MessageBox.Show("Выберите клиента.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (MessageBox.Show("Удалить выбранного клиента?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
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
        txtFullName.Clear(); txtPhone.Clear(); txtEmail.Clear(); txtAddress.Clear(); txtPassword.Clear();
        _selectedId = 0;
    }
}
