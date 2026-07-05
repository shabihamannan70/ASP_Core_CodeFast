using Era_1291250.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Era_1291250.Models;
using Era_1291250.Constants;
using System.Security.Claims;

namespace Era_1291250.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
    
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        public RoleController(RoleManager<IdentityRole> _roleManager, UserManager<ApplicationUser> _userManager)
        {
            this._roleManager = _roleManager;
            this._userManager = _userManager;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            return View(roles);
        }
        [HttpPost]
        public async Task<IActionResult> CreateRole(string userRole)
        {
            string msg = "";
            if (!string.IsNullOrEmpty(userRole))
            {
                if (await _roleManager.RoleExistsAsync(userRole))
                {
                    msg = "Role [" + userRole + "] already exist!!";
                }
                else
                {
                    IdentityRole r = new IdentityRole(userRole);
                    await _roleManager.CreateAsync(r);
                    msg = "Role [" + userRole + "] Created Successfully!!";
                }
            }
            else
            {
                msg = "Please enter a valid role name...";
            }
            TempData["msg"] = msg;
            return RedirectToAction("Index");
        }

        public IActionResult AssignRole()
        {
            ViewBag.users = _userManager.Users;
            ViewBag.roles = _roleManager.Roles;
            ViewBag.msg = TempData["msg"];
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AssignRole(string userData, string roleData)
        {
            string msg = "";
            if (!string.IsNullOrEmpty(userData) && !string.IsNullOrEmpty(roleData))
            {
                ApplicationUser u = await _userManager.FindByEmailAsync(userData);
                if (u != null)
                {
                    if (await _roleManager.RoleExistsAsync(roleData))
                    {
                        await _userManager.AddToRoleAsync(u, roleData);
                        msg = "Role has been assign to user!!!";
                    }
                    else
                    {
                        msg = "Role does not exist!!!";
                    }
                }
                else
                {
                    msg = "User not found!!!";
                }
            }
            else
            {
                msg = "Please select a valid user and role!!!";
            }
            TempData["msg"] = msg;
            return RedirectToAction("AssignRole");
        }

        [HttpGet]
        public async Task<IActionResult> ManagePermissions(string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null)
                return NotFound();

            var model = new ManageRolePermissionsViewModel
            {
                RoleId = roleId,
                RoleName = role.Name,
                RoleClaims = new List<RoleClaimsViewModel>()
            };

            var existingClaims = await _roleManager.GetClaimsAsync(role);
            var allPermissions = new List<string>();
            allPermissions.AddRange(Permissions.GeneratePermissionsForModule("Trainees"));
            allPermissions.AddRange(Permissions.GeneratePermissionsForModule("Courses"));
            allPermissions.AddRange(Permissions.GeneratePermissionsForModule("Instructors"));
            allPermissions.AddRange(Permissions.GeneratePermissionsForModule("Branches"));

            foreach (var permission in allPermissions)
            {
                var roleClaim = new RoleClaimsViewModel
                {
                    Type = "Permission",
                    Value = permission,
                    Selected = existingClaims.Any(c => c.Type == "Permission" && c.Value == permission)
                };
                model.RoleClaims.Add(roleClaim);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ManagePermissions(ManageRolePermissionsViewModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.RoleId);
            if (role == null)
                return NotFound();

            var claims = await _roleManager.GetClaimsAsync(role);
            
            // Remove existing permissions
            foreach (var claim in claims.Where(c => c.Type == "Permission"))
            {
                await _roleManager.RemoveClaimAsync(role, claim);
            }

            // Add selected permissions
            var selectedClaims = model.RoleClaims.Where(a => a.Selected).ToList();
            foreach (var claim in selectedClaims)
            {
                await _roleManager.AddClaimAsync(role, new Claim(claim.Type, claim.Value));
            }

            TempData["msg"] = $"Permissions updated for {role.Name}";
            return RedirectToAction("Index");
        }
    }
}
