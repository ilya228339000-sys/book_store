using System.Text.RegularExpressions;
using BookstoreApp.Shared.DataAccess;
using BookstoreApp.Shared.Models;

namespace BookstoreApp.Forms;

public class ClientRegisterForm : Form
{
    private TextBox txtFullName;
    private TextBox txtEmail;
    private TextBox txtPhone;
    private TextBox txtPassword;
    private TextBox txtConfirmPassword;
    private Button btnRegister;
    private Button btnCancel;
    private ErrorProvider _ep = new ErrorProvider();
    private ToolTip _tip = new();

    public Client? RegisteredClient { get; private set; }

    public ClientRegisterForm()
    {
        InitializeComponent();
        AttachValidation();
        SetupToolTips();
    }

    private void SetupToolTips()
    {
        _tip.SetToolTip(txtFullName, "ФИО, только буквы, минимум 3 символа");
        _tip.SetToolTip(txtEmail, "Например: user@example.com");
        _tip.SetToolTip(txtPhone, "Формат: +71234567890, только цифры и + (необязательно)");
        _tip.SetToolTip(txtPassword, "Пароль ровно 8 символов");
        _tip.SetToolTip(txtConfirmPassword, "Повторите пароль");
    }

    private void AttachValidation()
    {
        txtFullName.TextChanged += (s, e) => ValidateFullName();
        txtFullName.KeyPress += TxtFullName_KeyPress;
        txtEmail.TextChanged += (s, e) => ValidateEmail();
        txtPhone.TextChanged += (s, e) => ValidatePhone();
        txtPhone.KeyPress += TxtPhone_KeyPress;
        txtPassword.TextChanged += (s, e) => { ValidatePassword(); if (txtConfirmPassword.Text.Length > 0) ValidateConfirmPassword(); };
        txtConfirmPassword.TextChanged += (s, e) => ValidateConfirmPassword();
    }

    private void TxtFullName_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (char.IsControl(e.KeyChar)) return;
        if (char.IsLetter(e.KeyChar) || e.KeyChar == ' ' || e.KeyChar == '-') return;
        e.Handled = true;
    }

    private void TxtPhone_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (char.IsControl(e.KeyChar)) return;
        if (char.IsDigit(e.KeyChar) || e.KeyChar == '+') return;
        e.Handled = true;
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
            _ep.SetError(txtEmail, "Введите Email.");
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
            _ep.SetError(txtPhone, "Телефон: 10-15 цифр, например +71234567890");
        else
            _ep.SetError(txtPhone, "");
    }

    private void ValidatePassword()
    {
        var v = txtPassword.Text;
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtPassword, "Введите пароль.");
        else if (v.Length != 8)
            _ep.SetError(txtPassword, "Пароль должен быть ровно 8 символов.");
        else
            _ep.SetError(txtPassword, "");
    }

    private void ValidateConfirmPassword()
    {
        if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            _ep.SetError(txtConfirmPassword, "Подтвердите пароль.");
        else if (txtPassword.Text != txtConfirmPassword.Text)
            _ep.SetError(txtConfirmPassword, "Пароли не совпадают.");
        else
            _ep.SetError(txtConfirmPassword, "");
    }

    private void InitializeComponent()
    {
        Text = "Регистрация";
        Size = new Size(420, 380);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(240, 240, 245);

        var lblTitle = new Label
        {
            Text = "Регистрация нового покупателя",
            Location = new Point(10, 10),
            Size = new Size(380, 30),
            Font = new Font("Arial", 12, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };

        int y = 55;
        int labelW = 120;
        int inputW = 250;

        Controls.Add(lblTitle);

        AddField("ФИО *", ref txtFullName, ref y, labelW, inputW);
        AddField("Email *", ref txtEmail, ref y, labelW, inputW);
        AddField("Телефон", ref txtPhone, ref y, labelW, inputW);
        AddField("Пароль *", ref txtPassword, ref y, labelW, inputW, true);
        AddField("Подтвердите пароль *", ref txtConfirmPassword, ref y, labelW, inputW, true);

        y += 10;

        btnRegister = new Button
        {
            Text = "Зарегистрироваться",
            Location = new Point(50, y),
            Size = new Size(180, 38),
            BackColor = Color.FromArgb(60, 150, 100),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Arial", 10, FontStyle.Bold)
        };
        btnRegister.Click += BtnRegister_Click;

        btnCancel = new Button
        {
            Text = "Отмена",
            Location = new Point(240, y),
            Size = new Size(120, 38),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Arial", 10)
        };
        btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

        Controls.Add(btnRegister);
        Controls.Add(btnCancel);
    }

    private void AddField(string label, ref TextBox textBox, ref int y, int labelW, int inputW, bool isPassword = false)
    {
        var lbl = new Label
        {
            Text = label,
            Location = new Point(20, y + 3),
            Size = new Size(labelW, 25),
            Font = new Font("Arial", 10)
        };
        textBox = new TextBox
        {
            Location = new Point(140, y),
            Size = new Size(inputW, 25),
            Font = new Font("Arial", 10)
        };
        if (isPassword)
            textBox.UseSystemPasswordChar = true;

        Controls.Add(lbl);
        Controls.Add(textBox);
        y += 35;
    }

    private bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    private bool ValidateFields()
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text))
        {
            MessageBox.Show("Введите ФИО.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (txtFullName.Text.Trim().Length < 3)
        {
            MessageBox.Show("ФИО должно содержать минимум 3 символа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        var email = txtEmail.Text.Trim();
        if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
        {
            MessageBox.Show("Введите корректный Email.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (!string.IsNullOrWhiteSpace(txtPhone.Text))
        {
            var phone = txtPhone.Text.Trim();
            if (!Regex.IsMatch(phone, @"^\+?\d{10,15}$"))
            {
                MessageBox.Show("Телефон: 10-15 цифр, например +71234567890", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        if (string.IsNullOrWhiteSpace(txtPassword.Text) || txtPassword.Text.Length != 8)
        {
            MessageBox.Show("Пароль должен быть ровно 8 символов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (txtPassword.Text != txtConfirmPassword.Text)
        {
            MessageBox.Show("Пароли не совпадают.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        if (!ValidateFields()) return;

        var email = txtEmail.Text.Trim().ToLower();

        try
        {
            var clientRepo = new ClientRepository();

            var existing = clientRepo.GetByEmail(email);
            if (existing.Rows.Count > 0)
            {
                MessageBox.Show("Клиент с таким Email уже зарегистрирован.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text);

            var client = new Client
            {
                FullName = txtFullName.Text.Trim(),
                Email = email,
                Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                Password = hashedPassword,
                DeliveryAddress = null
            };

            var clientId = clientRepo.Insert(client);
            if (clientId == 0)
            {
                MessageBox.Show("Не удалось зарегистрировать клиента.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            client.ClientId = clientId;
            RegisteredClient = client;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
