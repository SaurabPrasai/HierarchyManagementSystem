using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MultiLevelErp.DLL.src.Data;
using MultiLevelErp.Areas.CompanyManagement.ViewModels.Company;
using MultiLevelErp.BLL.src.Company;
using Microsoft.AspNetCore.Authorization;


namespace MultiLevelErp.Areas.CompanyManagement.Controllers
{

    [Area("OrganizationManagement")]
    public class CompanyController : Controller
    {

        private readonly ICompanyService _companyService;
        private readonly AppDbContext _dbContext;

        public CompanyController(ICompanyService companyService, AppDbContext context)
        {
            _companyService = companyService;
            _dbContext = context;
        }

        [HttpGet]
        [Authorize]

        public async Task<IActionResult> Index()
        {

            var ViewModel = await _dbContext.Companies.Include(Company => Company.CompanyGroup)
                .Select(Company => new CompanyListViewModel
                {
                    Id = Company.Id,
                    Name = Company.Name,
                    Location = Company.Location,
                    CompanyGroupName = Company.CompanyGroup.Name
                }).ToListAsync();
            return View(ViewModel);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Add()
        {
            var CompanyGroups = await _dbContext.CompanyGroups
                .Select(CompanyGroup => new SelectListItem
                {
                    Value = CompanyGroup.Id.ToString(),
                    Text = CompanyGroup.Name
                }).ToListAsync();
            var ViewModel = new CreateCompanyViewModel
            {
                CompanyGroupOptions = CompanyGroups
            };
            return View(ViewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Add(CreateCompanyViewModel Model)
        {
            if (!ModelState.IsValid)
            {
                return View(Model);
            }
            var IsAlreadyExist = await _dbContext.Companies.AnyAsync(Company => Company.Name == Model.Name);
            if (IsAlreadyExist)
            {
                ModelState.AddModelError("Name", "Company name already exists");
                return View(Model);
            }

            var IsCompanyGroupExist=await _dbContext.CompanyGroups.AnyAsync(CompanyGroup => CompanyGroup.Id == Model.CompanyGroupId);
            Console.WriteLine(IsCompanyGroupExist);
            if (!IsCompanyGroupExist)
            {
                ModelState.AddModelError("CompanyGroupId", "Company group does not exist");
                return View(Model);
            }

            var Dto=new CreateCompanyDto
            {
                Name = Model.Name,
                Location = Model.Location,
                CompanyGroupId = Model.CompanyGroupId
            };

            await _companyService.AddCompany(Dto);


            return RedirectToAction("Index");

        }

        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Update(int Id)
        {
            var Company = await _dbContext.Companies.FirstOrDefaultAsync(Company => Company.Id == Id);

            if (Company == null)
            {
                ViewData["Message"] = "The Company you are looking for doesn't exist.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            var CompanyGroups = await _dbContext.CompanyGroups
                .Select(CompanyGroup => new SelectListItem
                {
                    Value = CompanyGroup.Id.ToString(),
                    Text = CompanyGroup.Name
                }).ToListAsync();

            var ViewModel = new UpdateCompanyViewModel
            {
                Id = Company.Id,
                Name = Company.Name,
                Location = Company.Location,
                CompanyGroupId = Company.CompanyGroupId,
                CompanyGroupOptions = CompanyGroups
            };
            return View(ViewModel);

        }

        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Update(UpdateCompanyViewModel Model)
        {
            if (!ModelState.IsValid)
            {
                return View(Model);
            }
            var Dto=new UpdateCompanyDto();
            Dto.Id = Model.Id;
            Dto.Name = Model.Name;
            Dto.Location = Model.Location;
            Dto.CompanyGroupId = Model.CompanyGroupId;

            await _companyService.UpdateCompany(Dto);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Remove(int id)
        {
            await _companyService.DeleteCompany(id);
            return RedirectToAction("Index");

        }


    }
}
