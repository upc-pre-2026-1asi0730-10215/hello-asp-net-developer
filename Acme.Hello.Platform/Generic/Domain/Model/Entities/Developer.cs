namespace Acme.Hello.Platform.Generic.Domain.Model.Entities;
/// <summary>
/// Represents a developer entity with a fisrt name, last name, and a
/// </summary>
/// <param name="firstName"> the fisrt name of the developer</param>
/// <param name="lastName">the last name of the developer</param>


public class Developer(string firstName, string lastName)
{
    /// <summary>
    ///Gets the full name of the developer.
    /// </summary>
    /// <returns>true if either the first name or last name, </returns>
    public string GetFullName() => $"{FirstName} {lastName}".Trim();
    public bool IsAnyNameEmpty() => string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(lastName);
    
    public Guid Id { get; } = Guid.NewGuid();
    public string FirstName { get; } = string.IsNullOrWhiteSpace(firstName) ? string.Empty : firstName.Trim();
    public string lastName { get; } = string.IsNullOrWhiteSpace(lastName) ? string.Empty : lastName.Trim();
    
    
}