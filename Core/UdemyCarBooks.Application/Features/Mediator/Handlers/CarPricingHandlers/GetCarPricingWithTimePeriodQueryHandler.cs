using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;
using UdemyCarBooks.Application.Features.Mediator.Queries.BlogQueries;
using UdemyCarBooks.Application.Features.Mediator.Queries.CarPricingQueries;
using UdemyCarBooks.Application.Features.Mediator.Results.BlogResults;
using UdemyCarBooks.Application.Features.Mediator.Results.CarPricingResults;
using UdemyCarBooks.Application.Interfaces.BlogInterfaces;
using UdemyCarBooks.Application.Interfaces.CarPricingInterfaces;

namespace UdemyCarBooks.Application.Features.Mediator.Handlers.CarPricingHandlers
{
	public class GetCarPricingWithTimePeriodQueryHandler : IRequestHandler<GetCarPricingWithTimePeriodQuery, List<GetCarPricingWithTimePeriodQueryResult>>
	{
		private readonly ICarPricingRepository _repository;

		public GetCarPricingWithTimePeriodQueryHandler(ICarPricingRepository repository)
		{
			_repository = repository;
		}
		public async Task<List<GetCarPricingWithTimePeriodQueryResult>> Handle(GetCarPricingWithTimePeriodQuery request, CancellationToken cancellationToken)
		{
			var values = _repository.GetCarPricingWithTimePeriod1();
			return values.Select(x => new GetCarPricingWithTimePeriodQueryResult
			{
				Brand=x.Brand,
				Model = x.Model,
				CoverImageUrl = x.CoverImageUrl,
				DailyAmount = x.Amounts[0],
				WeeklyAmount = x.Amounts[1],
				MonthlyAmount = x.Amounts[2]
			}).ToList();
		}
	}
}
