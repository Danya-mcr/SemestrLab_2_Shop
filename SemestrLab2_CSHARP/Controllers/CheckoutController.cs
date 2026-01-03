using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SemestrLab2_CSHARP.Models;

namespace MvcMusicStore.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly MusicStoreEntities _context;
    const string PromoCode = "FREE";

    public CheckoutController(MusicStoreEntities context)
    {
        _context = context;
    }

    public IActionResult AddressAndPayment()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddressAndPayment(IFormCollection values)
    {
        var order = new Order();
        await TryUpdateModelAsync(order);

        try
        {
            if (string.Equals(values["PromoCode"], PromoCode,
                    StringComparison.OrdinalIgnoreCase) == false)
            {
                return View(order);
            }
            else
            {
                order.Username = User.Identity.Name;
                order.OrderDate = DateTime.UtcNow;

                _context.Orders.Add(order);
                _context.SaveChanges();

                var cart = ShoppingCart.GetCart(this.HttpContext);
                cart.CreateOrder(order);

                return RedirectToAction("Complete",
                    new { id = order.OrderId });
            }
        }
        catch
        {
            return View(order);
        }
    }

    public IActionResult Complete(int id)
    {
        bool isValid = _context.Orders.Any(
            o => o.OrderId == id &&
                 o.Username == User.Identity.Name);

        if (isValid)
        {
            return View(id);
        }
        else
        {
            return View("Error");
        }
    }
}