using System.ComponentModel.DataAnnotations;

namespace HomeSimulation1.Areas.Admin.ViewModels.Position
{
    public class UpdateEmployeeVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Surname is required")]
        public string Surname { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile ImageFile { get; set; }
        [Required(ErrorMessage = "Position is required")]
        public int PositionId { get; set; }
    }
}
