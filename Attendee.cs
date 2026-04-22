using Microsoft.EntityFrameworkCore;

namespace efCore2;

public class Attendee
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public Address Address { get; set; } = null!;
    public Badge? Badge { get; set; }
    public ICollection<Registeration> Registrations { get; set; } = new HashSet<Registeration>();
}

[Owned]
public class Address
{
    public string Street { get; set; } = null!;
    public string City { get; set; } = null!;
    public string Country { get; set; } = null!;
}