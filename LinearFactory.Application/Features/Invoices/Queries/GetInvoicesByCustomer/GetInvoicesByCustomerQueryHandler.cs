using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Invoices.Queries.GetInvoicesByCustomer;

public class GetInvoicesByCustomerQueryHandler : IRequestHandler<GetInvoicesByCustomerQuery, List<InvoiceDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetInvoicesByCustomerQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<InvoiceDto>> Handle(GetInvoicesByCustomerQuery request, CancellationToken cancellationToken)
    {
        var invoices = await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.SalesOrder)
            .Where(i => i.CustomerId == request.CustomerId)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<InvoiceDto>>(invoices);
    }
}
