using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;
using UdemyCarBooks.Application.Features.Mediator.Commands.LocationCommands;
using UdemyCarBooks.Application.Features.Mediator.Commands.TagCloudCommands;
using UdemyCarBooks.Application.Interfaces;

namespace UdemyCarBooks.Application.Features.Mediator.Handlers.TagCloudHandlers
{
	public class UpdateTagCloudCommandHandler : IRequestHandler<UpdateTagCloudCommand>
	{
		private readonly IRepository<TagCloud> _repository;

		public UpdateTagCloudCommandHandler(IRepository<TagCloud> repository)
		{
			_repository = repository;
		}

		public async Task Handle(UpdateTagCloudCommand request, CancellationToken cancellationToken)
		{
			var values = await _repository.GetByIdAsync(request.TagCloudId);
			values.Title = request.Title;
			values.BlogId = request.BlogId;
			await _repository.UpdateAsync(values);
		}
	}
}
