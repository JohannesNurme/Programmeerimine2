using System;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Dto;

public class PaymentDto
{
    public int Id { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public int InvoiceId { get; set; }
    public int SystemUserId { get; set; }
}
