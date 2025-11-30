using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookShop.Models.ViewModels
{
    public class BookIndex
    {
        public List<Book> Books { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public string SearchTerm { get; set; }
        public string SortBy { get; set; }

        public BookIndex()
        {
            Books = new List<Book>();
            CurrentPage = 1;
            PageSize = 8;
        }
    }
}