using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultiLevelErp.Areas.UserManagement.ViewModels;
using MultiLevelErp.BLL.src.Role;
using MultiLevelErp.DLL.src.Data;

namespace MultiLevelErp.Areas.UserManagement.Controllers
{

    [Area("UserManagement")]
    public class RoleController : Controller
    {

        private readonly AppDbContext _context;
        private readonly IRoleService _roleService;

        public RoleController(AppDbContext context,IRoleService roleService)
        {
            _context = context;
            _roleService = roleService;
        }
        [Authorize]

        public async Task<IActionResult> Index()
        {
            var ViewModel = await _context.Roles.Where(r=>r.Name!="Admin").Select(r => new RoleListViewModel
            {
                Id = r.Id,
                Name = r.Name,
                
            }).ToListAsync();
            return View(ViewModel);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Add()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]

        [HttpPost]
        public async Task<IActionResult> Add(RoleCreateViewModel Model)
        {
            if (!ModelState.IsValid) { 
                    return View(Model);
            }

            var IsAlreadyExist=await _context.Roles.AnyAsync(Role=>Role.Name==Model.Name);
            if (IsAlreadyExist)
            {
                ModelState.AddModelError("Name", $"{Model.Name} role already exist");
                return View(Model);
            }

            var Dto = new CreateRoleDto()
            {
                Name = Model.Name,
            };

            await _roleService.AddRole(Dto);
            TempData["ToastMessage"] = "Role added successfully!";
            TempData["ToastType"] = "success";
            return RedirectToAction("Index");

        }
        [Authorize(Roles = "Admin")]

        [HttpGet]
        public async Task<IActionResult> Update(int Id)
        {

            var Role = await _context.Roles.FirstOrDefaultAsync(Company => Company.Id == Id);
            if (Role == null)
            {
                ViewData["Message"] = "The Roles you are looking for doesn't exist.";
                return View("~/Views/Shared/NotFound.cshtml");
            }
            var ViewModel = new RoleUpdateViewModel();
            ViewModel.Id = Role.Id;
            ViewModel.Name = Role.Name;
            return View(ViewModel);
        }

        [Authorize(Roles = "Admin")]

        [HttpPost]
        public async Task<IActionResult> Update(RoleUpdateViewModel Model)
        {
            if (!ModelState.IsValid)
            {
                return View(Model);
            }
            var IsAlreadyExist = await _context.Roles.AnyAsync(Role => Role.Name == Model.Name && Role.Id != Model.Id);
            if (IsAlreadyExist)
            {
                ModelState.AddModelError("Name", $"{Model.Name} role already exist ");
                return View(Model);
            }
            var Dto = new UpdateRoleDto()
            {
                Id = Model.Id,
                Name = Model.Name,
            };
            await _roleService.UpdateRole(Dto);
            TempData["ToastMessage"] = "Role updated successfully!";
            TempData["ToastType"] = "success";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]

        [HttpGet]
        public async Task<IActionResult> Remove(int id)
        {
            var CompanyGroup = await _context.Roles.FirstOrDefaultAsync(Company => Company.Id == id);
            if (CompanyGroup == null)
            {
                ViewData["Message"] = "The Company Group you are looking for doesn't exist.";
                return View("~/Views/Shared/NotFound.cshtml");
            }
            await _roleService.DeleteRole(id);
            TempData["ToastMessage"] = "Role deleted successfully!";
            TempData["ToastType"] = "success";
            return RedirectToAction("Index");

        }


    }
}
