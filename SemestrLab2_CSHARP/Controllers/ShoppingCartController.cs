using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SemestrLab2_CSHARP.Models;
using SemestrLab2_CSHARP.ViewModels;

namespace MvcMusicStore.Controllers
{
    public class ShoppingCartController : Controller
    {
        private readonly MusicStoreEntities _context;

        public ShoppingCartController(MusicStoreEntities context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cart = ShoppingCart.GetCart(HttpContext);

            var viewModel = new ShoppingCartViewModel
            {
                CartItems = cart.GetCartItems(),
                CartTotal = cart.GetTotal()
            };

            return View(viewModel);
        }

        public IActionResult AddToCart(int id)
        {
            var album = _context.Albums
                .Single(a => a.AlbumId == id);

            var cart = ShoppingCart.GetCart(HttpContext);
            cart.AddToCart(album);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int id)
        {
            var cart = ShoppingCart.GetCart(HttpContext);

            var item = _context.Carts
                .Include(c => c.Album)
                .Single(c => c.RecordId == id);

            var albumName = item.Album.Title;

            int itemCount = cart.RemoveFromCart(id);

            var results = new ShoppingCartRemoveViewModel
            {
                Message = $"{albumName} has been removed from your shopping cart.",
                CartTotal = cart.GetTotal(),
                CartCount = cart.GetCount(),
                ItemCount = itemCount,
                DeleteId = id
            };

            return Json(results);
        }

        public IActionResult CartSummary()
        {
            var cart = ShoppingCart.GetCart(HttpContext);
            ViewData["CartCount"] = cart.GetCount();

            return PartialView("CartSummary");
        }
    }
}