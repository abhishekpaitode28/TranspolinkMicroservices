using System;
using System.Collections.Generic;
using System.Text;

namespace TranspoLink.Modules.Traffic.Application.DTOs
{
	public class PagedResult<T>
	{
		public IEnumerable<T> Items { get; set; } = new List<T>();
		public int TotalCount { get; set; }
		public int PageNumber { get; set; }
		public int PageSize { get; set; }

		// Computed properties (Frontend developers love these!)
		public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
		public bool HasNextPage => PageNumber < TotalPages;
		public bool HasPreviousPage => PageNumber > 1;
	}
}
