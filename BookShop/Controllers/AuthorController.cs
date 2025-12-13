using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BookShop.Models.DTOs;
using BookShop.Models;

namespace BookShop.Controllers
{
    [RoutePrefix("Admin/Author")]
    [Authorize(Roles = "Admin")]
    public class AuthorController : Controller
    {
        private readonly BookShopDbContext db = new BookShopDbContext();
        // GET: Author
        [Route("")]
        public ActionResult Index()
        {
            List<Author> authors = db.authors.ToList();
            return View(authors);
        }

        [Route("Create")]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Route("Create")]
        public ActionResult Create(AuthorDto authorDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CreateStatus = false;
                return View();
            }
            Author author = new Author();
            author.Name = authorDto.Name;
            author.Bio = authorDto.Bio;
            db.authors.Add(author);
            db.SaveChanges();
            ViewBag.CreateStatus = true;
            return View();
        }

        [Route("Update/{id:int}")]
        public ActionResult Update(int id = 0)
        {
            Author author = db.authors.Where(r => r.Id == id).FirstOrDefault();
            if (author == null)
            {
                return RedirectToAction("Index");
            }
            return View(author);
        }

        [HttpPost]
        [Route("Update/{id:int}")]
        public ActionResult Update(Author newAuthor, int id = 0)
        {
            Author currentAuthor = db.authors.Where(r => r.Id == id).FirstOrDefault();
            if (!ModelState.IsValid || currentAuthor == null)
            {
                return View(newAuthor);
            }
            currentAuthor.Name = newAuthor.Name;
            currentAuthor.Bio = newAuthor.Bio;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [Route("Delete/{id:int}")]
        public ActionResult Delete(int id = 0)
        {
            Author author = db.authors.Where(r => r.Id == id).FirstOrDefault();
            if (author == null)
            {
                return RedirectToAction("Index");
            }
            return View(author);
        }

        [HttpPost]
        [Route("Delete/{id:int}")]
        public ActionResult Delete(Author author)
        {
            Author authorDb = db.authors.Where(r => r.Id == author.Id).FirstOrDefault();
            db.authors.Remove(authorDb);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}