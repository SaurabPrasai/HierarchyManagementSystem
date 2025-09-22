
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MultiLevelErp.Areas.CompanyManagement.ViewModels.Branch;
using MultiLevelErp.BLL.src.Branch;
using MultiLevelErp.DLL.src.Data;


namespace MultiLevelErp.Controllers
{
    [Area("OrganizationManagement")]
    public class BranchController : Controller
    {

        private readonly IBranchService _branchService;
        private readonly AppDbContext _dbContext;

        public BranchController(IBranchService branchService, AppDbContext context)
        {
            _branchService = branchService;
            _dbContext = context;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Index()
        {

            var ViewModel = await _dbContext.Branches.Include(Branch => Branch.Company)
                .Select(Branch => new BranchListViewModel
                {
                    Id = Branch.Id,
                    Name = Branch.Name,
                    Location = Branch.Location,
                    CompanyName = Branch.Company.Name
                }).ToListAsync();
            return View(ViewModel);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var CompanyList = await _dbContext.Companies
                .Select(Company => new SelectListItem
                {
                    Value = Company.Id.ToString(),
                    Text = Company.Name
                }).ToListAsync();
            var ViewModel = new CreateBranchViewModel
            {
                CompanyOptions = CompanyList
            };
            return View(ViewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]


        public async Task<IActionResult> Add(CreateBranchViewModel Model)
        {
            if (!ModelState.IsValid)
            {
                return View(Model);
            }

            var IsCompanyExist = await _dbContext.Companies.AnyAsync(Company => Company.Id == Model.CompanyId);
            if (!IsCompanyExist)
            {
                ModelState.AddModelError("CompanyId", "Company does not exist");
                return View(Model);
            }

            var IsAlreadyExist = await _dbContext.Companies.AnyAsync(Company => Company.Name == Model.Name);
            if (IsAlreadyExist)
            {
                ModelState.AddModelError("Name", "Company name already exists");
                return View(Model);
            }

           

            var Dto = new CreateBranchDto
            {
                Name = Model.Name,
                Location = Model.Location,
                CompanyId = Model.CompanyId
            };

            await _branchService.AddBranch(Dto);


            return RedirectToAction("Index");

        }

        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Update(int Id)
        {
            var Branch = await _dbContext.Branches.FirstOrDefaultAsync(branch => branch.Id == Id);

            if (Branch == null)
            {
                ViewData["Message"] = "The Branch you are looking for doesn't exist.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            var Companies = await _dbContext.Companies
                .Select(CompanyGroup => new SelectListItem
                {
                    Value = CompanyGroup.Id.ToString(),
                    Text = CompanyGroup.Name
                }).ToListAsync();

            var ViewModel = new UpdateBranchViewModel
            {
                Id = Branch.Id,
                Name = Branch.Name,
                Location = Branch.Location,
                CompanyId = Branch.CompanyId,
                CompanyOptions = Companies
            };
            return View(ViewModel);

        }

        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Update(UpdateBranchViewModel Model)
        {
            if (!ModelState.IsValid)
            {
                return View(Model);
            }
            var Dto = new UpdateBranchDto();
            Dto.Id = Model.Id;
            Dto.Name = Model.Name;
            Dto.Location = Model.Location;
            Dto.CompanyId = Model.CompanyId;

            await _branchService.UpdateBranch(Dto);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Remove(int id)
        {
            await _branchService.DeleteBranch(id);
            return RedirectToAction("Index");

        }


    }
}
