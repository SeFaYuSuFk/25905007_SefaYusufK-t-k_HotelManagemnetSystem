namespace HotelManagementSystem.Models;

// Çok biçimlilik (Polymorphism) ve Liskov Substitution (LSP) örneği:
// VipCustomer, Customer yerine her yerde kullanılabilir ve %10 indirim uygular
public class VipCustomer : Customer
{
    public override string CustomerType => "VIP (%10 İndirim)";

    public VipCustomer(int id, string firstName, string lastName, string phone, string email, string identityNo)
        : base(id, firstName, lastName, phone, email, identityNo)
    {
    }

    public override decimal GetDiscountRate() => 0.10m;

    public override string GetSummary()
    {
        return $"[VIP] {FullName} - {Phone}";
    }
}
