using System.ComponentModel.DataAnnotations;

namespace HomeSimulation1.Areas.Admin.ViewModels.Employee
{
    public class CreatePositionVM
    {
        [Required(ErrorMessage = "Name is required")]
        public string  Name { get; set; }
    }
}
