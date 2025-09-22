using MultiLevelErp.BLL.src.Branch;
using MultiLevelErp.BLL.src.CompanyGroup;

namespace MultiLevelErp.BLL.src.Company
{
    public class CompanyEntity
    {
        public const string Active = "Active";
        public const string InActive = "InActive";

        public CompanyEntity(string name, string location, int companyGroupId)
        {
            Name = name;
            CompanyGroupId = companyGroupId;
            Location = location;
            Status = Active;
        }

        protected CompanyEntity() { }
        public int Id { get;protected set; }
        public string Name { get; set; }
        public string Status { get; protected set; } 

        public int CompanyGroupId { get; set; }

        public string Location { get; set; }

        public CompanyGroupEntity CompanyGroup { get; set; }
        public List<BranchEntity> Branches { get; set; } = new();

        public void Activate()
        {
            Status = Active;
        }

        public void DeActivate()
        {
            Status = InActive;
        }
        public bool IsActive()
        {
            return Status == Active;
        }
    }
}
