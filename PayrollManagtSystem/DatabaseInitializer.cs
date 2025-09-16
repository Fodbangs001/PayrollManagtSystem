using System;
using System.IO;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;

namespace PayrollManagtSystem
{
    internal static class DatabaseInitializer
    {
        private const string DatabaseFileName = "payroll.db"; // reuse existing name

        public static string GetDatabasePath() => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DatabaseFileName);

        public static string GetConnectionString() => new SqliteConnectionStringBuilder { DataSource = GetDatabasePath(), ForeignKeys = true }.ToString();

        public static void Initialize()
        {
            try
            {
                var path = GetDatabasePath();
                bool createSeedUser = !File.Exists(path);

                Directory.CreateDirectory(Path.GetDirectoryName(path)!);

                using var conn = new SqliteConnection(GetConnectionString());
                conn.Open();

                // New standardized table definitions (lowercase names)
                ExecuteNonQuery(conn, @"CREATE TABLE IF NOT EXISTS users (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        username TEXT NOT NULL UNIQUE,
                        password_hash TEXT NOT NULL,
                        role TEXT NOT NULL DEFAULT 'user'
                    );");

                ExecuteNonQuery(conn, @"CREATE TABLE IF NOT EXISTS clients (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        name TEXT NOT NULL,
                        contact TEXT,
                        email TEXT,
                        address TEXT,
                        notes TEXT
                    );");

                ExecuteNonQuery(conn, @"CREATE TABLE IF NOT EXISTS cases (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        client_id INTEGER NOT NULL,
                        title TEXT NOT NULL,
                        description TEXT,
                        status TEXT,
                        start_date TEXT,
                        end_date TEXT,
                        FOREIGN KEY (client_id) REFERENCES clients(id) ON DELETE CASCADE
                    );");

                ExecuteNonQuery(conn, @"CREATE TABLE IF NOT EXISTS appointments (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        client_id INTEGER NOT NULL,
                        case_id INTEGER NOT NULL,
                        date TEXT,
                        time TEXT,
                        notes TEXT,
                        FOREIGN KEY (client_id) REFERENCES clients(id) ON DELETE CASCADE,
                        FOREIGN KEY (case_id) REFERENCES cases(id) ON DELETE CASCADE
                    );");

                ExecuteNonQuery(conn, @"CREATE TABLE IF NOT EXISTS payments (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        client_id INTEGER NOT NULL,
                        case_id INTEGER NOT NULL,
                        amount REAL,
                        date TEXT,
                        method TEXT,
                        status TEXT,
                        FOREIGN KEY (client_id) REFERENCES clients(id) ON DELETE CASCADE,
                        FOREIGN KEY (case_id) REFERENCES cases(id) ON DELETE CASCADE
                    );");

                // Helpful indexes
                ExecuteNonQuery(conn, "CREATE INDEX IF NOT EXISTS IX_cases_client ON cases(client_id);");
                ExecuteNonQuery(conn, "CREATE INDEX IF NOT EXISTS IX_appointments_case ON appointments(case_id);");
                ExecuteNonQuery(conn, "CREATE INDEX IF NOT EXISTS IX_payments_case ON payments(case_id);");

                if (createSeedUser)
                {
                    SeedInitialData(conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void SeedInitialData(SqliteConnection conn)
        {
            var adminHash = HashPassword("admin");
            using var seed = conn.CreateCommand();
            seed.CommandText = @"INSERT OR IGNORE INTO users (id, username, password_hash, role) VALUES (1,'admin',$p,'admin');";
            seed.Parameters.AddWithValue("$p", adminHash);
            seed.ExecuteNonQuery();
        }

        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes); // uppercase hex
        }

        private static void ExecuteNonQuery(SqliteConnection conn, string sql)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }
}
