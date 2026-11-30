using Microsoft.Data.Sqlite;
using System.IO;

namespace PasswordManager.Data.Services
{
    internal static class SqlitePasswordStorage
    {
        private const string Schema = """
            CREATE TABLE IF NOT EXISTS password_entries (
                id INTEGER PRIMARY KEY,
                payload BLOB NOT NULL
            ) STRICT;
            """;

        public static List<(int Id, byte[] Payload)> Read(string path)
        {
            using var connection = Open(path, false);
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, payload FROM password_entries ORDER BY id";
            using var reader = command.ExecuteReader();

            var entries = new List<(int, byte[])>();
            while (reader.Read())
                entries.Add((reader.GetInt32(0), reader.GetFieldValue<byte[]>(1)));

            return entries;
        }

        public static void Add(string path, int id, byte[] payload)
        {
            using var connection = Open(path, true);
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO password_entries (id, payload) VALUES ($id, $payload)";
            SetEntry(command, id, payload);
            command.ExecuteNonQuery();
        }

        public static void Update(string path, int id, byte[] payload)
        {
            using var connection = Open(path, false);
            using var command = connection.CreateCommand();
            command.CommandText = "UPDATE password_entries SET payload = $payload WHERE id = $id";
            SetEntry(command, id, payload);

            if (command.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("The selected entry was not found.");
        }

        public static void Delete(string path, int id)
        {
            using var connection = Open(path, false);
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM password_entries WHERE id = $id";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

        public static bool TryClearRetiredDatabase(string path)
        {
            try
            {
                _ = File.GetAttributes(path);
            }
            catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
            {
                return true;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                return false;
            }

            try
            {
                using var connection = Open(path, false);
                using var command = connection.CreateCommand();
                command.CommandTimeout = 3;
                command.CommandText = "PRAGMA secure_delete = ON";
                command.ExecuteNonQuery();
                command.CommandText = "DELETE FROM password_entries";
                command.ExecuteNonQuery();

                // A database opened by another SQLite client may be using a write-ahead log.
                command.CommandText = "PRAGMA wal_checkpoint(TRUNCATE)";
                using var checkpoint = command.ExecuteReader();

                return checkpoint.Read() && checkpoint.GetInt32(0) == 0;
            }
            catch (Exception error) when (error is SqliteException or IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }

        public static void Replace(string path, IEnumerable<(int Id, byte[] Payload)> entries)
        {
            using var connection = Open(path, true);
            using var transaction = connection.BeginTransaction();
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "DELETE FROM password_entries";
            command.ExecuteNonQuery();
            command.CommandText = "INSERT INTO password_entries (id, payload) VALUES ($id, $payload)";
            foreach (var (id, payload) in entries)
            {
                command.Parameters.Clear();
                SetEntry(command, id, payload);
                command.ExecuteNonQuery();
            }
            transaction.Commit();
        }

        private static SqliteConnection Open(string path, bool create)
        {
            if (create)
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);

            var connection = new SqliteConnection(new SqliteConnectionStringBuilder
            {
                DataSource = path,
                Mode = create ? SqliteOpenMode.ReadWriteCreate : SqliteOpenMode.ReadWrite,
                Pooling = false
            }.ToString());

            try
            {
                connection.Open();

                if (create)
                {
                    using var schema = connection.CreateCommand();
                    schema.CommandText = Schema;
                    schema.ExecuteNonQuery();
                }

                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        private static void SetEntry(SqliteCommand command, int id, byte[] payload)
        {
            command.Parameters.AddWithValue("$id", id);
            command.Parameters.Add("$payload", SqliteType.Blob).Value = payload;
        }
    }
}
