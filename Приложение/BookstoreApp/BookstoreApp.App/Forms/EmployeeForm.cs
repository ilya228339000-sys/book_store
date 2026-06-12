using System.Data;
using System.Text.RegularExpressions;
using BookstoreApp.Shared.Models;
using BookstoreApp.Shared.DataAccess;

namespace BookstoreApp.Forms;

public class EmployeeForm : Form
{
    private DataGridView dgvEmployees;
    private TextBox txtSearchEmployees;
    private TextBox txtFullName, txtPhone, txtEmail, txtLogin;
    private MaskedTextBox txtPassword;
    private ComboBox cmbPosition;
    private Button btnAdd, btnEdit, btnDelete, btnRefresh;
    private EmployeeRepository _repo = new();
    private ErrorProvider _ep = new();
    private ToolTip _tip = new();
    private int _selectedId;
    private DataTable _employeesTable;

    public EmployeeForm()
    {
        InitializeComponent();
        LoadPositions();
        LoadData();
        AttachValidation();
        SetupToolTips();
    }

    private void AttachValidation()
    {
        txtFullName.TextChanged += (s, e) => ValidateFullName();
        txtLogin.TextChanged += (s, e) => ValidateLogin();
        txtPassword.TextChanged += (s, e) => ValidatePassword();
        txtEmail.TextChanged += (s, e) => ValidateEmail();
        txtPhone.TextChanged += (s, e) => ValidatePhone();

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
        _tip.SetToolTip(txtLogin, "От 4 до 50 символов");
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

    private void ValidateLogin()
    {
        var v = txtLogin.Text.Trim();
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtLogin, "Введите логин.");
        else if (v.Length < 4)
            _ep.SetError(txtLogin, "Логин должен содержать от 4 до 50 символов.");
        else if (v.Length > 50)
            _ep.SetError(txtLogin, "Логин должен содержать от 4 до 50 символов.");
        else
            _ep.SetError(txtLogin, "");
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
        Text = "Сотрудники";

        txtSearchEmployees = new TextBox
        {
            Location = new Point(10, 10),
            Size = new Size(300, 25),
            ForeColor = Color.Gray,
            Text = "Поиск сотрудников..."
        };
        txtSearchEmployees.Enter += (s, e) => { if (txtSearchEmployees.Text == "Поиск сотрудников...") { txtSearchEmployees.Text = ""; txtSearchEmployees.ForeColor = Color.Black; } };
        txtSearchEmployees.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearchEmployees.Text)) { txtSearchEmployees.Text = "Поиск сотрудников..."; txtSearchEmployees.ForeColor = Color.Gray; } };
        txtSearchEmployees.TextChanged += (s, e) => FilterEmployees();

        dgvEmployees = new DataGridView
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
        dgvEmployees.SelectionChanged += DgvEmployees_SelectionChanged;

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

        var lblLogin = new Label { Text = "Логин", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtLogin = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblPassword = new Label { Text = "Пароль", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtPassword = new MaskedTextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25), UseSystemPasswordChar = true };
        y += rowH;

        var lblPosition = new Label { Text = "Должность", Location = new Point(lblX, y), Size = new Size(120, 25) };
        cmbPosition = new ComboBox { Location = new Point(txtX, y), Size = new Size(txtW, 25), DropDownStyle = ComboBoxStyle.DropDownList };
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
            txtSearchEmployees, dgvEmployees,
            lblFullName, txtFullName, lblPhone, txtPhone, lblEmail, txtEmail,
            lblLogin, txtLogin, lblPassword, txtPassword, lblPosition, cmbPosition,
            btnAdd, btnEdit, btnDelete, btnRefresh
        });
    }

    private void LoadPositions()
    {
        try
        {
            var dt = _repo.GetPositions();
            cmbPosition.DataSource = dt;
            cmbPosition.DisplayMember = "Name";
            cmbPosition.ValueMember = "PositionId";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки должностей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FilterEmployees()
    {
        if (_employeesTable == null) return;
        var text = txtSearchEmployees.Text.Trim();
        if (text == "" || text == "Поиск сотрудников...")
            _employeesTable.DefaultView.RowFilter = "";
        else
            _employeesTable.DefaultView.RowFilter = $"FullName LIKE '%{text.Replace("'", "''")}%' OR Email LIKE '%{text.Replace("'", "''")}%' OR PositionName LIKE '%{text.Replace("'", "''")}%'";
    }

    private void LoadData()
    {
        try
        {
            _employeesTable = _repo.GetAll();
            dgvEmployees.DataSource = _employeesTable;
            if (_employeesTable.Columns.Contains("EmployeeId")) dgvEmployees.Columns["EmployeeId"]!.HeaderText = "ID";
            if (_employeesTable.Columns.Contains("FullName")) dgvEmployees.Columns["FullName"]!.HeaderText = "ФИО";
            if (_employeesTable.Columns.Contains("Phone")) dgvEmployees.Columns["Phone"]!.HeaderText = "Телефон";
            if (_employeesTable.Columns.Contains("Email")) dgvEmployees.Columns["Email"]!.HeaderText = "Email";
            if (_employeesTable.Columns.Contains("Login")) dgvEmployees.Columns["Login"]!.HeaderText = "Логин";
            if (_employeesTable.Columns.Contains("PositionName")) dgvEmployees.Columns["PositionName"]!.HeaderText = "Должность";
            if (_employeesTable.Columns.Contains("Password")) dgvEmployees.Columns["Password"]!.Visible = false;
            if (_employeesTable.Columns.Contains("PositionId")) dgvEmployees.Columns["PositionId"]!.Visible = false;
            FilterEmployees();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvEmployees_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvEmployees.SelectedRows.Count == 0) return;
        var row = dgvEmployees.SelectedRows[0];
        if (row.Cells["EmployeeId"].Value == null) return;
        _selectedId = Convert.ToInt32(row.Cells["EmployeeId"].Value);
        txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
        txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
        txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
        txtLogin.Text = row.Cells["Login"].Value?.ToString() ?? "";
        txtPassword.Clear();
        if (row.Cells["PositionId"].Value != null)
            cmbPosition.SelectedValue = Convert.ToInt32(row.Cells["PositionId"].Value);
    }

    private bool ValidateFields(bool isEdit)
    {
        ValidateFullName();
        ValidateLogin();
        if (!isEdit) ValidatePassword();
        ValidateEmail();
        ValidatePhone();
        bool ok = string.IsNullOrWhiteSpace(_ep.GetError(txtFullName))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtLogin))
               && (isEdit || string.IsNullOrWhiteSpace(_ep.GetError(txtPassword)))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtEmail))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtPhone));
        if (cmbPosition.SelectedValue == null) ok = false;
        if (!ok) MessageBox.Show("Проверьте правильность заполнения полей.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return ok;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (!ValidateFields(false)) return;
        try
        {
            var password = txtPassword.Text;
            var emp = new Employee
            {
                FullName = txtFullName.Text.Trim(),
                Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                Login = txtLogin.Text.Trim(),
                Password = BCrypt.Net.BCrypt.HashPassword(password),
                PositionId = Convert.ToInt32(cmbPosition.SelectedValue)
            };
            _repo.Insert(emp);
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
        if (_selectedId == 0) { MessageBox.Show("Выберите сотрудника.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (!ValidateFields(true)) return;
        try
        {
            var password = txtPassword.Text;
            var emp = new Employee
            {
                EmployeeId = _selectedId,
                FullName = txtFullName.Text.Trim(),
                Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                Login = txtLogin.Text.Trim(),
                Password = string.IsNullOrEmpty(password) ? GetExistingPassword(_selectedId) : BCrypt.Net.BCrypt.HashPassword(password),
                PositionId = Convert.ToInt32(cmbPosition.SelectedValue)
            };
            _repo.Update(emp);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private string GetExistingPassword(int empId)
    {
        var dt = _repo.GetById(empId);
        if (dt.Rows.Count > 0)
            return dt.Rows[0]["Password"]?.ToString() ?? "";
        return "";
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedId == 0) { MessageBox.Show("Выберите сотрудника.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (MessageBox.Show("Удалить выбранного сотрудника?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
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
        txtFullName.Clear(); txtPhone.Clear(); txtEmail.Clear(); txtLogin.Clear(); txtPassword.Clear();
        _selectedId = 0;
    }
}
