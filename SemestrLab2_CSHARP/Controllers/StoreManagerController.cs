using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SemestrLab2_CSHARP.Models;

namespace SemestrLab2_CSHARP.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class StoreManagerController : Controller
    {
        private readonly MusicStoreEntities _db;

        public StoreManagerController(MusicStoreEntities db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var albums = _db.Albums
                .Include(a => a.Genre)
                .Include(a => a.Artist)
                .ToList();

            return View(albums);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Genres = _db.Genres.ToList();
            ViewBag.Artists = _db.Artists.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Album album)
        {
            if (ModelState.IsValid)
            {
                _db.Albums.Add(album);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Genres = _db.Genres.ToList();
            ViewBag.Artists = _db.Artists.ToList();
            return View(album);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var album = _db.Albums.Find(id);
            if (album == null) return NotFound();

            ViewBag.Genres = _db.Genres.ToList();
            ViewBag.Artists = _db.Artists.ToList();
            return View(album);
        }

        [HttpPost]
        public IActionResult Edit(Album album)
        {
            if (ModelState.IsValid)
            {
                _db.Entry(album).State = EntityState.Modified;
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Genres = _db.Genres.ToList();
            ViewBag.Artists = _db.Artists.ToList();
            return View(album);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var album = _db.Albums.Find(id);
            if (album != null)
            {
                _db.Albums.Remove(album);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}