namespace HotelManagementSystem.Models;

// Rezervasyon / konaklama için yapılan bir ödeme kaydını temsil eder
public class Payment
{
    private decimal _amount;

    public int PaymentId { get; set; }
    public int ReservationId { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; }

    public decimal Amount
    {
        get => _amount;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Ödeme tutarı 0'dan büyük olmalıdır.");
            _amount = value;
        }
    }

    public Payment(int paymentId, int reservationId, decimal amount, PaymentMethod method, PaymentStatus status)
    {
        PaymentId = paymentId;
        ReservationId = reservationId;
        Amount = amount;
        PaymentDate = DateTime.Now;
        PaymentMethod = method;
        PaymentStatus = status;
    }
}
