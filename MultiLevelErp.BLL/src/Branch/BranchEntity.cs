using MultiLevelErp.BLL.src.Company;

namespace MultiLevelErp.BLL.src.Branch
{

    public class BranchEntity
    {
      public const string Active = "Active";
        public const string InActive = "InActive";
        public BranchEntity(string name, string location, int companyId)
        {
            Name = name;
            Location = location;
            CompanyId = companyId;
            Status = Active;
        }
        protected BranchEntity() { }
        public int Id { get; protected set; }

        
        public string Name { get; set; }

        public string Status { get; protected set; }

        public string Location { get; set; }

        public int CompanyId { get; set; }
        public CompanyEntity Company { get; set; }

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
