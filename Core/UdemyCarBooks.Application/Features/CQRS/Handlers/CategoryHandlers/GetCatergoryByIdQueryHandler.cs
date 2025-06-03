using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;
using UdemyCarBooks.Application.Features.CQRS.Queries.CategoryQueries;
using UdemyCarBooks.Application.Features.CQRS.Results.CategoryResults;
using UdemyCarBooks.Application.Features.CQRS.Results.CategoryResults;
using UdemyCarBooks.Application.Interfaces;

namespace UdemyCarBooks.Application.Features.CQRS.Handlers.CategoryHandlers
{
    public class GetCatergoryByIdQueryHandler
    {
        private readonly IRepository<Category> _repository;

        public GetCatergoryByIdQueryHandler(IRepository<Category> repository)
        {
            _repository = repository;
        }

        public async Task<GetCategoryByIdQueryResult> Handle(GetCategoryByIdQuery query)
        {
            var values = await _repository.GetByIdAsync(query.Id);
            return new GetCategoryByIdQueryResult
            {
                CategoryId = values.CategoryId,
                Name = values.Name
            };
        }
        //public async Task<GetCategoryByIdQueryResult> Handle(GetCategoryByIdQueriy query)
        //{
        //    var values = await _repository.GetByIdAsync(query.Id);
        //    return new GetCategoryByIdQueryResult
        //    {
        //        CategoryID = values.CategoryID,
        //        Name = values.Name
        //    };
        //}
    }
}
