using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;
using UdemyCarBooks.Application.Features.CQRS.Commands.AboutCommands;
using UdemyCarBooks.Application.Interfaces;

namespace UdemyCarBooks.Application.Features.CQRS.Handlers.AboutHandlrs
{
    public class CreatAboutCommandHandler
    {
        private readonly IRepository<About> _repository;

        public CreatAboutCommandHandler(IRepository<About> repository)
        {
            _repository = repository;
        }


        public async Task Handle(CreatAboutCommand command)
        {
            await _repository.CreateAsync(new About
            {
                Title = command.Title,
                Description = command.Description,
                ImageUrl = command.ImageUrl
            });
            
        }
    }
}
