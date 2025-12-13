using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BookShop.Models.DTOs;
using BookShop.Models.ViewModels;
using BookShop.Models;
using System.Security.Cryptography.X509Certificates;
using System.Data.Entity;
using System.Web.UI.WebControls;

namespace BookShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly BookShopDbContext db = new BookShopDbContext();

        // GET: Home
        public ActionResult Index(
            int page = 1,
            int pageSize = 12,
            int? genreId = null,
            int? authorId = null,
            string keyword = "")
        {
            var query = db.books
                .Where(b => !b.IsDeleted)
                .Include("Genre")
                .Include("BookAuthors.Author")
                .AsQueryable();

            if (genreId.HasValue)
                query = query.Where(b => b.GenreId == genreId.Value);

            if (authorId.HasValue)
                query = query.Where(b =>
                    b.BookAuthors.Any(a => a.AuthorId == authorId.Value));

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                query = query.Where(b =>
                    b.Name.Contains(keyword) ||
                    b.BookAuthors.Any(a => a.Author.Name.Contains(keyword)));
            }

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var books = query
                .OrderByDescending(b => b.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new HomeIndex
            {
                Books = books,
                CurrentPage = page,
                TotalPages = totalPages,
                GenreId = genreId,
                AuthorId = authorId,
                Keyword = keyword,
                Genres = db.genres.ToList(),
                Authors = db.authors.ToList()
            };

            ViewBag.NewestBooks = db.books
                .OrderByDescending(b => b.CreatedAt)
                .Take(9)
                .ToList();

            return View(model);
        }

        public ActionResult Detail(int id = 0)
        {
            Book book = db.books.Where(r => r.Id == id).FirstOrDefault();
            if (book == null)
                return RedirectToAction("Index");
            return View(book);
        }
    }
}