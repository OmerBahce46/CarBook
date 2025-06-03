using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;
using UdemyCarBooks.Application.Interfaces.CarFeatureInterfaces;
using UdemyCarBooks.Persistence.Context;

namespace UdemyCarBooks.Persistence.Repositories.CarFeatureRepositories
{
	public class CarFeatureRepository : ICarFeatureRepository
	{
		private readonly CarBookContext _context;

		public CarFeatureRepository(CarBookContext context)
		{
			_context = context;
		}

		public void ChangeCarFeatureAvailableToFalse(int id)
		{
			var values = _context.CarFeatures.Where(x => x.CarFeatureID == id).FirstOrDefault();
			values.Avilable = false;
			_context.SaveChanges();
		}

		public void ChangeCarFeatureAvailableToTrue(int id)
		{
			var values = _context.CarFeatures.Where(x => x.CarFeatureID == id).FirstOrDefault();
			values.Avilable = true;
			_context.SaveChanges();
		}

		public void CreateCarFeatureByCar(CarFeature carFeature)
		{
			_context.CarFeatures.Add(carFeature);
			_context.SaveChanges();
		}

		public List<CarFeature> GetCarFeaturesByCarID(int carID)
		{
			var values = _context.CarFeatures.Include(y=>y.Feature).Where(x => x.CarID == carID).ToList();
			return values;
		}
	}
}
