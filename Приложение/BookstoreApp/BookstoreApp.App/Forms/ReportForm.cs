using System.Data;
using System.Drawing.Printing;
using System.Text;
using BookstoreApp.Shared.DataAccess;

namespace BookstoreApp.Forms;

public class ReportForm : Form
{
    private TabControl tabControl;
    private ReportRepository _repo = new();

    private DataGridView dgvSalesByDay;
    private DateTimePicker dtpSalesByDayFrom, dtpSalesByDayTo;

    private DataGridView dgvSalesByMonth;
    private NumericUpDown nudSalesByMonthYear;

    private DataGridView dgvTopBooks;
    private DateTimePicker dtpTopBooksFrom, dtpTopBooksTo;
    private NumericUpDown nudTopBooksCount;

    private DataGridView dgvStockReport;

    private DataGridView dgvSalesByGenre;
    private DateTimePicker dtpGenreFrom, dtpGenreTo;

    private DataGridView dgvProfit;
    private DateTimePicker dtpProfitFrom, dtpProfitTo;

    private DataGridView dgvOrderStatus;

    private DataGridView dgvTopCustomers;
    private DateTimePicker dtpCustomersFrom, dtpCustomersTo;
    private NumericUpDown nudCustomersCount;

    private DataGridView dgvSupplies;
    private DateTimePicker dtpSuppliesFrom, dtpSuppliesTo;

    private DataGridView dgvLowStock;
    private NumericUpDown nudLowStockThreshold;

    public ReportForm()
    {
        InitializeComponent();
        LoadAllReports();
    }

    private void InitializeComponent()
    {
        Text = "Отчёты";
        Size = new Size(1100, 750);
        StartPosition = FormStartPosition.CenterParent;

        tabControl = new TabControl
        {
            Dock = DockStyle.Fill
        };

        tabControl.TabPages.Add(CreateSalesByDayTab());
        tabControl.TabPages.Add(CreateSalesByMonthTab());
        tabControl.TabPages.Add(CreateTopBooksTab());
        tabControl.TabPages.Add(CreateStockReportTab());
        tabControl.TabPages.Add(CreateSalesByGenreTab());
        tabControl.TabPages.Add(CreateProfitTab());
        tabControl.TabPages.Add(CreateOrderStatusTab());
        tabControl.TabPages.Add(CreateTopCustomersTab());
        tabControl.TabPages.Add(CreateSuppliesTab());
        tabControl.TabPages.Add(CreateLowStockTab());

        Controls.Add(tabControl);
    }

    private Panel CreateFilterPanel(Control[] controls)
    {
        var panel = new Panel
        {
            Height = 40,
            Dock = DockStyle.Top,
            Padding = new Padding(5)
        };
        int x = 5;
        foreach (var c in controls)
        {
            c.Location = new Point(x, 8);
            x += c.Width + 8;
            panel.Controls.Add(c);
        }
        return panel;
    }

    private Button MakeBtn(string text, int width, EventHandler handler)
    {
        return new Button
        {
            Text = text,
            Size = new Size(width, 30),
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = true
        };
    }

    private DataGridView MakeGrid()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
    }

    #region Tab builders

    private TabPage CreateSalesByDayTab()
    {
        var page = new TabPage("Продажи по дням");

        dtpSalesByDayFrom = new DateTimePicker { Width = 130, Value = DateTime.Now.AddMonths(-1), Format = DateTimePickerFormat.Short };
        dtpSalesByDayTo = new DateTimePicker { Width = 130, Value = DateTime.Now, Format = DateTimePickerFormat.Short };
        var lblFrom = new Label { Text = "С:", Width = 20, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };
        var lblTo = new Label { Text = "По:", Width = 25, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };

        var btnRefresh = MakeBtn("Обновить", 100, (_, _) => LoadSalesByDay());
        var btnExport = MakeBtn("Экспорт CSV", 120, (_, _) => ExportToCsv(dgvSalesByDay, "Продажи_по_дням"));
        var btnPrint = MakeBtn("Печать", 100, (_, _) => PrintGrid(dgvSalesByDay, "Продажи по дням"));

        dgvSalesByDay = MakeGrid();

        var topPanel = CreateFilterPanel(new Control[] { lblFrom, dtpSalesByDayFrom, lblTo, dtpSalesByDayTo, btnRefresh, btnExport, btnPrint });
        page.Controls.Add(dgvSalesByDay);
        page.Controls.Add(topPanel);
        return page;
    }

    private TabPage CreateSalesByMonthTab()
    {
        var page = new TabPage("Продажи по месяцам");

        nudSalesByMonthYear = new NumericUpDown { Width = 80, Minimum = 2000, Maximum = 2100, Value = DateTime.Now.Year };
        var lblYear = new Label { Text = "Год:", Width = 35, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };

        var btnRefresh = MakeBtn("Обновить", 100, (_, _) => LoadSalesByMonth());
        var btnExport = MakeBtn("Экспорт CSV", 120, (_, _) => ExportToCsv(dgvSalesByMonth, "Продажи_по_месяцам"));
        var btnPrint = MakeBtn("Печать", 100, (_, _) => PrintGrid(dgvSalesByMonth, "Продажи по месяцам"));

        dgvSalesByMonth = MakeGrid();

        var topPanel = CreateFilterPanel(new Control[] { lblYear, nudSalesByMonthYear, btnRefresh, btnExport, btnPrint });
        page.Controls.Add(dgvSalesByMonth);
        page.Controls.Add(topPanel);
        return page;
    }

    private TabPage CreateTopBooksTab()
    {
        var page = new TabPage("Топ книг");

        dtpTopBooksFrom = new DateTimePicker { Width = 130, Value = DateTime.Now.AddMonths(-1), Format = DateTimePickerFormat.Short };
        dtpTopBooksTo = new DateTimePicker { Width = 130, Value = DateTime.Now, Format = DateTimePickerFormat.Short };
        nudTopBooksCount = new NumericUpDown { Width = 60, Minimum = 1, Maximum = 100, Value = 10 };
        var lblFrom = new Label { Text = "С:", Width = 20, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };
        var lblTo = new Label { Text = "По:", Width = 25, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };
        var lblTop = new Label { Text = "Топ:", Width = 35, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };

        var btnRefresh = MakeBtn("Обновить", 100, (_, _) => LoadTopBooks());
        var btnExport = MakeBtn("Экспорт CSV", 120, (_, _) => ExportToCsv(dgvTopBooks, "Топ_книг"));
        var btnPrint = MakeBtn("Печать", 100, (_, _) => PrintGrid(dgvTopBooks, "Топ книг"));

        dgvTopBooks = MakeGrid();

        var topPanel = CreateFilterPanel(new Control[] { lblFrom, dtpTopBooksFrom, lblTo, dtpTopBooksTo, lblTop, nudTopBooksCount, btnRefresh, btnExport, btnPrint });
        page.Controls.Add(dgvTopBooks);
        page.Controls.Add(topPanel);
        return page;
    }

    private TabPage CreateStockReportTab()
    {
        var page = new TabPage("Остатки на складе");

        var btnRefresh = MakeBtn("Обновить", 100, (_, _) => LoadStockReport());
        var btnExport = MakeBtn("Экспорт CSV", 120, (_, _) => ExportToCsv(dgvStockReport, "Остатки_на_складе"));
        var btnPrint = MakeBtn("Печать", 100, (_, _) => PrintGrid(dgvStockReport, "Остатки на складе"));

        dgvStockReport = MakeGrid();

        var topPanel = CreateFilterPanel(new Control[] { btnRefresh, btnExport, btnPrint });
        page.Controls.Add(dgvStockReport);
        page.Controls.Add(topPanel);
        return page;
    }

    private TabPage CreateSalesByGenreTab()
    {
        var page = new TabPage("Продажи по жанрам");

        dtpGenreFrom = new DateTimePicker { Width = 130, Value = DateTime.Now.AddMonths(-1), Format = DateTimePickerFormat.Short };
        dtpGenreTo = new DateTimePicker { Width = 130, Value = DateTime.Now, Format = DateTimePickerFormat.Short };
        var lblFrom = new Label { Text = "С:", Width = 20, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };
        var lblTo = new Label { Text = "По:", Width = 25, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };

        var btnRefresh = MakeBtn("Обновить", 100, (_, _) => LoadSalesByGenre());
        var btnExport = MakeBtn("Экспорт CSV", 120, (_, _) => ExportToCsv(dgvSalesByGenre, "Продажи_по_жанрам"));
        var btnPrint = MakeBtn("Печать", 100, (_, _) => PrintGrid(dgvSalesByGenre, "Продажи по жанрам"));

        dgvSalesByGenre = MakeGrid();

        var topPanel = CreateFilterPanel(new Control[] { lblFrom, dtpGenreFrom, lblTo, dtpGenreTo, btnRefresh, btnExport, btnPrint });
        page.Controls.Add(dgvSalesByGenre);
        page.Controls.Add(topPanel);
        return page;
    }

    private TabPage CreateProfitTab()
    {
        var page = new TabPage("Прибыль");

        dtpProfitFrom = new DateTimePicker { Width = 130, Value = DateTime.Now.AddMonths(-1), Format = DateTimePickerFormat.Short };
        dtpProfitTo = new DateTimePicker { Width = 130, Value = DateTime.Now, Format = DateTimePickerFormat.Short };
        var lblFrom = new Label { Text = "С:", Width = 20, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };
        var lblTo = new Label { Text = "По:", Width = 25, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };

        var btnRefresh = MakeBtn("Обновить", 100, (_, _) => LoadProfit());
        var btnExport = MakeBtn("Экспорт CSV", 120, (_, _) => ExportToCsv(dgvProfit, "Прибыль"));
        var btnPrint = MakeBtn("Печать", 100, (_, _) => PrintGrid(dgvProfit, "Прибыль по жанрам"));

        dgvProfit = MakeGrid();

        var topPanel = CreateFilterPanel(new Control[] { lblFrom, dtpProfitFrom, lblTo, dtpProfitTo, btnRefresh, btnExport, btnPrint });
        page.Controls.Add(dgvProfit);
        page.Controls.Add(topPanel);
        return page;
    }

    private TabPage CreateOrderStatusTab()
    {
        var page = new TabPage("Статусы заказов");

        var btnRefresh = MakeBtn("Обновить", 100, (_, _) => LoadOrderStatus());
        var btnExport = MakeBtn("Экспорт CSV", 120, (_, _) => ExportToCsv(dgvOrderStatus, "Статусы_заказов"));
        var btnPrint = MakeBtn("Печать", 100, (_, _) => PrintGrid(dgvOrderStatus, "Статусы заказов"));

        dgvOrderStatus = MakeGrid();

        var topPanel = CreateFilterPanel(new Control[] { btnRefresh, btnExport, btnPrint });
        page.Controls.Add(dgvOrderStatus);
        page.Controls.Add(topPanel);
        return page;
    }

    private TabPage CreateTopCustomersTab()
    {
        var page = new TabPage("Топ клиентов");

        dtpCustomersFrom = new DateTimePicker { Width = 130, Value = DateTime.Now.AddMonths(-1), Format = DateTimePickerFormat.Short };
        dtpCustomersTo = new DateTimePicker { Width = 130, Value = DateTime.Now, Format = DateTimePickerFormat.Short };
        nudCustomersCount = new NumericUpDown { Width = 60, Minimum = 1, Maximum = 100, Value = 10 };
        var lblFrom = new Label { Text = "С:", Width = 20, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };
        var lblTo = new Label { Text = "По:", Width = 25, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };
        var lblTop = new Label { Text = "Топ:", Width = 35, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };

        var btnRefresh = MakeBtn("Обновить", 100, (_, _) => LoadTopCustomers());
        var btnExport = MakeBtn("Экспорт CSV", 120, (_, _) => ExportToCsv(dgvTopCustomers, "Топ_клиентов"));
        var btnPrint = MakeBtn("Печать", 100, (_, _) => PrintGrid(dgvTopCustomers, "Топ клиентов"));

        dgvTopCustomers = MakeGrid();

        var topPanel = CreateFilterPanel(new Control[] { lblFrom, dtpCustomersFrom, lblTo, dtpCustomersTo, lblTop, nudCustomersCount, btnRefresh, btnExport, btnPrint });
        page.Controls.Add(dgvTopCustomers);
        page.Controls.Add(topPanel);
        return page;
    }

    private TabPage CreateSuppliesTab()
    {
        var page = new TabPage("Поставки");

        dtpSuppliesFrom = new DateTimePicker { Width = 130, Value = DateTime.Now.AddMonths(-1), Format = DateTimePickerFormat.Short };
        dtpSuppliesTo = new DateTimePicker { Width = 130, Value = DateTime.Now, Format = DateTimePickerFormat.Short };
        var lblFrom = new Label { Text = "С:", Width = 20, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };
        var lblTo = new Label { Text = "По:", Width = 25, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };

        var btnRefresh = MakeBtn("Обновить", 100, (_, _) => LoadSupplies());
        var btnExport = MakeBtn("Экспорт CSV", 120, (_, _) => ExportToCsv(dgvSupplies, "Поставки"));
        var btnPrint = MakeBtn("Печать", 100, (_, _) => PrintGrid(dgvSupplies, "Поставки"));

        dgvSupplies = MakeGrid();

        var topPanel = CreateFilterPanel(new Control[] { lblFrom, dtpSuppliesFrom, lblTo, dtpSuppliesTo, btnRefresh, btnExport, btnPrint });
        page.Controls.Add(dgvSupplies);
        page.Controls.Add(topPanel);
        return page;
    }

    private TabPage CreateLowStockTab()
    {
        var page = new TabPage("Малый остаток");

        nudLowStockThreshold = new NumericUpDown { Width = 60, Minimum = 1, Maximum = 999, Value = 5 };
        var lblThreshold = new Label { Text = "Меньше или равно:", Width = 120, Location = new Point(0, 0), TextAlign = ContentAlignment.MiddleLeft };

        var btnRefresh = MakeBtn("Обновить", 100, (_, _) => LoadLowStock());
        var btnExport = MakeBtn("Экспорт CSV", 120, (_, _) => ExportToCsv(dgvLowStock, "Малый_остаток"));
        var btnPrint = MakeBtn("Печать", 100, (_, _) => PrintGrid(dgvLowStock, "Малый остаток"));

        dgvLowStock = MakeGrid();

        var topPanel = CreateFilterPanel(new Control[] { lblThreshold, nudLowStockThreshold, btnRefresh, btnExport, btnPrint });
        page.Controls.Add(dgvLowStock);
        page.Controls.Add(topPanel);
        return page;
    }

    #endregion

    private void LoadAllReports()
    {
        LoadSalesByDay();
        LoadSalesByMonth();
        LoadTopBooks();
        LoadStockReport();
        LoadSalesByGenre();
        LoadProfit();
        LoadOrderStatus();
        LoadTopCustomers();
        LoadSupplies();
        LoadLowStock();
    }

    private DateOnly GetFrom(DateTimePicker dtp) => DateOnly.FromDateTime(dtp.Value);
    private DateOnly GetTo(DateTimePicker dtp) => DateOnly.FromDateTime(dtp.Value);

    private void LoadSalesByDay()
    {
        try
        {
            var dt = _repo.GetSalesByDay(GetFrom(dtpSalesByDayFrom), GetTo(dtpSalesByDayTo));
            dgvSalesByDay.DataSource = dt;
            RenameCol(dgvSalesByDay, "Date", "Дата");
            RenameCol(dgvSalesByDay, "OrderCount", "Кол-во заказов");
            RenameCol(dgvSalesByDay, "TotalSales", "Сумма продаж");
            FormatCol(dgvSalesByDay, "TotalSales", "C2");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadSalesByMonth()
    {
        try
        {
            var dt = _repo.GetSalesByMonth((int)nudSalesByMonthYear.Value);
            dgvSalesByMonth.DataSource = dt;
            RenameCol(dgvSalesByMonth, "Month", "Месяц");
            RenameCol(dgvSalesByMonth, "OrderCount", "Кол-во заказов");
            RenameCol(dgvSalesByMonth, "TotalSales", "Сумма продаж");
            FormatCol(dgvSalesByMonth, "TotalSales", "C2");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadTopBooks()
    {
        try
        {
            var dt = _repo.GetTopBooks(GetFrom(dtpTopBooksFrom), GetTo(dtpTopBooksTo), (int)nudTopBooksCount.Value);
            dgvTopBooks.DataSource = dt;
            RenameCol(dgvTopBooks, "Title", "Название");
            RenameCol(dgvTopBooks, "Author", "Автор");
            RenameCol(dgvTopBooks, "TotalSold", "Продано");
            RenameCol(dgvTopBooks, "TotalRevenue", "Выручка");
            FormatCol(dgvTopBooks, "TotalRevenue", "C2");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadStockReport()
    {
        try
        {
            var dt = _repo.GetStockReport();
            dgvStockReport.DataSource = dt;
            RenameCol(dgvStockReport, "BookId", "ID");
            RenameCol(dgvStockReport, "Title", "Название");
            RenameCol(dgvStockReport, "Author", "Автор");
            RenameCol(dgvStockReport, "Genre", "Жанр");
            RenameCol(dgvStockReport, "StockQuantity", "Остаток");
            RenameCol(dgvStockReport, "SellingPrice", "Цена продажи");
            RenameCol(dgvStockReport, "PurchasePrice", "Цена закупки");
            RenameCol(dgvStockReport, "StockValue", "Стоимость запасов");
            FormatCol(dgvStockReport, "SellingPrice", "C2");
            FormatCol(dgvStockReport, "PurchasePrice", "C2");
            FormatCol(dgvStockReport, "StockValue", "C2");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadSalesByGenre()
    {
        try
        {
            var dt = _repo.GetSalesByGenre(GetFrom(dtpGenreFrom), GetTo(dtpGenreTo));
            dgvSalesByGenre.DataSource = dt;
            RenameCol(dgvSalesByGenre, "Genre", "Жанр");
            RenameCol(dgvSalesByGenre, "OrderCount", "Кол-во заказов");
            RenameCol(dgvSalesByGenre, "TotalSold", "Продано");
            RenameCol(dgvSalesByGenre, "TotalRevenue", "Выручка");
            FormatCol(dgvSalesByGenre, "TotalRevenue", "C2");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadProfit()
    {
        try
        {
            var dt = _repo.GetProfitReport(GetFrom(dtpProfitFrom), GetTo(dtpProfitTo));
            dgvProfit.DataSource = dt;
            RenameCol(dgvProfit, "Genre", "Жанр");
            RenameCol(dgvProfit, "TotalSold", "Продано");
            RenameCol(dgvProfit, "Revenue", "Выручка");
            RenameCol(dgvProfit, "Cost", "Себестоимость");
            RenameCol(dgvProfit, "Profit", "Прибыль");
            FormatCol(dgvProfit, "Revenue", "C2");
            FormatCol(dgvProfit, "Cost", "C2");
            FormatCol(dgvProfit, "Profit", "C2");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadOrderStatus()
    {
        try
        {
            var dt = _repo.GetOrderStatusReport();
            dgvOrderStatus.DataSource = dt;
            RenameCol(dgvOrderStatus, "Status", "Статус");
            RenameCol(dgvOrderStatus, "OrderCount", "Кол-во заказов");
            RenameCol(dgvOrderStatus, "TotalAmount", "Сумма");
            FormatCol(dgvOrderStatus, "TotalAmount", "C2");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadTopCustomers()
    {
        try
        {
            var dt = _repo.GetTopCustomers(GetFrom(dtpCustomersFrom), GetTo(dtpCustomersTo), (int)nudCustomersCount.Value);
            dgvTopCustomers.DataSource = dt;
            RenameCol(dgvTopCustomers, "FullName", "ФИО");
            RenameCol(dgvTopCustomers, "Email", "Email");
            RenameCol(dgvTopCustomers, "OrderCount", "Кол-во заказов");
            RenameCol(dgvTopCustomers, "TotalSpent", "Потрачено");
            FormatCol(dgvTopCustomers, "TotalSpent", "C2");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadSupplies()
    {
        try
        {
            var dt = _repo.GetSupplyReport(GetFrom(dtpSuppliesFrom), GetTo(dtpSuppliesTo));
            dgvSupplies.DataSource = dt;
            RenameCol(dgvSupplies, "SupplyId", "ID");
            RenameCol(dgvSupplies, "Supplier", "Поставщик");
            RenameCol(dgvSupplies, "SupplyDate", "Дата");
            RenameCol(dgvSupplies, "TotalAmount", "Сумма");
            RenameCol(dgvSupplies, "Status", "Статус");
            FormatCol(dgvSupplies, "TotalAmount", "C2");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadLowStock()
    {
        try
        {
            var dt = _repo.GetLowStockReport((int)nudLowStockThreshold.Value);
            dgvLowStock.DataSource = dt;
            RenameCol(dgvLowStock, "BookId", "ID");
            RenameCol(dgvLowStock, "Title", "Название");
            RenameCol(dgvLowStock, "Author", "Автор");
            RenameCol(dgvLowStock, "Genre", "Жанр");
            RenameCol(dgvLowStock, "StockQuantity", "Остаток");
            RenameCol(dgvLowStock, "SellingPrice", "Цена");
            FormatCol(dgvLowStock, "SellingPrice", "C2");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void RenameCol(DataGridView dgv, string colName, string header)
    {
        if (dgv.Columns.Contains(colName))
            dgv.Columns[colName]!.HeaderText = header;
    }

    private static void FormatCol(DataGridView dgv, string colName, string format)
    {
        if (dgv.Columns.Contains(colName))
            dgv.Columns[colName]!.DefaultCellStyle.Format = format;
    }

    private void ExportToCsv(DataGridView dgv, string defaultName)
    {
        if (dgv.DataSource == null || dgv.Rows.Count == 0)
        {
            MessageBox.Show("Нет данных для экспорта.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
            FileName = $"{defaultName}_{DateTime.Now:yyyyMMdd}.csv",
            DefaultExt = "csv"
        };

        if (sfd.ShowDialog() != DialogResult.OK) return;

        try
        {
            var sb = new StringBuilder();
            var colCount = dgv.Columns.Count;

            for (int i = 0; i < colCount; i++)
            {
                sb.Append(EscapeCsv(dgv.Columns[i].HeaderText));
                if (i < colCount - 1) sb.Append(';');
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                for (int i = 0; i < colCount; i++)
                {
                    var val = row.Cells[i].Value?.ToString() ?? "";
                    sb.Append(EscapeCsv(val));
                    if (i < colCount - 1) sb.Append(';');
                }
                sb.AppendLine();
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show($"Отчёт сохранён:\n{sfd.FileName}", "Экспорт завершён", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string EscapeCsv(string val)
    {
        if (val.Contains(';') || val.Contains('"') || val.Contains('\n'))
            return $"\"{val.Replace("\"", "\"\"")}\"";
        return val;
    }

    private void PrintGrid(DataGridView dgv, string title)
    {
        if (dgv.Rows.Count == 0)
        {
            MessageBox.Show("Нет данных для печати.", "Печать", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var dt = dgv.DataSource as DataTable;
        if (dt == null) return;

        var doc = new PrintDocument();
        doc.DocumentName = title;
        doc.PrintPage += (_, e) => PrintDataTablePage(dt, title, e);

        using var ppd = new PrintPreviewDialog
        {
            Document = doc,
            WindowState = FormWindowState.Maximized
        };
        ppd.ShowDialog();
    }

    private static void PrintDataTablePage(DataTable dt, string title, PrintPageEventArgs e)
    {
        using var font = new Font("Consolas", 10);
        using var headerFont = new Font("Consolas", 12, FontStyle.Bold);
        var x = e.MarginBounds.Left;
        var y = e.MarginBounds.Top;

        e.Graphics!.DrawString(title, headerFont, Brushes.Black, x, y);
        y += headerFont.Height + 10;

        var colWidths = new int[dt.Columns.Count];
        var totalWidth = e.MarginBounds.Width;
        if (dt.Columns.Count > 0)
        {
            int avgColWidth = totalWidth / dt.Columns.Count;
            for (int i = 0; i < dt.Columns.Count; i++)
                colWidths[i] = avgColWidth;
        }

        for (int i = 0; i < dt.Columns.Count; i++)
        {
            e.Graphics.DrawString(dt.Columns[i].ColumnName, font, Brushes.Black, x, y);
            x += colWidths[i];
        }

        y += font.Height + 5;

        using var pen = new Pen(Color.Black);
        x = e.MarginBounds.Left;
        e.Graphics.DrawLine(pen, x, y - 2, x + totalWidth, y - 2);

        foreach (DataRow row in dt.Rows)
        {
            x = e.MarginBounds.Left;
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                var val = row[i]?.ToString() ?? "";
                e.Graphics.DrawString(val, font, Brushes.Black, x, y);
                x += colWidths[i];
            }
            y += font.Height + 2;

            if (y > e.MarginBounds.Bottom - font.Height)
            {
                e.HasMorePages = true;
                return;
            }
        }

        e.HasMorePages = false;
    }
}
