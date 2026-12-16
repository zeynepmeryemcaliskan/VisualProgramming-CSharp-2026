using System;

namespace StudentRegister
{
    /// <summary>
    /// Abstract base class for every person in the register.
    /// It cannot be instantiated: new Person() is a compile error.
    /// </summary>
    public abstract class Person
    {
        private string name;        // field -- hidden behind the Name property
        protected string id;        // protected field -- visible to derived classes (Student)

        /// <summary>
        /// Gets or sets the full name of the person.
        /// </summary>
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        /// <summary>
        /// Creates a person with a name and an identity number.
        /// </summary>
        /// <param name="name">Full name of the person.</param>
        /// <param name="id">Identity / student number.</param>
        protected Person(string name, string id)
        {
            this.name = name;
            this.id = id;
        }

        /// <summary>
        /// Prints a short description of the person.
        /// Every derived class must give its own implementation.
        /// </summary>
        public abstract void Describe();
    }
}
