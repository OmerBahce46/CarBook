using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;
using UdemyCarBooks.Application.Features.CQRS.Commands.BannerCommands;
using UdemyCarBooks.Application.Features.CQRS.Commands.BrandCommands;
using UdemyCarBooks.Application.Interfaces;

namespace UdemyCarBooks.Application.Features.CQRS.Handlers.BrandHanlers
{
    public class UpdateBrandCommandHandler
    {
        private readonly IRepository<Brand> _repository;

        public UpdateBrandCommandHandler(IRepository<Brand> repository)
        {
            _repository = repository;
        }
        public async Task Handle(UpdateBrandCommand command)
        {
            var values = await _repository.GetByIdAsync(command.BrandId);
            values.Name = command.Name;
            await _repository.UpdateAsync(values);
        }
    }
}
