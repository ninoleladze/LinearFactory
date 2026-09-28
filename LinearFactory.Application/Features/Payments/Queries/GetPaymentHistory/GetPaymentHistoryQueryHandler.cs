using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Payments.Queries.GetPaymentHistory;

public class GetPaymentHistoryQueryHandler : IRequestHandler<GetPaymentHistoryQuery, List<PaymentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetPaymentHistoryQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<PaymentDto>> Handle(GetPaymentHistoryQuery request, CancellationToken cancellationToken)
    {
        var payments = await _context.Payments
            .Include(p => p.Invoice)
            .Where(p => p.PaymentDate >= request.From && p.PaymentDate <= request.To)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<PaymentDto>>(payments);
    }
}
