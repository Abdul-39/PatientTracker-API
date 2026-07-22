using System;
using System.Collections.Generic;

namespace PatientTrackerAPI.Models;

public partial class Patient
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Contact { get; set; }

    public int? DoctorId { get; set; }

    public int? Age { get; set; }

    public string? Gender { get; set; }

    public virtual Doctor? Doctor { get; set; }
}
