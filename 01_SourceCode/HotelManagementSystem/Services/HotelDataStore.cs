using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services;

// Tek Sorumluluk (SRP): Uygulamanın bellek içi List<T> koleksiyonlarını yönetir
public class HotelDataStore
{
    public List<RoomType> RoomTypes { get; } = new();
    public List<Room> Rooms { get; } = new();
    public List<Customer> Customers { get; } = new();
    public List<Reservation> Reservations { get; } = new();
    public List<Stay> Stays { get; } = new();
    public List<Payment> Payments { get; } = new();

    private int _roomTypeSeq = 1;
    private int _roomSeq = 1;
    private int _customerSeq = 1;
    private int _reservationSeq = 1;
    private int _staySeq = 1;
    private int _paymentSeq = 1;

    public int NextRoomTypeId() => _roomTypeSeq++;
    public int NextRoomId() => _roomSeq++;
    public int NextCustomerId() => _customerSeq++;
    public int NextReservationId() => _reservationSeq++;
    public int NextStayId() => _staySeq++;
    public int NextPaymentId() => _paymentSeq++;

    public HotelDataStore()
    {
        SeedData();
    }

    // Uygulama ilk açıldığında test ve demo için hazır örnek kayıtlar oluşturur
    private void SeedData()
    {
        var std = new RoomType(NextRoomTypeId(), "Standart", "Tek veya çift kişilik temel oda", 1500m);
        var dlx = new RoomType(NextRoomTypeId(), "Deluxe", "Geniş balkonlu konfor oda", 2500m);
        var suite = new RoomType(NextRoomTypeId(), "Suite", "Oturma alanlı lüks süit", 4000m);
        RoomTypes.AddRange(new[] { std, dlx, suite });

        var r101 = new Room(NextRoomId(), "101", std.RoomTypeId, 2, 1500m, RoomStatus.Musait);
        var r102 = new Room(NextRoomId(), "102", std.RoomTypeId, 2, 1600m, RoomStatus.Rezerve);
        var r201 = new Room(NextRoomId(), "201", dlx.RoomTypeId, 3, 2500m, RoomStatus.Dolu);
        var r202 = new Room(NextRoomId(), "202", dlx.RoomTypeId, 3, 2600m, RoomStatus.Musait);
        var r301 = new Room(NextRoomId(), "301", suite.RoomTypeId, 4, 4000m, RoomStatus.Musait);
        var r302 = new Room(NextRoomId(), "302", suite.RoomTypeId, 4, 4200m, RoomStatus.Bakimda);
        Rooms.AddRange(new[] { r101, r102, r201, r202, r301, r302 });

        var c1 = new Customer(NextCustomerId(), "Ahmet", "Yılmaz", "05321112233", "ahmet@mail.com", "11111111110");
        var c2 = new VipCustomer(NextCustomerId(), "Ayşe", "Demir", "05334445566", "ayse@mail.com", "22222222220");
        var c3 = new Customer(NextCustomerId(), "Mehmet", "Kaya", "05357778899", "mehmet@mail.com", "33333333330");
        Customers.AddRange(new[] { c1, c2, c3 });

        // Örnek aktif rezervasyon (Oda 102 - bugün girişli)
        var res1 = new Reservation(NextReservationId(), c1.CustomerId, r102.RoomId,
            DateTime.Today, DateTime.Today.AddDays(3), 2, 4800m);
        Reservations.Add(res1);

        // Örnek aktif konaklama (Oda 201 - Check-in yapılmış, VIP müşteri %10 indirimli)
        var res2 = new Reservation(NextReservationId(), c2.CustomerId, r201.RoomId,
            DateTime.Today.AddDays(-1), DateTime.Today.AddDays(2), 2, 6750m)
        {
            ReservationStatus = ReservationStatus.CheckInYapildi
        };
        Reservations.Add(res2);

        var stay1 = new Stay(NextStayId(), res2.ReservationId, DateTime.Today.AddDays(-1).AddHours(14));
        Stays.Add(stay1);

        // Örnek kısmi ödeme
        var pay1 = new Payment(NextPaymentId(), res2.ReservationId, 3000m, PaymentMethod.KrediKarti, PaymentStatus.KismiOdeme);
        Payments.Add(pay1);
    }
}
