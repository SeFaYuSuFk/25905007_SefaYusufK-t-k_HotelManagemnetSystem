using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces;

// Interface Segregation (ISP): Sadece müşteri yönetimi işlemlerini içerir
public interface ICustomerService
{
    List<Customer> GetAllCustomers();
    Customer? GetCustomerById(int customerId);
    List<Customer> SearchCustomers(string keyword);
    Customer AddCustomer(string firstName, string lastName, string phone, string email, string identityNo, bool isVip);
    void UpdateCustomer(int customerId, string firstName, string lastName, string phone, string email, string identityNo, bool isVip);
    void DeleteCustomer(int customerId);
    List<Reservation> GetCustomerReservations(int customerId);
}
