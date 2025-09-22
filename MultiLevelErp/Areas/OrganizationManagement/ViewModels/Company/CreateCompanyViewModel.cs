using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MultiLevelErp.Areas.CompanyManagement.ViewModels.Company
{
    public class CreateCompanyViewModel 
    {
        [Required]
        [StringLength(50,ErrorMessage ="must not exceed 50 characters")]
        [MinLength(3, ErrorMessage = "must be at least 3 characters long")]
        [RegularExpression(@"^[^\d]+$", ErrorMessage = "Name must not be a number")]
        public string Name { get; set; }

        [Required(ErrorMessage ="Please select a company group")]
        public int CompanyGroupId { get; set; }

        [Required(ErrorMessage = "Please enter a location")]
        [StringLength(50, ErrorMessage = "must not exceed 50 characters")]
        [MinLength(3, ErrorMessage = "must be at least 3 characters long")]
      
        public string Location { get; set; }

        [ValidateNever]
        public List<SelectListItem> CompanyGroupOptions { get; set; } 
    }
}
