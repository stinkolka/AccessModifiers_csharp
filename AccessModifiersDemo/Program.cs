using DemoLibrary;

namespace AccessModifiersDemo;

class Program
{
    static void Main(string[] args)
    {
        Person person = new Person();
        
        // DataAccess data = new DataAccess();
        // data.GetConnectionString(); - - - > takto nie, DataAccess je internal 
        
        person.SavePerson();
        
        Console.ReadLine();
    }

    public class CEO : Manager
    {
        public void GetConnectionInfo()
        {
            formerLastName = "";
            //DataAccess data = new DataAccess(); 
        }
    }
}