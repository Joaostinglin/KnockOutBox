using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KnockOutBox.Entity.Config;

public class EventsConfig : IEntityTypeConfiguration<Events>
{

    public void Configure(EntityTypeBuilder<Events> builder)
    {
        builder.ToTable(nameof(Events), "OutBox");
    }
}

