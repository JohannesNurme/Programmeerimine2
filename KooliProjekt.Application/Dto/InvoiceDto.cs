using System;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Dto;

public class InvoiceDto
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public InvoiceStatus Status { get; set; }
    public int RegistrationId { get; set; }
    public int SystemUserId { get; set; }
}
