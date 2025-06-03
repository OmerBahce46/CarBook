using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBooks.Application.Features.Mediator.Queries.CarPricingQueries;
using UdemyCarBooks.Application.Features.Mediator.Results.CarPricingResults;
using UdemyCarBooks.Application.Features.Mediator.Results.LocationResults;
using UdemyCarBooks.Application.Interfaces.CarPricingInterfaces;

namespace UdemyCarBooks.Application.Features.Mediator.Handlers.CarPricingHandlers
{
	public class GetCarPricingWithCarQueryHandler : IRequestHandler<GetCarPricingWithCarQuery, List<GetCarPricingWithCarQueryResult>>
	{
		private readonly ICarPricingRepository _repository;

		public GetCarPricingWithCarQueryHandler(ICarPricingRepository repository)
		{
			_repository = repository;
		}

		public async Task<List<GetCarPricingWithCarQueryResult>> Handle(GetCarPricingWithCarQuery request, CancellationToken cancellationToken)
		{
			var values = _repository.GetCarPricingWithCars();
			return values.Select(x => new GetCarPricingWithCarQueryResult
			{
				Amount = x.Amount,
				CarPricingId = x.CarPricingId,
				Brand = x.Car.Brand.Name,
				CoverImageUrl = x.Car.CoverImageUrl,
				Model = x.Car.Model,
				CarId = x.CarID
			}).ToList();
		}
	}
}
