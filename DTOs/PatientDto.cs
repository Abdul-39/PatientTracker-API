namespace PatientTrackerAPI.DTOs
{
    public class PatientDto
    {
        public int PatientId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int? Age { get; set; }

        public string? Gender { get; set; }

        public string? Contact { get; set; }

        // Add this property
        public int? DoctorId { get; set; }

        public string? DoctorName { get; set; }
    }
}