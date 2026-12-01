using Call_Center_Management_System.Data;
using Call_Center_Management_System.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Call_Center_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public PermissionController(RoleManager<IdentityRole> roleManager, ApplicationDbContext context)
        {
            _roleManager = roleManager;
            _context = context;
        }

        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var permissions = await (
                from claim in _context.RoleClaims join role in _context.Roles on claim.RoleId equals role.Id
                select new
                {
                    RoleName = role.Name,
                    Permission = claim.ClaimValue
                }
            ).ToListAsync();  
            if (!permissions.Any())
            {
                return Ok(new { message = "List is empty." });
            }
            return Ok(permissions);
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreatePermissionDTO model)
        {
            try
            {
                var role = await _roleManager.FindByNameAsync(model.role);
                if (role == null)
                    return NotFound(new { message = "Role not found." });

                if (model.Permissions == null || !model.Permissions.Any())
                    return BadRequest(new { message = "Please provide at least one permission." });

                var result = await ReplaceRolePermissionsAsync(role, model.Permissions);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(x => x.Description);
                    return BadRequest(new { error = errors });
                }
                return Ok(new { message = "Permission processing completed." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex });
            }
        }

        private async Task<IdentityResult> ReplaceRolePermissionsAsync(IdentityRole role, List<string> permissions)
        {
            var claims = await _roleManager.GetClaimsAsync(role);
            foreach (var claim in claims.Where(x => x.Type == "Permission"))
            {
                var removeResult = await _roleManager.RemoveClaimAsync(role, claim);

                if (!removeResult.Succeeded)
                    return removeResult;
            }
            foreach (var permission in permissions.Distinct())
            {
                if (string.IsNullOrWhiteSpace(permission))
                    continue;

                var claim = new Claim("Permission", permission);
                var addResult = await _roleManager.AddClaimAsync(role, claim);
                if (!addResult.Succeeded)
                {
                    return addResult;
                }
            }
            return IdentityResult.Success;
        }
    }
}
