using System;

namespace StudentRegister
{
    /// <summary>
    /// Entry point of the Student Register console application.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Subscriber method -- its signature matches the MarkHandler delegate.
        /// </summary>
        /// <param name="msg">The message sent by the student.</param>
        static void ShowMessage(string msg)
        {
            Console.WriteLine("  >> Event: " + msg);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("===== STUDENT REGISTER =====");
            Console.WriteLine();

            // Person p = new Person("x", "1");   // ERROR: Person is abstract

            CourseCode cpe317 = new CourseCode("CPE317", 5);

            // 1. create two students
            Student s1 = new Student("Elif Demir", "20250001", cpe317);
            Student s2 = new Student("Ali Yilmaz", "20250002", cpe317);

            // 2. subscribe to the event with +=
            s1.OnMarkAdded += ShowMessage;
            s2.OnMarkAdded += ShowMessage;

            // 3. add valid marks -- the event fires once for each
            Console.WriteLine("Adding valid marks:");
            s1.Mark = 85;
            s2.Mark = 72;
            Console.WriteLine();

            // 4. try invalid marks -- the setter rejects them, the event does NOT fire
            Console.WriteLine("Adding invalid marks:");
            try
            {
                s1.Mark = 150;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("  Error: " + ex.Message);
            }

            try
            {
                s2.Mark = -10;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("  Error: " + ex.Message);
            }
            Console.WriteLine();

            // 5. print -- Describe() is overridden in Student
            Console.WriteLine("Register:");
            Person[] register = { s1, s2 };
            foreach (Person p in register)
            {
                p.Describe();   // polymorphism: Student.Describe() runs
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
