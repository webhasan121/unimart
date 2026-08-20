namespace Unimart.Models;

public class ProductAttributeSelection
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int ProductAttributeId { get; set; }
    public ProductAttribute ProductAttribute { get; set; } = null!;
    public int ProductAttributeValueId { get; set; }
    public ProductAttributeValue ProductAttributeValue { get; set; } = null!;
}
