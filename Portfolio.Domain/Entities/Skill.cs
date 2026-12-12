namespace Portfolio.Domain.Entities;

public class Skill : IEntity
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public int ProficiencyLevel { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
