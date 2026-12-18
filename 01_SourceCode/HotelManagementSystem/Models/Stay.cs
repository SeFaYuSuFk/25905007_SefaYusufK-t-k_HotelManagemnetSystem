namespace HotelManagementSystem.Models;

// Rezervasyonun fiili Check-in ve Check-out (konaklama) sürecini temsil eder
public class Stay
{
    private decimal _extraCharges;

    public int StayId { get; set; }
    public int ReservationId { get; set; }
    public DateTime ActualCheckIn { get; set; }
    public DateTime? ActualCheckOut { get; set; }
    public StayStatus StayStatus { get; set; }

    public decimal ExtraCharges
    {
        get => _extraCharges;
        set
        {
            if (value < 0)
                throw new ArgumentException("Ek ücret negatif olamaz.");
            _extraCharges = value;
        }
    }

    public Stay(int stayId, int reservationId, DateTime actualCheckIn)
    {
        StayId = stayId;
        ReservationId = reservationId;
        ActualCheckIn = actualCheckIn;
        StayStatus = StayStatus.Aktif;
        ExtraCharges = 0;
    }
}
