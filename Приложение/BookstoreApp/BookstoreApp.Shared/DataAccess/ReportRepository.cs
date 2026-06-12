using Npgsql;

namespace BookstoreApp.Shared.DataAccess;
public class ReportRepository
{
    public DataTable GetSalesByDay(DateOnly from, DateOnly to)
    {
        var param = new NpgsqlParameter[]
        {
            new("@from", from.ToDateTime(TimeOnly.MinValue)),
            new("@to", to.ToDateTime(TimeOnly.MaxValue)),
        };
        return DatabaseHelper.ExecuteQuery(
            @"SELECT o.""OrderDate""::date AS ""Date"", COUNT(*) AS ""OrderCount"", SUM(o.""TotalAmount"") AS ""TotalSales""
              FROM ""CustomerOrders"" o
              WHERE o.""Status"" = 'отгружен' AND o.""OrderDate"" BETWEEN @from AND @to
              GROUP BY o.""OrderDate""::date
              ORDER BY o.""OrderDate""::date", param);
    }

    public DataTable GetSalesByMonth(int year)
    {
        var param = new NpgsqlParameter("@year", year);
        return DatabaseHelper.ExecuteQuery(
            @"SELECT EXTRACT(MONTH FROM o.""OrderDate"")::int AS ""Month"",
                     COUNT(*) AS ""OrderCount"", SUM(o.""TotalAmount"") AS ""TotalSales""
              FROM ""CustomerOrders"" o
              WHERE o.""Status"" = 'отгружен' AND EXTRACT(YEAR FROM o.""OrderDate"") = @year
              GROUP BY EXTRACT(MONTH FROM o.""OrderDate"")
              ORDER BY ""Month""", new[] { param });
    }

    public DataTable GetTopBooks(DateOnly from, DateOnly to, int top = 10)
    {
        var param = new NpgsqlParameter[]
        {
            new("@from", from.ToDateTime(TimeOnly.MinValue)),
            new("@to", to.ToDateTime(TimeOnly.MaxValue)),
            new("@top", top),
        };
        return DatabaseHelper.ExecuteQuery(
            @"SELECT b.""Title"", b.""Author"", SUM(oi.""Quantity"") AS ""TotalSold"", SUM(oi.""Amount"") AS ""TotalRevenue""
              FROM ""OrderItems"" oi
              JOIN ""CustomerOrders"" o ON oi.""OrderId"" = o.""OrderId""
              JOIN ""Books"" b ON oi.""BookId"" = b.""BookId""
              WHERE o.""Status"" = 'отгружен' AND o.""OrderDate"" BETWEEN @from AND @to
              GROUP BY b.""BookId"", b.""Title"", b.""Author""
              ORDER BY ""TotalSold"" DESC
              LIMIT @top", param);
    }

    public DataTable GetStockReport()
    {
        return DatabaseHelper.ExecuteQuery(
            @"SELECT b.""BookId"", b.""Title"", b.""Author"", b.""Genre"", b.""StockQuantity"",
                     b.""SellingPrice"", b.""PurchasePrice"",
                     (b.""StockQuantity"" * b.""PurchasePrice"")::decimal(10,2) AS ""StockValue""
              FROM ""Books"" b
              ORDER BY b.""StockQuantity"" DESC");
    }

    public DataTable GetSalesByGenre(DateOnly from, DateOnly to)
    {
        var param = new NpgsqlParameter[]
        {
            new("@from", from.ToDateTime(TimeOnly.MinValue)),
            new("@to", to.ToDateTime(TimeOnly.MaxValue)),
        };
        return DatabaseHelper.ExecuteQuery(
            @"SELECT b.""Genre"", COUNT(DISTINCT o.""OrderId"") AS ""OrderCount"",
                     SUM(oi.""Quantity"") AS ""TotalSold"", SUM(oi.""Amount"") AS ""TotalRevenue""
              FROM ""OrderItems"" oi
              JOIN ""CustomerOrders"" o ON oi.""OrderId"" = o.""OrderId""
              JOIN ""Books"" b ON oi.""BookId"" = b.""BookId""
              WHERE o.""Status"" = 'отгружен' AND o.""OrderDate"" BETWEEN @from AND @to
              GROUP BY b.""Genre""
              ORDER BY ""TotalRevenue"" DESC", param);
    }

    public DataTable GetProfitReport(DateOnly from, DateOnly to)
    {
        var param = new NpgsqlParameter[]
        {
            new("@from", from.ToDateTime(TimeOnly.MinValue)),
            new("@to", to.ToDateTime(TimeOnly.MaxValue)),
        };
        return DatabaseHelper.ExecuteQuery(
            @"SELECT b.""Genre"",
                     SUM(oi.""Quantity"") AS ""TotalSold"",
                     SUM(oi.""Amount"") AS ""Revenue"",
                     SUM(oi.""Quantity"" * b.""PurchasePrice"") AS ""Cost"",
                     (SUM(oi.""Amount"") - SUM(oi.""Quantity"" * b.""PurchasePrice""))::decimal(10,2) AS ""Profit""
              FROM ""OrderItems"" oi
              JOIN ""CustomerOrders"" o ON oi.""OrderId"" = o.""OrderId""
              JOIN ""Books"" b ON oi.""BookId"" = b.""BookId""
              WHERE o.""Status"" = 'отгружен' AND o.""OrderDate"" BETWEEN @from AND @to
              GROUP BY b.""Genre""
              ORDER BY ""Profit"" DESC", param);
    }

    public DataTable GetOrderStatusReport()
    {
        return DatabaseHelper.ExecuteQuery(
            @"SELECT o.""Status"", COUNT(*) AS ""OrderCount"", SUM(o.""TotalAmount"") AS ""TotalAmount""
              FROM ""CustomerOrders"" o
              GROUP BY o.""Status""
              ORDER BY o.""Status""");
    }

    public DataTable GetTopCustomers(DateOnly from, DateOnly to, int top = 10)
    {
        var param = new NpgsqlParameter[]
        {
            new("@from", from.ToDateTime(TimeOnly.MinValue)),
            new("@to", to.ToDateTime(TimeOnly.MaxValue)),
            new("@top", top),
        };
        return DatabaseHelper.ExecuteQuery(
            @"SELECT c.""FullName"", c.""Email"", COUNT(*) AS ""OrderCount"", SUM(o.""TotalAmount"") AS ""TotalSpent""
              FROM ""CustomerOrders"" o
              JOIN ""Clients"" c ON o.""ClientId"" = c.""ClientId""
              WHERE o.""Status"" = 'отгружен' AND o.""OrderDate"" BETWEEN @from AND @to
              GROUP BY c.""ClientId"", c.""FullName"", c.""Email""
              ORDER BY ""TotalSpent"" DESC
              LIMIT @top", param);
    }

    public DataTable GetSupplyReport(DateOnly from, DateOnly to)
    {
        var param = new NpgsqlParameter[]
        {
            new("@from", from.ToDateTime(TimeOnly.MinValue)),
            new("@to", to.ToDateTime(TimeOnly.MaxValue)),
        };
        return DatabaseHelper.ExecuteQuery(
            @"SELECT s.""SupplyId"", sup.""Name"" AS ""Supplier"", s.""SupplyDate"", s.""TotalAmount"", s.""Status""
              FROM ""Supplies"" s
              JOIN ""Suppliers"" sup ON s.""SupplierId"" = sup.""SupplierId""
              WHERE s.""SupplyDate"" BETWEEN @from AND @to
              ORDER BY s.""SupplyDate"" DESC", param);
    }

    public DataTable GetLowStockReport(int threshold = 5)
    {
        var param = new NpgsqlParameter("@threshold", threshold);
        return DatabaseHelper.ExecuteQuery(
            @"SELECT b.""BookId"", b.""Title"", b.""Author"", b.""Genre"", b.""StockQuantity"", b.""SellingPrice""
              FROM ""Books"" b
              WHERE b.""StockQuantity"" <= @threshold
              ORDER BY b.""StockQuantity""", new[] { param });
    }

    public DataTable GetSystemSummary()
    {
        return DatabaseHelper.ExecuteQuery(
            @"SELECT 'Книги' AS ""Metric"", COUNT(*)::text AS ""Value"" FROM ""Books""
              UNION ALL SELECT 'Клиенты', COUNT(*)::text FROM ""Clients""
              UNION ALL SELECT 'Сотрудники', COUNT(*)::text FROM ""Employees""
              UNION ALL SELECT 'Поставщики', COUNT(*)::text FROM ""Suppliers""
              UNION ALL SELECT 'Заказы', COUNT(*)::text FROM ""CustomerOrders""
              UNION ALL SELECT 'Поставки', COUNT(*)::text FROM ""Supplies""
              UNION ALL SELECT 'Выручка', COALESCE(SUM(""TotalAmount"")::text, '0') FROM ""CustomerOrders"" WHERE ""Status"" = 'отгружен'
              UNION ALL SELECT 'Прибыль', COALESCE(ROUND(SUM(oi.""Amount"") - SUM(oi.""Quantity"" * b.""PurchasePrice""))::text, '0')
                FROM ""OrderItems"" oi
                JOIN ""CustomerOrders"" o ON oi.""OrderId"" = o.""OrderId""
                JOIN ""Books"" b ON oi.""BookId"" = b.""BookId""
                WHERE o.""Status"" = 'отгружен'
              UNION ALL SELECT 'Стоимость склада', COALESCE(ROUND(SUM(""StockQuantity"" * ""PurchasePrice""))::text, '0') FROM ""Books""");
    }

    public DataTable GetRecentOrders(int count = 20)
    {
        var param = new NpgsqlParameter("@count", count);
        return DatabaseHelper.ExecuteQuery(
            @"SELECT o.""OrderId"", c.""FullName"" AS ""Client"", o.""OrderDate"", o.""TotalAmount"", o.""Status""
              FROM ""CustomerOrders"" o
              JOIN ""Clients"" c ON o.""ClientId"" = c.""ClientId""
              ORDER BY o.""OrderDate"" DESC
              LIMIT @count", new[] { param });
    }

    public DataTable GetRecentSupplies(int count = 10)
    {
        var param = new NpgsqlParameter("@count", count);
        return DatabaseHelper.ExecuteQuery(
            @"SELECT s.""SupplyId"", sup.""Name"" AS ""Supplier"", s.""SupplyDate"", s.""TotalAmount"", s.""Status""
              FROM ""Supplies"" s
              JOIN ""Suppliers"" sup ON s.""SupplierId"" = sup.""SupplierId""
              ORDER BY s.""SupplyDate"" DESC
              LIMIT @count", new[] { param });
    }

    public DataTable GetGenreDistribution()
    {
        return DatabaseHelper.ExecuteQuery(
            @"SELECT ""Genre"", COUNT(*) AS ""Count"", SUM(""StockQuantity"") AS ""TotalQty""
              FROM ""Books""
              GROUP BY ""Genre""
              ORDER BY ""TotalQty"" DESC");
    }

    public DataTable GetTotalSuppliesQuantity()
    {
        return DatabaseHelper.ExecuteQuery(
            @"SELECT COALESCE(SUM(si.""Quantity""), 0)::text AS ""Total"" FROM ""SupplyItems"" si");
    }

    public DataTable GetTotalShippedQuantity()
    {
        return DatabaseHelper.ExecuteQuery(
            @"SELECT COALESCE(SUM(oi.""Quantity""), 0)::text AS ""Total""
              FROM ""OrderItems"" oi
              JOIN ""CustomerOrders"" o ON oi.""OrderId"" = o.""OrderId""
              WHERE o.""Status"" = 'отгружен'");
    }
}
