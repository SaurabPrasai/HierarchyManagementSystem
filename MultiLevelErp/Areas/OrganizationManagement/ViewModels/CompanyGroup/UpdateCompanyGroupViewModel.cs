using System.ComponentModel.DataAnnotations;

namespace MultiLevelErp.Areas.CompanyManagement.ViewModels.CompanyGroup
{
    public class UpdateCompanyGroupViewModel:CreateCompanyGroupViewModel
    {
        [Required]
        public int Id { get; set; }
    }
}
