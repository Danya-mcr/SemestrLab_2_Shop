using Microsoft.AspNetCore.Mvc;
using SemestrLab2_CSHARP.Models;
using System.Collections.Generic;
using System.Linq;

namespace MvcMusicStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly MusicStoreEntities storeDB;

        public HomeController(MusicStoreEntities sdb)
        {
            storeDB = sdb;
        }
        public ActionResult Index()
        {
            var albums = GetTopSellingAlbums(5);

            return View(albums);
        }
        private List<Album> GetTopSellingAlbums(int count)
        {
            return storeDB.Albums
                .OrderByDescending(a => a.OrderDetails.Count())
                .Take(count)
                .ToList();
        }
    }
}