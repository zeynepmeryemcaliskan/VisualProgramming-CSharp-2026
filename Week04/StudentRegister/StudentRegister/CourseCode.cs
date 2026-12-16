using System;

namespace StudentRegister
{
    /// <summary>
    /// A small, fixed, value-like type: a course code and its credits.
    /// Declared as a struct (value type) -- assigning it makes a copy.
    /// </summary>
    public struct CourseCode
    {
        string code;
        int credits;

        /// <summary>
        /// Creates a course code with its credits.
        /// </summary>
        /// <param name="code">Course code, e.g. CPE317.</param>
        /// <param name="credits">Number of credits.</param>
        public CourseCode(string code, int credits)
        {
            this.code = code;
            this.credits = credits;
        }

        /// <summary>
        /// Gets or sets the course code.
        /// </summary>
        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        /// <summary>
        /// Gets or sets the number of credits.
        /// </summary>
        public int Credits
        {
            get { return credits; }
            set { credits = value; }
        }
    }
}
