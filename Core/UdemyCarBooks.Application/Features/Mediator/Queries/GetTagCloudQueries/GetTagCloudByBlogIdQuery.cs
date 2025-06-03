using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBooks.Application.Features.Mediator.Results.TagCloudResults;

namespace UdemyCarBooks.Application.Features.Mediator.Queries.GetTagCloudQueries
{
	public class GetTagCloudByBlogIdQuery : IRequest<List<GetTagCloudByBlogIdQueryResult>>
	{
		public int Id { get; set; }

		public GetTagCloudByBlogIdQuery(int id)
		{
			Id = id;
		}
	}
}
