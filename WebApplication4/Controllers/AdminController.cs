using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication4.Models.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplication4.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        public async Task<IActionResult> Users()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var users = _userManager.Users.ToList();

            var userViewModels = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault() ?? "User";

                userViewModels.Add(new UserViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    Role = role,
                    IsCurrentUser = user.Id == currentUser.Id
                });
            }

            return View(userViewModels);
        }

        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            var currentRole = roles.FirstOrDefault() ?? "User";

            var model = new EditUserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                CurrentRole = currentRole,
                NewRole = currentRole
            };

            ViewBag.Roles = new[] { "User", "Admin" };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(EditUserViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser.Id == model.Id && model.NewRole != "Admin")
            {
                TempData["Error"] = "Вы не можете снять роль администратора с самого себя!";
                return RedirectToAction("Users");
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
                return NotFound();

            if (user.Email != model.Email)
            {
                user.Email = model.Email;
                user.UserName = model.Email;
                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    TempData["Error"] = "Ошибка при обновлении email";
                    return RedirectToAction("Users");
                }
            }

            if (model.CurrentRole != model.NewRole)
            {
                await _userManager.RemoveFromRoleAsync(user, model.CurrentRole);
                await _userManager.AddToRoleAsync(user, model.NewRole);
                TempData["Success"] = "Роль пользователя успешно обновлена";
            }
            else
            {
                TempData["Success"] = "Данные пользователя обновлены";
            }

            return RedirectToAction("Users");
        }

        public IActionResult Settings()
        {
            return View();
        }
    }
}