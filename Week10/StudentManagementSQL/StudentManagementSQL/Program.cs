using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Data.Sqlite;

namespace StudentManagementSQL
{
    /// <summary>
    /// Lab 10 - Part A runner. Runs sql\01_create.sql ... sql\07_extension.sql in order
    /// against StudentManagement.db and prints every statement and its result,
    /// the same way the sqlite3 CLI does (.headers on, .mode column).
    /// Usage: StudentManagementSQL.exe [step numbers to show] [--pause]
    /// </summary>
    internal static class Program
    {
        static StringBuilder log;                 // output of the current script
        static bool show;                         // print this script on the console?

        static int Main(string[] args)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            Environment.CurrentDirectory = baseDir;          // backup.db goes next to the .exe
            string sqlDir = Path.Combine(baseDir, "sql");
            string resultDir = Path.Combine(baseDir, "results");
            Directory.CreateDirectory(resultDir);

            // Start from an empty database every run, so the result is always the same
            File.Delete(Path.Combine(baseDir, "StudentManagement.db"));
            File.Delete(Path.Combine(baseDir, "backup.db"));

            var visible = new HashSet<int>(args.Where(a => !a.StartsWith("--")).Select(int.Parse));
            bool pause = args.Contains("--pause");
            int errors = 0;

            using var con = new SqliteConnection("Data Source=StudentManagement.db");
            con.Open();

            foreach (string file in Directory.GetFiles(sqlDir, "*.sql").OrderBy(f => f))
            {
                int step = int.Parse(Path.GetFileName(file).Substring(0, 2));
                show = visible.Count == 0 || visible.Contains(step);
                log = new StringBuilder();

                foreach (string statement in SplitStatements(File.ReadAllLines(file)))
                {
                    if (statement.StartsWith("--")) { Write(statement + "\n", ConsoleColor.DarkGreen); continue; }
                    Echo(statement);
                    try { Execute(con, statement); }
                    catch (SqliteException ex)
                    {
                        string msg = ex.Message.Replace("SQLite Error " + ex.SqliteErrorCode + ": ", "").Trim('\'', '.');
                        Write("Error: " + msg + "\n", ConsoleColor.Red);
                        if (step != 6) errors++;       // step 6 tests that bad data is REFUSED
                    }
                }
                Write("\n", ConsoleColor.Gray);
                File.WriteAllText(Path.Combine(resultDir, Path.GetFileNameWithoutExtension(file) + ".txt"), log.ToString());
            }

            if (pause) Console.ReadKey(true);
            return errors == 0 ? 0 : 1;
        }

        // A comment line is its own item; a statement ends with ';' at the end of a line
        static IEnumerable<string> SplitStatements(string[] lines)
        {
            var current = new List<string>();
            foreach (string raw in lines)
            {
                string line = raw.TrimEnd();
                if (line.Length == 0) continue;
                if (current.Count == 0 && line.StartsWith("--")) { yield return line; continue; }
                current.Add(line);
                if (line.EndsWith(";")) { yield return string.Join("\n", current); current.Clear(); }
            }
        }

        static void Echo(string statement)
        {
            string[] lines = statement.Split('\n');
            for (int i = 0; i < lines.Length; i++)
                Write((i == 0 ? "sqlite> " : "   ...> ") + lines[i] + "\n", ConsoleColor.White);
        }

        static void Execute(SqliteConnection con, string sql)
        {
            using var cmd = new SqliteCommand(sql, con);
            using var reader = cmd.ExecuteReader();

            if (reader.FieldCount == 0)                       // INSERT / UPDATE / DELETE / CREATE ...
            {
                string verb = sql.TrimStart().Split(' ')[0].ToUpperInvariant();
                bool dml = verb == "INSERT" || verb == "UPDATE" || verb == "DELETE";
                Write(dml ? $"({reader.RecordsAffected} row{(reader.RecordsAffected == 1 ? "" : "s")} affected)\n" : "OK\n",
                      ConsoleColor.Cyan);
                return;
            }

            // Read every row first, then size each column to its widest value
            var header = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToArray();
            var rows = new List<string[]>();
            while (reader.Read())
                rows.Add(Enumerable.Range(0, reader.FieldCount).Select(i => Format(reader.GetValue(i))).ToArray());

            if (rows.Count == 0) { Write("(no rows)\n", ConsoleColor.Yellow); return; }

            int[] width = header.Select((h, i) => Math.Max(h.Length, rows.Max(r => r[i].Length))).ToArray();
            Write(string.Join("  ", header.Select((h, i) => h.PadRight(width[i]))).TrimEnd() + "\n", ConsoleColor.Yellow);
            Write(string.Join("  ", width.Select(w => new string('-', w))) + "\n", ConsoleColor.Yellow);
            foreach (var r in rows)
                Write(string.Join("  ", r.Select((v, i) => v.PadRight(width[i]))).TrimEnd() + "\n", ConsoleColor.Gray);
        }

        static string Format(object value)
        {
            if (value is DBNull) return "NULL";
            if (value is double d) return d.ToString("0.00", CultureInfo.InvariantCulture);   // 3.40, not 3,4
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        static void Write(string text, ConsoleColor color)
        {
            log.Append(text);
            if (!show) return;
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ResetColor();
        }
    }
}
