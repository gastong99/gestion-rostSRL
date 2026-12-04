using System.ComponentModel.DataAnnotations;
using System.Reflection;
using TransformadoresApp.Models.Purchasing;

namespace TransformadoresApp.Tests.Models;

public class SupplierUnicodeValidationTests
{
    [Theory]
    [InlineData(nameof(Supplier.Address), "Av. Córdoba 1234, Piso 2", true)]
    [InlineData(nameof(Supplier.Address), "1234 - #2", false)]
    [InlineData(nameof(Supplier.City), "Córdoba", true)]
    [InlineData(nameof(Supplier.City), "Córdoba 2", false)]
    [InlineData(nameof(Supplier.Province), "Buenos Aires", true)]
    [InlineData(nameof(Supplier.Province), "Buenos Aires 2", false)]
    [InlineData(nameof(Supplier.Country), "Argentina", true)]
    [InlineData(nameof(Supplier.Country), "Argentina 2", false)]
    public void Values_AreCheckedByDataAnnotations(string propertyName, string value, bool expectedValid)
    {
        var supplier = new Supplier
        {
            Code = "PROV-001",
            BusinessName = "Proveedor de Prueba S.A.",
            Address = "Av. Córdoba 1234, Piso 2",
            City = "Córdoba",
            Province = "Buenos Aires",
            Country = "Argentina"
        };

        var property = typeof(Supplier).GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public)
            ?? throw new InvalidOperationException($"No existe la propiedad {propertyName}.");

        property.SetValue(supplier, value);

        var context = new ValidationContext(supplier)
        {
            MemberName = propertyName
        };
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateProperty(
            property.GetValue(supplier),
            context,
            results);

        Assert.Equal(expectedValid, isValid);
    }
}
