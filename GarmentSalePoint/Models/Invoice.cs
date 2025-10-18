using System.ComponentModel.DataAnnotations.Schema;

namespace GarmentSalePoint.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }

        public List<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
    }
    public class InvoiceItem
    {
        public int Id { get; set; }

        public int InvoiceId { get; set; }
        [ForeignKey("InvoiceId")]
        public Invoice Invoice { get; set; }

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        [NotMapped]
        public decimal SubTotal => Price * Quantity;
    }
}
