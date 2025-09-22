namespace MultiLevelErp.Models
{
    public class CompanyGroupModel
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public  List<CompanyModel> Companies { get; set; } = new();

    }
}
