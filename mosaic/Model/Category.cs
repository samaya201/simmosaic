using mosaic.Model.Common;

namespace mosaic.Model;

public class Category : BaseEntity 
{
    public string Title { get; set; } = null!;
    public ICollection<Member> Members { get; set; } = [];
}
