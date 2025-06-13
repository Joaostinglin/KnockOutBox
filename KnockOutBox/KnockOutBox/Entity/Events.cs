using KnockOutBox.Entity.Config;
using Microsoft.EntityFrameworkCore;

namespace KnockOutBox.Entity;

[EntityTypeConfiguration(typeof(EventsConfig))]

public class Events
{
    public Guid Id { get; set; }
    public string Message { get; set; }
    public string EventName { get; set; }
}

