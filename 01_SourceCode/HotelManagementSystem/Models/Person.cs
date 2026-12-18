using HotelManagementSystem.Helpers;

namespace HotelManagementSystem.Models;

// Soyutlama (Abstraction) ve Kalıtım (Inheritance) için temel kişi sınıfı
public abstract class Person
{
    // Kapsülleme (Encapsulation): Alanlar private tutulur, property ile doğrulanır
    private string _firstName = "";
    private string _lastName = "";
    private string _phone = "";
    private string _email = "";

    public int Id { get; set; }

    public string FirstName
    {
        get => _firstName;
        set
        {
            ValidationHelper.RequireNotEmpty(value, "Ad");
            _firstName = value.Trim();
        }
    }

    public string LastName
    {
        get => _lastName;
        set
        {
            ValidationHelper.RequireNotEmpty(value, "Soyad");
            _lastName = value.Trim();
        }
    }

    public string Phone
    {
        get => _phone;
        set
        {
            ValidationHelper.ValidatePhone(value);
            _phone = value.Trim();
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            ValidationHelper.ValidateEmail(value);
            _email = value.Trim();
        }
    }

    public string FullName => $"{FirstName} {LastName}";

    protected Person(int id, string firstName, string lastName, string phone, string email)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Phone = phone;
        Email = email;
    }

    // Soyut metot: Alt sınıflar bu metodu override etmek zorundadır
    public abstract string GetSummary();
}
