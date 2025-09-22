namespace MultiLevelErp.Models
{
    public class BranchModel
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Location { get; set; }

        public int CompanyId { get; set; }
        public  CompanyModel Company { get; set; } = new();
       

    }
}
