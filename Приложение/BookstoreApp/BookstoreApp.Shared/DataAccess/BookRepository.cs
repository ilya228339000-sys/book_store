using BookstoreApp.Shared.Models;
using Npgsql;

namespace BookstoreApp.Shared.DataAccess;
public class BookRepository
{
    public DataTable GetAll()
    {
        return DatabaseHelper.ExecuteQuery("SELECT * FROM \"Books\" ORDER BY \"Author\", \"Title\"");
    }

    public DataTable GetById(int bookId)
    {
        var param = new NpgsqlParameter("@id", bookId);
        return DatabaseHelper.ExecuteQuery("SELECT * FROM \"Books\" WHERE \"BookId\" = @id", new[] { param });
    }

    public int Insert(Book book)
    {
        var query = @"INSERT INTO ""Books"" (""Author"", ""Genre"", ""Publisher"", ""Title"", ""PublicationYear"", ""SellingPrice"", ""PurchasePrice"", ""StockQuantity"", ""Description"")
                      VALUES (@author, @genre, @publisher, @title, @pubYear, @sellPrice, @buyPrice, @stock, @desc)";
        var param = new NpgsqlParameter[]
        {
            new("@author", book.Author),
            new("@genre", book.Genre),
            new("@publisher", book.Publisher),
            new("@title", book.Title),
            new("@pubYear", (object?)book.PublicationYear ?? DBNull.Value),
            new("@sellPrice", book.SellingPrice),
            new("@buyPrice", book.PurchasePrice),
            new("@stock", book.StockQuantity),
            new("@desc", (object?)book.Description ?? DBNull.Value),
        };
        return DatabaseHelper.ExecuteNonQuery(query, param);
    }

    public int Update(Book book)
    {
        var query = @"UPDATE ""Books"" SET ""Author"" = @author, ""Genre"" = @genre, ""Publisher"" = @publisher, ""Title"" = @title,
                      ""PublicationYear"" = @pubYear, ""SellingPrice"" = @sellPrice, ""PurchasePrice"" = @buyPrice,
                      ""StockQuantity"" = @stock, ""Description"" = @desc WHERE ""BookId"" = @id";
        var param = new NpgsqlParameter[]
        {
            new("@id", book.BookId),
            new("@author", book.Author),
            new("@genre", book.Genre),
            new("@publisher", book.Publisher),
            new("@title", book.Title),
            new("@pubYear", (object?)book.PublicationYear ?? DBNull.Value),
            new("@sellPrice", book.SellingPrice),
            new("@buyPrice", book.PurchasePrice),
            new("@stock", book.StockQuantity),
            new("@desc", (object?)book.Description ?? DBNull.Value),
        };
        return DatabaseHelper.ExecuteNonQuery(query, param);
    }

    public int Delete(int bookId)
    {
        var param = new NpgsqlParameter("@id", bookId);
        return DatabaseHelper.ExecuteNonQuery("DELETE FROM \"Books\" WHERE \"BookId\" = @id", new[] { param });
    }

    public DataTable Search(string searchText)
    {
        var param = new NpgsqlParameter("@search", $"%{searchText}%");
        return DatabaseHelper.ExecuteQuery(
            "SELECT * FROM \"Books\" WHERE \"Title\" ILIKE @search OR \"Author\" ILIKE @search ORDER BY \"Author\", \"Title\"",
            new[] { param });
    }

    public DataTable GetLowStock(int threshold = 5)
    {
        var param = new NpgsqlParameter("@threshold", threshold);
        return DatabaseHelper.ExecuteQuery(
            "SELECT * FROM \"Books\" WHERE \"StockQuantity\" <= @threshold ORDER BY \"StockQuantity\"",
            new[] { param });
    }

    public DataTable SearchAdvanced(string? title, string? author, string? genre, decimal? priceFrom, decimal? priceTo)
    {
        var sql = "SELECT * FROM \"Books\" WHERE 1=1";
        var parameters = new List<NpgsqlParameter>();

        if (!string.IsNullOrEmpty(title))
        {
            sql += " AND \"Title\" ILIKE @title";
            parameters.Add(new NpgsqlParameter("@title", $"%{title}%"));
        }
        if (!string.IsNullOrEmpty(author))
        {
            sql += " AND \"Author\" ILIKE @author";
            parameters.Add(new NpgsqlParameter("@author", $"%{author}%"));
        }
        if (!string.IsNullOrEmpty(genre))
        {
            sql += " AND \"Genre\" ILIKE @genre";
            parameters.Add(new NpgsqlParameter("@genre", $"%{genre}%"));
        }
        if (priceFrom.HasValue && priceFrom.Value > 0)
        {
            sql += " AND \"SellingPrice\" >= @priceFrom";
            parameters.Add(new NpgsqlParameter("@priceFrom", priceFrom.Value));
        }
        if (priceTo.HasValue && priceTo.Value > 0)
        {
            sql += " AND \"SellingPrice\" <= @priceTo";
            parameters.Add(new NpgsqlParameter("@priceTo", priceTo.Value));
        }

        sql += " ORDER BY \"Author\", \"Title\"";
        return DatabaseHelper.ExecuteQuery(sql, parameters.ToArray());
    }

    public DataTable GetGenres()
    {
        return DatabaseHelper.ExecuteQuery("SELECT DISTINCT \"Genre\" FROM \"Books\" ORDER BY \"Genre\"");
    }
}
