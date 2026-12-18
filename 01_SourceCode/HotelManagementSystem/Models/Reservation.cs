namespace HotelManagementSystem.Models;

// Müşteri ile oda arasındaki rezervasyon kaydını temsil eder
public class Reservation
{
    private int _guestCount;
    private decimal _totalAmount;

    public int ReservationId { get; set; }
    public int CustomerId { get; set; }
    public int RoomId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }

    public int GuestCount
    {
        get => _guestCount;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Konuk sayısı en az 1 olmalıdır.");
            _guestCount = value;
        }
    }

    public decimal TotalAmount
    {
        get => _totalAmount;
        set
        {
            if (value < 0)
                throw new ArgumentException("Toplam tutar negatif olamaz.");
            _totalAmount = value;
        }
    }

    public ReservationStatus ReservationStatus { get; set; }

    // Konaklama gece sayısını hesaplayan salt okunur özellik
    public int Nights => (CheckOutDate.Date - CheckInDate.Date).Days;

    public Reservation(int reservationId, int customerId, int roomId,
        DateTime checkInDate, DateTime checkOutDate, int guestCount, decimal totalAmount)
    {
        if (checkOutDate.Date <= checkInDate.Date)
            throw new ArgumentException("Çıkış tarihi, giriş tarihinden sonra olmalıdır.");

        ReservationId = reservationId;
        CustomerId = customerId;
        RoomId = roomId;
        CheckInDate = checkInDate.Date;
        CheckOutDate = checkOutDate.Date;
        GuestCount = guestCount;
        TotalAmount = totalAmount;
        ReservationStatus = ReservationStatus.Aktif;
    }
}
