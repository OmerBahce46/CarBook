using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;
using UdemyCarBooks.Application.Features.Mediator.Queries.GetTagCloudQueries;
using UdemyCarBooks.Application.Features.Mediator.Queries.LocationQueries;
using UdemyCarBooks.Application.Features.Mediator.Results.LocationResults;
using UdemyCarBooks.Application.Features.Mediator.Results.TagCloudResults;
using UdemyCarBooks.Application.Interfaces;

namespace UdemyCarBooks.Application.Features.Mediator.Handlers.TagCloudHandlers
{
	public class GetTagCloudByIdQueryHandler : IRequestHandler<GetTagCloudByIdQuery, GetTagCloudByIdQueryResult>
	{
		private readonly IRepository<TagCloud> _repository;

		public GetTagCloudByIdQueryHandler(IRepository<TagCloud> repository)
		{
			_repository = repository;
		}

		public async Task<GetTagCloudByIdQueryResult> Handle(GetTagCloudByIdQuery request, CancellationToken cancellationToken)
		{
			var values = await _repository.GetByIdAsync(request.Id);
			return new GetTagCloudByIdQueryResult
			{
				TagCloudId = values.TagCloudId,
				Title = values.Title,
				BlogId = values.BlogId
			};
		}
	}
}
