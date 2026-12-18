using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Services;

// Tek Sorumluluk (SRP): Oda ve oda türü iş kurallarını yönetir
public class RoomService : IRoomService
{
    private readonly HotelDataStore _store;

    public RoomService(HotelDataStore store)
    {
        _store = store;
    }

    public List<RoomType> GetAllRoomTypes() => _store.RoomTypes.OrderBy(t => t.RoomTypeId).ToList();

    public RoomType AddRoomType(string typeName, string description, decimal baseRate)
    {
        if (_store.RoomTypes.Any(t => t.TypeName.Equals(typeName.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Bu isimde bir oda türü zaten mevcut.");

        var roomType = new RoomType(_store.NextRoomTypeId(), typeName, description, baseRate);
        _store.RoomTypes.Add(roomType);
        return roomType;
    }

    public void UpdateRoomType(int roomTypeId, string typeName, string description, decimal baseRate)
    {
        var existing = _store.RoomTypes.FirstOrDefault(t => t.RoomTypeId == roomTypeId)
            ?? throw new InvalidOperationException("Oda türü bulunamadı.");

        if (_store.RoomTypes.Any(t => t.RoomTypeId != roomTypeId && t.TypeName.Equals(typeName.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Bu isimde başka bir oda türü zaten mevcut.");

        existing.TypeName = typeName;
        existing.Description = description.Trim();
        existing.BaseRate = baseRate;
    }

    public void DeleteRoomType(int roomTypeId)
    {
        var existing = _store.RoomTypes.FirstOrDefault(t => t.RoomTypeId == roomTypeId)
            ?? throw new InvalidOperationException("Oda türü bulunamadı.");

        if (_store.Rooms.Any(r => r.RoomTypeId == roomTypeId))
            throw new InvalidOperationException("Bu oda türüne bağlı odalar olduğu için silinemez.");

        _store.RoomTypes.Remove(existing);
    }

    public List<Room> GetAllRooms() => _store.Rooms.OrderBy(r => r.RoomNumber).ToList();

    public Room? GetRoomById(int roomId) => _store.Rooms.FirstOrDefault(r => r.RoomId == roomId);

    public string GetRoomTypeName(int roomTypeId)
    {
        return _store.RoomTypes.FirstOrDefault(t => t.RoomTypeId == roomTypeId)?.TypeName ?? "Bilinmiyor";
    }

    public Room AddRoom(string roomNumber, int roomTypeId, int capacity, decimal nightlyRate, RoomStatus status)
    {
        if (_store.Rooms.Any(r => r.RoomNumber.Equals(roomNumber.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"'{roomNumber}' numaralı oda zaten kayıtlı.");

        if (!_store.RoomTypes.Any(t => t.RoomTypeId == roomTypeId))
            throw new InvalidOperationException("Geçerli bir oda türü seçiniz.");

        var room = new Room(_store.NextRoomId(), roomNumber, roomTypeId, capacity, nightlyRate, status);
        _store.Rooms.Add(room);
        return room;
    }

    public void UpdateRoom(int roomId, string roomNumber, int roomTypeId, int capacity, decimal nightlyRate, RoomStatus status)
    {
        var existing = GetRoomById(roomId)
            ?? throw new InvalidOperationException("Oda bulunamadı.");

        if (_store.Rooms.Any(r => r.RoomId != roomId && r.RoomNumber.Equals(roomNumber.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"'{roomNumber}' numaralı başka bir oda zaten kayıtlı.");

        existing.RoomNumber = roomNumber;
        existing.RoomTypeId = roomTypeId;
        existing.Capacity = capacity;
        existing.NightlyRate = nightlyRate;
        existing.RoomStatus = status;
    }

    public void DeleteRoom(int roomId)
    {
        var existing = GetRoomById(roomId)
            ?? throw new InvalidOperationException("Oda bulunamadı.");

        bool hasActiveUsage = _store.Reservations.Any(r =>
            r.RoomId == roomId &&
            (r.ReservationStatus == ReservationStatus.Aktif || r.ReservationStatus == ReservationStatus.CheckInYapildi));

        if (hasActiveUsage)
            throw new InvalidOperationException("Aktif rezervasyonu veya konaklaması bulunan oda silinemez.");

        _store.Rooms.Remove(existing);
    }
}
