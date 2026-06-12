using System.Data;
using BookstoreApp.Shared.Models;
using BookstoreApp.Shared.DataAccess;

namespace BookstoreApp.Forms;

public class CatalogForm : Form
{
    private DataGridView dgvCatalog;
    private TextBox txtSearchTitle, txtSearchAuthor;
    private ComboBox cmbGenre;
    private NumericUpDown nudPrice;
    private Button btnSearch, btnReset;
    private Panel pnlLeft;
    private ContextMenuStrip cmsCatalog;
    private BookRepository _repo = new();

    public static List<(Book book, int quantity)> Cart = new();

    public CatalogForm()
    {
        InitializeComponent();
        LoadGenres();
        LoadCatalog();
    }

    private void InitializeComponent()
    {
        Text = "Каталог книг";
        BackColor = Color.White;

        int x = 10, w = 240, y = 40;

        pnlLeft = new Panel
        {
            Width = 260,
            Dock = DockStyle.Left,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(245, 245, 250)
        };

        pnlLeft.Controls.Add(new Label
        {
            Text = "Поиск книг", Location = new Point(x, y), Size = new Size(w, 25),
            Font = new Font("Arial", 12, FontStyle.Bold)
        });
        y += 35;

        pnlLeft.Controls.Add(new Label { Text = "Название:", Location = new Point(x, y), Size = new Size(w, 22) });
        y += 42;
        txtSearchTitle = new TextBox { Location = new Point(x, y), Size = new Size(w, 25) };
        txtSearchTitle.KeyPress += TxtSearch_KeyPress;
        pnlLeft.Controls.Add(txtSearchTitle);
        y += 42;

        pnlLeft.Controls.Add(new Label { Text = "Автор:", Location = new Point(x, y), Size = new Size(w, 22) });
        y += 42;
        txtSearchAuthor = new TextBox { Location = new Point(x, y), Size = new Size(w, 25) };
        txtSearchAuthor.KeyPress += TxtSearch_KeyPress;
        pnlLeft.Controls.Add(txtSearchAuthor);
        y += 42;

        pnlLeft.Controls.Add(new Label { Text = "Жанр:", Location = new Point(x, y), Size = new Size(w, 22) });
        y += 42;
        cmbGenre = new ComboBox { Location = new Point(x, y), Size = new Size(w, 25), DropDownStyle = ComboBoxStyle.DropDownList };
        pnlLeft.Controls.Add(cmbGenre);
        y += 42;

        pnlLeft.Controls.Add(new Label { Text = "Цена до:", Location = new Point(x, y), Size = new Size(w, 22) });
        y += 42;
        nudPrice = new NumericUpDown { Location = new Point(x, y), Size = new Size(w, 25), Minimum = 0, Maximum = 10000000, DecimalPlaces = 2, ThousandsSeparator = true };
        pnlLeft.Controls.Add(nudPrice);
        y += 53;

        btnSearch = new Button { Text = "Найти", Location = new Point(x, y), Size = new Size(115, 30), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(70, 130, 180), ForeColor = Color.White };
        btnSearch.Click += BtnSearch_Click;
        pnlLeft.Controls.Add(btnSearch);

        btnReset = new Button { Text = "Сбросить", Location = new Point(x + 125, y), Size = new Size(115, 30), FlatStyle = FlatStyle.Flat };
        btnReset.Click += (s, e) => { ClearFilters(); LoadCatalog(); };
        pnlLeft.Controls.Add(btnReset);

        dgvCatalog = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            MultiSelect = false,
            BackgroundColor = Color.White,
            RowHeadersVisible = false,
            ColumnHeadersVisible = true,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            EnableHeadersVisualStyles = false
        };
        dgvCatalog.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(70, 130, 180);
        dgvCatalog.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvCatalog.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        cmsCatalog = new ContextMenuStrip();
        cmsCatalog.Items.Add("Добавить в корзину...", null, (s, e) => AddToCartFromContextMenu());
        dgvCatalog.ContextMenuStrip = cmsCatalog;

        var pnlContent = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 45, 50, 0)
        };
        dgvCatalog.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(dgvCatalog);

        Controls.Add(pnlLeft);
        Controls.Add(pnlContent);
        Load += (s, e) => pnlContent.BringToFront();
    }

    private void LoadGenres()
    {
        try
        {
            var dt = _repo.GetGenres();
            cmbGenre.Items.Clear();
            cmbGenre.Items.Add("Все жанры");
            foreach (DataRow r in dt.Rows)
                cmbGenre.Items.Add(r["Genre"]?.ToString() ?? "");
            cmbGenre.SelectedIndex = 0;
        }
        catch { }
    }

    private void LoadCatalog()
    {
        try
        {
            var dt = _repo.GetAll();
            SetupCatalogGrid(dt);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetupCatalogGrid(DataTable dt)
    {
        dgvCatalog.DataSource = dt;
        if (dt.Columns.Contains("BookId")) dgvCatalog.Columns["BookId"]!.Visible = false;
        if (dt.Columns.Contains("Title")) { dgvCatalog.Columns["Title"]!.HeaderText = "Название"; dgvCatalog.Columns["Title"]!.Width = 250; }
        if (dt.Columns.Contains("Author")) { dgvCatalog.Columns["Author"]!.HeaderText = "Автор"; dgvCatalog.Columns["Author"]!.Width = 200; }
        if (dt.Columns.Contains("Genre")) { dgvCatalog.Columns["Genre"]!.HeaderText = "Жанр"; dgvCatalog.Columns["Genre"]!.Width = 150; }
        if (dt.Columns.Contains("SellingPrice")) { dgvCatalog.Columns["SellingPrice"]!.HeaderText = "Цена"; dgvCatalog.Columns["SellingPrice"]!.DefaultCellStyle.Format = "F2"; dgvCatalog.Columns["SellingPrice"]!.Width = 100; }
        if (dt.Columns.Contains("StockQuantity")) { dgvCatalog.Columns["StockQuantity"]!.HeaderText = "В наличии"; dgvCatalog.Columns["StockQuantity"]!.Width = 150; }
        if (dt.Columns.Contains("PurchasePrice")) dgvCatalog.Columns["PurchasePrice"]!.Visible = false;
        if (dt.Columns.Contains("Publisher")) dgvCatalog.Columns["Publisher"]!.Visible = false;
        if (dt.Columns.Contains("PublicationYear")) dgvCatalog.Columns["PublicationYear"]!.Visible = false;
        if (dt.Columns.Contains("Description")) dgvCatalog.Columns["Description"]!.Visible = false;

        var firstVisible = dgvCatalog.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.Visible);
        if (firstVisible != null)
            dgvCatalog.FirstDisplayedScrollingColumnIndex = firstVisible.Index;
    }

    private void BtnSearch_Click(object? sender, EventArgs e)
    {
        try
        {
            var title = txtSearchTitle.Text.Trim();
            var author = txtSearchAuthor.Text.Trim();
            var genre = cmbGenre.SelectedIndex > 0 ? cmbGenre.SelectedItem?.ToString() : null;
            decimal? price = nudPrice.Value > 0 ? nudPrice.Value : null;

            if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(author) && genre == null && price == null)
            {
                LoadCatalog();
                return;
            }

            var dt = _repo.SearchAdvanced(
                string.IsNullOrEmpty(title) ? null : title,
                string.IsNullOrEmpty(author) ? null : author,
                genre,
                null,
                price.HasValue ? (decimal?)price.Value : null);
            SetupCatalogGrid(dt);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearFilters()
    {
        txtSearchTitle.Clear();
        txtSearchAuthor.Clear();
        cmbGenre.SelectedIndex = 0;
        nudPrice.Value = 0;
    }

    private void TxtSearch_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (char.IsControl(e.KeyChar) || char.IsLetterOrDigit(e.KeyChar) || e.KeyChar == ' ')
            return;
        e.Handled = true;
    }

    private void AddToCartFromContextMenu()
    {
        if (dgvCatalog.SelectedRows.Count == 0) return;
        var row = dgvCatalog.SelectedRows[0];
        if (row.Cells["BookId"].Value == null) return;

        var available = Convert.ToInt32(row.Cells["StockQuantity"].Value);
        if (available <= 0) { MessageBox.Show("Товара нет в наличии.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        var title = row.Cells["Title"]?.ToString() ?? "";
        using var dialog = new QuantitySelectDialog(available, title);
        if (dialog.ShowDialog() != DialogResult.OK) return;

        var bookId = Convert.ToInt32(row.Cells["BookId"].Value);
        var author = row.Cells["Author"]?.ToString() ?? "";
        var genre = row.Cells["Genre"]?.ToString() ?? "";
        var publisher = row.Cells["Publisher"]?.ToString() ?? "";
        var pubYear = row.Cells["PublicationYear"].Value == null ? null : (int?)Convert.ToInt32(row.Cells["PublicationYear"].Value);
        var sellPrice = Convert.ToDecimal(row.Cells["SellingPrice"].Value);
        var buyPrice = row.Cells["PurchasePrice"].Value == null ? 0 : Convert.ToDecimal(row.Cells["PurchasePrice"].Value);
        var stockQty = Convert.ToInt32(row.Cells["StockQuantity"].Value);
        var desc = row.Cells["Description"]?.ToString();
        int qty = dialog.SelectedQuantity;

        var book = new Book
        {
            BookId = bookId,
            Title = title,
            Author = author,
            Genre = genre,
            Publisher = publisher,
            PublicationYear = pubYear,
            SellingPrice = sellPrice,
            PurchasePrice = buyPrice,
            StockQuantity = stockQty,
            Description = desc
        };

        var existing = Cart.FindIndex(c => c.book.BookId == bookId);
        if (existing >= 0)
        {
            var entry = Cart[existing];
            Cart[existing] = (entry.book, entry.quantity + qty);
        }
        else
        {
            Cart.Add((book, qty));
        }

        MessageBox.Show($"Книга \"{title}\" добавлена в корзину. ({qty} шт.)", "Корзина", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private class QuantitySelectDialog : Form
    {
        public int SelectedQuantity { get; private set; }

        public QuantitySelectDialog(int maxQuantity, string bookTitle)
        {
            Text = "Добавление в корзину";
            Size = new Size(320, 160);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lbl = new Label
            {
                Text = $"Количество для \"{bookTitle}\":",
                Location = new Point(15, 15), Size = new Size(280, 25),
                AutoEllipsis = true
            };

            var nud = new NumericUpDown
            {
                Minimum = 1, Maximum = maxQuantity, Value = 1,
                Location = new Point(15, 45), Size = new Size(100, 25)
            };

            var btnOk = new Button
            {
                Text = "Добавить",
                Location = new Point(15, 80), Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White
            };
            btnOk.Click += (s, e) =>
            {
                SelectedQuantity = (int)nud.Value;
                DialogResult = DialogResult.OK;
                Close();
            };

            var btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(145, 80), Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] { lbl, nud, btnOk, btnCancel });
        }
    }
}
