using System.Data;
using System.Text.RegularExpressions;
using BookstoreApp.Shared.DataAccess;
using BookstoreApp.Shared.Models;

namespace BookstoreApp.Forms;

public partial class ClientLoginForm : Form
{
    private TextBox txtEmail;
    private TextBox txtPassword;
    private Button btnLogin;
    private Button btnRegister;
    private Button btnBack;
    private ErrorProvider _ep = new ErrorProvider();
    private ToolTip _tip = new();

    public ClientLoginForm()
    {
        InitializeComponent();
        SetupToolTips();
    }

    private void SetupToolTips()
    {
        _tip.SetToolTip(txtEmail, "Введите email, например: user@example.com");
        _tip.SetToolTip(txtPassword, "Пароль ровно 8 символов");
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
        Text = "Вход для покупателей";
        WindowState = FormWindowState.Maximized;
        BackColor = Color.FromArgb(240, 240, 245);

        var lblTitle = new Label
        {
            Text = "Вход в учётную запись",
            Size = new Size(400, 35),
            Font = new Font("Arial", 14, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(45, 45, 48)
        };

        var lblEmail = new Label { Text = "Email", Size = new Size(100, 25), Font = new Font("Arial", 10) };
        txtEmail = new TextBox { Size = new Size(250, 25), Font = new Font("Arial", 10) };
        txtEmail.TextChanged += (s, e) => ValidateEmail();

        var lblPassword = new Label { Text = "Пароль", Size = new Size(100, 25), Font = new Font("Arial", 10) };
        txtPassword = new TextBox { Size = new Size(250, 25), UseSystemPasswordChar = true, Font = new Font("Arial", 10) };
        txtPassword.TextChanged += (s, e) => ValidatePassword();

        btnLogin = new Button
        {
            Text = "Войти",
            Size = new Size(130, 38),
            BackColor = Color.FromArgb(70, 130, 180),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Arial", 10, FontStyle.Bold)
        };
        btnLogin.Click += BtnLogin_Click;

        btnRegister = new Button
        {
            Text = "Зарегистрироваться",
            Size = new Size(180, 38),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Arial", 10)
        };
        btnRegister.Click += BtnRegister_Click;

        btnBack = new Button
        {
            Text = "Назад",
            Size = new Size(100, 38),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Arial", 10)
        };
        btnBack.Click += (s, e) =>
        {
            Hide();
            var roleForm = new RoleSelectForm();
            roleForm.FormClosed += (s2, args) => Application.Exit();
            roleForm.Show();
        };

        Controls.Add(lblTitle);
        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(btnLogin);
        Controls.Add(btnRegister);
        Controls.Add(btnBack);

        Load += (s, e) => CenterControls();
        Resize += (s, e) => CenterControls();
    }

    private void CenterControls()
    {
        int cx = ClientSize.Width / 2;
        int cy = ClientSize.Height / 2;

        foreach (Control c in Controls)
        {
            if (c is Label l)
            {
                if (l.Text == "Вход в учётную запись")
                    l.Location = new Point(cx - 200, cy - 140);
                else if (l.Text == "Email")
                    l.Location = new Point(cx - 130, cy - 80);
                else if (l.Text == "Пароль")
                    l.Location = new Point(cx - 130, cy - 40);
            }
            else if (c is TextBox tb)
            {
                if (tb == txtEmail) tb.Location = new Point(cx - 20, cy - 80);
                else if (tb == txtPassword) tb.Location = new Point(cx - 20, cy - 40);
            }
            else if (c is Button b)
            {
                if (b == btnLogin) b.Location = new Point(cx - 130, cy + 10);
                else if (b == btnRegister) b.Location = new Point(cx + 20, cy + 10);
                else if (b == btnBack) b.Location = new Point(cx - 50, cy + 60);
            }
        }
    }

    private bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        var email = txtEmail.Text.Trim().ToLower();
        var password = txtPassword.Text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Заполните Email и пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!IsValidEmail(email))
        {
            MessageBox.Show("Введите корректный Email.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var clientRepo = new ClientRepository();
            var dt = clientRepo.GetByEmail(email);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Клиент с таким Email не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var row = dt.Rows[0];
            var storedPassword = row["Password"] as string ?? "";

            if (string.IsNullOrEmpty(storedPassword))
            {
                MessageBox.Show("Ошибка учётной записи. Обратитесь в поддержку.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!BCrypt.Net.BCrypt.Verify(password, storedPassword))
            {
                MessageBox.Show("Неверный пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var client = new Client
            {
                ClientId = Convert.ToInt32(row["ClientId"]),
                FullName = row["FullName"] as string ?? "",
                Email = row["Email"] as string,
                Phone = row["Phone"] as string,
                DeliveryAddress = row["DeliveryAddress"] as string
            };

            Hide();
            var mainForm = new MainForm(client);
            mainForm.FormClosed += (s2, args) => Application.Exit();
            mainForm.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        using var regForm = new ClientRegisterForm();
        if (regForm.ShowDialog() == DialogResult.OK)
        {
            var client = regForm.RegisteredClient;
            if (client != null)
            {
                Hide();
                var mainForm = new MainForm(client);
                mainForm.FormClosed += (s2, args) => Application.Exit();
                mainForm.Show();
            }
        }
    }
}
