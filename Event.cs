namespace efCore2;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int MaxAttendees { get; set; }
    public int? ParentEventId { get; set; }
    public Event? ParentEvent { get; set; } 
    public virtual ICollection<Event> Sessions { get; set; } = new HashSet<Event>();
    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;
    public ICollection<Registeration> Registrations { get; set; } = new HashSet<Registeration>();

}