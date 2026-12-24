namespace Entities
{
    public class Reservation
    {
        public int IdReservation { get; set; }
        public string? Guest { get; set; }
        public string? RoomType { get; set; }
        public DateTime CheckIn { get; set; }
        public int Nights { get; set; }
        public decimal PricePerNight { get; set; }
    }
}
