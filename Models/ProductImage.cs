namespace Winter__MVC.Models
{
    public class ProductImage : BaseModel
    {
        public int ProductId { get; set; }
        public Product product { get; set; }
        public string ImageURL { get; set; }
    }
}
