using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;

namespace UdemyCarBooks.Application.Features.Mediator.Results.CarFeatureResult
{
	public class GetCarFeatureByCarIdQueryResult
	{
		public int CarFeatureID { get; set; }
		public int FeatureID { get; set; }
		public string FeatureName { get; set; }
		public bool Avilable { get; set; }
	}
}
