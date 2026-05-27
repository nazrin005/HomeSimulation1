using HomeSimulation1.Models.Base;

namespace HomeSimulation1.Models
{
    public class Employee : BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string? ImageUrl { get; set; }
        public Position Position { get; set; }
        public int PositionId { get; set; }
    }
}
