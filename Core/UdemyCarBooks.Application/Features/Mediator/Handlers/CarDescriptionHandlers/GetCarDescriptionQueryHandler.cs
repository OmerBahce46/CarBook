using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;
using UdemyCarBooks.Application.Features.Mediator.Queries.CarDescriptionQueries;
using UdemyCarBooks.Application.Features.Mediator.Results.CarDescriptionResult;
using UdemyCarBooks.Application.Interfaces;
using UdemyCarBooks.Application.Interfaces.CarDescriptionInterfaces;

namespace UdemyCarBooks.Application.Features.Mediator.Handlers.CarDescriptionHandlers
{
	public class GetCarDescriptionQueryHandler : IRequestHandler<GetCarDescriptionByCarIdQuery, GetCarDescriptionQueryResult>
	{
		private readonly ICarDescriptionRepository _repository;

		public GetCarDescriptionQueryHandler(ICarDescriptionRepository repository)
		{
			_repository = repository;
		}

		public async Task<GetCarDescriptionQueryResult> Handle(GetCarDescriptionByCarIdQuery request, CancellationToken cancellationToken)
		{
			var values = await _repository.GetCarDescription(request.Id);
			return new GetCarDescriptionQueryResult
			{
				CarDescriptionID = values.CarDescriptionID,
				CarID = values.CarID,
				Details = values.Details
			};
		}
	}
}
