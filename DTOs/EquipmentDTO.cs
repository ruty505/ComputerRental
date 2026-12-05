namespace DTOs
{
    public class EquipmentDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public double PricePerDay { get; set; }
        public bool IsAvailable { get; set; }
        public string DisplayName { get; set; } = string.Empty;
    }
}