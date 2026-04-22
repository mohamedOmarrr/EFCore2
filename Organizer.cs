namespace efCore2;

public class Organizer
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? CompanyName { get; set; }
    public bool IsVerified { get; set; }
    public Profile Profile { get; set; } = null!;
    public virtual ICollection<Event> Events { get; set; } = new HashSet<Event>();  
}