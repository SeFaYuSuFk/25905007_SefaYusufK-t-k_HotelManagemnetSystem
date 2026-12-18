using HotelManagementSystem.Helpers;

namespace HotelManagementSystem.Models;

// Kalıtım: Customer sınıfı Person soyut sınıfından türetilir
public class Customer : Person
{
    private string _identityNo = "";

    public int CustomerId => Id;

    public string IdentityNo
    {
        get => _identityNo;
        set
        {
            ValidationHelper.RequireNotEmpty(value, "Kimlik / Pasaport No");
            _identityNo = value.Trim();
        }
    }

    public virtual string CustomerType => "Standart";

    public Customer(int id, string firstName, string lastName, string phone, string email, string identityNo)
        : base(id, firstName, lastName, phone, email)
    {
        IdentityNo = identityNo;
    }

    // Çok biçimlilik (Polymorphism): Alt sınıflar indirim oranını değiştirebilir
    public virtual decimal GetDiscountRate() => 0m;

    // Abstract metodun uygulanması (override)
    public override string GetSummary()
    {
        return $"{FullName} ({CustomerType}) - {Phone}";
    }

    public override string ToString() => GetSummary();
}
