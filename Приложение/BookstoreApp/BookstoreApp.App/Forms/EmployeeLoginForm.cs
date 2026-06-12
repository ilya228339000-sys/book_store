using System.Data;
using System.Text.RegularExpressions;
using BookstoreApp.Shared.DataAccess;

namespace BookstoreApp.Forms;

public class EmployeeLoginForm : Form
{
    private TextBox txtEmail;
    private TextBox txtPassword;
    private Button btnLogin;
    private Button btnBack;
    private ErrorProvider _ep = new();
    private ToolTip _tip = new();

    public EmployeeLoginForm()
    {
        InitializeComponent();
        SetupValidation();
        SetupToolTips();
    }

    private void SetupValidation()
    {
        txtEmail.TextChanged += (s, e) => ValidateEmail();
        txtPassword.TextChanged += (s, e) => ValidatePassword();
    }

    private void SetupToolTips()
    {
        _tip.SetToolTip(txtEmail, "Введите email, например: user@example.com");
        _tip.SetToolTip(txtPassword, "Введите рабочий пароль сотрудника");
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
        else
            _ep.SetError(txtPassword, "");
    }

    private void InitializeComponent()
    {
        Text = "Вход для сотрудников";
        WindowState = FormWindowState.Maximized;
        BackColor = Color.FromArgb(240, 240, 245);

        int totalW = 320;
        int labelW = 100;
        int inputW = 200;
        int leftX = 0; // Will be centered in Load

        var lblEmail = new Label { Text = "Email", Size = new Size(labelW, 25) };
        txtEmail = new TextBox { Size = new Size(inputW, 25) };

        var lblPassword = new Label { Text = "Пароль", Size = new Size(labelW, 25) };
        txtPassword = new TextBox { Size = new Size(inputW, 25), UseSystemPasswordChar = true };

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

        btnBack = new Button
        {
            Text = "Назад",
            Size = new Size(130, 38),
            FlatStyle = FlatStyle.Flat
        };
        btnBack.Click += (s, e) =>
        {
            Hide();
            var roleForm = new RoleSelectForm();
            roleForm.FormClosed += (s2, args) => Application.Exit();
            roleForm.Show();
        };

        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(btnLogin);
        Controls.Add(btnBack);

        Load += (s, e) => CenterLoginControls(totalW, labelW, inputW, leftX);
        Resize += (s, e) => CenterLoginControls(totalW, labelW, inputW, leftX);
    }

    private void CenterLoginControls(int totalW, int labelW, int inputW, int leftX)
    {
        int cx = ClientSize.Width / 2;
        int cy = ClientSize.Height / 2;
        int startX = cx - totalW / 2;

        foreach (Control c in Controls)
        {
            if (c is Label l)
            {
                if (l.Text == "Email") l.Location = new Point(startX, cy - 80);
                else if (l.Text == "Пароль") l.Location = new Point(startX, cy - 40);
            }
            else if (c is TextBox tb)
            {
                if (tb == txtEmail) tb.Location = new Point(startX + labelW, cy - 80);
                else if (tb == txtPassword) tb.Location = new Point(startX + labelW, cy - 40);
            }
        }

        btnLogin.Location = new Point(startX, cy + 10);
        btnBack.Location = new Point(startX + 150, cy + 10);
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        ValidateEmail();
        ValidatePassword();
        if (!string.IsNullOrWhiteSpace(_ep.GetError(txtEmail))
            || !string.IsNullOrWhiteSpace(_ep.GetError(txtPassword)))
            return;

        var email = txtEmail.Text.Trim();
        var password = txtPassword.Text;

        try
        {
            var empRepo = new EmployeeRepository();
            DataRow? empRow = null;
            foreach (DataRow r in empRepo.GetAll().Rows)
            {
                if ((r["Email"] as string ?? "").Equals(email, StringComparison.OrdinalIgnoreCase))
                {
                    empRow = r;
                    break;
                }
            }

            if (empRow == null)
            {
                MessageBox.Show("Сотрудник не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var storedPassword = empRow["Password"] as string ?? "";
            if (!BCrypt.Net.BCrypt.Verify(password, storedPassword) && password != storedPassword)
            {
                MessageBox.Show("Неверный пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var employee = new BookstoreApp.Shared.Models.Employee
            {
                EmployeeId = Convert.ToInt32(empRow["EmployeeId"]),
                FullName = empRow["FullName"] as string ?? "",
                Email = empRow["Email"] as string,
                PositionName = empRow["PositionName"] as string ?? "",
                Login = empRow["Login"] as string ?? ""
            };

            Hide();
            var mainForm = new MainForm(employee);
            mainForm.FormClosed += (s2, args) => Application.Exit();
            mainForm.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
