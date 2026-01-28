namespace Multipage.MVC.ApplicationServices.Dtos
{
    public class PostProductDto
    {
        public string? Title { get; set; }
        public int? UnitPrice { get; set; }
        public int? Quantity { get; set; }
        public int? Price { get { return UnitPrice * Quantity; } }
    }
}
