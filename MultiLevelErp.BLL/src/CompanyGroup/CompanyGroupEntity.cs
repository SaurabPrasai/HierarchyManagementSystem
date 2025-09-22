using MultiLevelErp.BLL.src.Company;

namespace MultiLevelErp.BLL.src.CompanyGroup
{
    public class CompanyGroupEntity
    {
        public const string Active = "Active";
        public const string InActive = "InActive";

        public CompanyGroupEntity(string name)
        {
           Name = name;
           Status = Active;

        }
        protected CompanyGroupEntity() { }
        public int Id { get; protected set; }
        public string Name { get; set; }

        public string Status { get; protected set; } 

        public List<CompanyEntity> Companies { get; set; } = new();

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
