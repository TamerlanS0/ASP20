using Project.Entities;

namespace Project.DTOs;

public class CreateInvoiceDto
{
    public Guid CustomerId { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string? Comment { get; set; }
    public List<CreateInvoiceRowDto> Rows { get; set; } = new();
}

public class CreateInvoiceRowDto
{
    public string Service { get; set; } = null!;
    public decimal Quantity { get; set; }
    public decimal Amount { get; set; }
}

public class ChangeInvoiceStatusDto
{
    public InvoiceStatus NewStatus { get; set; }
}

public class UpdateInvoiceDto
{
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string? Comment { get; set; }
    public List<CreateInvoiceRowDto> Rows { get; set; } = new();
}

public class InvoiceResponseDto
{
    public Guid Id { get; set; }
    public string Status { get; set; } = null!;
    public decimal TotalSum { get; set; }
    public List<InvoiceRowResponseDto> Rows { get; set; } = new();
}

public class InvoiceRowResponseDto
{
    public string Service { get; set; } = null!;
    public decimal Sum { get; set; }
}