using Time2Go.Enums;

namespace Time2Go.DTOs.Profile
{
    public class EmployeeProfileDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public string Surname { get; set; }

        public string IDNP { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string AboutMe { get; set; }

        public IEnumerable<EmployeeExperienceDto> Experiences { get; set; }
    }
}
