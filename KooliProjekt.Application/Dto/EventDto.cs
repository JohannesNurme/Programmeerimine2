using System;

namespace KooliProjekt.Application.Dto;

public class EventDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public decimal Price { get; set; }
    public string? Schedule { get; set; }
    public string? Summary { get; set; }
}
