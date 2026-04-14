using System; // Enables console operations

class Program
{
    static void Main(string[] args)
    {
        // Creating object of Employee class
        Employee emp = new Employee();

        // Assigning values to employee properties
        emp.FirstName = "John";
        emp.LastName = "Doe";

        // POLYMORPHISM:
        // Creating an object of type IQuittable but assigning Employee instance
        IQuittable quittableEmployee = emp;

        // Calling Quit method using interface reference
        quittableEmployee.Quit();

        // Prevents console window from closing immediately
        Console.ReadLine();
    }
}