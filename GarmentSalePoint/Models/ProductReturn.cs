using System.ComponentModel.DataAnnotations.Schema;

namespace GarmentSalePoint.Models
{
    public class ProductReturn
    {
        public int Id { get; set; }
        public int InvoiceItemId { get; set; }  // Link to sold item
        public int ReturnQuantity { get; set; }
        public decimal ReturnPrice { get; set; }
        public DateTime ReturnDate { get; set; } = DateTime.Now;
        public string? Reason { get; set; }

        [NotMapped]
        public decimal SubTotal => ReturnPrice * ReturnQuantity;

        [ForeignKey("InvoiceItemId")]
        public virtual InvoiceItem? InvoiceItem { get; set; }
    }
}
