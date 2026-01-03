using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions.Infrastructure;
using SemestrLab2_CSHARP.Models;
using System.Data.Entity;
using System.Diagnostics;
using System.Web;


namespace SemestrLab2_CSHARP.Controllers
{
    public class StoreController : Controller
    {
        MusicStoreEntities storeDb;

        public StoreController(MusicStoreEntities sdb)
        {
            storeDb = sdb;
        }

        public ActionResult Index()
        {
            var genres = storeDb.Genres.ToList();
            return View(genres);
        }
        public ActionResult Details(int id)
        {
            var album = storeDb.Albums.Find(id);
            album.Artist = storeDb.Artists.Find(album.ArtistId);
            album.Genre = storeDb.Genres.Find(album.GenreId);
            return View(album);
        }

        public ActionResult Browse(string genre)
        {
            var genreModel = storeDb.Genres.FirstOrDefault(g => g.Name == genre);
            var albums = storeDb.Albums.Where(a => a.GenreId == genreModel.GenreId).ToList();
            genreModel.Albums = albums;
            return View(genreModel);
        }

        public ActionResult GenreMenu()
        {
            var genres = storeDb.Genres.ToList();
            return PartialView(genres);
        }

    }   

}
