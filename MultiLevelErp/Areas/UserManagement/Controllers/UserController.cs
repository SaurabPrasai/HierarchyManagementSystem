using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MultiLevelErp.Areas.UserManagement.ViewModels;
using MultiLevelErp.BLL.src.User;
using MultiLevelErp.DLL.src.Data;

namespace MultiLevelErp.Areas.UserManagement.Controllers
{

    [Area("UserManagement")]
    public class UserController : Controller
    {

        private readonly AppDbContext _context;
        private readonly IUserService _userService;
        public UserController(AppDbContext context, IUserService userService)
        {
            _context = context;
            _userService = userService;
        }
        [Authorize]

        public async Task<IActionResult>  Index()
        {
            var ViewModel=await _context.Users.Include(u=>u.Role).Where(u=>u.Role.Name!="Admin").Select(User => new UserListViewModel
            {
                Id = User.Id,
                Name = User.Name,
                Email = User.Email,
                RoleName = User.Role.Name,
                Address = User.Address,
                RoleId = User.RoleId
            }).ToListAsync();
          

            return View(ViewModel);
        }

        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Add()
        {
            var RoleList = await _context.Roles.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Name
            }).ToListAsync();

            var ViewModel = new UserCreateViewModel
            {
                RoleList = RoleList
            };
            return View(ViewModel);

        }

        [Authorize(Roles = "Admin")]

        [HttpPost]
        public async Task<IActionResult> Add(UserCreateViewModel Model)
        {



            if (!ModelState.IsValid)
            {
                return View(Model);
            }
            var IsAlreadyExist = await _context.Users.AnyAsync(User => User.Email == Model.Email);
            if (IsAlreadyExist)
            {
                ModelState.AddModelError("Email", $"{Model.Email} already exist");
                return View(Model);
            }

            var Role=await _context.Roles.FindAsync(Model.RoleId);
            if(Role == null)
            {
                ModelState.AddModelError("RoleId", "Role does not exist");
                return View(Model);
            }
            var Dto = new CreateUserDto
            {
                Name = Model.Name,
                Email = Model.Email,
                Password = Model.Password,
                Address = Model.Address,
                RoleId = Role.Id
            };
            await _userService.AddUser(Dto);
            TempData["ToastMessage"] = "User added successfully!";
            TempData["ToastType"] = "success";
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Update(int Id)
        {
             var User = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(user => user.Id == Id);
            if (User == null)
            {
                ViewData["Message"] = "The User you are looking for doesn't exist.";
                return View("~/Views/Shared/NotFound.cshtml");
            }
            var RoleList = await _context.Roles.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Name
            }).ToListAsync();


            // have to changes hashedPassword and name as password
            var ViewModel = new UserUpdateViewModel
            {
                Id = User.Id,
                Name = User.Name,
                Email = User.Email,
                Password = User.Password,
                ConfirmPassword = User.Password,
                Address = User.Address,
                RoleId = User.RoleId,
                RoleList = RoleList
            };
            return View(ViewModel);

        }

        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Update(UserUpdateViewModel Model)
        {
            if(!ModelState.IsValid)
            {
                return View(Model);
            }
            var IsAlreadyExist = await _context.Users.AnyAsync(User => User.Email == Model.Email && User.Id != Model.Id);
            if (IsAlreadyExist)
            {
                ModelState.AddModelError("Email", $"{Model.Email} already exist");
                return View(Model);
            }
            var Role = await _context.Roles.FindAsync(Model.RoleId);
            if (Role == null)
            {
                ModelState.AddModelError("RoleId", "Role does not exist");
                return View(Model);
            }
            var Dto = new UpdateUserDto
            {
                Id = Model.Id,
                Name = Model.Name,
                Email = Model.Email,
                Password = Model.Password,
                Address = Model.Address,
                RoleId = Role.Id
            };
            await _userService.UpdateUser(Dto);
            TempData["ToastMessage"] = "User updated successfully!";
            TempData["ToastType"] = "success";
            return RedirectToAction("Index");
        }



        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Remove(int Id)
        {
            var User = await _context.Users.FirstOrDefaultAsync(user => user.Id == Id);
            if (User == null)
            {
                ViewData["Message"] = "The User you are looking for doesn't exist.";
                return View("~/Views/Shared/NotFound.cshtml");
            }

            await _userService.DeleteUser(Id);
            TempData["ToastMessage"] = "User deleted successfully!";
            TempData["ToastType"] = "success";
            return RedirectToAction("Index");

        }
    }
}
