using HotelManagementSystem.Helpers;

namespace HotelManagementSystem.Models;

// Oda türünü (Standart, Deluxe, Suite vb.) temsil eder
public class RoomType
{
    private string _typeName = "";
    private decimal _baseRate;

    public int RoomTypeId { get; set; }

    public string TypeName
    {
        get => _typeName;
        set
        {
            ValidationHelper.RequireNotEmpty(value, "Oda Türü Adı");
            _typeName = value.Trim();
        }
    }

    public string Description { get; set; } = "";

    public decimal BaseRate
    {
        get => _baseRate;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Taban ücret 0'dan büyük olmalıdır.");
            _baseRate = value;
        }
    }

    public RoomType(int roomTypeId, string typeName, string description, decimal baseRate)
    {
        RoomTypeId = roomTypeId;
        TypeName = typeName;
        Description = description.Trim();
        BaseRate = baseRate;
    }

    public override string ToString() => $"{TypeName} ({BaseRate:N0} TL)";
}
