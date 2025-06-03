using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UdemyCarBooks.Application.Features.CQRS.Queries.BrandQueries
{
    public class GetBrandByIdQueriy
    {
        public int Id { get; set; }

        public GetBrandByIdQueriy(int id)
        {
            Id = id;
        }
    }
}
