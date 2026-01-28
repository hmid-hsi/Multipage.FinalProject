using System.ComponentModel.DataAnnotations.Schema;

namespace Multipage.MVC.Models.DomainModels.ProductAggregate
{
    public class Product
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public int? UnitPrice { get; set; }
        public int? Quantity { get; set; }
        public int? Price { get { return UnitPrice * Quantity; } }
    }
}
