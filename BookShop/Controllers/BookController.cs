using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Generator;
using System.Web.Services.Description;
using BookShop.Models;
using BookShop.Models.CustomBinder;
using BookShop.Models.DTOs;
using BookShop.Models.ViewModels;
using System.Data.Entity;

namespace BookShop.Controllers
{
    [RoutePrefix("Admin/Book")]
    [Authorize(Roles = "Admin")]
    public class BookController : Controller
    {
        private readonly BookShopDbContext db = new BookShopDbContext();

        public void RemoveCoverImage(string url)
        {
            string oldImagePath = Server.MapPath(url);
            bool isDefaultImage = url.Contains("no-image");
            if (!isDefaultImage && System.IO.File.Exists(oldImagePath))
            {
                System.IO.File.Delete(oldImagePath);
            }
        }

        private void RemoveBookAuthors(int bookId)
        {
            var existingAuthors = db.bookAuthors.Where(ba => ba.BookId == bookId).ToList();
            foreach (var bookAuthor in existingAuthors)
            {
                db.bookAuthors.Remove(bookAuthor);
            }
        }

        private void SaveBookAuthors(Book book, List<int> authorIds)
        {
            if (authorIds != null && authorIds.Any())
            {
                foreach (int authorId in authorIds)
                {
                    var bookAuthor = new BookAuthor
                    {
                        BookId = book.Id,
                        AuthorId = authorId
                    };
                    db.bookAuthors.Add(bookAuthor);
                }
            }
        }

        [Route("")]
        public ActionResult Index(
            string searchTerm = "",
            string sortBy = "date_new",
            int genreId = 0,
            int page = 1,
            int pageSize = 8
        )
        {
            var query = db.books.Where(r => r.IsDeleted == false);

            // Search
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();
                query = query.Where(b => b.Name.ToLower().Contains(searchTerm));
            }

            // Filter by Genre
            if (genreId > 0)
            {
                query = query.Where(b => b.GenreId == genreId);
            }

            // Sorting
            switch (sortBy)
            {
                case "name": query = query.OrderBy(b => b.Name); break;
                case "price_asc": query = query.OrderBy(b => b.Price); break;
                case "price_desc": query = query.OrderByDescending(b => b.Price); break;
                case "date_old": query = query.OrderBy(b => b.CreatedAt); break;
                default: query = query.OrderByDescending(b => b.CreatedAt); break;
            }

            // Pagination
            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            page = Math.Max(1, Math.Min(page, totalPages == 0 ? 1 : totalPages));

            var books = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var viewModel = new BookIndex
            {
                Books = books,
                CurrentPage = page,
                TotalPages = totalPages,
                PageSize = pageSize,
                TotalItems = totalItems,
                SearchTerm = searchTerm,
                SortBy = sortBy
            };

            // Pass filter states
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SortBy = sortBy;
            ViewBag.PageSize = pageSize;
            ViewBag.GenreId = genreId;
            ViewBag.Genres = db.genres.ToList();

            return View(viewModel);
        }

        private ActionResult PendingBooks(Book book, List<int> authorIds)
        {
            List<Book> books = Session["PendingBooks"] as List<Book>;
            Dictionary<int, List<int>> pendingAuthors = Session["PendingAuthors"] as Dictionary<int, List<int>>;
            if (pendingAuthors == null)
            {
                pendingAuthors = new Dictionary<int, List<int>>();
            }

            int bookIndex = books.Count;
            pendingAuthors[bookIndex] = authorIds ?? new List<int>();
            Session["PendingAuthors"] = pendingAuthors;

            books.Add(book);
            return PartialView("_PendingBooks", books);
        }

        [Route("Create")]
        public ActionResult Create()
        {
            List<Book> pendingBooks = Session["PendingBooks"] as List<Book>;
            if (pendingBooks != null)
            {
                foreach (Book pendingBook in pendingBooks)
                {
                    RemoveCoverImage(pendingBook.CoverImageUrl);
                }
            }
            Session["PendingBooks"] = new List<Book>();
            Session["PendingAuthors"] = new Dictionary<int, List<int>>();

            ViewBag.Genres = new SelectList(db.genres.ToList(), "Id", "Name");
            ViewBag.Authors = db.authors.ToList();
            return View();
        }

        [HttpPost]
        [Route("Create")]
        public ActionResult Create([ModelBinder(typeof(BinderBook))] Book book, List<int> AuthorIds)
        {
            List<string> errors = new List<string>();

            bool isInvalid =
                AuthorIds == null || !AuthorIds.Any()
                || !AuthorIds.All(id => db.authors.Any(a => a.Id == id))
                || string.IsNullOrWhiteSpace(book.Name)
                || book.Price <= 0
                || book.CoverImageUrl == null
                || book.GenreId <= 0
                || book.PublicationDate == null;

            if (isInvalid)
            {
                Response.StatusCode = 400;
                return Json(new { message = "Thông tin sách không hợp lệ!" });
            }

            ModelState.Clear();
            return PendingBooks(book, AuthorIds);
        }

        [HttpPost]
        public ActionResult RemoveFromPending(int id = -1)
        {
            List<Book> books = Session["PendingBooks"] as List<Book>;
            Dictionary<int, List<int>> pendingAuthors = Session["PendingAuthors"] as Dictionary<int, List<int>>;

            if (id <= -1 || id >= books.Count)
            {
                return RedirectToAction("Index");
            }

            RemoveCoverImage(books[id].CoverImageUrl);
            books.RemoveAt(id);

            var newPendingAuthors = new Dictionary<int, List<int>>();
            foreach (var kvp in pendingAuthors)
            {
                if (kvp.Key < id)
                {
                    newPendingAuthors[kvp.Key] = kvp.Value;
                }
                else if (kvp.Key > id)
                {
                    newPendingAuthors[kvp.Key - 1] = kvp.Value;
                }
            }
            Session["PendingAuthors"] = newPendingAuthors;

            return PartialView("_PendingBooks", books);
        }

        public ActionResult SaveAllBooks()
        {
            List<Book> books = Session["PendingBooks"] as List<Book>;
            Dictionary<int, List<int>> pendingAuthors = Session["PendingAuthors"] as Dictionary<int, List<int>>;

            if (books == null || books.Count == 0)
            {
                return RedirectToAction("Index");
            }

            for (int i = 0; i < books.Count; i++)
            {
                Book book = books[i];
                db.books.Add(book);
                db.SaveChanges();
                if (pendingAuthors != null && pendingAuthors.ContainsKey(i))
                {
                    SaveBookAuthors(book, pendingAuthors[i]);
                }
            }

            db.SaveChanges();
            Session["PendingBooks"] = new List<Book>();
            Session["PendingAuthors"] = new Dictionary<int, List<int>>();

            return RedirectToAction("Index");
        }

        [Route("Update/{id:int}")]
        public ActionResult Update(int id = -1)
        {
            Book book = db.books.Find(id);
            if (book == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.GenreList = new SelectList(db.genres, "Id", "Name", book.GenreId);
            ViewBag.Authors = db.authors.ToList();

            var currentAuthorIds = db.bookAuthors
                .Where(ba => ba.BookId == id)
                .Select(ba => ba.AuthorId)
                .ToList();
            ViewBag.CurrentAuthorIds = currentAuthorIds;

            return View(book);
        }

        [HttpPost]
        [Route("Update/{id:int}")]
        public ActionResult Update([ModelBinder(typeof(BinderBook))] Book newBook, List<int> AuthorIds, int id = -1)
        {
            Book oldBook = db.books.Find(id);
            if (oldBook == null)
            {
                return RedirectToAction("Index");
            }

            if (AuthorIds == null || !AuthorIds.Any())
            {
                ModelState.AddModelError("", "Vui lòng chọn ít nhất một tác giả");
            }

            if (newBook.PublicationDate == null)
            {
                ModelState.AddModelError("PublicationDate", "Ngày xuất bản không hợp lệ");
            }

            if (newBook.CoverImageUrl == null)
            {
                ModelState.AddModelError("CoverImageUrl", "Ảnh bìa không hợp lệ");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.GenreList = new SelectList(db.genres, "Id", "Name", oldBook.GenreId);
                ViewBag.Authors = db.authors.ToList();

                var currentAuthorIds = db.bookAuthors
                    .Where(ba => ba.BookId == id)
                    .Select(ba => ba.AuthorId)
                    .ToList();
                ViewBag.CurrentAuthorIds = currentAuthorIds;

                return View(oldBook);
            }

            if (newBook.CoverImageUrl != oldBook.CoverImageUrl)
            {
                RemoveCoverImage(oldBook.CoverImageUrl);
            }

            oldBook.Name = newBook.Name;
            oldBook.Price = newBook.Price;
            oldBook.Description = newBook.Description;
            oldBook.CoverImageUrl = newBook.CoverImageUrl;
            oldBook.GenreId = newBook.GenreId;
            oldBook.PublicationDate = newBook.PublicationDate;

            RemoveBookAuthors(id);
            db.SaveChanges();
            SaveBookAuthors(oldBook, AuthorIds);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        [Route("Delete/{id:int}")]
        public ActionResult Delete(int id = -1)
        {
            Book book = db.books.Find(id);
            if (book == null)
            {
                return RedirectToAction("Index");
            }
            return View(book);
        }

        [HttpPost]
        public ActionResult SoftDelete(int id = -1)
        {
            Book book = db.books.Find(id);
            if (book != null)
            {
                book.IsDeleted = true;
                book.DeletedAt = DateTime.Now;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [Route("Trash")]
        public ActionResult Trash()
        {
            List<Book> books = db.books.Where(r => r.IsDeleted == true).ToList();
            return View(books);
        }

        public ActionResult Restore(int id)
        {
            Book book = db.books.Find(id);
            if (book != null)
            {
                book.IsDeleted = false;
                book.DeletedAt = null;
            }
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult HardDelete(int id)
        {
            var book = db.books.Find(id);
            if (book == null) return RedirectToAction("Index");

            RemoveCoverImage(book.CoverImageUrl);
            db.books.Remove(book);
            db.SaveChanges();

            return RedirectToAction("Trash");
        }

        [Route("Detail/{id:int}")]
        public ActionResult Detail(int id = 0)
        {
            Book book = db.books.Where(r => r.Id == id).FirstOrDefault();
            if (book == null)
            {
                return RedirectToAction("Index");
            }
            return View(book);
        }

        [Route("StockManagement")]
        public ActionResult StockManagement(
            string searchTerm = "",
            int genreId = 0,
            string stockFilter = "all",
            int page = 1,
            int pageSize = 10
        )
        {
            var query = db.books.Where(r => r.IsDeleted == false);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();
                query = query.Where(b => b.Name.ToLower().Contains(searchTerm));
            }

            if (genreId > 0)
            {
                query = query.Where(b => b.GenreId == genreId);
            }

            switch (stockFilter)
            {
                case "out_of_stock":
                    query = query.Where(b => b.Stock == 0);
                    break;
                case "low_stock":
                    query = query.Where(b => b.Stock > 0 && b.Stock <= 5);
                    break;
                case "in_stock":
                    query = query.Where(b => b.Stock > 5);
                    break;
                default: // all
                    break;
            }

            query = query.OrderBy(b => b.Name);

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            page = Math.Max(1, Math.Min(page, totalPages == 0 ? 1 : totalPages));

            var books = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var viewModel = new BookIndex
            {
                Books = books,
                CurrentPage = page,
                TotalPages = totalPages,
                PageSize = pageSize,
                TotalItems = totalItems,
                SearchTerm = searchTerm
            };

            ViewBag.SearchTerm = searchTerm;
            ViewBag.GenreId = genreId;
            ViewBag.StockFilter = stockFilter;
            ViewBag.PageSize = pageSize;
            ViewBag.Genres = db.genres.ToList();

            return View(viewModel);
        }

        [Route("UpdateStock/{id:int}")]
        public ActionResult UpdateStock(int id = -1)
        {
            Book book = db.books.Find(id);
            if (book == null || book.IsDeleted)
            {
                TempData["ErrorMessage"] = "Không tìm thấy sách!";
                return RedirectToAction("StockManagement");
            }

            return View(book);
        }

        [HttpPost]
        [Route("UpdateStock/{id:int}")]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStock(int id, int newStock, string action = "set")
        {
            Book book = db.books.Find(id);
            if (book == null || book.IsDeleted)
            {
                TempData["ErrorMessage"] = "Không tìm thấy sách!";
                return RedirectToAction("StockManagement");
            }

            if (newStock < 0)
            {
                TempData["ErrorMessage"] = "Số lượng không hợp lệ!";
                return View(book);
            }

            switch (action)
            {
                case "add":
                    book.Stock += newStock;
                    break;
                case "subtract":
                    if (book.Stock >= newStock)
                    {
                        book.Stock -= newStock;
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Số lượng trừ vượt quá tồn kho hiện tại!";
                        return View(book);
                    }
                    break;
                default:
                    TempData["ErrorMessage"] = "Hành động không hợp lệ!";
                    return View(book);
            }

            try
            {
                db.SaveChanges();
                TempData["SuccessMessage"] = "Cập nhật tồn kho thành công!";
                return RedirectToAction("StockManagement");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra: " + ex.Message;
                return View(book);
            }
        }
    }
}