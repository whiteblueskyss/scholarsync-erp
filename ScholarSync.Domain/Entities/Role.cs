namespace ScholarSync.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
    //This line tells EF Core: "One Role has many Users" — it's the one-to-many relationship from the Role side.The relationship still works — EF Core only needs the FK (RoleId) on the User entity to maintain the relationship.    You just lose the ability to navigate from Role → Users.    You cannot do role.Users or.Include(r => r.Users) anymore.
}
