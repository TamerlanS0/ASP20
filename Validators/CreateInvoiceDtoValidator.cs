using FluentValidation;
using Project.DTOs;

namespace Project.Validators;

public class CreateInvoiceDtoValidator : AbstractValidator<CreateInvoiceDto>
{
    public CreateInvoiceDtoValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate);

        RuleForEach(x => x.Rows).ChildRules(row => {
            row.RuleFor(r => r.Service).NotEmpty();
            row.RuleFor(r => r.Quantity).GreaterThan(0);
            row.RuleFor(r => r.Amount).GreaterThan(0);
        });
    }
}