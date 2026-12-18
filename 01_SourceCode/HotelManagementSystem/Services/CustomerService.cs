using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services;

// Tek Sorumluluk (SRP): Müşteri kayıtlarını ve müşteri geçmişini yönetir
public class CustomerService : ICustomerService
{
    private readonly HotelDataStore _store;

    public CustomerService(HotelDataStore store)
    {
        _store = store;
    }

    public List<Customer> GetAllCustomers() => _store.Customers.OrderBy(c => c.CustomerId).ToList();

    public Customer? GetCustomerById(int customerId) => _store.Customers.FirstOrDefault(c => c.CustomerId == customerId);

    public List<Customer> SearchCustomers(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return GetAllCustomers();

        string q = keyword.Trim().ToLowerInvariant();
        return _store.Customers
            .Where(c => c.FullName.ToLowerInvariant().Contains(q)
                     || c.Phone.Contains(q)
                     || c.IdentityNo.ToLowerInvariant().Contains(q))
            .OrderBy(c => c.CustomerId)
            .ToList();
    }

    public Customer AddCustomer(string firstName, string lastName, string phone, string email, string identityNo, bool isVip)
    {
        if (_store.Customers.Any(c => c.IdentityNo.Equals(identityNo.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Bu kimlik/pasaport numarasına sahip müşteri zaten kayıtlı.");

        // Liskov Substitution (LSP): VIP seçilirse VipCustomer, değilse Customer oluşturulur
        int newId = _store.NextCustomerId();
        Customer customer = isVip
            ? new VipCustomer(newId, firstName, lastName, phone, email, identityNo)
            : new Customer(newId, firstName, lastName, phone, email, identityNo);

        _store.Customers.Add(customer);
        return customer;
    }

    public void UpdateCustomer(int customerId, string firstName, string lastName, string phone, string email, string identityNo, bool isVip)
    {
        int index = _store.Customers.FindIndex(c => c.CustomerId == customerId);
        if (index < 0)
            throw new InvalidOperationException("Müşteri bulunamadı.");

        if (_store.Customers.Any(c => c.CustomerId != customerId && c.IdentityNo.Equals(identityNo.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Bu kimlik/pasaport numarası başka bir müşteriye ait.");

        // Müşteri tipi (Standart <-> VIP) değişmişse uygun nesne ile değiştirilir
        Customer updated = isVip
            ? new VipCustomer(customerId, firstName, lastName, phone, email, identityNo)
            : new Customer(customerId, firstName, lastName, phone, email, identityNo);

        _store.Customers[index] = updated;
    }

    public void DeleteCustomer(int customerId)
    {
        var existing = GetCustomerById(customerId)
            ?? throw new InvalidOperationException("Müşteri bulunamadı.");

        bool hasActiveUsage = _store.Reservations.Any(r =>
            r.CustomerId == customerId &&
            (r.ReservationStatus == ReservationStatus.Aktif || r.ReservationStatus == ReservationStatus.CheckInYapildi));

        if (hasActiveUsage)
            throw new InvalidOperationException("Aktif rezervasyonu veya konaklaması bulunan müşteri silinemez.");

        _store.Customers.Remove(existing);
    }

    public List<Reservation> GetCustomerReservations(int customerId)
    {
        return _store.Reservations
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.CheckInDate)
            .ToList();
    }
}
