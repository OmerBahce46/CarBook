using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UdemyCarBooks.Application.Tools
{
	public class JwtTokenDefaults
	{
		public const string ValidAudience = "http://localhost";
		public const string ValidIssuer = "http://localhost";
		public const string Key = "carbookcarbook01carbookcarbook01";
		public const int Expire = 3;
	}
}
