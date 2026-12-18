namespace HotelManagementSystem.Helpers;

// Tek Sorumluluk (SRP): Ortak doğrulama kurallarını tek yerde toplar
public static class ValidationHelper
{
    public static void RequireNotEmpty(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} boş bırakılamaz.");
    }

    public static void ValidatePhone(string phone)
    {
        RequireNotEmpty(phone, "Telefon");
        string digits = new string(phone.Where(char.IsDigit).ToArray());
        if (digits.Length < 10)
            throw new ArgumentException("Telefon numarası en az 10 rakam içermelidir.");
    }

    public static void ValidateEmail(string email)
    {
        RequireNotEmpty(email, "E-posta");
        if (!email.Contains('@') || !email.Contains('.'))
            throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");
    }
}
