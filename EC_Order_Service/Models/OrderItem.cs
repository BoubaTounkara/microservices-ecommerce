namespace EC_Order_Service.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public string NomProduit { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public int Quantite { get; set; }

        public int OrderId { get; set; }
    }
}
