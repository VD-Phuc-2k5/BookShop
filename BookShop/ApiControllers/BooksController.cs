using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Data.Entity;
using BookShop.Models;

namespace BookShop.ApiControllers
{
    public class BooksController : ApiController
    {
        private readonly BookShopDbContext db = new BookShopDbContext();

        // GET api/books
        public IHttpActionResult Get()
        {
            var books = db.books
                .Include(b => b.Genre)
                .Include(b => b.BookAuthors.Select(ba => ba.Author))
                .ToList();

            return Ok(books);
        }

        [HttpGet]
        [Route("api/books/related/{bookId:int}/{genreId:int}")]
        public IHttpActionResult GetRelated(int bookId, int genreId)
        {
            try
            {
                var allBooks = db.books
                    .Include(b => b.Genre)
                    .Include(b => b.BookAuthors.Select(ba => ba.Author))
                    .Where(b => b.Id != bookId)
                    .ToList();

                if (!allBooks.Any())
                    return Ok(new List<Book>());

                var relatedBooks = allBooks
                    .Where(b => b.GenreId == genreId)
                    .OrderByDescending(b => b.Id)
                    .Take(4)
                    .ToList();

                if (relatedBooks.Count < 4)
                {
                    var need = 4 - relatedBooks.Count;

                    var randomBooks = allBooks
                        .Where(b => b.GenreId != genreId &&
                                    !relatedBooks.Select(x => x.Id).Contains(b.Id))
                        .OrderBy(b => Guid.NewGuid())
                        .Take(need)
                        .ToList();

                    relatedBooks.AddRange(randomBooks);
                }

                return Ok(relatedBooks);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

    }
}