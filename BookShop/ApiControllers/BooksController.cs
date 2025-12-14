using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.Entity;
using BookShop.Models;

namespace BookShop.ApiControllers
{
    public class BooksController : ApiController
    {
        private readonly BookShopDbContext db = new BookShopDbContext();

        public List<Book> Get()
        {
            List<Book> books = db.books
                .Include(b => b.Genre)
                .Include(b => b.BookAuthors.Select(ba => ba.Author))
                .ToList();
            return books;
        }

        [HttpGet]
        [Route("api/books/related/{bookId}/{genreId}")]
        public IHttpActionResult GetRelated(int bookId, int genreId)
        {
            var relatedBooks = db.books
                .Include(b => b.Genre)
                .Include(b => b.BookAuthors.Select(ba => ba.Author))
                .Where(b => b.GenreId == genreId && b.Id != bookId)
                .OrderByDescending(b => b.Id)
                .Take(4)
                .ToList();
            if (relatedBooks.Count < 4)
            {
                var remainingCount = 4 - relatedBooks.Count;
                var existingIds = relatedBooks.Select(b => b.Id).ToList();
                existingIds.Add(bookId);

                var otherBooks = db.books
                    .Include(b => b.Genre)
                    .Include(b => b.BookAuthors.Select(ba => ba.Author))
                    .Where(b => !existingIds.Contains(b.Id))
                    .OrderByDescending(b => b.Id)
                    .Take(remainingCount)
                    .ToList();

                relatedBooks.AddRange(otherBooks);
            }
            return Ok(relatedBooks);
        }
    }
}