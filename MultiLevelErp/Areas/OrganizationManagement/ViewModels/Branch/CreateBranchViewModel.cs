using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MultiLevelErp.Areas.CompanyManagement.ViewModels.Branch
{
    public class CreateBranchViewModel
    {
        [Required]
        [StringLength(50, ErrorMessage = "must not exceed 50 characters")]
        [MinLength(3, ErrorMessage = "must be at least 3 characters long")]
        [RegularExpression(@"^[^\d]+$", ErrorMessage = "Name must not be a number")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter a location")]
        [StringLength(50, ErrorMessage = "must not exceed 50 characters")]
        [MinLength(3, ErrorMessage = "must be at least 3 characters long")]
        public string Location { get; set; }
        [Required(ErrorMessage = "Please select a company ")]
        public int CompanyId { get; set; }


        [ValidateNever]
        public List<SelectListItem> CompanyOptions { get; set; } 
    }
}
