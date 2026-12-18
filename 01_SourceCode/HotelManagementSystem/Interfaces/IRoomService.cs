using HotelManagementSystem.Models;

namespace HotelManagementSystem.Interfaces;

// Interface Segregation (ISP): Sadece oda ve oda türü işlemlerini içerir
public interface IRoomService
{
    List<RoomType> GetAllRoomTypes();
    RoomType AddRoomType(string typeName, string description, decimal baseRate);
    void UpdateRoomType(int roomTypeId, string typeName, string description, decimal baseRate);
    void DeleteRoomType(int roomTypeId);

    List<Room> GetAllRooms();
    Room? GetRoomById(int roomId);
    string GetRoomTypeName(int roomTypeId);
    Room AddRoom(string roomNumber, int roomTypeId, int capacity, decimal nightlyRate, RoomStatus status);
    void UpdateRoom(int roomId, string roomNumber, int roomTypeId, int capacity, decimal nightlyRate, RoomStatus status);
    void DeleteRoom(int roomId);
}
