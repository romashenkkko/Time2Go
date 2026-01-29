using Time2Go.Enums;

namespace Time2Go.DTOs.Profile
{
    public class BusinessProfileDto
    {
        public Guid Id { get; set; }

        public string CompanyName { get; set; }

        public string ContactPersonName { get; set; }
        public string ContactPersonSurname { get; set; }

        public string IDNO { get; set; }

        public CompanyCategory CompanyCategory { get; set; }

        public string InfoForStaff { get; set; }

        public IEnumerable<BranchDto> Branches { get; set; }
    }
}
