using AutoMapper;
using Home_Work_3_ASPNET.DTO;
using Home_Work_3_ASPNET.Models;

namespace Home_Work_3_ASPNET.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        
        CreateMap<Customer, CustomerReadDto>();
        CreateMap<CustomerCreateUpdateDto, Customer>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Invoices, opt => opt.Ignore());

        
        CreateMap<Invoice, InvoiceReadDto>()
            .ForMember(dest => dest.Customer, opt => opt.MapFrom(src => src.Customer))
            .ForMember(dest => dest.Rows, opt => opt.MapFrom(src => src.InvoiceRows));
        CreateMap<InvoiceCreateUpdateDto, Invoice>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.InvoiceRows, opt => opt.Ignore());

       
        CreateMap<InvoiceRowCreateUpdateDto, InvoiceRow>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Sum, opt => opt.Ignore());
        CreateMap<InvoiceRow, InvoiceRowReadDto>();
    }
}


