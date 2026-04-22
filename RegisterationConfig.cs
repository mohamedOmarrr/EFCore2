using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace efCore2;

public class RegisterationConfig : IEntityTypeConfiguration<Registeration>
{
    public void Configure(EntityTypeBuilder<Registeration> builder)
    {
        builder.HasKey(r => new
        {
            r.AttendeeId, r.EventId
        });

        builder.HasOne(r => r.Attendee)
            .WithMany(a => a.Registrations)
            .HasForeignKey(r => r.AttendeeId);
        
        builder.HasOne(r => r.Event)
            .WithMany(a => a.Registrations)
            .HasForeignKey(r => r.EventId);
    }
}