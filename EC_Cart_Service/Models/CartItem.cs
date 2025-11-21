namespace EC_Cart_Service.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public int ProductId { get; set; }

        public string NomProduit { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public int Quantite { get; set; }

        public DateTime DateAjout { get; set; } = DateTime.UtcNow;
    }
}
