using System.Data.SQLite;

namespace System.Data.SQLite2.Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = new SQLiteConnectionStringBuilder();
            builder.DataSource = "test.db";
            using (var conn = new SQLiteConnection(builder.ToString()))
            using (var comand = conn.CreateCommand())
            {
                conn.Open();
                try
                {
                    //conn.EnableExtensions(true);
                    //conn.LoadExtension("e_sqlite3.dll", "sqlite3_fts5_init");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"sqlite3_fts5_init load failed: {ex}");
                }
                comand.CommandText = "SELECT rowid, title, content FROM docs WHERE docs MATCH 'search'";
                using (var reader = comand.ExecuteReader())
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader.GetString(1)} - {reader.GetString(2)}");
                    }
            }
            Console.ReadKey();
        }
    }
}
