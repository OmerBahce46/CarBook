using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;

namespace UdemyCarBooks.Application.Interfaces.TagCloudInterfaces
{
	public interface ITagCloudRepository
	{
		List<TagCloud> GetTagCloudsByBlogID(int id);
	}
}
