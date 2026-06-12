namespace BookstoreApp.Forms;

public class RoleSelectForm : Form
{
    public RoleSelectForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "Книжный магазин";
        WindowState = FormWindowState.Maximized;
        BackColor = Color.FromArgb(240, 240, 245);

        var lblTitle = new Label
        {
            Text = "Добро пожаловать в книжный магазин!",
            Size = new Size(500, 40),
            Font = new Font("Arial", 16, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(45, 45, 48)
        };

        var lblSubtitle = new Label
        {
            Text = "Выберите режим работы",
            Size = new Size(500, 25),
            Font = new Font("Arial", 12),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.Gray
        };

        var btnClient = new Button
        {
            Text = "Покупатель",
            Size = new Size(360, 65),
            Font = new Font("Arial", 14, FontStyle.Bold),
            BackColor = Color.FromArgb(70, 130, 180),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { MouseOverBackColor = Color.FromArgb(100, 160, 210) }
        };
        btnClient.Click += (s, e) =>
        {
            Hide();
            var clientLogin = new ClientLoginForm();
            clientLogin.FormClosed += (s2, args) => Application.Exit();
            clientLogin.Show();
        };

        var btnEmployee = new Button
        {
            Text = "Сотрудник",
            Size = new Size(360, 65),
            Font = new Font("Arial", 14, FontStyle.Bold),
            BackColor = Color.FromArgb(60, 150, 100),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { MouseOverBackColor = Color.FromArgb(90, 180, 130) }
        };
        btnEmployee.Click += (s, e) =>
        {
            Hide();
            var employeeLogin = new EmployeeLoginForm();
            employeeLogin.FormClosed += (s2, args) => Application.Exit();
            employeeLogin.Show();
        };

        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(btnClient);
        Controls.Add(btnEmployee);

        Load += (s, e) =>
        {
            int cx = ClientSize.Width / 2;
            int cy = ClientSize.Height / 2;
            lblTitle.Location = new Point(cx - 250, cy - 160);
            lblSubtitle.Location = new Point(cx - 250, cy - 110);
            btnClient.Location = new Point(cx - 180, cy - 50);
            btnEmployee.Location = new Point(cx - 180, cy + 30);
        };
        Resize += (s, e) =>
        {
            int cx = ClientSize.Width / 2;
            int cy = ClientSize.Height / 2;
            lblTitle.Location = new Point(cx - 250, cy - 160);
            lblSubtitle.Location = new Point(cx - 250, cy - 110);
            btnClient.Location = new Point(cx - 180, cy - 50);
            btnEmployee.Location = new Point(cx - 180, cy + 30);
        };
    }
}
