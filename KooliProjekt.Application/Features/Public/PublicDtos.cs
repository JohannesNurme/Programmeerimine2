using System;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Public;

public class PublicEventDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public string? Description { get; set; }
    public string? Summary { get; set; }
    public decimal Price { get; set; }
    public int Capacity { get; set; }
    public int RegisteredCount { get; set; }
    public int AvailablePlaces => Capacity - RegisteredCount;
}

public class MyProfileDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
}

public class MyRegistrationDto
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public DateTime EventStartTime { get; set; }
    public DateTime RegisteredAt { get; set; }
    public RegistrationStatus Status { get; set; }
}

public class MyInvoiceDto
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public InvoiceStatus Status { get; set; }
    public string EventName { get; set; } = string.Empty;
}

public class MyPaymentDto
{
    public int Id { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
}
