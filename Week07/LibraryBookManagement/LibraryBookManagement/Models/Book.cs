using System;
using System.ComponentModel;
using System.Globalization;

namespace LibraryBookManagement
{
    /// <summary>The model layer: one library book. No form code here.</summary>
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public string Category { get; set; }

        // ---- loan data (hidden from the grid; the grid shows Status / Borrower / Due instead)
        [Browsable(false)] public bool IsBorrowed { get; set; }
        [Browsable(false)] public DateTime? BorrowDate { get; set; }
        [Browsable(false)] public DateTime? DueDate { get; set; }

        public string Borrower { get; set; }

        /// <summary>Shown in the grid: Available / Borrowed / Overdue.</summary>
        public string Status => !IsBorrowed ? "Available" : IsOverdue ? "Overdue" : "Borrowed";

        /// <summary>Shown in the grid as text, e.g. 18.12.2026.</summary>
        public string Due => DueDate.HasValue ? DueDate.Value.ToString("dd.MM.yyyy") : "";

        [Browsable(false)]
        public bool IsOverdue => IsBorrowed && DueDate.HasValue && DueDate.Value.Date < DateTime.Today;

        [Browsable(false)]
        public int DaysLate => IsOverdue ? (DateTime.Today - DueDate.Value.Date).Days : 0;

        /// <summary>
        /// The drop-off rule from the slide "When Is the Book Due Back?":
        /// borrowed on Friday, Saturday or Sunday -- 3 days; Monday to Thursday -- 2 days.
        /// </summary>
        public static DateTime DueDateFor(DateTime borrowed)
        {
            if (borrowed.DayOfWeek == DayOfWeek.Friday ||
                borrowed.DayOfWeek == DayOfWeek.Saturday ||
                borrowed.DayOfWeek == DayOfWeek.Sunday)
                return borrowed.Date.AddDays(3);
            return borrowed.Date.AddDays(2);
        }

        public void Lend(string borrower, DateTime borrowed)
        {
            IsBorrowed = true;
            Borrower = borrower;
            BorrowDate = borrowed.Date;
            DueDate = DueDateFor(borrowed);
        }

        public void GiveBack()
        {
            IsBorrowed = false;
            Borrower = "";
            BorrowDate = null;
            DueDate = null;
        }

        // ---------------- CSV: one line per book ----------------
        private const string DateFormat = "yyyy-MM-dd";

        public string ToCsv()
        {
            return string.Join(",", Id, Title, Author, Year, Category, IsBorrowed ? "1" : "0", Borrower,
                BorrowDate?.ToString(DateFormat, CultureInfo.InvariantCulture),
                DueDate?.ToString(DateFormat, CultureInfo.InvariantCulture));
        }

        /// <summary>Returns null for a broken line instead of throwing.</summary>
        public static Book FromCsv(string line)
        {
            string[] p = line.Split(',');
            if (p.Length != 9) return null;
            if (!int.TryParse(p[0], out int id) || !int.TryParse(p[3], out int year)) return null;
            if (p[1].Trim() == "" || p[2].Trim() == "") return null;

            var book = new Book { Id = id, Title = p[1], Author = p[2], Year = year, Category = p[4], Borrower = p[6] };
            if (p[5] == "1")
            {
                if (!DateTime.TryParseExact(p[7], DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime b) ||
                    !DateTime.TryParseExact(p[8], DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d))
                    return null;
                book.IsBorrowed = true;
                book.BorrowDate = b;
                book.DueDate = d;
            }
            return book;
        }
    }
}
