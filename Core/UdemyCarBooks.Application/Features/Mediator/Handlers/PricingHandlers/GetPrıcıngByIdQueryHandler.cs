using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;
using UdemyCarBooks.Application.Features.Mediator.Queries.PricingQueries;
using UdemyCarBooks.Application.Features.Mediator.Results.LocationResults;
using UdemyCarBooks.Application.Features.Mediator.Results.PricingResults;
using UdemyCarBooks.Application.Interfaces;

namespace UdemyCarBooks.Application.Features.Mediator.Handlers.PricingHandlers
{
    public class GetPrıcıngByIdQueryHandler : IRequestHandler<GetPricingByIdQuery, GetPricingByIdQueryResult>
    {
        private readonly IRepository<Pricing> _repository;

        public GetPrıcıngByIdQueryHandler(IRepository<Pricing> repository)
        {
            _repository = repository;
        }

        public async Task<GetPricingByIdQueryResult> Handle(GetPricingByIdQuery request, CancellationToken cancellationToken)
        {
            var values = await _repository.GetByIdAsync(request.Id);
            return new GetPricingByIdQueryResult
            {
                PricingId = values.PricingId,
                Name = values.Name
            };
        }
    }
}
