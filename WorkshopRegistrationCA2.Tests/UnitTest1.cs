using Xunit;
using WorkshopRegistrationCA2.Models;

namespace WorkshopRegistrationCA2.Tests;


public class RegistrationTests
{
    [Fact]
    public void Registration_ShouldStoreParticipantDetails()
    {
        // Creates a registration for a user
        var registration = new WorkshopRegistration(
            "John Doe",
            35,
            "C# Programming",
            true,
            "London"
        );

        // Reads the users name and age from the registration object
        var name = registration.Name;
        var age = registration.Age;

        // Checks that the values match what I will be expecting
        Assert.Equal("John Doe", name);
        Assert.Equal(35, age);
    }
}
