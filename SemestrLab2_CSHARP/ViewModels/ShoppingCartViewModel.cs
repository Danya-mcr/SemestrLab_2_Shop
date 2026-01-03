using SemestrLab2_CSHARP.Models;

namespace SemestrLab2_CSHARP.ViewModels
{
    public class ShoppingCartViewModel
    {
        public List<Cart> CartItems { get; set; }
        public decimal CartTotal { get; set; }
    }
}
