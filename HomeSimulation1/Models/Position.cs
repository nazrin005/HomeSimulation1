using HomeSimulation1.Models.Base;

namespace HomeSimulation1.Models
{
    public class Position : BaseEntity
    {
        public string Name { get; set; }
        public List<Employee> Employees { get; set; }
    }
}
