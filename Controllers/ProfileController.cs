using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Time2Go.Data;
using Time2Go.DTOs.Profile;
using Time2Go.Enums;

namespace Time2Go.Controllers
{
    [ApiController]
    [Route("api/profile")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("me")]
        public IActionResult GetMyProfile()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userIdClaim))
                return Unauthorized("Missing user id claim.");

            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized("Invalid user id claim.");

            var role = User.FindFirstValue(ClaimTypes.Role);
            if (string.IsNullOrWhiteSpace(role))
                return Unauthorized("Missing role claim.");

            if (role == UserRole.Employee.ToString())
            {
                var profile = _context.EmployeeProfiles
                    .Include(e => e.Experiences)
                    .FirstOrDefault(e => e.UserId == userId); // ✅ use ==

                if (profile == null)
                    return NotFound("Employee profile not found");

                var dto = new EmployeeProfileDto
                {
                    Id = profile.Id, // make sure EmployeeProfileDto.Id is Guid if profile.Id is Guid
                    Name = profile.Name,
                    Surname = profile.Surname,
                    IDNP = profile.IDNP,
                    DateOfBirth = profile.DateOfBirth,
                    AboutMe = profile.AboutMe,
                    Experiences = profile.Experiences.Select(x => new EmployeeExperienceDto
                    {
                        Id = x.Id, // Experience.Id is Guid
                        JobCategory = x.JobCategory,
                        Duration = x.Duration,
                        Description = x.Description
                    }).ToList()
                };

                return Ok(dto);
            }

            if (role == UserRole.Business.ToString())
            {
                var profile = _context.BusinessProfiles
                    .Include(b => b.Branches)
                    .FirstOrDefault(b => b.UserId == userId); // ✅ use ==

                if (profile == null)
                    return NotFound("Business profile not found");

                var dto = new BusinessProfileDto
                {
                    Id = profile.Id, // make sure BusinessProfileDto.Id is Guid if profile.Id is Guid
                    CompanyName = profile.CompanyName,
                    ContactPersonName = profile.ContactPersonName,
                    ContactPersonSurname = profile.ContactPersonSurname,
                    IDNO = profile.IDNO,
                    CompanyCategory = profile.CompanyCategory,
                    InfoForStaff = profile.InfoForStaff,
                    Branches = profile.Branches.Select(br => new BranchDto
                    {
                        Id = br.Id, // make sure BranchDto.Id is Guid if Branch.Id is Guid
                        Name = br.Name,
                        Address = br.Address,
                        City = br.City,
                        IsActive = br.IsActive
                    }).ToList()
                };

                return Ok(dto);
            }

            return Forbid();
        }
    }
}
