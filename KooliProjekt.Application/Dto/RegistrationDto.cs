using System;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Dto;

public class RegistrationDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }
    public RegistrationStatus Status { get; set; }
}
