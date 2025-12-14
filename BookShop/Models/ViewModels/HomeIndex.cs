using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookShop.Models.ViewModels
{
    public class HomeIndex
    {
        public List<Book> Books { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public int? GenreId { get; set; }
        public int? AuthorId { get; set; }
        public List<Genre> Genres { get; set; }
        public List<Author> Authors { get; set; }
        public string Keyword { get; set; }
    }
}