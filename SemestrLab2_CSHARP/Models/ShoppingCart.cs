using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SemestrLab2_CSHARP.Models
{
    public class ShoppingCart
    {
        private readonly MusicStoreEntities _storeDb;

        private ShoppingCart(MusicStoreEntities context)
        {
            _storeDb = context;
        }

        public string ShoppingCartId { get; private set; } = default!;
        public const string CartSessionKey = "CartId";

        public static ShoppingCart GetCart(HttpContext context)
        {
            var db = context.RequestServices.GetRequiredService<MusicStoreEntities>();

            var cart = new ShoppingCart(db)
            {
                ShoppingCartId = GetCartId(context)
            };

            return cart;
        }

        public void AddToCart(Album album)
        {
            var cartItem = _storeDb.Carts
                .SingleOrDefault(c => c.CartId == ShoppingCartId &&
                                      c.AlbumId == album.AlbumId);

            if (cartItem == null)
            {
                cartItem = new Cart
                {
                    AlbumId = album.AlbumId,
                    CartId = ShoppingCartId,
                    Count = 1,
                    DateCreated = DateTime.UtcNow
                };
                _storeDb.Carts.Add(cartItem);
            }
            else
            {
                cartItem.Count++;
            }

            _storeDb.SaveChanges();
        }

        public int RemoveFromCart(int recordId)
        {
            var cartItem = _storeDb.Carts
                .SingleOrDefault(c => c.CartId == ShoppingCartId &&
                                      c.RecordId == recordId);

            var itemCount = 0;

            if (cartItem != null)
            {
                if (cartItem.Count > 1)
                {
                    cartItem.Count--;
                    itemCount = cartItem.Count;
                }
                else
                {
                    _storeDb.Carts.Remove(cartItem);
                }

                _storeDb.SaveChanges();
            }

            return itemCount;
        }

        public void EmptyCart()
        {
            var cartItems = _storeDb.Carts
                .Where(c => c.CartId == ShoppingCartId)
                .ToList();

            _storeDb.Carts.RemoveRange(cartItems);
            _storeDb.SaveChanges();
        }

        public List<Cart> GetCartItems()
        {
            return _storeDb.Carts
                .Include(c => c.Album)   
                .Where(cart => cart.CartId == ShoppingCartId)
                .ToList();
        }

        public int GetCount()
        {
            int? count = _storeDb.Carts
                .Where(c => c.CartId == ShoppingCartId)
                .Select(c => (int?)c.Count)
                .Sum();

            return count ?? 0;
        }

        public decimal GetTotal()
        {
            decimal? total = _storeDb.Carts
                .Where(c => c.CartId == ShoppingCartId)
                .Select(c => (int?)c.Count * c.Album.Price)
                .Sum();

            return total ?? decimal.Zero;
        }

        public int CreateOrder(Order order)
        {
            decimal orderTotal = 0m;

            var cartItems = GetCartItems();

            foreach (var item in cartItems)
            {
                var orderDetail = new OrderDetail
                {
                    AlbumId = item.AlbumId,
                    OrderId = order.OrderId,
                    UnitPrice = item.Album.Price,
                    Quantity = item.Count
                };

                orderTotal += item.Count * item.Album.Price;

                _storeDb.OrderDetails.Add(orderDetail);
            }

            order.Total = orderTotal;

            _storeDb.SaveChanges();
            EmptyCart();

            return order.OrderId;
        }

        public void MigrateCart(string userName)
        {
            var shoppingCart = _storeDb.Carts
                .Where(c => c.CartId == ShoppingCartId);

            foreach (var item in shoppingCart)
            {
                item.CartId = userName;
            }

            _storeDb.SaveChanges();
        }

        private static string GetCartId(HttpContext context)
        {
            var session = context.Session;
            var cartId = session.GetString(CartSessionKey);

            if (string.IsNullOrWhiteSpace(cartId))
            {
                if (!string.IsNullOrWhiteSpace(context.User.Identity?.Name))
                {
                    cartId = context.User.Identity!.Name!;
                }
                else
                {
                    cartId = Guid.NewGuid().ToString();
                }

                session.SetString(CartSessionKey, cartId);
            }

            return cartId;
        }
    }
}