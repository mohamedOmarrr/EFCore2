namespace efCore2;

public class Profile
{
    public int Id { get; set; }
    public string Bio { get; set; } = null!;
    public string LogPath { get; set; } = null!;
    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;
    
}