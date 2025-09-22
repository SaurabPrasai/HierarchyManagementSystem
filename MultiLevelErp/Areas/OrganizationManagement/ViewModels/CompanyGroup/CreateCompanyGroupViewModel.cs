using System.ComponentModel.DataAnnotations;

namespace MultiLevelErp.Areas.CompanyManagement.ViewModels.CompanyGroup
{
    public class CreateCompanyGroupViewModel
    {
        [Required(ErrorMessage = "Please enter a company group name")]
        [MinLength(3, ErrorMessage = "Must be at least 3 characters long")]
        [MaxLength(50, ErrorMessage = "Must not exceed 50 characters")]
        [RegularExpression(@"^[^\d]+$", ErrorMessage = "Name must not be a number")]
        public string Name { get; set; }
    }
}
