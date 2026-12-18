using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces;

// Delegate tanımı: Rezervasyon veya konaklama durumu değiştiğinde bildirim gönderir
public delegate void ReservationEventHandler(string message);

// Interface Segregation (ISP): Rezervasyon, check-in/out, ödeme ve raporlama sözleşmesi
public interface IReservationService
{
    // Event: Form katmanı bu olaya abone olup Dashboard'u otomatik günceller
    event ReservationEventHandler? ReservationChanged;

    // Rezervasyon işlemleri
    List<Reservation> GetAllReservations();
    List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut, int guestCount);
    decimal CalculatePrice(int customerId, int roomId, DateTime checkIn, DateTime checkOut);
    Reservation CreateReservation(int customerId, int roomId, DateTime checkIn, DateTime checkOut, int guestCount);
    void CancelReservation(int reservationId);

    // Check-in / Check-out işlemleri
    List<Stay> GetAllStays();
    List<Stay> GetActiveStays();
    Stay CheckIn(int reservationId);
    void CheckOut(int stayId, decimal extraCharges, RoomStatus nextRoomStatus);

    // Ödeme işlemleri
    List<Payment> GetAllPayments();
    List<Payment> GetPaymentsByReservation(int reservationId);
    decimal GetPaidAmount(int reservationId);
    decimal GetRemainingAmount(int reservationId);
    PaymentStatus GetReservationPaymentStatus(int reservationId);
    Payment AddPayment(int reservationId, decimal amount, PaymentMethod method);

    // Raporlama ve Dashboard
    List<Reservation> GetReservationsByDateRange(DateTime startDate, DateTime endDate);
}
