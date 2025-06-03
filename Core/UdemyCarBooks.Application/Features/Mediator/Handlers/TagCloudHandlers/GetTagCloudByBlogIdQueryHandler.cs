using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBooks.Application.Features.Mediator.Queries.GetTagCloudQueries;
using UdemyCarBooks.Application.Features.Mediator.Results.TagCloudResults;
using UdemyCarBooks.Application.Interfaces.TagCloudInterfaces;

namespace UdemyCarBooks.Application.Features.Mediator.Handlers.TagCloudHandlers
{
	public class GetTagCloudByBlogIdQueryHandler : IRequestHandler<GetTagCloudByBlogIdQuery, List<GetTagCloudByBlogIdQueryResult>>
	{
		private readonly ITagCloudRepository _repository;

		public GetTagCloudByBlogIdQueryHandler(ITagCloudRepository repository)
		{
			_repository = repository;
		}

		public async Task<List<GetTagCloudByBlogIdQueryResult>> Handle(GetTagCloudByBlogIdQuery request, CancellationToken cancellationToken)
		{
			var values =  _repository.GetTagCloudsByBlogID(request.Id);
			return values.Select(x => new GetTagCloudByBlogIdQueryResult
			{
				Title = x.Title,
				TagCloudId = x.TagCloudId,
				BlogId = x.BlogId
			}).ToList();
		}
	}
}
