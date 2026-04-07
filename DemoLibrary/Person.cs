namespace DemoLibrary;

internal class DataAccess
{
    internal string GetConnectionString()
    {
        return "Sensitive data";
    }
}

public class Person
{
    protected string formerLastName = "";
    public string FirstName { get; private set; }
    public string LastName { get; private set; }

    private string _ssn;
    public string SSN
    {
        get
        {
            return $"***-**-{ _ssn.Substring(_ssn.Length - 4) }"; 
        }
        set
        {
            _ssn = value;
        }
    }

    // Since LastName has a private set, it cannot be changed directly from outside the class.
    // Instead, we use this public method to update it safely from inside the class.
    public void ChangeLastName(string newLastName)
    {
        formerLastName = LastName;
        LastName = newLastName;
    }

    public void SayHello()
    {
        Console.WriteLine($"Hello { FirstName }");
    }

    public void SavePerson()
    {
        DataAccess data = new DataAccess();
        string connectionData = data.GetConnectionString();
    }

}

public class Employee : Person
{
    public string GetFormerLastName()
    {
        return formerLastName;
    }
}

public class Manager : Employee
{
}