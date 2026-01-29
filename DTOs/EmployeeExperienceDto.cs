using Time2Go.Enums;

namespace Time2Go.DTOs.Profile
{
    public class EmployeeExperienceDto
    {
        public Guid Id { get; set; }

        public JobCategory JobCategory { get; set; }

        public ExperienceDuration Duration { get; set; }

        public string Description { get; set; }
    }
}
