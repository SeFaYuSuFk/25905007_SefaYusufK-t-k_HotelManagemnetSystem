namespace HotelManagementSystem.Models;

// Oda durumlarını tutan enum
public enum RoomStatus
{
    Musait,
    Rezerve,
    Dolu,
    Bakimda
}

// Rezervasyon durumlarını tutan enum
public enum ReservationStatus
{
    Aktif,
    CheckInYapildi,
    Tamamlandi,
    IptalEdildi
}

// Konaklama (Check-in / Check-out) durumlarını tutan enum
public enum StayStatus
{
    Aktif,
    Tamamlandi
}

// Ödeme yöntemlerini tutan enum
public enum PaymentMethod
{
    Nakit,
    KrediKarti,
    Havale
}

// Ödeme durumlarını tutan enum
public enum PaymentStatus
{
    Odenmedi,
    KismiOdeme,
    TamOdeme
}
