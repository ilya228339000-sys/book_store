using System.Data;
using BookstoreApp.Shared.Models;
using BookstoreApp.Shared.DataAccess;

namespace BookstoreApp.Forms;

public class OrderForm : Form
{
    private DataGridView dgvOrders, dgvItems;
    private TextBox txtSearchOrders;
    private ComboBox cmbStatus;
    private Button btnChangeStatus, btnRefresh;
    private OrderRepository _repo = new();
    private int _selectedOrderId;
    private DataTable _ordersTable;

    public OrderForm()
    {
        InitializeComponent();
        LoadOrders();
    }

    private void InitializeComponent()
    {
        Text = "Заказы";

        txtSearchOrders = new TextBox
        {
            Location = new Point(10, 10),
            Size = new Size(300, 25),
            ForeColor = Color.Gray,
            Text = "Поиск заказов..."
        };
        txtSearchOrders.Enter += (s, e) => { if (txtSearchOrders.Text == "Поиск заказов...") { txtSearchOrders.Text = ""; txtSearchOrders.ForeColor = Color.Black; } };
        txtSearchOrders.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearchOrders.Text)) { txtSearchOrders.Text = "Поиск заказов..."; txtSearchOrders.ForeColor = Color.Gray; } };
        txtSearchOrders.TextChanged += (s, e) => FilterOrders();

        dgvOrders = new DataGridView
        {
            Location = new Point(10, 42),
            Size = new Size(960, 240),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;

        var lblItems = new Label { Text = "Позиции заказа", Location = new Point(10, 290), Size = new Size(200, 25), Font = new Font(Font, FontStyle.Bold) };

        dgvItems = new DataGridView
        {
            Location = new Point(10, 318),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        int y = 510;
        var lblStatus = new Label { Text = "Статус:", Location = new Point(10, y + 5), Size = new Size(60, 25), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        cmbStatus = new ComboBox
        {
            Location = new Point(70, y),
            Size = new Size(150, 25),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left
        };
        cmbStatus.Items.AddRange(new[] { "новый", "подтверждён", "отгружен", "завершён", "отменён" });

        btnChangeStatus = new Button { Text = "Изменить статус", Location = new Point(230, y), Size = new Size(140, 35), BackColor = Color.LightSteelBlue, FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        btnChangeStatus.Click += BtnChangeStatus_Click;

        btnRefresh = new Button { Text = "Обновить", Location = new Point(380, y), Size = new Size(100, 35), FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };

        Controls.AddRange(new Control[] {
            txtSearchOrders, dgvOrders, lblItems, dgvItems,
            lblStatus, cmbStatus, btnChangeStatus, btnRefresh
        });
    }

    private void FilterOrders()
    {
        if (_ordersTable == null) return;
        var text = txtSearchOrders.Text.Trim();
        if (text == "" || text == "Поиск заказов...")
            _ordersTable.DefaultView.RowFilter = "";
        else
            _ordersTable.DefaultView.RowFilter = $"CONVERT(OrderId, 'System.String') LIKE '%{text.Replace("'", "''")}%' OR ClientName LIKE '%{text.Replace("'", "''")}%' OR EmployeeName LIKE '%{text.Replace("'", "''")}%' OR Status LIKE '%{text.Replace("'", "''")}%'";
    }

    private void LoadOrders()
    {
        try
        {
            _ordersTable = _repo.GetAll();
            dgvOrders.DataSource = _ordersTable;
            if (_ordersTable.Columns.Contains("OrderId")) dgvOrders.Columns["OrderId"]!.HeaderText = "ID";
            if (_ordersTable.Columns.Contains("ClientName")) dgvOrders.Columns["ClientName"]!.HeaderText = "Клиент";
            if (_ordersTable.Columns.Contains("EmployeeName")) dgvOrders.Columns["EmployeeName"]!.HeaderText = "Сотрудник";
            if (_ordersTable.Columns.Contains("OrderDate")) dgvOrders.Columns["OrderDate"]!.HeaderText = "Дата";
            if (_ordersTable.Columns.Contains("TotalAmount")) dgvOrders.Columns["TotalAmount"]!.HeaderText = "Сумма";
            if (_ordersTable.Columns.Contains("Status")) dgvOrders.Columns["Status"]!.HeaderText = "Статус";
            if (_ordersTable.Columns.Contains("ClientId")) dgvOrders.Columns["ClientId"]!.Visible = false;
            if (_ordersTable.Columns.Contains("EmployeeId")) dgvOrders.Columns["EmployeeId"]!.Visible = false;
            FilterOrders();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvOrders_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvOrders.SelectedRows.Count == 0) return;
        var row = dgvOrders.SelectedRows[0];
        if (row.Cells["OrderId"].Value == null) return;
        _selectedOrderId = Convert.ToInt32(row.Cells["OrderId"].Value);
        cmbStatus.Text = row.Cells["Status"].Value?.ToString() ?? "";
        LoadItems();
    }

    private void LoadItems()
    {
        try
        {
            if (_selectedOrderId == 0) { dgvItems.DataSource = null; return; }
            var dt = _repo.GetItems(_selectedOrderId);
            dgvItems.DataSource = dt;
            if (dt.Columns.Contains("BookTitle")) dgvItems.Columns["BookTitle"]!.HeaderText = "Книга";
            if (dt.Columns.Contains("Quantity")) dgvItems.Columns["Quantity"]!.HeaderText = "Количество";
            if (dt.Columns.Contains("Price")) dgvItems.Columns["Price"]!.HeaderText = "Цена";
            if (dt.Columns.Contains("Amount")) dgvItems.Columns["Amount"]!.HeaderText = "Сумма";
            if (dt.Columns.Contains("OrderItemId")) dgvItems.Columns["OrderItemId"]!.Visible = false;
            if (dt.Columns.Contains("OrderId")) dgvItems.Columns["OrderId"]!.Visible = false;
            if (dt.Columns.Contains("BookId")) dgvItems.Columns["BookId"]!.Visible = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки позиций: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnChangeStatus_Click(object? sender, EventArgs e)
    {
        if (_selectedOrderId == 0) { MessageBox.Show("Выберите заказ.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (string.IsNullOrEmpty(cmbStatus.Text)) { MessageBox.Show("Выберите статус.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try
        {
            var dt = _repo.GetById(_selectedOrderId);
            if (dt.Rows.Count == 0) return;
            var row = dt.Rows[0];
            var order = new CustomerOrder
            {
                OrderId = _selectedOrderId,
                ClientId = Convert.ToInt32(row["ClientId"]),
                EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                OrderDate = DateOnly.FromDateTime(Convert.ToDateTime(row["OrderDate"])),
                TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                Status = cmbStatus.Text
            };
            _repo.Update(order);
            LoadOrders();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        LoadOrders();
    }
}
