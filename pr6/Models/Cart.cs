using System;
using System.Collections.Generic;

namespace ShopApp.Models
{
    public class Cart
    {
        public int CartId { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public List<CartItem> CartItems { get; set; } = new();
    }
}