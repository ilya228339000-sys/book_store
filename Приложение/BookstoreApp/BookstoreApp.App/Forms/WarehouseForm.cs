using System.Data;
using BookstoreApp.Shared.Models;
using BookstoreApp.Shared.DataAccess;

namespace BookstoreApp.Forms;

public class WarehouseForm : Form
{
    private DataGridView dgvStock;
    private Button btnLowStock, btnWriteOff, btnRefresh;
    private BookRepository _bookRepo = new();
    private WarehouseRepository _warehouseRepo = new();
    private bool _lowStockFilter;

    public WarehouseForm()
    {
        InitializeComponent();
        LoadStock();
    }

    private void InitializeComponent()
    {
        Text = "Склад";

        dgvStock = new DataGridView
        {
            Location = new Point(10, 10),
            Size = new Size(960, 450),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        int y = 470;
        btnLowStock = new Button { Text = "Показать малое наличие (<=5)", Location = new Point(10, y), Size = new Size(200, 35), FlatStyle = FlatStyle.Flat };
        btnLowStock.Click += BtnLowStock_Click;

        btnWriteOff = new Button { Text = "Списание", Location = new Point(220, y), Size = new Size(120, 35), BackColor = Color.IndianRed, FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
        btnWriteOff.Click += BtnWriteOff_Click;

        btnRefresh = new Button { Text = "Обновить", Location = new Point(350, y), Size = new Size(100, 35), FlatStyle = FlatStyle.Flat };
        btnRefresh.Click += BtnRefresh_Click;

        Controls.AddRange(new Control[] { dgvStock, btnLowStock, btnWriteOff, btnRefresh });
    }

    private void LoadStock()
    {
        try
        {
            DataTable dt;
            if (_lowStockFilter)
                dt = _bookRepo.GetLowStock(5);
            else
                dt = _bookRepo.GetAll();

            dgvStock.DataSource = dt;
            if (dt.Columns.Contains("BookId")) dgvStock.Columns["BookId"]!.HeaderText = "ID";
            if (dt.Columns.Contains("Title")) dgvStock.Columns["Title"]!.HeaderText = "Название";
            if (dt.Columns.Contains("Author")) dgvStock.Columns["Author"]!.HeaderText = "Автор";
            if (dt.Columns.Contains("Genre")) dgvStock.Columns["Genre"]!.HeaderText = "Жанр";
            if (dt.Columns.Contains("StockQuantity")) dgvStock.Columns["StockQuantity"]!.HeaderText = "Остаток";
            if (dt.Columns.Contains("SellingPrice")) dgvStock.Columns["SellingPrice"]!.HeaderText = "Цена продажи";
            if (dt.Columns.Contains("PurchasePrice")) dgvStock.Columns["PurchasePrice"]!.HeaderText = "Цена закупки";
            if (dt.Columns.Contains("Description")) dgvStock.Columns["Description"]!.Visible = false;
            if (dt.Columns.Contains("Publisher")) dgvStock.Columns["Publisher"]!.Visible = false;
            if (dt.Columns.Contains("PublicationYear")) dgvStock.Columns["PublicationYear"]!.Visible = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnLowStock_Click(object? sender, EventArgs e)
    {
        _lowStockFilter = !_lowStockFilter;
        btnLowStock.Text = _lowStockFilter ? "Показать все" : "Показать малое наличие (<=5)";
        LoadStock();
    }

    private void BtnWriteOff_Click(object? sender, EventArgs e)
    {
        using var dialog = new WriteOffDialog();
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            LoadStock();
        }
    }

    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        LoadStock();
    }
}

public class WriteOffDialog : Form
{
    private ComboBox cmbBook, cmbOperationType;
    private NumericUpDown nudQuantity;
    private TextBox txtComment;
    private Button btnSave;
    private BookRepository _bookRepo = new();
    private WarehouseRepository _warehouseRepo = new();
    private ErrorProvider _ep = new();
    private DataTable _opTypes;

    public WriteOffDialog()
    {
        InitializeComponent();
        LoadBooks();
        LoadOperationTypes();
        AttachValidation();
    }

    private void AttachValidation()
    {
        cmbBook.SelectedIndexChanged += (s, e) => ValidateBook();
        cmbOperationType.SelectedIndexChanged += (s, e) => ValidateOperationType();
        nudQuantity.ValueChanged += (s, e) => ValidateQuantity();
        txtComment.TextChanged += (s, e) => ValidateComment();
    }

    private void ValidateBook()
    {
        if (cmbBook.SelectedValue == null)
            _ep.SetError(cmbBook, "Выберите книгу.");
        else
            _ep.SetError(cmbBook, "");
    }

    private void ValidateOperationType()
    {
        if (cmbOperationType.SelectedValue == null)
            _ep.SetError(cmbOperationType, "Выберите тип операции.");
        else
            _ep.SetError(cmbOperationType, "");
    }

    private void ValidateQuantity()
    {
        if (nudQuantity.Value <= 0)
            _ep.SetError(nudQuantity, "Количество должно быть больше 0.");
        else
            _ep.SetError(nudQuantity, "");
    }

    private void ValidateComment()
    {
        if (string.IsNullOrWhiteSpace(txtComment.Text))
            _ep.SetError(txtComment, "Укажите причину списания.");
        else
            _ep.SetError(txtComment, "");
    }

    private void InitializeComponent()
    {
        Text = "Списание товара";
        Size = new Size(400, 300);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        int y = 20;
        int lblX = 10;
        int ctrlX = 120;
        int ctrlW = 240;

        var lblBook = new Label { Text = "Книга", Location = new Point(lblX, y), Size = new Size(100, 25) };
        cmbBook = new ComboBox { Location = new Point(ctrlX, y), Size = new Size(ctrlW, 25), DropDownStyle = ComboBoxStyle.DropDownList };
        cmbBook.DisplayMember = "Title";
        cmbBook.ValueMember = "BookId";
        y += 35;

        var lblType = new Label { Text = "Тип операции", Location = new Point(lblX, y), Size = new Size(100, 25) };
        cmbOperationType = new ComboBox { Location = new Point(ctrlX, y), Size = new Size(ctrlW, 25), DropDownStyle = ComboBoxStyle.DropDownList };
        cmbOperationType.DisplayMember = "Name";
        cmbOperationType.ValueMember = "OperationTypeId";
        y += 35;

        var lblQty = new Label { Text = "Количество", Location = new Point(lblX, y), Size = new Size(100, 25) };
        nudQuantity = new NumericUpDown { Location = new Point(ctrlX, y), Size = new Size(ctrlW, 25), Minimum = 1, Maximum = 99999 };
        y += 35;

        var lblComment = new Label { Text = "Причина", Location = new Point(lblX, y), Size = new Size(100, 25) };
        txtComment = new TextBox { Location = new Point(ctrlX, y), Size = new Size(ctrlW, 25) };
        y += 45;

        btnSave = new Button { Text = "Оформить списание", Location = new Point(100, y), Size = new Size(180, 35), BackColor = Color.IndianRed, FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
        btnSave.Click += BtnSave_Click;

        Controls.AddRange(new Control[] {
            lblBook, cmbBook,
            lblType, cmbOperationType,
            lblQty, nudQuantity,
            lblComment, txtComment,
            btnSave
        });
    }

    private void LoadBooks()
    {
        var dt = _bookRepo.GetAll();
        cmbBook.DataSource = dt;
        cmbBook.DisplayMember = "Title";
        cmbBook.ValueMember = "BookId";
    }

    private void LoadOperationTypes()
    {
        _opTypes = DatabaseHelper.ExecuteQuery("SELECT * FROM \"OperationTypes\" ORDER BY \"Name\"");
        cmbOperationType.DataSource = _opTypes;
        cmbOperationType.DisplayMember = "Name";
        cmbOperationType.ValueMember = "OperationTypeId";
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        ValidateBook();
        ValidateOperationType();
        ValidateQuantity();
        ValidateComment();
        if (!string.IsNullOrWhiteSpace(_ep.GetError(cmbBook))
            || !string.IsNullOrWhiteSpace(_ep.GetError(cmbOperationType))
            || !string.IsNullOrWhiteSpace(_ep.GetError(nudQuantity))
            || !string.IsNullOrWhiteSpace(_ep.GetError(txtComment)))
        {
            MessageBox.Show("Проверьте правильность заполнения полей.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var bookId = Convert.ToInt32(cmbBook.SelectedValue);
            var qty = (int)nudQuantity.Value;
            var opTypeId = Convert.ToInt32(cmbOperationType.SelectedValue);

            var bookDt = _bookRepo.GetById(bookId);
            if (bookDt.Rows.Count == 0) return;
            var currentStock = Convert.ToInt32(bookDt.Rows[0]["StockQuantity"]);
            if (qty > currentStock)
            {
                MessageBox.Show($"Недостаточно товара на складе. В наличии: {currentStock}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var op = new WarehouseOperation
            {
                BookId = bookId,
                EmployeeId = 1,
                OperationTypeId = opTypeId,
                Quantity = qty,
                OperationDate = DateOnly.FromDateTime(DateTime.Now),
                Comment = txtComment.Text.Trim()
            };
            _warehouseRepo.Insert(op);

            var row = bookDt.Rows[0];
            var book = new Book
            {
                BookId = bookId,
                Author = row["Author"]?.ToString() ?? "",
                Genre = row["Genre"]?.ToString() ?? "",
                Publisher = row["Publisher"]?.ToString() ?? "",
                Title = row["Title"]?.ToString() ?? "",
                PublicationYear = row["PublicationYear"] == DBNull.Value ? null : Convert.ToInt32(row["PublicationYear"]),
                SellingPrice = Convert.ToDecimal(row["SellingPrice"]),
                PurchasePrice = Convert.ToDecimal(row["PurchasePrice"]),
                StockQuantity = currentStock - qty,
                Description = row["Description"]?.ToString()
            };
            _bookRepo.Update(book);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
