using System.Data;
using BookstoreApp.Shared.Models;
using BookstoreApp.Shared.DataAccess;

namespace BookstoreApp.Forms;

public class SupplyForm : Form
{
    private DataGridView dgvSupplies, dgvItems;
    private Button btnNewSupply, btnAcceptSupply, btnRefresh;
    private SupplyRepository _repo = new();
    private BookRepository _bookRepo = new();
    private int _selectedSupplyId;

    public SupplyForm()
    {
        InitializeComponent();
        LoadSupplies();
    }

    private void InitializeComponent()
    {
        Text = "Поставки";

        var lblSupplies = new Label { Text = "Поставки", Location = new Point(10, 10), Size = new Size(200, 25), Font = new Font(Font, FontStyle.Bold) };

        dgvSupplies = new DataGridView
        {
            Location = new Point(10, 35),
            Size = new Size(960, 220),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        dgvSupplies.SelectionChanged += DgvSupplies_SelectionChanged;

        var lblItems = new Label { Text = "Позиции поставки", Location = new Point(10, 265), Size = new Size(200, 25), Font = new Font(Font, FontStyle.Bold) };

        dgvItems = new DataGridView
        {
            Location = new Point(10, 290),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        int y = 480;
        btnNewSupply = new Button { Text = "Новая поставка", Location = new Point(10, y), Size = new Size(140, 35), BackColor = Color.LightGreen, FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        btnNewSupply.Click += BtnNewSupply_Click;

        btnAcceptSupply = new Button { Text = "Принять поставку", Location = new Point(160, y), Size = new Size(150, 35), BackColor = Color.LightSteelBlue, FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        btnAcceptSupply.Click += BtnAcceptSupply_Click;

        btnRefresh = new Button { Text = "Обновить", Location = new Point(320, y), Size = new Size(100, 35), FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        btnRefresh.Click += BtnRefresh_Click;

        Controls.AddRange(new Control[] {
            lblSupplies, dgvSupplies, lblItems, dgvItems,
            btnNewSupply, btnAcceptSupply, btnRefresh
        });
    }

    private void LoadSupplies()
    {
        try
        {
            var dt = _repo.GetAll();
            dgvSupplies.DataSource = dt;
            if (dt.Columns.Contains("SupplyId")) dgvSupplies.Columns["SupplyId"]!.HeaderText = "ID";
            if (dt.Columns.Contains("SupplierName")) dgvSupplies.Columns["SupplierName"]!.HeaderText = "Поставщик";
            if (dt.Columns.Contains("EmployeeName")) dgvSupplies.Columns["EmployeeName"]!.HeaderText = "Сотрудник";
            if (dt.Columns.Contains("SupplyDate")) dgvSupplies.Columns["SupplyDate"]!.HeaderText = "Дата";
            if (dt.Columns.Contains("TotalAmount")) dgvSupplies.Columns["TotalAmount"]!.HeaderText = "Сумма";
            if (dt.Columns.Contains("Status")) dgvSupplies.Columns["Status"]!.HeaderText = "Статус";
            if (dt.Columns.Contains("SupplierId")) dgvSupplies.Columns["SupplierId"]!.Visible = false;
            if (dt.Columns.Contains("EmployeeId")) dgvSupplies.Columns["EmployeeId"]!.Visible = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvSupplies_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvSupplies.SelectedRows.Count == 0) return;
        var row = dgvSupplies.SelectedRows[0];
        if (row.Cells["SupplyId"].Value == null) return;
        _selectedSupplyId = Convert.ToInt32(row.Cells["SupplyId"].Value);
        LoadItems();
    }

    private void LoadItems()
    {
        try
        {
            if (_selectedSupplyId == 0) { dgvItems.DataSource = null; return; }
            var dt = _repo.GetItems(_selectedSupplyId);
            dgvItems.DataSource = dt;
            if (dt.Columns.Contains("BookTitle")) dgvItems.Columns["BookTitle"]!.HeaderText = "Книга";
            if (dt.Columns.Contains("Quantity")) dgvItems.Columns["Quantity"]!.HeaderText = "Количество";
            if (dt.Columns.Contains("PurchasePrice")) dgvItems.Columns["PurchasePrice"]!.HeaderText = "Цена закупки";
            if (dt.Columns.Contains("Amount")) dgvItems.Columns["Amount"]!.HeaderText = "Сумма";
            if (dt.Columns.Contains("SupplyItemId")) dgvItems.Columns["SupplyItemId"]!.Visible = false;
            if (dt.Columns.Contains("SupplyId")) dgvItems.Columns["SupplyId"]!.Visible = false;
            if (dt.Columns.Contains("BookId")) dgvItems.Columns["BookId"]!.Visible = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки позиций: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnNewSupply_Click(object? sender, EventArgs e)
    {
        using var dialog = new NewSupplyDialog();
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            LoadSupplies();
        }
    }

    private void BtnAcceptSupply_Click(object? sender, EventArgs e)
    {
        if (_selectedSupplyId == 0) { MessageBox.Show("Выберите поставку.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        try
        {
            var dt = _repo.GetById(_selectedSupplyId);
            if (dt.Rows.Count == 0) return;
            var status = dt.Rows[0]["Status"]?.ToString() ?? "";
            if (status != "заказан")
            {
                MessageBox.Show("Можно принять только поставку со статусом 'заказан'.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var itemsDt = _repo.GetItems(_selectedSupplyId);
            foreach (DataRow item in itemsDt.Rows)
            {
                var bookId = Convert.ToInt32(item["BookId"]);
                var qty = Convert.ToInt32(item["Quantity"]);
                var bookDt = _bookRepo.GetById(bookId);
                if (bookDt.Rows.Count == 0) continue;
                var currentStock = Convert.ToInt32(bookDt.Rows[0]["StockQuantity"]);
                var book = new Book
                {
                    BookId = bookId,
                    Author = bookDt.Rows[0]["Author"]?.ToString() ?? "",
                    Genre = bookDt.Rows[0]["Genre"]?.ToString() ?? "",
                    Publisher = bookDt.Rows[0]["Publisher"]?.ToString() ?? "",
                    Title = bookDt.Rows[0]["Title"]?.ToString() ?? "",
                    PublicationYear = bookDt.Rows[0]["PublicationYear"] == DBNull.Value ? null : Convert.ToInt32(bookDt.Rows[0]["PublicationYear"]),
                    SellingPrice = Convert.ToDecimal(bookDt.Rows[0]["SellingPrice"]),
                    PurchasePrice = Convert.ToDecimal(bookDt.Rows[0]["PurchasePrice"]),
                    StockQuantity = currentStock + qty,
                    Description = bookDt.Rows[0]["Description"]?.ToString()
                };
                _bookRepo.Update(book);
            }

            var supplyDt = _repo.GetById(_selectedSupplyId);
            var supplyRow = supplyDt.Rows[0];
            var supply = new Supply
            {
                SupplyId = _selectedSupplyId,
                SupplierId = Convert.ToInt32(supplyRow["SupplierId"]),
                EmployeeId = Convert.ToInt32(supplyRow["EmployeeId"]),
                SupplyDate = DateOnly.FromDateTime(Convert.ToDateTime(supplyRow["SupplyDate"])),
                TotalAmount = Convert.ToDecimal(supplyRow["TotalAmount"]),
                Status = "получен"
            };
            _repo.Update(supply);

            LoadSupplies();
            MessageBox.Show("Поставка принята. Товар оприходован на склад.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        LoadSupplies();
    }
}

public class NewSupplyDialog : Form
{
    private ComboBox cmbSupplier, cmbBook;
    private NumericUpDown nudQuantity, nudPrice;
    private ListBox lstItems;
    private Button btnAddItem, btnSave;
    private SupplierRepository _supplierRepo = new();
    private BookRepository _bookRepo = new();
    private SupplyRepository _supplyRepo = new();
    private ErrorProvider _ep = new();
    private List<(int BookId, string Title, int Quantity, decimal Price)> _items = new();

    public NewSupplyDialog()
    {
        InitializeComponent();
        LoadSuppliers();
        LoadBooks();
        AttachValidation();
    }

    private void AttachValidation()
    {
        cmbBook.SelectedIndexChanged += (s, e) => ValidateBook();
        nudQuantity.ValueChanged += (s, e) => ValidateQty();
        nudPrice.ValueChanged += (s, e) => ValidatePrice();
        cmbSupplier.SelectedIndexChanged += (s, e) => ValidateSupplier();
    }

    private void ValidateBook()
    {
        if (cmbBook.SelectedValue == null)
            _ep.SetError(cmbBook, "Выберите книгу.");
        else
            _ep.SetError(cmbBook, "");
    }

    private void ValidateQty()
    {
        if (nudQuantity.Value <= 0)
            _ep.SetError(nudQuantity, "Количество должно быть больше 0.");
        else
            _ep.SetError(nudQuantity, "");
    }

    private void ValidatePrice()
    {
        if (nudPrice.Value <= 0)
            _ep.SetError(nudPrice, "Цена закупки должна быть больше 0.");
        else
            _ep.SetError(nudPrice, "");
    }

    private void ValidateSupplier()
    {
        if (cmbSupplier.SelectedValue == null)
            _ep.SetError(cmbSupplier, "Выберите поставщика.");
        else
            _ep.SetError(cmbSupplier, "");
    }

    private void InitializeComponent()
    {
        Text = "Новая поставка";
        Size = new Size(500, 500);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        int y = 20;
        int lblX = 10;
        int ctrlX = 130;
        int ctrlW = 230;

        var lblSupplier = new Label { Text = "Поставщик", Location = new Point(lblX, y), Size = new Size(110, 25) };
        cmbSupplier = new ComboBox { Location = new Point(ctrlX, y), Size = new Size(ctrlW, 25), DropDownStyle = ComboBoxStyle.DropDownList };
        y += 35;

        var lblBook = new Label { Text = "Книга", Location = new Point(lblX, y), Size = new Size(110, 25) };
        cmbBook = new ComboBox { Location = new Point(ctrlX, y), Size = new Size(ctrlW, 25), DropDownStyle = ComboBoxStyle.DropDownList };
        cmbBook.DisplayMember = "Title";
        cmbBook.ValueMember = "BookId";
        y += 35;

        var lblQty = new Label { Text = "Количество", Location = new Point(lblX, y), Size = new Size(110, 25) };
        nudQuantity = new NumericUpDown { Location = new Point(ctrlX, y), Size = new Size(ctrlW, 25), Minimum = 1, Maximum = 99999 };
        y += 35;

        var lblPrice = new Label { Text = "Цена закупки", Location = new Point(lblX, y), Size = new Size(110, 25) };
        nudPrice = new NumericUpDown { Location = new Point(ctrlX, y), Size = new Size(ctrlW, 25), Minimum = 0, Maximum = 999999, DecimalPlaces = 2 };
        y += 35;

        btnAddItem = new Button { Text = "Добавить в список", Location = new Point(130, y), Size = new Size(150, 30), BackColor = Color.LightSteelBlue, FlatStyle = FlatStyle.Flat };
        btnAddItem.Click += BtnAddItem_Click;
        y += 40;

        var lblList = new Label { Text = "Товары в поставке:", Location = new Point(lblX, y), Size = new Size(200, 25) };
        y += 25;

        lstItems = new ListBox { Location = new Point(lblX, y), Size = new Size(460, 150) };
        y += 160;

        btnSave = new Button { Text = "Сохранить поставку", Location = new Point(150, y), Size = new Size(180, 40), BackColor = Color.LightGreen, FlatStyle = FlatStyle.Flat };
        btnSave.Click += BtnSave_Click;

        Controls.AddRange(new Control[] {
            lblSupplier, cmbSupplier,
            lblBook, cmbBook,
            lblQty, nudQuantity,
            lblPrice, nudPrice,
            btnAddItem,
            lblList, lstItems,
            btnSave
        });
    }

    private void LoadSuppliers()
    {
        var dt = _supplierRepo.GetAll();
        cmbSupplier.DataSource = dt;
        cmbSupplier.DisplayMember = "Name";
        cmbSupplier.ValueMember = "SupplierId";
    }

    private void LoadBooks()
    {
        var dt = _bookRepo.GetAll();
        cmbBook.DataSource = dt;
        cmbBook.DisplayMember = "Title";
        cmbBook.ValueMember = "BookId";
    }

    private void BtnAddItem_Click(object? sender, EventArgs e)
    {
        ValidateBook();
        ValidateQty();
        ValidatePrice();
        if (!string.IsNullOrWhiteSpace(_ep.GetError(cmbBook))
            || !string.IsNullOrWhiteSpace(_ep.GetError(nudQuantity))
            || !string.IsNullOrWhiteSpace(_ep.GetError(nudPrice)))
        {
            MessageBox.Show("Проверьте правильность заполнения полей.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var bookId = Convert.ToInt32(cmbBook.SelectedValue);
        var title = cmbBook.Text;
        var qty = (int)nudQuantity.Value;
        var price = nudPrice.Value;
        _items.Add((bookId, title, qty, price));
        lstItems.Items.Add($"{title} — {qty} шт. × {price:F2} руб.");
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        ValidateSupplier();
        if (cmbSupplier.SelectedValue == null) { MessageBox.Show("Выберите поставщика.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (_items.Count == 0) { MessageBox.Show("Добавьте хотя бы один товар.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        try
        {
            var total = _items.Sum(i => i.Quantity * i.Price);
            var supply = new Supply
            {
                SupplierId = Convert.ToInt32(cmbSupplier.SelectedValue),
                EmployeeId = 1,
                SupplyDate = DateOnly.FromDateTime(DateTime.Now),
                TotalAmount = total,
                Status = "заказан"
            };
            var supplyId = _supplyRepo.Insert(supply);
            if (supplyId == 0) { MessageBox.Show("Не удалось создать поставку.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            foreach (var item in _items)
            {
                var si = new SupplyItem
                {
                    SupplyId = supplyId,
                    BookId = item.BookId,
                    Quantity = item.Quantity,
                    PurchasePrice = item.Price,
                    Amount = item.Quantity * item.Price
                };
                _supplyRepo.AddItem(si);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
