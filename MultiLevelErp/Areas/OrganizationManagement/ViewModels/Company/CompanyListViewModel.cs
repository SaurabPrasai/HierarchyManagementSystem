namespace MultiLevelErp.Areas.CompanyManagement.ViewModels.Company
{
    public class CompanyListViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CompanyGroupId { get; set; }
        public string Location { get; set; }

        public string CompanyGroupName { get; set; }

    }
}
