using HotelManagementSystem.Forms;
using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Services;

namespace HotelManagementSystem;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Dependency Inversion (DIP):
        // Bağımlılıklar en üst katmanda oluşturulup arayüzler (interface) üzerinden Form'a verilir
        var dataStore = new HotelDataStore();
        IPricingStrategy pricingStrategy = new StandardPricingStrategy();
        IRoomService roomService = new RoomService(dataStore);
        ICustomerService customerService = new CustomerService(dataStore);
        IReservationService reservationService = new ReservationService(dataStore, pricingStrategy);

        Application.Run(new MainForm(roomService, customerService, reservationService));
    }
}
