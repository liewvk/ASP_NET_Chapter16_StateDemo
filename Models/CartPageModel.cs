namespace StateDemo.Models;

public record Product(int Id, string Name, decimal Price);

public record CartLine(Product Product, int Quantity)
{
    public decimal Subtotal => Product.Price * Quantity;
}

public class CartPageModel
{
    public List<Product> Products { get; set; } = new();
    public List<CartLine> Lines { get; set; } = new();
    public decimal Total => Lines.Sum(x => x.Subtotal);
}
