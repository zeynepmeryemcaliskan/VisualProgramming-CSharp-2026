namespace StudentHub
{
    /// <summary>One student -- the data the control edits and LINQ asks questions about.</summary>
    public class Student
    {
        public string StudentId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Dept { get; set; }
        public int Grade { get; set; }

        public Student() { }

        public Student(string id, string name, string email, string dept, int grade)
        {
            StudentId = id;
            FullName = name;
            Email = email;
            Dept = dept;
            Grade = grade;
        }
    }
}
