namespace MultiLevelErp.Models
{
    public class CompanyModel
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int CompanyGroupId { get; set; }

        public string Location { get; set; }

        public CompanyGroupModel CompanyGroup { get; set; }

        public  List<BranchModel> Branches { get; set; } = new();
    }
}
