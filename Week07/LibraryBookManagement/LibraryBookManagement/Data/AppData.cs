using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace LibraryBookManagement
{
    /// <summary>
    /// The shared brain of the application: every form reads and changes the same list.
    /// books.csv is its hard drive.
    /// </summary>
    public static class AppData
    {
        public static List<Book> Books { get; } = new List<Book>();

        public static string FilePath => Path.Combine(Application.StartupPath, "books.csv");

        /// <summary>True when there are changes that are not saved yet.</summary>
        public static bool Dirty { get; set; }

        public static int NextId()
        {
            int max = 0;
            foreach (Book b in Books)
                if (b.Id > max) max = b.Id;
            return max + 1;
        }

        public static Book Find(int id)
        {
            foreach (Book b in Books)
                if (b.Id == id) return b;
            return null;
        }

        public static void Save()
        {
            var lines = new List<string>();
            foreach (Book b in Books)
                lines.Add(b.ToCsv());
            File.WriteAllLines(FilePath, lines);
            Dirty = false;
        }

        /// <summary>Loads books.csv; returns how many lines were skipped because they were broken.</summary>
        public static int Load()
        {
            Books.Clear();
            int skipped = 0;
            foreach (string line in File.ReadAllLines(FilePath))
            {
                Book b = Book.FromCsv(line);
                if (b == null) skipped++;
                else Books.Add(b);
            }
            Dirty = false;
            return skipped;
        }

        /// <summary>Sample books for the first run (no books.csv yet).</summary>
        public static void Seed()
        {
            Books.Clear();
            Books.Add(new Book { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", Year = 2008, Category = "Programming" });
            Books.Add(new Book { Id = 2, Title = "The C# Programming Language", Author = "Anders Hejlsberg", Year = 2010, Category = "Programming" });
            Books.Add(new Book { Id = 3, Title = "Calculus", Author = "Michael Spivak", Year = 1967, Category = "Mathematics" });
            Books.Add(new Book { Id = 4, Title = "The Art of Electronics", Author = "Paul Horowitz", Year = 1980, Category = "Electronics" });
            Books.Add(new Book { Id = 5, Title = "Six Easy Pieces", Author = "Richard Feynman", Year = 1994, Category = "Physics" });
            Books.Add(new Book { Id = 6, Title = "Kuyucakli Yusuf", Author = "Sabahattin Ali", Year = 1937, Category = "Literature" });
            Books.Add(new Book { Id = 7, Title = "Introduction to Algorithms", Author = "Thomas H. Cormen", Year = 1990, Category = "Programming" });
            Books.Add(new Book { Id = 8, Title = "Linear Algebra Done Right", Author = "Sheldon Axler", Year = 1995, Category = "Mathematics" });

            // two loans: one still on time, one overdue (dates relative to today)
            Books[1].Lend("Elif Demir", DateTime.Today);
            Books[4].Lend("Ahmet Yilmaz", DateTime.Today.AddDays(-9));
            Dirty = true;
        }
    }
}
