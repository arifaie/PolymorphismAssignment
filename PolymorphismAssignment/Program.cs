using System;

namespace PolymorphismAssignment
{
    // Interface that defines a Quit method
    interface IQuittable
    {
        // Any class that uses this interface must have a Quit method
        void Quit();
    }

    // Abstract class - acts as a base blueprint for a person
    abstract class Person
    {
        // Property to store first name
        public string FirstName { get; set; }

        // Property to store last name
        public string LastName { get; set; }

        // Abstract method - must be implemented by any class that inherits Person
        public abstract void SayName();
    }

    // Employee class inherits from Person and also implements IQuittable
    class Employee : Person, IQuittable
    {
        // Property to store the employee ID number
        public int Id { get; set; }

        // Implementing the SayName method required by the abstract Person class
        public override void SayName()
        {
            // Print the employee's full name to the screen
            Console.WriteLine("Name: " + FirstName + " " + LastName);
        }

        // Implementing the Quit method required by the IQuittable interface
        public void Quit()
        {
            // Print a message when the employee quits
            Console.WriteLine(FirstName + " " + LastName + " has quit.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create an Employee object and set its properties
            Employee emp = new Employee();
            emp.FirstName = "Sample";
            emp.LastName = "Student";
            emp.Id = 1;

            // Call SayName to show the employee's name
            emp.SayName();

            // Use polymorphism - create an IQuittable variable and assign the Employee to it
            // This works because Employee implements IQuittable
            IQuittable quittable = emp;

            // Call the Quit method through the IQuittable interface
            quittable.Quit();

            // Keep the window open until Enter is pressed
            Console.ReadLine();
        }
    }
}