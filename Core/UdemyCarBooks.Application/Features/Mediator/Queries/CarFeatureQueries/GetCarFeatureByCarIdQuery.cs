using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBooks.Application.Features.Mediator.Results.CarFeatureResult;

namespace UdemyCarBooks.Application.Features.Mediator.Queries.CarFeatureQueries
{
	public class GetCarFeatureByCarIdQuery :IRequest<List<GetCarFeatureByCarIdQueryResult>>
	{
		public int Id { get; set; }

		public GetCarFeatureByCarIdQuery(int id)
		{
			Id = id;
		}
	}
}
