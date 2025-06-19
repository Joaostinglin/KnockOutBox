using System;
using KnockOutBox.Entity.Config;
using Microsoft.EntityFrameworkCore;

namespace KnockOutBox.Entity;

[EntityTypeConfiguration(typeof(EventsConfig))]
public class Events
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Message { get; set; }
    public string EventName { get; set; }
    public DateTime? PublishedAt { get; set; }
}