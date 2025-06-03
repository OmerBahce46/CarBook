using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;
using UdemyCarBooks.Application.Interfaces.ReviewInterfaces;
using UdemyCarBooks.Persistence.Context;

namespace UdemyCarBooks.Persistence.Repositories.ReviewRepositories
{
	public class ReviewRepository : IReviewRepository
	{
		private readonly CarBookContext _context;

		public ReviewRepository(CarBookContext context)
		{
			_context = context;
		}

		public List<Review> GetReviewByCarId(int id)
		{
			var values = _context.Reviews.Where(x => x.CarID == id).ToList();
			return values;
		}
	}
}
