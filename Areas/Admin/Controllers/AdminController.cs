using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AdminPanel.Models.ViewModels;
using AdminPanel.Data;
using Microsoft.EntityFrameworkCore;

namespace AdminPanel.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
         public AdminController(UserManager<IdentityUser> userManager,RoleManager<IdentityRole> roleManager,ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
             _context = context;
        }
        public async Task<IActionResult> Dashboard()
        {
            var model = new DashboardViewModel
            {
                TotalProducts = await _context.Products.CountAsync(),
                ActiveProducts = await _context.Products.CountAsync(p => p.IsActive),
                InactiveProducts = await _context.Products.CountAsync(p => !p.IsActive),
                TotalUsers = await _context.Users.CountAsync()
            };

            return View(model);
        }

    }
}