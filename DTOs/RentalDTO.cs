using System;

namespace DTOs
{
    public class RentalDTO
    {
        public int Id { get; set; }
        public int? ClientId { get; set; }
        public int? EquipmentId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public int RentalDays { get; set; }
    }
}