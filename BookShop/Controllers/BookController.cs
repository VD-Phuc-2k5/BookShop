using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Generator;
using System.Web.Services.Description;
using BookShop.Models;
using BookShop.Models.CustomBinder;
using BookShop.Models.DTOs;

namespace BookShop.Controllers
{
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

        public ActionResult Index()
        {
            List<Book> books = db.books.Where(r => r.IsDeleted == false)
                                 .OrderByDescending(row => row.CreatedAt).ToList();
            return View(books);
        }

        private ActionResult PendingBooks(Book book)
        {
            List<Book> books = Session["PendingBooks"] as List<Book>;
            books.Add(book);
            return PartialView("_PendingBooks", books);
        }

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
            return View();
        }

        [HttpPost]
        public ActionResult Create([ModelBinder(typeof(BinderBook))] Book book)
        {
            if (!ModelState.IsValid || book.PublicationDate == null || book.CoverImageUrl == null)
            {
                Response.StatusCode = 400;
                return Json(new { message =  "Thông tin cung cấp không hợp lệ!" });
            }
            ModelState.Clear();
            return PendingBooks(book);
        }

        [HttpPost]
        public ActionResult RemoveFromPending(int id = -1)
        {
            List<Book> books = Session["PendingBooks"] as List<Book>;
            if (id <= -1 || id >= books.Count)
            {
                return RedirectToAction("Index");
            }
            RemoveCoverImage(books[id].CoverImageUrl);
            books.RemoveAt(id);
            return PartialView("_PendingBooks", books);
        }

        public ActionResult SaveAllBooks()
        {
            List<Book> books = Session["PendingBooks"] as List<Book>;
            foreach (Book book in books)
            {
                db.books.Add(book);
            }
            db.SaveChanges();
            Session["PendingBooks"] = new List<Book>();
            return RedirectToAction("Index");
        }

        public ActionResult Update(int id = -1)
        {
            Book book = db.books.Find(id);
            if (book == null)
            {
                return RedirectToAction("Index");
            }
            return View(book);
        }

        [HttpPost]
        public ActionResult Update([ModelBinder(typeof(BinderBook))] Book newBook, int id = -1)
        {
            Book oldBook = db.books.Find(id);
            if (oldBook == null)
            {
                return RedirectToAction("Index");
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
                return View(oldBook);
            }

            RemoveCoverImage(oldBook.CoverImageUrl);

            oldBook.Name = newBook.Name;
            oldBook.Price = newBook.Price;
            oldBook.Description = newBook.Description;
            oldBook.CoverImageUrl = newBook.CoverImageUrl;
            oldBook.PublicationDate = newBook.PublicationDate;
            db.SaveChanges();

            return RedirectToAction("Index");
        }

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
    }
}