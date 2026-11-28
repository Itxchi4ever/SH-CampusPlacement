using System.ComponentModel.DataAnnotations;
using SH_CampusPlacement.Domain.Enums;

namespace SH_CampusPlacement.Application.DTOs;

public class UpdateApplicationStatusDto
{
    [Required]
    public ApplicationStatus Status { get; set; }
}