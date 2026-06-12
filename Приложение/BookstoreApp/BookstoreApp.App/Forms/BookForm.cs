using System.Data;
using BookstoreApp.Shared.Models;
using BookstoreApp.Shared.DataAccess;

namespace BookstoreApp.Forms;

public class BookForm : Form
{
    private DataGridView dgvBooks;
    private TextBox txtSearchBooks;
    private TextBox txtTitle, txtAuthor, txtGenre, txtPublisher, txtPubYear, txtSellPrice, txtBuyPrice, txtStock, txtDescription;
    private Button btnAdd, btnEdit, btnDelete, btnRefresh;
    private BookRepository _repo = new();
    private ErrorProvider _ep = new();
    private ToolTip _tip = new();
    private int _selectedId;
    private DataTable _booksTable;

    public BookForm()
    {
        InitializeComponent();
        LoadData();
        AttachValidation();
        SetupToolTips();
    }

    private void AttachValidation()
    {
        txtTitle.TextChanged += (s, e) => ValidateTitle();
        txtAuthor.TextChanged += (s, e) => ValidateAuthor();
        txtGenre.TextChanged += (s, e) => ValidateGenre();
        txtPublisher.TextChanged += (s, e) => ValidatePublisher();
        txtPubYear.TextChanged += (s, e) => ValidatePubYear();
        txtSellPrice.TextChanged += (s, e) => ValidateSellPrice();
        txtBuyPrice.TextChanged += (s, e) => ValidateBuyPrice();
        txtStock.TextChanged += (s, e) => ValidateStock();

        txtAuthor.KeyPress += (s, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '-' && e.KeyChar != '.')
                e.Handled = true;
        };
        txtPubYear.KeyPress += (s, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        };
        txtSellPrice.KeyPress += (s, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
                e.Handled = true;
        };
        txtBuyPrice.KeyPress += (s, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
                e.Handled = true;
        };
        txtStock.KeyPress += (s, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        };
    }

    private void SetupToolTips()
    {
        _tip.SetToolTip(txtTitle, "Название книги, до 200 символов");
        _tip.SetToolTip(txtAuthor, "Автор, от 2 до 100 символов");
        _tip.SetToolTip(txtGenre, "Жанр книги");
        _tip.SetToolTip(txtPublisher, "Издательство");
        _tip.SetToolTip(txtPubYear, "Год издания (1000-2100), необязательно");
        _tip.SetToolTip(txtSellPrice, "Цена продажи, > 0");
        _tip.SetToolTip(txtBuyPrice, "Цена закупки, > 0");
        _tip.SetToolTip(txtStock, "Количество на складе, необязательно");
    }

    private void ValidateTitle()
    {
        var v = txtTitle.Text.Trim();
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtTitle, "Введите название книги.");
        else if (v.Length > 200)
            _ep.SetError(txtTitle, "Название должно быть до 200 символов.");
        else
            _ep.SetError(txtTitle, "");
    }

    private void ValidateAuthor()
    {
        var v = txtAuthor.Text.Trim();
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtAuthor, "Введите автора.");
        else if (v.Length < 2)
            _ep.SetError(txtAuthor, "Автор должен содержать минимум 2 символа.");
        else if (v.Length > 100)
            _ep.SetError(txtAuthor, "Автор должен быть до 100 символов.");
        else
            _ep.SetError(txtAuthor, "");
    }

    private void ValidateGenre()
    {
        var v = txtGenre.Text.Trim();
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtGenre, "Введите жанр.");
        else
            _ep.SetError(txtGenre, "");
    }

    private void ValidatePublisher()
    {
        var v = txtPublisher.Text.Trim();
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtPublisher, "Введите издателя.");
        else
            _ep.SetError(txtPublisher, "");
    }

    private void ValidatePubYear()
    {
        var v = txtPubYear.Text.Trim();
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtPubYear, "");
        else if (!int.TryParse(v, out var year) || year < 1000 || year > 2100)
            _ep.SetError(txtPubYear, "Год должен быть числом от 1000 до 2100.");
        else
            _ep.SetError(txtPubYear, "");
    }

    private void ValidateSellPrice()
    {
        var v = txtSellPrice.Text.Trim();
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtSellPrice, "Введите цену продажи.");
        else if (!decimal.TryParse(v, out var p) || p <= 0)
            _ep.SetError(txtSellPrice, "Цена должна быть > 0.");
        else
            _ep.SetError(txtSellPrice, "");
    }

    private void ValidateBuyPrice()
    {
        var v = txtBuyPrice.Text.Trim();
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtBuyPrice, "Введите цену закупки.");
        else if (!decimal.TryParse(v, out var p) || p <= 0)
            _ep.SetError(txtBuyPrice, "Цена должна быть > 0.");
        else
            _ep.SetError(txtBuyPrice, "");
    }

    private void ValidateStock()
    {
        var v = txtStock.Text.Trim();
        if (string.IsNullOrWhiteSpace(v))
            _ep.SetError(txtStock, "");
        else if (!int.TryParse(v, out var s) || s < 0)
            _ep.SetError(txtStock, "Количество должно быть >= 0.");
        else
            _ep.SetError(txtStock, "");
    }

    private void InitializeComponent()
    {
        Text = "Книги";

        txtSearchBooks = new TextBox
        {
            Location = new Point(10, 10),
            Size = new Size(300, 25),
            ForeColor = Color.Gray,
            Text = "Поиск книг..."
        };
        txtSearchBooks.Enter += (s, e) => { if (txtSearchBooks.Text == "Поиск книг...") { txtSearchBooks.Text = ""; txtSearchBooks.ForeColor = Color.Black; } };
        txtSearchBooks.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearchBooks.Text)) { txtSearchBooks.Text = "Поиск книг..."; txtSearchBooks.ForeColor = Color.Gray; } };
        txtSearchBooks.TextChanged += (s, e) => FilterBooks();

        dgvBooks = new DataGridView
        {
            Location = new Point(10, 42),
            Size = new Size(960, 270),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        dgvBooks.SelectionChanged += DgvBooks_SelectionChanged;

        int y = 320;
        int lblX = 10;
        int txtX = 140;
        int txtW = 200;
        int rowH = 30;

        var lblTitle = new Label { Text = "Название", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtTitle = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblAuthor = new Label { Text = "Автор", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtAuthor = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblGenre = new Label { Text = "Жанр", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtGenre = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblPublisher = new Label { Text = "Издатель", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtPublisher = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblPubYear = new Label { Text = "Год издания", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtPubYear = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblSellPrice = new Label { Text = "Цена продажи", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtSellPrice = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblBuyPrice = new Label { Text = "Цена закупки", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtBuyPrice = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblStock = new Label { Text = "В наличии", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtStock = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 25) };
        y += rowH;

        var lblDesc = new Label { Text = "Описание", Location = new Point(lblX, y), Size = new Size(120, 25) };
        txtDescription = new TextBox { Location = new Point(txtX, y), Size = new Size(txtW, 50), Multiline = true };
        y += 55;

        btnAdd = new Button { Text = "Добавить", Location = new Point(10, y), Size = new Size(100, 35), BackColor = Color.LightGreen, FlatStyle = FlatStyle.Flat };
        btnAdd.Click += BtnAdd_Click;

        btnEdit = new Button { Text = "Изменить", Location = new Point(120, y), Size = new Size(100, 35), BackColor = Color.LightSteelBlue, FlatStyle = FlatStyle.Flat };
        btnEdit.Click += BtnEdit_Click;

        btnDelete = new Button { Text = "Удалить", Location = new Point(230, y), Size = new Size(100, 35), BackColor = Color.IndianRed, FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
        btnDelete.Click += BtnDelete_Click;

        btnRefresh = new Button { Text = "Обновить", Location = new Point(340, y), Size = new Size(100, 35), FlatStyle = FlatStyle.Flat };
        btnRefresh.Click += BtnRefresh_Click;

        Controls.AddRange(new Control[] {
            txtSearchBooks, dgvBooks,
            lblTitle, txtTitle, lblAuthor, txtAuthor, lblGenre, txtGenre,
            lblPublisher, txtPublisher, lblPubYear, txtPubYear,
            lblSellPrice, txtSellPrice, lblBuyPrice, txtBuyPrice,
            lblStock, txtStock, lblDesc, txtDescription,
            btnAdd, btnEdit, btnDelete, btnRefresh
        });
    }

    private void FilterBooks()
    {
        if (_booksTable == null) return;
        var text = txtSearchBooks.Text.Trim();
        if (text == "" || text == "Поиск книг...")
            _booksTable.DefaultView.RowFilter = "";
        else
            _booksTable.DefaultView.RowFilter = $"Title LIKE '%{text.Replace("'", "''")}%' OR Author LIKE '%{text.Replace("'", "''")}%' OR Genre LIKE '%{text.Replace("'", "''")}%' OR Publisher LIKE '%{text.Replace("'", "''")}%'";
    }

    private void LoadData()
    {
        try
        {
            _booksTable = _repo.GetAll();
            dgvBooks.DataSource = _booksTable;
            if (_booksTable.Columns.Contains("BookId")) dgvBooks.Columns["BookId"]!.HeaderText = "ID";
            if (_booksTable.Columns.Contains("Title")) dgvBooks.Columns["Title"]!.HeaderText = "Название";
            if (_booksTable.Columns.Contains("Author")) dgvBooks.Columns["Author"]!.HeaderText = "Автор";
            if (_booksTable.Columns.Contains("Genre")) dgvBooks.Columns["Genre"]!.HeaderText = "Жанр";
            if (_booksTable.Columns.Contains("Publisher")) dgvBooks.Columns["Publisher"]!.HeaderText = "Издатель";
            if (_booksTable.Columns.Contains("PublicationYear")) dgvBooks.Columns["PublicationYear"]!.HeaderText = "Год";
            if (_booksTable.Columns.Contains("SellingPrice")) dgvBooks.Columns["SellingPrice"]!.HeaderText = "Цена продажи";
            if (_booksTable.Columns.Contains("PurchasePrice")) dgvBooks.Columns["PurchasePrice"]!.HeaderText = "Цена закупки";
            if (_booksTable.Columns.Contains("StockQuantity")) dgvBooks.Columns["StockQuantity"]!.HeaderText = "В наличии";
            if (_booksTable.Columns.Contains("Description")) dgvBooks.Columns["Description"]!.HeaderText = "Описание";
            FilterBooks();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvBooks_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvBooks.SelectedRows.Count == 0) return;
        var row = dgvBooks.SelectedRows[0];
        if (row.Cells["BookId"].Value == null) return;
        _selectedId = Convert.ToInt32(row.Cells["BookId"].Value);
        txtTitle.Text = row.Cells["Title"].Value?.ToString() ?? "";
        txtAuthor.Text = row.Cells["Author"].Value?.ToString() ?? "";
        txtGenre.Text = row.Cells["Genre"].Value?.ToString() ?? "";
        txtPublisher.Text = row.Cells["Publisher"].Value?.ToString() ?? "";
        txtPubYear.Text = row.Cells["PublicationYear"].Value?.ToString() ?? "";
        txtSellPrice.Text = row.Cells["SellingPrice"].Value?.ToString() ?? "";
        txtBuyPrice.Text = row.Cells["PurchasePrice"].Value?.ToString() ?? "";
        txtStock.Text = row.Cells["StockQuantity"].Value?.ToString() ?? "";
        txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
    }

    private bool ValidateFields()
    {
        ValidateTitle();
        ValidateAuthor();
        ValidateGenre();
        ValidatePublisher();
        ValidatePubYear();
        ValidateSellPrice();
        ValidateBuyPrice();
        ValidateStock();
        bool ok = string.IsNullOrWhiteSpace(_ep.GetError(txtTitle))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtAuthor))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtGenre))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtPublisher))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtPubYear))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtSellPrice))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtBuyPrice))
               && string.IsNullOrWhiteSpace(_ep.GetError(txtStock));
        if (!ok) MessageBox.Show("Проверьте правильность заполнения полей.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return ok;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (!ValidateFields()) return;
        try
        {
            var book = new Book
            {
                Title = txtTitle.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                Genre = txtGenre.Text.Trim(),
                Publisher = txtPublisher.Text.Trim(),
                PublicationYear = int.TryParse(txtPubYear.Text.Trim(), out var y) ? y : null,
                SellingPrice = decimal.TryParse(txtSellPrice.Text.Trim(), out var sp) ? sp : 0,
                PurchasePrice = decimal.TryParse(txtBuyPrice.Text.Trim(), out var bp) ? bp : 0,
                StockQuantity = int.TryParse(txtStock.Text.Trim(), out var sq) ? sq : 0,
                Description = txtDescription.Text.Trim()
            };
            _repo.Insert(book);
            LoadData();
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (_selectedId == 0) { MessageBox.Show("Выберите книгу.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (!ValidateFields()) return;
        try
        {
            var book = new Book
            {
                BookId = _selectedId,
                Title = txtTitle.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                Genre = txtGenre.Text.Trim(),
                Publisher = txtPublisher.Text.Trim(),
                PublicationYear = int.TryParse(txtPubYear.Text.Trim(), out var y) ? y : null,
                SellingPrice = decimal.TryParse(txtSellPrice.Text.Trim(), out var sp) ? sp : 0,
                PurchasePrice = decimal.TryParse(txtBuyPrice.Text.Trim(), out var bp) ? bp : 0,
                StockQuantity = int.TryParse(txtStock.Text.Trim(), out var sq) ? sq : 0,
                Description = txtDescription.Text.Trim()
            };
            _repo.Update(book);
            LoadData();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedId == 0) { MessageBox.Show("Выберите книгу.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (MessageBox.Show("Удалить выбранную книгу?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _repo.Delete(_selectedId);
            LoadData();
            _selectedId = 0;
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        LoadData();
    }

    private void ClearFields()
    {
        txtTitle.Clear(); txtAuthor.Clear(); txtGenre.Clear(); txtPublisher.Clear();
        txtPubYear.Clear(); txtSellPrice.Clear(); txtBuyPrice.Clear(); txtStock.Clear();
        txtDescription.Clear();
        _selectedId = 0;
    }
}
