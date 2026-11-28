using System.ComponentModel.DataAnnotations;

namespace SH_CampusPlacement.Application.DTOs;

public class CreateApplicationDto
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    public int JobId { get; set; }
}