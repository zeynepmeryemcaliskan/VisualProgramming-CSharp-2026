using System;
using System.Data;
using Microsoft.Data.Sqlite;

namespace StudentManager
{
    /// <summary>
    /// The only class that talks to the database. Every method follows the same
    /// pipeline: open -> command -> parameters -> execute -> consume.
    /// </summary>
    public static class Db
    {
        // one address, defined once
        private const string Cs = "Data Source=kbu_students.db";

        public static SqliteConnection GetConnection() => new SqliteConnection(Cs);

        /// <summary>
        /// Creates the table on first run and inserts sample rows if it is empty.
        /// </summary>
        public static void EnsureCreated()
        {
            using var conn = GetConnection();
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText =
                "CREATE TABLE IF NOT EXISTS students (" +
                "  id   INTEGER PRIMARY KEY AUTOINCREMENT," +
                "  name TEXT NOT NULL," +
                "  dept TEXT NOT NULL," +
                "  gpa  REAL NOT NULL CHECK (gpa >= 0 AND gpa <= 4)" +
                ")";
            cmd.ExecuteNonQuery();

            // literal: program-owned, no user input
            cmd.CommandText = "SELECT COUNT(*) FROM students";
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count == 0)
            {
                CreateStudent("Zeynep Aslan", "CE", 3.91);
                CreateStudent("Ayse Demir", "CE", 3.42);
                CreateStudent("Can Yilmaz", "CE", 3.05);
                CreateStudent("Mert Kaya", "EE", 2.71);
            }
        }

        // ---------------------------------------------------------- CREATE
        public static int CreateStudent(string name, string dept, double gpa)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText =
                "INSERT INTO students (name, dept, gpa) " +
                "VALUES ($n, $d, $g)";
            cmd.Parameters.AddWithValue("$n", name);
            cmd.Parameters.AddWithValue("$d", dept);
            cmd.Parameters.AddWithValue("$g", gpa);
            return cmd.ExecuteNonQuery();                 // expect 1
        }

        // ---------------------------------------------------------- READ
        public static DataTable LoadStudents()
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id, name, dept, gpa FROM students ORDER BY id";
            var table = new DataTable();
            using var reader = cmd.ExecuteReader();
            table.Load(reader);                          // schema + all rows
            return table;                                // valid after using ends
        }

        public static DataTable LoadDepartments()
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT DISTINCT dept FROM students ORDER BY dept";
            var table = new DataTable();
            using var reader = cmd.ExecuteReader();
            table.Load(reader);
            return table;
        }

        public static int CountStudents()
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM students";
            return Convert.ToInt32(cmd.ExecuteScalar());  // object -> int
        }

        // ---------------------------------------------------------- UPDATE
        public static int UpdateStudent(int id, string name, string dept, double gpa)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText =
                "UPDATE students SET name = $n, dept = $d, gpa = $g " +
                "WHERE id = $id";                         // WHERE is not optional
            cmd.Parameters.AddWithValue("$n", name);
            cmd.Parameters.AddWithValue("$d", dept);
            cmd.Parameters.AddWithValue("$g", gpa);
            cmd.Parameters.AddWithValue("$id", id);
            return cmd.ExecuteNonQuery();                 // 1 = applied, 0 = id gone
        }

        // ---------------------------------------------------------- DELETE
        public static int DeleteStudent(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM students WHERE id = $id";
            cmd.Parameters.AddWithValue("$id", id);
            return cmd.ExecuteNonQuery();
        }
    }
}
