using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services;

// Tek Sorumluluk (SRP) ve Dependency Inversion (DIP):
// Fiyat hesaplama için somut sınıfa değil IPricingStrategy arayüzüne bağımlıdır.
public class ReservationService : IReservationService
{
    private readonly HotelDataStore _store;
    private readonly IPricingStrategy _pricingStrategy;

    public event ReservationEventHandler? ReservationChanged;

    public ReservationService(HotelDataStore store, IPricingStrategy pricingStrategy)
    {
        _store = store;
        _pricingStrategy = pricingStrategy;
    }

    public List<Reservation> GetAllReservations()
    {
        return _store.Reservations.OrderByDescending(r => r.ReservationId).ToList();
    }

    // Seçilen tarih aralığında çakışması olmayan, bakımda olmayan ve kapasitesi yeterli odaları döner
    public List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut, int guestCount)
    {
        if (checkOut.Date <= checkIn.Date)
            throw new ArgumentException("Çıkış tarihi, giriş tarihinden sonra olmalıdır.");

        if (guestCount <= 0)
            throw new ArgumentException("Konuk sayısı en az 1 olmalıdır.");

        return _store.Rooms
            .Where(room => room.RoomStatus != RoomStatus.Bakimda
                        && room.Capacity >= guestCount
                        && !HasDateConflict(room.RoomId, checkIn.Date, checkOut.Date))
            .OrderBy(room => room.RoomNumber)
            .ToList();
    }

    // Aynı oda için aktif/check-in yapılmış rezervasyonlarla tarih çakışması kontrolü
    private bool HasDateConflict(int roomId, DateTime checkIn, DateTime checkOut)
    {
        return _store.Reservations.Any(r =>
            r.RoomId == roomId &&
            (r.ReservationStatus == ReservationStatus.Aktif || r.ReservationStatus == ReservationStatus.CheckInYapildi) &&
            checkIn < r.CheckOutDate &&
            checkOut > r.CheckInDate);
    }

    // Çok biçimlilik (Polymorphism): customer.GetDiscountRate() Standart müşteri için 0, VIP için 0.10 döner
    public decimal CalculatePrice(int customerId, int roomId, DateTime checkIn, DateTime checkOut)
    {
        if (checkOut.Date <= checkIn.Date)
            throw new ArgumentException("Çıkış tarihi, giriş tarihinden sonra olmalıdır.");

        var customer = _store.Customers.FirstOrDefault(c => c.CustomerId == customerId)
            ?? throw new InvalidOperationException("Müşteri bulunamadı.");

        var room = _store.Rooms.FirstOrDefault(r => r.RoomId == roomId)
            ?? throw new InvalidOperationException("Oda bulunamadı.");

        int nights = (checkOut.Date - checkIn.Date).Days;
        return _pricingStrategy.CalculateTotal(room.NightlyRate, nights, customer.GetDiscountRate());
    }

    public Reservation CreateReservation(int customerId, int roomId, DateTime checkIn, DateTime checkOut, int guestCount)
    {
        if (checkOut.Date <= checkIn.Date)
            throw new ArgumentException("Çıkış tarihi, giriş tarihinden sonra olmalıdır.");

        var customer = _store.Customers.FirstOrDefault(c => c.CustomerId == customerId)
            ?? throw new InvalidOperationException("Müşteri bulunamadı.");

        var room = _store.Rooms.FirstOrDefault(r => r.RoomId == roomId)
            ?? throw new InvalidOperationException("Oda bulunamadı.");

        if (room.RoomStatus == RoomStatus.Bakimda)
            throw new InvalidOperationException("Bakımda olan oda için rezervasyon yapılamaz.");

        if (guestCount > room.Capacity)
            throw new InvalidOperationException($"Konuk sayısı oda kapasitesini ({room.Capacity}) aşamaz.");

        if (HasDateConflict(roomId, checkIn.Date, checkOut.Date))
            throw new InvalidOperationException("Seçilen tarih aralığında bu oda için çakışan bir rezervasyon bulunmaktadır.");

        decimal totalAmount = CalculatePrice(customerId, roomId, checkIn, checkOut);
        var reservation = new Reservation(_store.NextReservationId(), customerId, roomId, checkIn, checkOut, guestCount, totalAmount);
        _store.Reservations.Add(reservation);

        // Oda şu an müsaitse Rezerve olarak işaretle
        if (room.RoomStatus == RoomStatus.Musait)
            room.RoomStatus = RoomStatus.Rezerve;

        ReservationChanged?.Invoke($"Yeni rezervasyon oluşturuldu (#{reservation.ReservationId} - {customer.FullName}, Oda {room.RoomNumber}).");
        return reservation;
    }

    public void CancelReservation(int reservationId)
    {
        var reservation = _store.Reservations.FirstOrDefault(r => r.ReservationId == reservationId)
            ?? throw new InvalidOperationException("Rezervasyon bulunamadı.");

        if (reservation.ReservationStatus != ReservationStatus.Aktif)
            throw new InvalidOperationException("Yalnızca aktif durumdaki rezervasyonlar iptal edilebilir.");

        reservation.ReservationStatus = ReservationStatus.IptalEdildi;

        // Odanın başka aktif rezervasyonu yoksa ve dolu değilse tekrar Müsait yap
        var room = _store.Rooms.FirstOrDefault(r => r.RoomId == reservation.RoomId);
        if (room != null && room.RoomStatus == RoomStatus.Rezerve)
        {
            bool hasOtherActive = _store.Reservations.Any(r =>
                r.RoomId == room.RoomId && r.ReservationStatus == ReservationStatus.Aktif);
            if (!hasOtherActive)
                room.RoomStatus = RoomStatus.Musait;
        }

        ReservationChanged?.Invoke($"Rezervasyon #{reservationId} iptal edildi.");
    }

    public List<Stay> GetAllStays() => _store.Stays.OrderByDescending(s => s.StayId).ToList();

    public List<Stay> GetActiveStays() => _store.Stays.Where(s => s.StayStatus == StayStatus.Aktif).ToList();

    public Stay CheckIn(int reservationId)
    {
        var reservation = _store.Reservations.FirstOrDefault(r => r.ReservationId == reservationId)
            ?? throw new InvalidOperationException("Rezervasyon bulunamadı.");

        if (reservation.ReservationStatus != ReservationStatus.Aktif)
            throw new InvalidOperationException("Yalnızca aktif rezervasyonlar için check-in yapılabilir.");

        var room = _store.Rooms.FirstOrDefault(r => r.RoomId == reservation.RoomId)
            ?? throw new InvalidOperationException("Oda bulunamadı.");

        if (room.RoomStatus == RoomStatus.Dolu || room.RoomStatus == RoomStatus.Bakimda)
            throw new InvalidOperationException("Oda şu anda check-in için uygun değil.");

        reservation.ReservationStatus = ReservationStatus.CheckInYapildi;
        room.RoomStatus = RoomStatus.Dolu;

        var stay = new Stay(_store.NextStayId(), reservationId, DateTime.Now);
        _store.Stays.Add(stay);

        ReservationChanged?.Invoke($"Check-in yapıldı (Rezervasyon #{reservationId}, Oda {room.RoomNumber} -> Dolu).");
        return stay;
    }

    public void CheckOut(int stayId, decimal extraCharges, RoomStatus nextRoomStatus)
    {
        var stay = _store.Stays.FirstOrDefault(s => s.StayId == stayId)
            ?? throw new InvalidOperationException("Konaklama kaydı bulunamadı.");

        if (stay.StayStatus != StayStatus.Aktif)
            throw new InvalidOperationException("Bu konaklama zaten tamamlanmış.");

        if (nextRoomStatus != RoomStatus.Musait && nextRoomStatus != RoomStatus.Bakimda)
            throw new ArgumentException("Check-out sonrası oda sadece Müsait veya Bakımda yapılabilir.");

        stay.ExtraCharges = extraCharges;
        stay.ActualCheckOut = DateTime.Now;
        stay.StayStatus = StayStatus.Tamamlandi;

        var reservation = _store.Reservations.First(r => r.ReservationId == stay.ReservationId);
        reservation.TotalAmount += extraCharges;
        reservation.ReservationStatus = ReservationStatus.Tamamlandi;

        var room = _store.Rooms.First(r => r.RoomId == reservation.RoomId);
        bool hasAnotherActive = _store.Reservations.Any(r =>
            r.RoomId == room.RoomId && r.ReservationStatus == ReservationStatus.Aktif);

        room.RoomStatus = (nextRoomStatus == RoomStatus.Musait && hasAnotherActive)
            ? RoomStatus.Rezerve
            : nextRoomStatus;

        ReservationChanged?.Invoke($"Check-out tamamlandı (Konaklama #{stayId}, Oda {room.RoomNumber} -> {room.RoomStatus}).");
    }

    public List<Payment> GetAllPayments() => _store.Payments.OrderByDescending(p => p.PaymentId).ToList();

    public List<Payment> GetPaymentsByReservation(int reservationId)
    {
        return _store.Payments
            .Where(p => p.ReservationId == reservationId)
            .OrderByDescending(p => p.PaymentDate)
            .ToList();
    }

    public decimal GetPaidAmount(int reservationId)
    {
        return _store.Payments
            .Where(p => p.ReservationId == reservationId)
            .Sum(p => p.Amount);
    }

    public decimal GetRemainingAmount(int reservationId)
    {
        var reservation = _store.Reservations.FirstOrDefault(r => r.ReservationId == reservationId);
        if (reservation == null) return 0m;
        decimal remaining = reservation.TotalAmount - GetPaidAmount(reservationId);
        return remaining < 0 ? 0m : remaining;
    }

    public PaymentStatus GetReservationPaymentStatus(int reservationId)
    {
        decimal paid = GetPaidAmount(reservationId);
        decimal remaining = GetRemainingAmount(reservationId);

        if (paid <= 0) return PaymentStatus.Odenmedi;
        if (remaining <= 0) return PaymentStatus.TamOdeme;
        return PaymentStatus.KismiOdeme;
    }

    public Payment AddPayment(int reservationId, decimal amount, PaymentMethod method)
    {
        var reservation = _store.Reservations.FirstOrDefault(r => r.ReservationId == reservationId)
            ?? throw new InvalidOperationException("Rezervasyon bulunamadı.");

        if (reservation.ReservationStatus == ReservationStatus.IptalEdildi)
            throw new InvalidOperationException("İptal edilmiş rezervasyon için ödeme alınamaz.");

        if (amount <= 0)
            throw new ArgumentException("Ödeme tutarı 0'dan büyük olmalıdır.");

        decimal remaining = GetRemainingAmount(reservationId);
        if (amount > remaining)
            throw new InvalidOperationException($"Ödeme tutarı kalan borçtan ({remaining:N2} TL) fazla olamaz.");

        PaymentStatus newStatus = (amount == remaining) ? PaymentStatus.TamOdeme : PaymentStatus.KismiOdeme;
        var payment = new Payment(_store.NextPaymentId(), reservationId, amount, method, newStatus);
        _store.Payments.Add(payment);

        ReservationChanged?.Invoke($"Ödeme alındı (Rezervasyon #{reservationId}, {amount:N2} TL, {newStatus}).");
        return payment;
    }

    public List<Reservation> GetReservationsByDateRange(DateTime startDate, DateTime endDate)
    {
        if (endDate.Date < startDate.Date)
            throw new ArgumentException("Bitiş tarihi başlangıç tarihinden önce olamaz.");

        return _store.Reservations
            .Where(r => r.CheckInDate.Date >= startDate.Date && r.CheckInDate.Date <= endDate.Date)
            .OrderBy(r => r.CheckInDate)
            .ToList();
    }
}
