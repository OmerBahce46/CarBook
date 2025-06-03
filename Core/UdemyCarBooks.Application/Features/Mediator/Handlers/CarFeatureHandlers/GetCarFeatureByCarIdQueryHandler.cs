using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;
using UdemyCarBooks.Application.Features.Mediator.Queries.CarFeatureQueries;
using UdemyCarBooks.Application.Features.Mediator.Results.BlogResults;
using UdemyCarBooks.Application.Features.Mediator.Results.CarFeatureResult;
using UdemyCarBooks.Application.Features.Mediator.Results.LocationResults;
using UdemyCarBooks.Application.Interfaces;
using UdemyCarBooks.Application.Interfaces.BlogInterfaces;
using UdemyCarBooks.Application.Interfaces.CarFeatureInterfaces;

namespace UdemyCarBooks.Application.Features.Mediator.Handlers.CarFeatureHandlers
{
	public class GetCarFeatureByCarIdQueryHandler : IRequestHandler<GetCarFeatureByCarIdQuery, List<GetCarFeatureByCarIdQueryResult>>
	{
		private readonly ICarFeatureRepository _repository;

		public GetCarFeatureByCarIdQueryHandler(ICarFeatureRepository repository)
		{
			_repository = repository;
		}
		public async Task<List<GetCarFeatureByCarIdQueryResult>> Handle(GetCarFeatureByCarIdQuery request, CancellationToken cancellationToken)
		{
			var values = _repository.GetCarFeaturesByCarID(request.Id);
			return values.Select(x => new GetCarFeatureByCarIdQueryResult
			{
				Avilable = x.Avilable,
				CarFeatureID = x.CarFeatureID,
				FeatureID = x.FeatureID,
				FeatureName=x.Feature.Name
			}).ToList();
		}
	}
}
