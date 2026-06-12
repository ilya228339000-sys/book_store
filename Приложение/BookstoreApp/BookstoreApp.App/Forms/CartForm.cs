using System.Data;
using BookstoreApp.Shared.Models;
using BookstoreApp.Shared.DataAccess;

namespace BookstoreApp.Forms;

public class CartForm : Form
{
    private DataGridView dgvCart;
    private Button btnCheckout;
    private Label lblTotal;
    private ContextMenuStrip cmsCart;
    private readonly Client _client;
    private OrderRepository _orderRepo = new();
    private BookRepository _bookRepo = new();
    private EmployeeRepository _empRepo = new();
    private ClientRepository _clientRepo = new();

    public CartForm(Client client)
    {
        _client = client;
        InitializeComponent();
        LoadCart();
    }

    private void InitializeComponent()
    {
        Text = "Корзина";

        dgvCart = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };

        cmsCart = new ContextMenuStrip();
        cmsCart.Items.Add("Удалить из корзины", null, (s, e) => BtnRemove_Click(s, e));
        dgvCart.ContextMenuStrip = cmsCart;

        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 90, Padding = new Padding(10, 5, 10, 10) };

        lblTotal = new Label
        {
            Dock = DockStyle.Top,
            Height = 30,
            Font = new Font("Arial", 14, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleRight
        };

        var btnPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 45,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };

        btnCheckout = new Button { Text = "Оформить заказ", Size = new Size(200, 40), BackColor = Color.FromArgb(70, 130, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 11, FontStyle.Bold) };
        btnCheckout.Click += BtnCheckout_Click;

        btnPanel.Controls.Add(btnCheckout);
        bottomPanel.Controls.Add(lblTotal);
        bottomPanel.Controls.Add(btnPanel);
        Controls.Add(dgvCart);
        Controls.Add(bottomPanel);
    }

    private void LoadCart()
    {
        try
        {
            var dt = new DataTable();
            dt.Columns.Add("Title", typeof(string));
            dt.Columns.Add("Author", typeof(string));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("SellingPrice", typeof(decimal));
            dt.Columns.Add("Amount", typeof(decimal));

            foreach (var item in CatalogForm.Cart)
            {
                dt.Rows.Add(item.book.Title, item.book.Author, item.quantity, item.book.SellingPrice, item.quantity * item.book.SellingPrice);
            }

            dgvCart.DataSource = dt;
            if (dt.Columns.Contains("Title")) dgvCart.Columns["Title"]!.HeaderText = "Название";
            if (dt.Columns.Contains("Author")) dgvCart.Columns["Author"]!.HeaderText = "Автор";
            if (dt.Columns.Contains("Quantity")) dgvCart.Columns["Quantity"]!.HeaderText = "Количество";
            if (dt.Columns.Contains("SellingPrice")) { dgvCart.Columns["SellingPrice"]!.HeaderText = "Цена"; dgvCart.Columns["SellingPrice"]!.DefaultCellStyle.Format = "F2"; }
            if (dt.Columns.Contains("Amount")) { dgvCart.Columns["Amount"]!.HeaderText = "Сумма"; dgvCart.Columns["Amount"]!.DefaultCellStyle.Format = "F2"; }

            var total = CatalogForm.Cart.Sum(c => c.quantity * c.book.SellingPrice);
            lblTotal.Text = $"Итого: {total:F2} ₽";
            btnCheckout.Enabled = CatalogForm.Cart.Count > 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnRemove_Click(object? sender, EventArgs e)
    {
        if (dgvCart.SelectedRows.Count == 0) { MessageBox.Show("Выберите товар для удаления.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        var rowIndex = dgvCart.SelectedRows[0].Index;
        if (rowIndex >= 0 && rowIndex < CatalogForm.Cart.Count)
        {
            CatalogForm.Cart.RemoveAt(rowIndex);
            LoadCart();
        }
    }

    private void BtnCheckout_Click(object? sender, EventArgs e)
    {
        if (CatalogForm.Cart.Count == 0) { MessageBox.Show("Корзина пуста.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

        var address = ShowAddressDialog();
        if (address == null) return;

        try
        {
            var totalAmount = CatalogForm.Cart.Sum(c => c.quantity * c.book.SellingPrice);

            var clientId = _client.ClientId;

            var empDt = _empRepo.GetAll();
            int empId = empDt.Rows.Count > 0 ? Convert.ToInt32(empDt.Rows[0]["EmployeeId"]) : 1;

            var order = new CustomerOrder
            {
                ClientId = clientId,
                EmployeeId = empId,
                OrderDate = DateOnly.FromDateTime(DateTime.Now),
                TotalAmount = totalAmount,
                Status = "новый"
            };

            var orderId = _orderRepo.Insert(order);
            if (orderId == 0) { MessageBox.Show("Не удалось создать заказ.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            foreach (var item in CatalogForm.Cart)
            {
                var oi = new OrderItem
                {
                    OrderId = orderId,
                    BookId = item.book.BookId,
                    Quantity = item.quantity,
                    Price = item.book.SellingPrice,
                    Amount = item.quantity * item.book.SellingPrice
                };
                _orderRepo.AddItem(oi);

                var bookDt = _bookRepo.GetById(item.book.BookId);
                if (bookDt.Rows.Count > 0)
                {
                    var row = bookDt.Rows[0];
                    var currentStock = Convert.ToInt32(row["StockQuantity"]);
                    var book = new Book
                    {
                        BookId = item.book.BookId,
                        Author = row["Author"]?.ToString() ?? "",
                        Genre = row["Genre"]?.ToString() ?? "",
                        Publisher = row["Publisher"]?.ToString() ?? "",
                        Title = row["Title"]?.ToString() ?? "",
                        PublicationYear = row["PublicationYear"] == DBNull.Value ? null : Convert.ToInt32(row["PublicationYear"]),
                        SellingPrice = Convert.ToDecimal(row["SellingPrice"]),
                        PurchasePrice = Convert.ToDecimal(row["PurchasePrice"]),
                        StockQuantity = currentStock - item.quantity,
                        Description = row["Description"]?.ToString()
                    };
                    _bookRepo.Update(book);
                }
            }

            CatalogForm.Cart.Clear();
            LoadCart();
            MessageBox.Show($"Заказ №{orderId} оформлен!\nАдрес доставки: {address}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при оформлении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private string? ShowAddressDialog()
    {
        var form = new Form
        {
            Text = "Адрес доставки",
            Size = new Size(450, 200),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var lbl = new Label
        {
            Text = "Введите адрес доставки:",
            Location = new Point(20, 20),
            Size = new Size(400, 25)
        };

        var txt = new TextBox
        {
            Location = new Point(20, 55),
            Size = new Size(400, 25),
            Text = _client.DeliveryAddress ?? ""
        };

        var btnOk = new Button
        {
            Text = "OK",
            Location = new Point(220, 100),
            Size = new Size(90, 35),
            DialogResult = DialogResult.OK
        };

        var btnCancel = new Button
        {
            Text = "Отмена",
            Location = new Point(330, 100),
            Size = new Size(90, 35),
            DialogResult = DialogResult.Cancel
        };

        form.Controls.Add(lbl);
        form.Controls.Add(txt);
        form.Controls.Add(btnOk);
        form.Controls.Add(btnCancel);
        form.AcceptButton = btnOk;
        form.CancelButton = btnCancel;

        return form.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(txt.Text)
            ? txt.Text.Trim()
            : null;
    }
}
