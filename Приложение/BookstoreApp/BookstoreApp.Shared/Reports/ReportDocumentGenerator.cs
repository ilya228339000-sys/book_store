using System.Data;
using System.IO.Compression;
using System.Text.RegularExpressions;
using BookstoreApp.Shared.DataAccess;

namespace BookstoreApp.Shared.Reports;

public class ReportDocumentGenerator
{
    private readonly string _templatePath;
    private readonly ReportRepository _repo;

    public ReportDocumentGenerator(string templatePath)
    {
        _templatePath = templatePath;
        _repo = new ReportRepository();
    }

    public void Generate(string outputPath)
    {
        if (!File.Exists(_templatePath))
            throw new FileNotFoundException("Шаблон не найден", _templatePath);

        File.Copy(_templatePath, outputPath, true);

        var data = LoadAllData();

        using (var archive = new ZipArchive(File.Open(outputPath, FileMode.Open, FileAccess.ReadWrite), ZipArchiveMode.Update))
        {
            var entry = archive.GetEntry("word/document.xml")!;

            string content;
            using (var reader = new StreamReader(entry.Open()))
                content = reader.ReadToEnd();

            content = ApplyReplacements(content, data);
            content = CleanRemainingPlaceholders(content);

            entry.Delete();
            var newEntry = archive.CreateEntry("word/document.xml");
            using (var writer = new StreamWriter(newEntry.Open()))
                writer.Write(content);
        }
    }

    private Dictionary<string, string> LoadAllData()
    {
        var d = new Dictionary<string, string>();
        var summary = _repo.GetSystemSummary();
        foreach (DataRow row in summary.Rows)
            d[row["Metric"]?.ToString() ?? ""] = row["Value"]?.ToString() ?? "0";

        var lowStock = _repo.GetLowStockReport();
        var lowList = lowStock.Rows.Cast<DataRow>()
            .Select(r => $"• {r["Title"]} — {r["Author"]} — остаток: {r["StockQuantity"]}").ToList();
        d["_LowStockLines"] = lowList.Count > 0 ? string.Join("\n", lowList) : "• Нет критических остатков";

        var status = _repo.GetOrderStatusReport();
        foreach (DataRow row in status.Rows)
        {
            var s = (row["Status"]?.ToString() ?? "").ToLower();
            d["_Status_" + s] = row["OrderCount"]?.ToString() ?? "0";
        }

        var genre = _repo.GetGenreDistribution();
        var genreMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow row in genre.Rows)
        {
            var g = row["Genre"]?.ToString() ?? "";
            var qty = row["TotalQty"]?.ToString() ?? "0";
            genreMap[g] = qty;
        }
        d["_Genre_Художественная"] = genreMap.GetValueOrDefault("художественная литература", genreMap.GetValueOrDefault("Художественная", "—"));
        d["_Genre_Учебная"] = genreMap.GetValueOrDefault("учебная литература", genreMap.GetValueOrDefault("Учебная", "—"));
        d["_Genre_Детская"] = genreMap.GetValueOrDefault("детская литература", genreMap.GetValueOrDefault("Детская", "—"));
        d["_Genre_Научная"] = genreMap.GetValueOrDefault("научная литература", genreMap.GetValueOrDefault("Научно-популярная", "—"));
        d["_Genre_Прочие"] = genreMap.GetValueOrDefault("прочие", "—");
        d["_Genre_All"] = string.Join(", ", genre.Rows.Cast<DataRow>()
            .Select(r => $"{r["Genre"]}: {r["TotalQty"]} экз."));

        d["_TotalBooks"] = GetScalar(@"SELECT COUNT(*) FROM ""Books""");
        d["_TotalStockQty"] = GetScalar(@"SELECT COALESCE(SUM(""StockQuantity""), 0)::text FROM ""Books""");
        d["_StockValue"] = GetScalar(@"SELECT COALESCE(ROUND(SUM(""StockQuantity"" * ""PurchasePrice""))::text, '0') FROM ""Books""");
        d["_SuppliesQty"] = GetScalar(@"SELECT COALESCE(SUM(si.""Quantity""), 0)::text FROM ""SupplyItems"" si");
        d["_ShippedQty"] = GetScalar(@"SELECT COALESCE(SUM(oi.""Quantity""), 0)::text
            FROM ""OrderItems"" oi JOIN ""CustomerOrders"" o ON oi.""OrderId"" = o.""OrderId""
            WHERE o.""Status"" = 'отгружен'");

        d["_Date"] = DateTime.Now.ToString("dd.MM.yyyy");
        d["_DateTime"] = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        d["_Period"] = "за весь период работы";
        d["_Responsible"] = "Система управления книжным магазином";

        return d;
    }

    private string GetScalar(string sql)
    {
        var dt = DatabaseHelper.ExecuteQuery(sql);
        return dt.Rows[0][0]?.ToString() ?? "0";
    }

    private static string ApplyReplacements(string content, Dictionary<string, string> d)
    {
        var reps = new[]
        {
            // -- Date & meta --
            ("[ВСТАВИТЬ: ДД.ММ.ГГГГ]", d["_Date"]),
            ("[ВСТАВИТЬ: ФИО/должность]", d["_Responsible"]),
            ("[ВСТАВИТЬ: с ДД.ММ.ГГГГ по ДД.ММ.ГГГГ]", d["_Period"]),

            // -- Stock (first copy, general) --
            ("Общий объём складских запасов (шт./ед.): [ВСТАВИТЬ]", $"Общий объём складских запасов (шт./ед.): {d["_TotalStockQty"]}"),
            ("Стоимость запасов на складе (руб.): [ВСТАВИТЬ]", $"Стоимость запасов на складе (руб.): {d["_StockValue"]} руб."),
            ("Заполненность склада (% от максимальной ёмкости): [ВСТАВИТЬ]", "Заполненность склада (% от максимальной ёмкости): —"),
            ("Количество SKU (ассортиментных позиций): [ВСТАВИТЬ]", $"Количество SKU (ассортиментных позиций): {d["_TotalBooks"]}"),

            // -- Stock (second copy, книжный магазин) --
            ("Общее количество книг на складе (экз.): [ВСТАВИТЬ]", $"Общее количество книг на складе (экз.): {d["_TotalStockQty"]}"),
            ("Стоимость книжного запаса (руб.): [ВСТАВИТЬ]", $"Стоимость книжного запаса (руб.): {d["_StockValue"]} руб."),
            ("Заполненность склада (% от максимальной ёмкости): [ВСТАВИТЬ]", "Заполненность склада (% от максимальной ёмкости): —"),
            ("Количество ассортиментных позиций (SKU): [ВСТАВИТЬ]", $"Количество ассортиментных позиций (SKU): {d["_TotalBooks"]}"),

            // -- Orders --
            ("Всего заказов за период: [ВСТАВИТЬ]", $"Всего заказов за период: {d.GetValueOrDefault("Заказы", "0")}"),
            ("Сумма заказов за период (руб.): [ВСТАВИТЬ]", $"Сумма заказов за период (руб.): {d.GetValueOrDefault("Выручка", "0")} руб."),

            // -- Order statuses --
            ("В обработке: [ВСТАВИТЬ]", $"В обработке: {d.GetValueOrDefault("_Status_в обработке", "0")}"),
            ("Собрано: [ВСТАВИТЬ]", $"Собрано: {d.GetValueOrDefault("_Status_собран", "0")}"),
            ("Отправлено: [ВСТАВИТЬ]", $"Отправлено: {d.GetValueOrDefault("_Status_отгружен", "0")}"),
            ("Доставлено: [ВСТАВИТЬ]", $"Доставлено: {d.GetValueOrDefault("_Status_доставлен", "0")}"),
            ("Отменены/возвращены: [ВСТАВИТЬ]", $"Отменены/возвращены: {d.GetValueOrDefault("_Status_отменён", "0")}"),

            ("Средний срок выполнения заказа (дни): [ВСТАВИТЬ]", "Средний срок выполнения заказа (дни): —"),

            // -- Movement (first copy) --
            ("Поступило на склад за период (шт./ед.): [ВСТАВИТЬ]", $"Поступило на склад за период (шт./ед.): {d["_SuppliesQty"]}"),
            ("Отправлено со склада за период (шт./ед.): [ВСТАВИТЬ]", $"Отправлено со склада за период (шт./ед.): {d["_ShippedQty"]}"),
            ("Внутренние перемещения (шт./ед.): [ВСТАВИТЬ]", "Внутренние перемещения (шт./ед.): —"),
            ("Списания (шт./ед.): [ВСТАВИТЬ]", "Списания (шт./ед.): —"),

            // -- Movement (second copy) --
            ("Поступило на склад за период (экз.): [ВСТАВИТЬ]", $"Поступило на склад за период (экз.): {d["_SuppliesQty"]}"),
            ("Отправлено со склада за период (экз.): [ВСТАВИТЬ]", $"Отправлено со склада за период (экз.): {d["_ShippedQty"]}"),
            ("Внутренние перемещения (экз.): [ВСТАВИТЬ]", "Внутренние перемещения (экз.): —"),
            ("Списания (экз., причины): [ВСТАВИТЬ]", "Списания (экз., причины): —"),
            ("Повреждённые экземпляры: [ВСТАВИТЬ]", "Повреждённые экземпляры: —"),
            ("Утраченные экземпляры: [ВСТАВИТЬ]", "Утраченные экземпляры: —"),
            ("Прочие причины: [ВСТАВИТЬ]", "Прочие причины: —"),

            // -- KPI --
            ("Точность учёта запасов (%): [ВСТАВИТЬ]", "Точность учёта запасов (%): —"),
            ("Процент выполнения заказов в срок (%): [ВСТАВИТЬ]", "Процент выполнения заказов в срок (%): —"),
            ("Оборот склада (раз за период): [ВСТАВИТЬ]", "Оборот склада (раз за период): —"),
            ("Средняя стоимость обработки заказа (руб.): [ВСТАВИТЬ]", "Средняя стоимость обработки заказа (руб.): —"),
            ("Доля возвратов/отказа от заказов (% от общего числа заказов): [ВСТАВИТЬ]", "Доля возвратов/отказа от заказов (% от общего числа заказов): —"),

            // -- Genre categories (second copy) --
            ("Художественная литература: [ВСТАВИТЬ]", $"Художественная литература: {d["_Genre_Художественная"]} экз."),
            ("Учебная литература: [ВСТАВИТЬ]", $"Учебная литература: {d["_Genre_Учебная"]} экз."),
            ("Детская литература: [ВСТАВИТЬ]", $"Детская литература: {d["_Genre_Детская"]} экз."),
            ("Научно-популярная литература: [ВСТАВИТЬ]", $"Научно-популярная литература: {d["_Genre_Научная"]} экз."),
            ("Прочие категории: [ВСТАВИТЬ]", $"Прочие категории: {d["_Genre_Прочие"]} экз."),

            // -- Placeholder paragraphs to remove (they contain [ВСТАВИТЬ) --
        };

        foreach (var (key, val) in reps)
            content = content.Replace(key, XmlEscape(val));

        content = ReplaceBulletPlaceholders(content, d);
        content = ReplaceConclusionPlaceholder(content, d);

        return content;
    }

    private static string ReplaceBulletPlaceholders(string content, Dictionary<string, string> d)
    {
        var lowLines = d["_LowStockLines"].Split('\n').Select(l => $"<w:p><w:r><w:t>{XmlEscape(l)}</w:t></w:r></w:p>");
        var lowBlock = string.Join("", lowLines);

        // Remove placeholder lines for low stock items
        var placeholders = new[]
        {
            @"<w:p[^>]*>.*?\[ВСТАВИТЬ: позиция 1[^<]*</w:p>",
            @"<w:p[^>]*>.*?\[ВСТАВИТЬ: позиция 2[^<]*</w:p>",
            @"<w:p[^>]*>.*?\[ВСТАВИТЬ: название книги[^<]*</w:p>",
            @"<w:p[^>]*>.*?\[ВСТАВИТЬ: номер заказа[^<]*</w:p>",
        };
        foreach (var p in placeholders)
            content = Regex.Replace(content, p, lowBlock, RegexOptions.Singleline);

        return content;
    }

    private static string ReplaceConclusionPlaceholder(string content, Dictionary<string, string> d)
    {
        var summary = new List<string>();
        summary.Add($"Общее количество книг: {d["_TotalBooks"]}");
        summary.Add($"Остаток на складе: {d["_TotalStockQty"]} экз.");
        summary.Add($"Стоимость запасов: {d["_StockValue"]} руб.");
        summary.Add($"Всего заказов: {d.GetValueOrDefault("Заказы", "0")}");
        summary.Add($"Выручка: {d.GetValueOrDefault("Выручка", "0")} руб.");
        summary.Add($"Прибыль: {d.GetValueOrDefault("Прибыль", "0")} руб.");
        summary.Add($"Поставок: {d.GetValueOrDefault("Поставки", "0")}");
        var conclusion = string.Join("; ", summary) + ".";

        content = Regex.Replace(content,
            @"\[ВСТАВИТЬ: краткие выводы[^\]]*\]",
            conclusion, RegexOptions.Singleline);

        return content;
    }

    private static string CleanRemainingPlaceholders(string content)
    {
        content = Regex.Replace(content,
            @"<w:p[^>]*>.*?\[ВСТАВИТЬ[^\]]*\][^<]*</w:p>",
            "", RegexOptions.Singleline);
        return content;
    }

    private static string XmlEscape(string text)
    {
        return System.Security.SecurityElement.Escape(text) ?? text;
    }
}
