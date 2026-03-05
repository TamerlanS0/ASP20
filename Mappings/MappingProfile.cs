using AutoMapper;
using Project.Entities;
using Project.DTOs;

namespace Project.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<RegisterUserDto, User>();
        CreateMap<UserUpdateDto, User>();

        CreateMap<CreateCustomerDto, Customer>();
        CreateMap<Customer, CustomerResponseDto>();

        CreateMap<CreateInvoiceDto, Invoice>();
        CreateMap<CreateInvoiceRowDto, InvoiceRow>();
        CreateMap<Invoice, InvoiceResponseDto>();
        CreateMap<InvoiceRow, InvoiceRowResponseDto>();
    }
}