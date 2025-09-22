using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiLevelErp.BLL.src.Company
{
    public class CreateCompanyDto
    {
        public string Name { get; set; }

        public string Location { get; set; }
        public int CompanyGroupId { get; set; }
    }
}
