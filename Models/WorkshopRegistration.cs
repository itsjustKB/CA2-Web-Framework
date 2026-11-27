namespace WorkshopRegistrationCA2.Models;

// Creating the class (The Blueprint)
public class WorkshopRegistration
{
    // These Properties store user's information
    public string Name {get; set;}
    public int Age {get; set;}
    public string Workshop {get; set;}
    public bool RequiresLaptop {get; set;}
    public string Location {get; set;}

    // This Constructor creates new registration objects
    public WorkshopRegistration(
        string name,
        int age,
        string workshop,
        bool requiresLaptop,
        string location)
    {
        // Assigning the info received by the constuctor to the object's properties
        Name = name;
        Age = age;
        Workshop = workshop;
        RequiresLaptop = requiresLaptop;
        Location = location;
    }
}