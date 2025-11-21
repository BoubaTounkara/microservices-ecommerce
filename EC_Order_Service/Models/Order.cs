using System.ComponentModel.DataAnnotations;

namespace EC_Order_Service.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }
        public DateTime DateCommande { get; set; } = DateTime.UtcNow;
        public decimal Total { get; set; }

        public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
