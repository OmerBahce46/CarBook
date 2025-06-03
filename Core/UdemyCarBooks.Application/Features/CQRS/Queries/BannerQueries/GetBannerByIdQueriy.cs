using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UdemyCarBooks.Application.Features.CQRS.Queries.BannerQueries
{
    public class GetBannerByIdQueriy
    {
        public int Id { get; set; }

        public GetBannerByIdQueriy(int id)
        {
            Id = id;
        }
    }
}
