using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using BookShop.Models;
using BookShop.Models.DTOs;

namespace BookShop.Controllers
{
    public class BookController : Controller
    {
        private readonly BookShopDbContext db = new BookShopDbContext();
        private string GetCoverImage(BookDto bookDto, int id)
        {
            string coverImageUrl;
            if (bookDto.ImageFile != null)
            {
                string fileName = Path.GetFileNameWithoutExtension(bookDto.ImageFile.FileName);
                string extension = Path.GetExtension(bookDto.ImageFile.FileName);
                fileName = $"{fileName}{DateTime.Now.ToString("ddMMyyyyHHmmssfff")}{extension}";
                coverImageUrl = $"~/Images/CoverImages/{fileName}";
                fileName = Path.Combine(Server.MapPath("~/Images/CoverImages/"), fileName);
                bookDto.ImageFile.SaveAs(fileName);
            }
            else
            {
                Book book = db.books.Find(id);
                if (book == null)
                {
                    coverImageUrl = "~/Images/no-image.jpg";
                }
                else
                {
                    coverImageUrl = book.CoverImageUrl;
                }
            }
            return coverImageUrl;
        }

        private void RemoveCoverImage(BookDto bookDto, int id)
        {
            Book book = db.books.Find(id);
            if (bookDto.ImageFile != null && bookDto.ImageFile.ContentLength > 0)
            {
                string oldImagePath = Server.MapPath(book.CoverImageUrl);
                bool isDefaultImage = book.CoverImageUrl.Contains("no-image");
                if (!isDefaultImage && System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }
        }

        /* View Hien Thi Danh Sach Sach */
        public ActionResult Index()
        {
            List<Book> books = db.books.OrderByDescending(row => row.CreatedAt).ToList();
            return View(books);
        }

        /* View Tao Sach Moi */
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(BookDto bookDto)
        {
            if (ModelState.IsValid)
            {
                string coverImageUrl = GetCoverImage(bookDto, -1);
                Book book = new Book()
                {
                    Name = bookDto.Name,
                    Price = bookDto.Price,
                    Description = bookDto.Description,
                    CoverImageUrl = coverImageUrl,
                    PublicationDate = bookDto.PublicationDate ?? DateTime.Now,
                    CreatedAt = DateTime.Now
                };

                db.books.Add(book);
                db.SaveChanges();
                ModelState.Clear();
                return RedirectToAction("Index");
            }
            return View();
        }

        /* View Cap Nhat Thong Tin Sach */
        public ActionResult Update(int id = -1)
        {
            Book book = db.books.Find(id);
            if (book == null)
            {
                return RedirectToAction("Index");
            }

            BookDto bookDto = new BookDto()
            {
                Name = book.Name,
                Price = book.Price,
                Description = book.Description,
                Day = book.PublicationDate.Day,
                Month = book.PublicationDate.Month,
                Year = book.PublicationDate.Year,
            };

            ViewBag.BookId = book.Id;
            ViewBag.CoverImageUrl = book.CoverImageUrl;
            ViewBag.CreatedAt = book.CreatedAt.ToString("dd-MM-yyyy");
            return View(bookDto);
        }

        [HttpPost]
        public ActionResult Update(BookDto bookDto, int id = -1)
        {
            Book book = db.books.Find(id);
            if (book == null)
            {
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.BookId = book.Id;
                ViewBag.CoverImageUrl = book.CoverImageUrl;
                ViewBag.CreatedAt = book.CreatedAt.ToString("dd-MM-yyyy");
                return View(bookDto);
            }

            RemoveCoverImage(bookDto, id);
            string coverImageUrl = GetCoverImage(bookDto, id);

            book.Name = bookDto.Name;
            book.Price = bookDto.Price;
            book.Description = bookDto.Description;
            book.CoverImageUrl = coverImageUrl;
            book.PublicationDate = bookDto.PublicationDate ?? DateTime.Now;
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
        public ActionResult DeleteBook(int id = -1)
        {
            Book book = db.books.Find(id);
            if (book != null)
            {
                db.books.Remove(book);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}