using BookstoreApp.Shared.Models;

namespace BookstoreApp.Forms;

public class MainForm : Form
{
    private readonly Employee? _currentEmployee;
    private readonly Client? _currentClient;
    private readonly bool _isClient;
    private Panel _topPanel;
    private Panel _contentPanel;
    private Button _btnLogout;
    private List<Button> _navButtons = new();

    public MainForm(Client client)
    {
        _currentClient = client;
        _isClient = true;
        InitializeClientMode();
    }

    public MainForm(Employee employee)
    {
        _currentEmployee = employee;
        _isClient = false;
        InitializeEmployeeMode();
    }

    private Button MakeNavButton(string text, EventHandler onClick, int width = 130)
    {
        var btn = new Button
        {
            Text = text,
            Size = new Size(width, 34),
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(60, 60, 65),
            FlatAppearance = { MouseOverBackColor = Color.FromArgb(80, 80, 90) },
            TextAlign = ContentAlignment.MiddleCenter,
            UseVisualStyleBackColor = false
        };
        btn.Click += onClick;
        return btn;
    }

    private void InitializeClientMode()
    {
        Text = "Книжный магазин";
        WindowState = FormWindowState.Maximized;

        _topPanel = new Panel { Height = 44, BackColor = Color.FromArgb(45, 45, 48), Dock = DockStyle.Top };
        _contentPanel = new Panel { Dock = DockStyle.Fill };

        _navButtons.Add(MakeNavButton("Каталог", (s, e) => SwitchClientView("Каталог")));
        _navButtons.Add(MakeNavButton("Корзина", (s, e) => SwitchClientView("Корзина")));
        _navButtons.Add(MakeNavButton("Мои заказы", (s, e) => SwitchClientView("Мои заказы"), 150));

        _topPanel.Controls.AddRange(_navButtons.ToArray());

        _btnLogout = new Button
        {
            Text = "На главную",
            Size = new Size(130, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.IndianRed,
            ForeColor = Color.White,
            FlatAppearance = { MouseOverBackColor = Color.FromArgb(200, 80, 80) },
            UseVisualStyleBackColor = false
        };
        _btnLogout.Click += (s, e) => Logout();
        _topPanel.Controls.Add(_btnLogout);

        Controls.Add(_topPanel);
        Controls.Add(_contentPanel);
        _topPanel.Resize += (s, e) => LayoutTopPanel();
        LayoutTopPanel();

        SwitchClientView("Каталог");
    }

    private void InitializeEmployeeMode()
    {
        var emp = _currentEmployee!;
        Text = $"Панель управления — {emp.FullName} ({emp.PositionName})";
        WindowState = FormWindowState.Maximized;

        _topPanel = new Panel { Height = 44, BackColor = Color.FromArgb(45, 45, 48), Dock = DockStyle.Top };
        _contentPanel = new Panel { Dock = DockStyle.Fill };

        var role = emp.PositionName?.ToLower() ?? "";

        _navButtons.Add(MakeNavButton("Заказы", (s, e) => SwitchEmployeeView("Заказы")));
        _navButtons.Add(MakeNavButton("Книги", (s, e) => SwitchEmployeeView("Книги")));
        _navButtons.Add(MakeNavButton("Клиенты", (s, e) => SwitchEmployeeView("Клиенты")));

        if (role == "менеджер" || role == "директор")
        {
            _navButtons.Add(MakeNavButton("Поставщики", (s, e) => SwitchEmployeeView("Поставщики")));
            _navButtons.Add(MakeNavButton("Поставки", (s, e) => SwitchEmployeeView("Поставки")));
            _navButtons.Add(MakeNavButton("Склад", (s, e) => SwitchEmployeeView("Склад")));
            _navButtons.Add(MakeNavButton("Сводный отчёт", (s, e) => SwitchEmployeeView("Сводный отчёт"), 150));
        }

        if (role == "директор")
        {
            _navButtons.Add(MakeNavButton("Сотрудники", (s, e) => SwitchEmployeeView("Сотрудники")));
        }

        _topPanel.Controls.AddRange(_navButtons.ToArray());

        _btnLogout = new Button
        {
            Text = "На главную",
            Size = new Size(130, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.IndianRed,
            ForeColor = Color.White,
            FlatAppearance = { MouseOverBackColor = Color.FromArgb(200, 80, 80) },
            UseVisualStyleBackColor = false
        };
        _btnLogout.Click += (s, e) => Logout();
        _topPanel.Controls.Add(_btnLogout);

        Controls.Add(_topPanel);
        Controls.Add(_contentPanel);
        _topPanel.Resize += (s, e) => LayoutTopPanel();
        LayoutTopPanel();

        SwitchEmployeeView("Заказы");
    }

    private void LayoutTopPanel()
    {
        int x = 8;
        int y = 5;
        foreach (var btn in _navButtons)
        {
            btn.Location = new Point(x, y);
            x += btn.Width + 4;
        }
        _btnLogout.Location = new Point(_topPanel.ClientSize.Width - _btnLogout.Width - 8, y);
    }

    public void SwitchClientView(string view)
    {
        _contentPanel.Controls.Clear();

        Form form = view switch
        {
            "Каталог" => new CatalogForm(),
            "Корзина" => new CartForm(_currentClient!),
            "Мои заказы" => new OrderHistoryForm(_currentClient!),
            _ => new CatalogForm()
        };

        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        _contentPanel.Controls.Add(form);
        form.Show();
    }

    private void SwitchEmployeeView(string view)
    {
        _contentPanel.Controls.Clear();

        Form form = view switch
        {
            "Заказы" => new OrderForm(),
            "Книги" => new BookForm(),
            "Клиенты" => new ClientForm(),
            "Поставщики" => new SupplierForm(),
            "Поставки" => new SupplyForm(),
            "Склад" => new WarehouseForm(),
            "Сводный отчёт" => new FullReportForm(),
            "Сотрудники" => new EmployeeForm(),
            _ => new OrderForm()
        };

        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        _contentPanel.Controls.Add(form);
        form.Show();
    }

    private void Logout()
    {
        Hide();
        var roleForm = new RoleSelectForm();
        roleForm.FormClosed += (s, args) => Application.Exit();
        roleForm.Show();
    }
}
