using System.Data;
using BookstoreApp.Shared.Models;
using BookstoreApp.Shared.DataAccess;

namespace BookstoreApp.Forms;

public class OrderHistoryForm : Form
{
    private readonly Client _client;
    private DataGridView dgvOrders, dgvItems;
    private OrderRepository _repo = new();

    public OrderHistoryForm(Client client)
    {
        _client = client;
        InitializeComponent();
        LoadOrders(_client.ClientId);
    }

    private void InitializeComponent()
    {
        Text = "Мои заказы";

        var lblWelcome = new Label
        {
            Text = $"Заказы покупателя: {_client.FullName}",
            Location = new Point(10, 10),
            Size = new Size(600, 25),
            Font = new Font("Arial", 11, FontStyle.Bold),
            ForeColor = Color.FromArgb(45, 45, 48)
        };

        var lblOrders = new Label { Text = "Заказы", Location = new Point(10, 40), Size = new Size(200, 25), Font = new Font(Font, FontStyle.Bold) };

        dgvOrders = new DataGridView
        {
            Location = new Point(10, 65),
            Size = new Size(980, 300),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;

        var lblItems = new Label { Text = "Позиции заказа", Location = new Point(10, 375), Size = new Size(200, 25), Font = new Font(Font, FontStyle.Bold) };

        dgvItems = new DataGridView
        {
            Location = new Point(10, 400),
            Size = new Size(980, 280),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
        };

        Controls.AddRange(new Control[] { lblWelcome, lblOrders, dgvOrders, lblItems, dgvItems });
    }

    private void LoadOrders(int clientId)
    {
        try
        {
            var dt = _repo.GetByClient(clientId);
            dgvOrders.DataSource = dt;
            if (dt.Columns.Contains("OrderId")) dgvOrders.Columns["OrderId"]!.HeaderText = "ID";
            if (dt.Columns.Contains("EmployeeName")) dgvOrders.Columns["EmployeeName"]!.HeaderText = "Сотрудник";
            if (dt.Columns.Contains("OrderDate")) dgvOrders.Columns["OrderDate"]!.HeaderText = "Дата";
            if (dt.Columns.Contains("TotalAmount")) dgvOrders.Columns["TotalAmount"]!.HeaderText = "Сумма";
            if (dt.Columns.Contains("Status")) dgvOrders.Columns["Status"]!.HeaderText = "Статус";
            if (dt.Columns.Contains("ClientName")) dgvOrders.Columns["ClientName"]!.Visible = false;
            if (dt.Columns.Contains("ClientId")) dgvOrders.Columns["ClientId"]!.Visible = false;
            if (dt.Columns.Contains("EmployeeId")) dgvOrders.Columns["EmployeeId"]!.Visible = false;

            dgvItems.DataSource = null;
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
        var orderId = Convert.ToInt32(row.Cells["OrderId"].Value);
        LoadItems(orderId);
    }

    private void LoadItems(int orderId)
    {
        try
        {
            var dt = _repo.GetItems(orderId);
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
}
