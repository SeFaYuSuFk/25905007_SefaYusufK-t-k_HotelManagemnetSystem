using HotelManagementSystem.Helpers;

namespace HotelManagementSystem.Models;

// Oteldeki bir odayı temsil eder
public class Room
{
    private string _roomNumber = "";
    private int _capacity;
    private decimal _nightlyRate;

    public int RoomId { get; set; }

    public string RoomNumber
    {
        get => _roomNumber;
        set
        {
            ValidationHelper.RequireNotEmpty(value, "Oda Numarası");
            _roomNumber = value.Trim();
        }
    }

    public int RoomTypeId { get; set; }

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Oda kapasitesi en az 1 olmalıdır.");
            _capacity = value;
        }
    }

    public decimal NightlyRate
    {
        get => _nightlyRate;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Gecelik ücret 0'dan büyük olmalıdır.");
            _nightlyRate = value;
        }
    }

    public RoomStatus RoomStatus { get; set; }

    public Room(int roomId, string roomNumber, int roomTypeId, int capacity, decimal nightlyRate, RoomStatus status = RoomStatus.Musait)
    {
        RoomId = roomId;
        RoomNumber = roomNumber;
        RoomTypeId = roomTypeId;
        Capacity = capacity;
        NightlyRate = nightlyRate;
        RoomStatus = status;
    }

    public override string ToString() => $"Oda {RoomNumber} (Kapasite: {Capacity}, {NightlyRate:N0} TL/gece)";
}
