
//namespace MultiLevelErp.Controllers;
//using MultiLevelErp.ViewModel.CompanyGroup;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using MultiLevelErp.BLL.src.Services;
//using MultiLevelErp.BLL.src.Dtos.CompanyGroup;
//using MultiLevelErp.DLL.src.Data;

//public class CompanyGroupController : Controller
//{
//    private readonly ICompanyGroupService _companyGroupService;
//    private readonly AppDbContext _dbContext;

//    public CompanyGroupController(ICompanyGroupService companyGroupService, AppDbContext context)
//    {
//        _companyGroupService = companyGroupService;
//        _dbContext = context;
//    }

//    [HttpGet]
//    public async Task<IActionResult> Index()
//    {
//        var ViewModel = await _dbContext.CompanyGroups
//           .Select(CompanyGroup => new CompanyGroupListViewModel
//           {
//               Id = CompanyGroup.Id,
//               Name = CompanyGroup.Name
//           }).ToListAsync();

//        return View(ViewModel);
//    }

//    [HttpGet]
//    public IActionResult Add()
//    {
//        return View();
//    }



//    [HttpPost]
//    public async Task<IActionResult> Add(CreateCompanyGroupViewModel CompanyGroup)
//    {

//        if (!ModelState.IsValid)
//        {
//            return View(CompanyGroup);
//        }

//        var IsAlreadyExist = await _dbContext.CompanyGroups.AnyAsync(Company => Company.Name == CompanyGroup.Name);
//        if (IsAlreadyExist)
//        {
//            ModelState.AddModelError("Name", "Company group name already exists");
//            return View(CompanyGroup);
//        }
//        var Dto = new CreateCompanyGroupDto
//        {
//            Name = CompanyGroup.Name
//        };
//        await _companyGroupService.AddCompanyGroup(Dto);
//        TempData["ToastMessage"] = "Company Group added successfully!";
//        TempData["ToastType"] = "success";
//        return RedirectToAction("Index");

//    }




//    [HttpGet]
//    public async Task<IActionResult> Update(int Id)
//    {

//        var CompanyGroup = await _dbContext.CompanyGroups.FirstOrDefaultAsync(Company => Company.Id == Id);
//        if (CompanyGroup == null)
//        {
//            ViewData["Message"] = "The Company Group you are looking for doesn't exist.";
//            return View("~/Views/Shared/NotFound.cshtml");
//        }
//        var ViewModel = new UpdateCompanyGroupViewModel();
//        ViewModel.Id = CompanyGroup.Id;
//        ViewModel.Name = CompanyGroup.Name;
//        return View(ViewModel);
//    }


//    [HttpPost]
//    public async Task<IActionResult> Update(UpdateCompanyGroupViewModel CompanyGroup)
//    {
//        if (!ModelState.IsValid)
//        {
//            return View(CompanyGroup);
//        }
//        var IsAlreadyExist = await _dbContext.CompanyGroups.AnyAsync(Company => Company.Name == CompanyGroup.Name);
//        if (IsAlreadyExist)
//        {
//            ModelState.AddModelError("Name", "Company group name already exists");
//            return View(CompanyGroup);
//        }
//        var Dto = new UpdateCompanyGroupDto
//        {
//            Id = CompanyGroup.Id,
//            Name = CompanyGroup.Name
//        };
//        await _companyGroupService.UpdateCompanyGroup(Dto);
//        TempData["ToastMessage"] = "Company Group updated successfully!";
//        TempData["ToastType"] = "success";
//        return RedirectToAction("Index");
//    }


//    [HttpGet]
//    public async Task<IActionResult> Remove(int id)
//    {
//        var CompanyGroup = await _dbContext.CompanyGroups.FirstOrDefaultAsync(Company => Company.Id == id);
//        if (CompanyGroup == null)
//        {
//            ViewData["Message"] = "The Company Group you are looking for doesn't exist.";
//            return View("~/Views/Shared/NotFound.cshtml");
//        }
//        await _companyGroupService.DeleteCompanyGroup(id);
//        TempData["ToastMessage"] = "Company Group deleted successfully!";
//        TempData["ToastType"] = "success";
//        return RedirectToAction("Index");

//    }

//}