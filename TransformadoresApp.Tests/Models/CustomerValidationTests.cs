using System.ComponentModel.DataAnnotations;
using System.Reflection;
using TransformadoresApp.Models.Customers;

namespace TransformadoresApp.Tests.Models;

public class CustomerValidationTests
{
    [Theory]
    [InlineData(nameof(Customer.Code), "CLI-001", true)]
    [InlineData(nameof(Customer.Code), "CLI 001", false)]
    [InlineData(nameof(Customer.FirstName), "José María", true)]
    [InlineData(nameof(Customer.FirstName), "Juan123", false)]
    [InlineData(nameof(Customer.LastName), "Pérez-Gómez", true)]
    [InlineData(nameof(Customer.LastName), "Gómez123", false)]
    [InlineData(nameof(Customer.DocumentNumber), "DNI 12.345.678", true)]
    [InlineData(nameof(Customer.DocumentNumber), "1234", false)]
    [InlineData(nameof(Customer.Address), "Av. Córdoba 1234, Piso 2", true)]
    [InlineData(nameof(Customer.Address), "1234 - #2", false)]
    [InlineData(nameof(Customer.City), "Córdoba", true)]
    [InlineData(nameof(Customer.City), "Córdoba 2", false)]
    [InlineData(nameof(Customer.Province), "Buenos Aires", true)]
    [InlineData(nameof(Customer.Province), "Buenos Aires 2", false)]
    [InlineData(nameof(Customer.Country), "Argentina", true)]
    [InlineData(nameof(Customer.Country), "Argentina 2", false)]
    public void Values_AreCheckedByDataAnnotations(string propertyName, string value, bool expectedValid)
    {
        var customer = new Customer
        {
            Code = "CLI-001",
            CustomerType = CustomerType.Person,
            FirstName = "José María",
            LastName = "Pérez-Gómez",
            DocumentNumber = "DNI 12.345.678",
            Address = "Av. Córdoba 1234, Piso 2",
            City = "Córdoba",
            Province = "Buenos Aires",
            Country = "Argentina"
        };

        var property = typeof(Customer).GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public)
            ?? throw new InvalidOperationException($"No existe la propiedad {propertyName}.");

        property.SetValue(customer, value);

        var context = new ValidationContext(customer)
        {
            MemberName = propertyName
        };
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateProperty(
            property.GetValue(customer),
            context,
            results);

        Assert.Equal(expectedValid, isValid);
    }
}
