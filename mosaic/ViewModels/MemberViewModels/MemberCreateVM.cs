using System.ComponentModel.DataAnnotations;

namespace mosaic.ViewModels.MemberViewModels;

public class MemberCreateVM
{
    [Required,MaxLength(256)]
    public string FullName { get; set; } = string.Empty;
    [Required, MaxLength(256)]
    public string Description { get; set; } = string.Empty;
    [Required]
    public IFormFile Image { get; set; } = null!;
    [Required]
    public int CategoryId { get; set; } 
}
