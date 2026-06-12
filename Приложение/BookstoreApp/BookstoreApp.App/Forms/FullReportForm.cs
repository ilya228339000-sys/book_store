using System.Data;
using System.Drawing.Printing;
using System.Text;
using BookstoreApp.Shared.DataAccess;
using BookstoreApp.Shared.Reports;

namespace BookstoreApp.Forms;

public class FullReportForm : Form
{
    private ReportRepository _repo = new();
    private Panel summaryPanel;
    private TabControl tabControl;
    private DataGridView dgvOrders, dgvSupplies, dgvLowStock;
    private Label[] summaryLabels;

    public FullReportForm()
    {
        InitializeComponent();
        LoadAllData();
    }

    private void InitializeComponent()
    {
        Text = "Сводный отчёт";
        Size = new Size(1100, 750);
        StartPosition = FormStartPosition.CenterParent;

        BuildSummaryPanel();
        BuildTabControl();

        var btnPanel = new Panel { Height = 45, Dock = DockStyle.Bottom, Padding = new Padding(5) };

        var btnRefresh = new Button
        {
            Text = "Обновить всё",
            Size = new Size(130, 32),
            FlatStyle = FlatStyle.Flat,
            Location = new Point(5, 6)
        };
        btnRefresh.Click += (_, _) => LoadAllData();

        var btnExport = new Button
        {
            Text = "Экспорт CSV",
            Size = new Size(130, 32),
            FlatStyle = FlatStyle.Flat,
            Location = new Point(145, 6)
        };
        btnExport.Click += (_, _) => ExportAll();

        var btnPrint = new Button
        {
            Text = "Печать",
            Size = new Size(100, 32),
            FlatStyle = FlatStyle.Flat,
            Location = new Point(285, 6)
        };
        btnPrint.Click += (_, _) => PrintCurrentTab();

        var btnDoc = new Button
        {
            Text = "Сформировать DOCX",
            Size = new Size(180, 32),
            FlatStyle = FlatStyle.Flat,
            Location = new Point(395, 6),
            BackColor = Color.FromArgb(220, 230, 250)
        };
        btnDoc.Click += (_, _) => GenerateDocx();

        btnPanel.Controls.AddRange(new Control[] { btnRefresh, btnExport, btnPrint, btnDoc });
        Controls.Add(btnPanel);
        Controls.Add(tabControl);
        Controls.Add(summaryPanel);
    }

    private void BuildSummaryPanel()
    {
        summaryPanel = new Panel
        {
            Height = 80,
            Dock = DockStyle.Top,
            BackColor = Color.FromArgb(240, 240, 245),
            Padding = new Padding(10)
        };

        var metrics = new string[]
        {
            "Книги", "Клиенты", "Сотрудники", "Поставщики",
            "Заказы", "Поставки", "Выручка", "Прибыль", "Склад"
        };

        summaryLabels = new Label[metrics.Length];
        int x = 10;
        for (int i = 0; i < metrics.Length; i++)
        {
            var lbl = new Label
            {
                Size = new Size(110, 60),
                Location = new Point(x, 10),
                Text = $"{metrics[i]}:\n—",
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9, FontStyle.Regular)
            };
            summaryLabels[i] = lbl;
            summaryPanel.Controls.Add(lbl);
            x += 118;
        }
    }

    private void BuildTabControl()
    {
        tabControl = new TabControl { Dock = DockStyle.Fill };

        dgvOrders = MakeGrid();
        var pageOrders = new TabPage("Заказы");
        pageOrders.Controls.Add(dgvOrders);
        tabControl.TabPages.Add(pageOrders);

        dgvSupplies = MakeGrid();
        var pageSupplies = new TabPage("Поставки");
        pageSupplies.Controls.Add(dgvSupplies);
        tabControl.TabPages.Add(pageSupplies);

        dgvLowStock = MakeGrid();
        var pageLowStock = new TabPage("Малый остаток");
        pageLowStock.Controls.Add(dgvLowStock);
        tabControl.TabPages.Add(pageLowStock);
    }

    private static DataGridView MakeGrid()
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

    private void LoadAllData()
    {
        LoadSummary();
        LoadOrders();
        LoadSupplies();
        LoadLowStock();
    }

    private void LoadSummary()
    {
        try
        {
            var dt = _repo.GetSystemSummary();
            foreach (DataRow row in dt.Rows)
            {
                var metric = row["Metric"]?.ToString() ?? "";
                var value = row["Value"]?.ToString() ?? "0";

                for (int i = 0; i < summaryLabels.Length; i++)
                {
                    if (summaryLabels[i].Text.StartsWith(metric))
                    {
                        summaryLabels[i].Text = $"{metric}:\n{value}";
                        break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки сводки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadOrders()
    {
        try
        {
            var dt = _repo.GetRecentOrders();
            dgvOrders.DataSource = dt;
            RenameCol(dgvOrders, "OrderId", "ID");
            RenameCol(dgvOrders, "Client", "Клиент");
            RenameCol(dgvOrders, "OrderDate", "Дата");
            RenameCol(dgvOrders, "TotalAmount", "Сумма");
            RenameCol(dgvOrders, "Status", "Статус");
            FormatCol(dgvOrders, "TotalAmount", "C2");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadSupplies()
    {
        try
        {
            var dt = _repo.GetRecentSupplies();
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
            MessageBox.Show($"Ошибка загрузки поставок: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadLowStock()
    {
        try
        {
            var dt = _repo.GetLowStockReport();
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
            MessageBox.Show($"Ошибка загрузки остатков: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

    private void ExportAll()
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
            FileName = $"Сводный_отчёт_{DateTime.Now:yyyyMMdd}.csv",
            DefaultExt = "csv"
        };
        if (sfd.ShowDialog() != DialogResult.OK) return;

        try
        {
            using var sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8);

            sw.WriteLine("=== СВОДНЫЙ ОТЧЁТ ===");
            sw.WriteLine($"Сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sw.WriteLine();

            sw.WriteLine("--- Статистика ---");
            foreach (var lbl in summaryLabels)
                sw.WriteLine(lbl.Text.Replace(":\n", ": "));
            sw.WriteLine();

            sw.WriteLine("--- Заказы ---");
            WriteGridToStream(sw, dgvOrders);
            sw.WriteLine();

            sw.WriteLine("--- Поставки ---");
            WriteGridToStream(sw, dgvSupplies);
            sw.WriteLine();

            sw.WriteLine("--- Малый остаток ---");
            WriteGridToStream(sw, dgvLowStock);

            MessageBox.Show($"Отчёт сохранён:\n{sfd.FileName}", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void WriteGridToStream(StreamWriter sw, DataGridView dgv)
    {
        if (dgv.Rows.Count == 0) { sw.WriteLine("(нет данных)"); return; }

        for (int i = 0; i < dgv.Columns.Count; i++)
        {
            sw.Write(EscapeCsv(dgv.Columns[i].HeaderText));
            if (i < dgv.Columns.Count - 1) sw.Write(';');
        }
        sw.WriteLine();

        foreach (DataGridViewRow row in dgv.Rows)
        {
            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                sw.Write(EscapeCsv(row.Cells[i].Value?.ToString() ?? ""));
                if (i < dgv.Columns.Count - 1) sw.Write(';');
            }
            sw.WriteLine();
        }
    }

    private static string EscapeCsv(string val)
    {
        if (val.Contains(';') || val.Contains('"') || val.Contains('\n'))
            return $"\"{val.Replace("\"", "\"\"")}\"";
        return val;
    }

    private void PrintCurrentTab()
    {
        var dgv = tabControl.SelectedIndex switch
        {
            0 => dgvOrders,
            1 => dgvSupplies,
            2 => dgvLowStock,
            _ => dgvOrders
        };

        if (dgv.Rows.Count == 0)
        {
            MessageBox.Show("Нет данных для печати.", "Печать", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var dt = dgv.DataSource as DataTable;
        if (dt == null) return;

        var title = tabControl.SelectedTab?.Text ?? "Отчёт";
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

        var totalWidth = e.MarginBounds.Width;
        int avgColWidth = dt.Columns.Count > 0 ? totalWidth / dt.Columns.Count : totalWidth;
        var colWidths = new int[dt.Columns.Count];
        for (int i = 0; i < dt.Columns.Count; i++)
            colWidths[i] = avgColWidth;

        x = e.MarginBounds.Left;
        for (int i = 0; i < dt.Columns.Count; i++)
        {
            e.Graphics.DrawString(dt.Columns[i].ColumnName, font, Brushes.Black, x, y);
            x += colWidths[i];
        }
        y += font.Height + 5;

        x = e.MarginBounds.Left;
        using var pen = new Pen(Color.Black);
        e.Graphics.DrawLine(pen, x, y - 2, x + totalWidth, y - 2);

        foreach (DataRow row in dt.Rows)
        {
            x = e.MarginBounds.Left;
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                e.Graphics.DrawString(row[i]?.ToString() ?? "", font, Brushes.Black, x, y);
                x += colWidths[i];
            }
            y += font.Height + 2;
            if (y > e.MarginBounds.Bottom - font.Height) { e.HasMorePages = true; return; }
        }
        e.HasMorePages = false;
    }

    private void GenerateDocx()
    {
        var templatePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "Шаблон.docx");

        if (!File.Exists(templatePath))
        {
            templatePath = @"C:\Users\novik\Desktop\Курсовая\Шаблон.docx";
        }

        if (!File.Exists(templatePath))
        {
            MessageBox.Show("Файл шаблона Шаблон.docx не найден.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "Word документ (*.docx)|*.docx",
            FileName = $"Сводный_отчёт_{DateTime.Now:yyyyMMdd_HHmm}.docx",
            DefaultExt = "docx"
        };

        if (sfd.ShowDialog() != DialogResult.OK) return;

        try
        {
            var gen = new ReportDocumentGenerator(templatePath);
            gen.Generate(sfd.FileName);

            var result = MessageBox.Show(
                $"Документ сохранён:\n{sfd.FileName}\n\nОткрыть файл?", "Готово",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = sfd.FileName,
                    UseShellExecute = true
                });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при формировании документа: {ex.Message}", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
