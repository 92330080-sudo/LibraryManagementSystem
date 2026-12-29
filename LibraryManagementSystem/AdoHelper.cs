using System.Data;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystem
{
    // ADO.NET: login, delete (with a transaction) and statistics
    public static class AdoHelper
    {
        // ===== LOGIN =====
        // Returns the user if the username and password are correct, otherwise null
        public static User? CheckLogin(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                con.Open();

                // Parameters (@username, @password) protect from SQL Injection
                // COLLATE ..._CS_AS makes the password case-sensitive
                string sql = "SELECT Username, Password, FullName FROM Users " +
                             "WHERE Username = @username AND Password = @password COLLATE Latin1_General_CS_AS";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User((string)reader["Username"],
                                        (string)reader["Password"],
                                        (string)reader["FullName"]);
                    }
                }
            }
            return null;
        }

        // ===== DELETE with a TRANSACTION =====
        // Delete the book AND write it in the ActivityLog: both are saved, or nothing is saved
        public static void DeleteBook(int bookID, string title)
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    SqlCommand deleteCmd = new SqlCommand("DELETE FROM Books WHERE BookID = @id", con, transaction);
                    deleteCmd.Parameters.AddWithValue("@id", bookID);
                    deleteCmd.ExecuteNonQuery();

                    SqlCommand logCmd = new SqlCommand(
                        "INSERT INTO ActivityLog (ActionType, BookTitle, Username) VALUES ('Delete', @title, @username)",
                        con, transaction);
                    logCmd.Parameters.AddWithValue("@title", title);
                    logCmd.Parameters.AddWithValue("@username", Session.GetUsername());
                    logCmd.ExecuteNonQuery();

                    transaction.Commit();       // everything OK: save for real
                }
                catch
                {
                    transaction.Rollback();     // something failed: cancel everything
                    throw;                      // send the error to the form
                }
            }
        }

        // ===== STATISTICS =====
        // Runs a query that returns ONE number (ExecuteScalar)
        private static int GetNumber(string sql)
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                object result = cmd.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }

        public static int CountBooks()
        {
            return GetNumber("SELECT COUNT(*) FROM Books");
        }

        public static int CountCopies()
        {
            return GetNumber("SELECT ISNULL(SUM(Quantity), 0) FROM Books");
        }

        public static int CountAuthors()
        {
            return GetNumber("SELECT COUNT(*) FROM Authors");
        }

        public static int CountCategories()
        {
            return GetNumber("SELECT COUNT(*) FROM Categories");
        }

        // Runs a query and returns all its rows in a DataTable (to show it in a DataGridView)
        private static DataTable GetTable(string sql)
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(sql, con);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static DataTable BooksPerCategory()
        {
            return GetTable("SELECT c.CategoryName AS [Category], " +
                            "COUNT(b.BookID) AS [Number of Books], " +
                            "ISNULL(SUM(b.Quantity), 0) AS [Total Copies] " +
                            "FROM Categories c LEFT JOIN Books b ON b.CategoryID = c.CategoryID " +
                            "GROUP BY c.CategoryName " +
                            "ORDER BY [Number of Books] DESC");
        }

        public static DataTable BooksPerAuthor()
        {
            return GetTable("SELECT a.AuthorName AS [Author], " +
                            "COUNT(b.BookID) AS [Number of Books], " +
                            "ISNULL(SUM(b.Quantity), 0) AS [Total Copies] " +
                            "FROM Authors a LEFT JOIN Books b ON b.AuthorID = a.AuthorID " +
                            "GROUP BY a.AuthorName " +
                            "ORDER BY [Number of Books] DESC");
        }

        public static DataTable LowStockBooks()
        {
            return GetTable("SELECT Title, ISBN, Quantity FROM Books " +
                            "WHERE Quantity <= 2 ORDER BY Quantity");
        }

        public static DataTable ActivityLogTable()
        {
            return GetTable("SELECT ActionDate AS [Date], ActionType AS [Action], " +
                            "BookTitle AS [Book], Username AS [User] " +
                            "FROM ActivityLog ORDER BY ActionDate DESC");
        }
    }
}