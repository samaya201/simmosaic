using mosaic.Model.Common;

namespace mosaic.Model;

public class Member:BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string ImagePath { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public Category category { get; set; } = null!;
}
