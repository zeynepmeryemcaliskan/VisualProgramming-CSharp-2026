using System;

namespace StudentRegister
{
    /// <summary>
    /// Signature of the methods that can subscribe to OnMarkAdded.
    /// </summary>
    /// <param name="msg">The message sent by the student.</param>
    public delegate void MarkHandler(string msg);

    /// <summary>
    /// A student is a Person with a mark and a course.
    /// </summary>
    public class Student : Person
    {
        private int mark;
        private CourseCode course;

        /// <summary>
        /// Raised exactly once every time a valid mark is added.
        /// </summary>
        public event MarkHandler OnMarkAdded;

        /// <summary>
        /// Creates a student; name and id are passed to the Person constructor.
        /// </summary>
        /// <param name="name">Full name of the student.</param>
        /// <param name="id">Student number.</param>
        /// <param name="course">The course the student is registered in.</param>
        public Student(string name, string id, CourseCode course)
            : base(name, id)
        {
            this.course = course;
        }

        /// <summary>
        /// Gets or sets the mark. Only values between 0 and 100 are accepted.
        /// </summary>
        /// <exception cref="ArgumentException">The mark is outside 0-100.</exception>
        public int Mark
        {
            get { return mark; }
            set
            {
                // validation: reject the value before it reaches the field
                if (value < 0 || value > 100)
                {
                    throw new ArgumentException(
                        "Mark must be between 0 and 100. Rejected value: " + value);
                }
                mark = value;

                // the event fires only after a valid mark was stored
                if (OnMarkAdded != null)
                    OnMarkAdded(Name + " received the mark " + mark + ".");
            }
        }

        /// <summary>
        /// Gets the course the student is registered in.
        /// </summary>
        public CourseCode Course
        {
            get { return course; }
        }

        /// <summary>
        /// Prints the student's number, name, course and mark.
        /// </summary>
        public override void Describe()
        {
            // id is a protected field of Person -- accessible here
            Console.WriteLine($"[{id}] {Name} | {course.Code} ({course.Credits} credits) | Mark: {mark}");
        }
    }
}
