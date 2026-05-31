namespace ClotchingStoreApp.Models;

public class Clothing
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
    public int BrandId { get; set; }
    public string BrandName { get; set; } = "";
    public decimal Price { get; set; }
    public string? Size { get; set; }
    public int Quantity { get; set; }
    public string? Description { get; set; }
}