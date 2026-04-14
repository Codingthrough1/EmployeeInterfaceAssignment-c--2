using System; // Allows use of Console output

// Employee class implements IQuittable interface
public class Employee : IQuittable
{
    // Property to store employee first name
    public string FirstName { get; set; }

    // Property to store employee last name
    public string LastName { get; set; }

    // Implementation of Quit() method from IQuittable interface
    public void Quit()
    {
        // Custom behavior when Quit is called
        Console.WriteLine("Employee has quit the organization.");
    }
}