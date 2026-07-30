using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace PatientTrackerAPI.Models;

public partial class Patient
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    [Required]
    [StringLength(11)]
    public string? Contact { get; set; }

    public int? DoctorId { get; set; }

    [Range(1,120)]
    public int? Age { get; set; }

    [Required]
    public string? Gender { get; set; }

    public virtual Doctor? Doctor { get; set; }
}
