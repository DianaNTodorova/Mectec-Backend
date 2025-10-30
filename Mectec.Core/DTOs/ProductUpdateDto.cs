namespace Mectec.Core.DTOs
{
    public class ProductUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string ArticleNumber { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int Stock { get; set; }
    }
}

