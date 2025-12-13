using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BookShop.Models.DTOs;
using BookShop.Models;

namespace BookShop.Controllers
{
    [RoutePrefix("Admin/Genre")]
    [Authorize(Roles = "Admin")]
    public class GenreController : Controller
    {
        private readonly BookShopDbContext db = new BookShopDbContext();
        // GET: Genre
        [Route("")]
        public ActionResult Index()
        {
            List<Genre> genres = db.genres.ToList();
            return View(genres);
        }

        [Route("Create")]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Route("Create")]
        public ActionResult Create(GenreDto genreDto)
        {
            List <Genre> genres = db.genres.ToList();
            Genre genreDb = genres.Where(r => r.Name == genreDto.Name).FirstOrDefault();

            if (genreDb != null)
            {
                ModelState.AddModelError("Name", "Thể loại đã tồn tại");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.CreateStatus = false;
                return View();
            }
            Genre genre = new Genre();
            genre.Name = genreDto.Name.ToLower();
            genre.Description = genreDto.Description;
            db.genres.Add(genre);
            db.SaveChanges();
            ViewBag.CreateStatus = true;
            return View();
        }

        [Route("Update/{id:int}")]        
        public ActionResult Update(int id = 0)
        {
            Genre genre = db.genres.Where(r => r.Id == id).FirstOrDefault();
            if (genre == null)
            {
                return RedirectToAction("Index");
            }
            return View(genre);
        }

        [HttpPost]
        [Route("Update/{id:int}")]
        public ActionResult Update(Genre newGenre, int id = 0)
        {
            Genre currentGenre = db.genres.Where(r => r.Id == id).FirstOrDefault();
            if (!ModelState.IsValid || currentGenre == null)
            {
                return View(newGenre);
            }
            currentGenre.Name = newGenre.Name;
            currentGenre.Description = newGenre.Description;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [Route("Delete/{id:int}")]
        public ActionResult Delete(int id = 0)
        {
            Genre genre = db.genres.Where(r => r.Id == id).FirstOrDefault();
            if (genre == null)
            {
                return RedirectToAction("Index");
            }
            return View(genre);
        }

        [HttpPost]
        [Route("Delete/{id:int}")]
        public ActionResult Delete(Genre genre)
        {
            Genre genreDb = db.genres.Where(r => r.Id == genre.Id).FirstOrDefault();
            db.genres.Remove(genreDb);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}