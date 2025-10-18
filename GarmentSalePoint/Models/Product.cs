using System.ComponentModel.DataAnnotations;

namespace GarmentSalePoint.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required] public string Name { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }

        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        public int StockQty { get; set; }
        public string Type { get; set; }
       
    }
}
