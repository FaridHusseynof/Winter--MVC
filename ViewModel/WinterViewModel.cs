using Winter__MVC.Models;

namespace Winter__MVC.ViewModel
{
    public class WinterViewModel
    {
        public List<Product> Products { get; set; }
        public List<Category> Categories { get; set; }
        public Summary Summary { get; set; }
    }
}
