using System;

namespace API.Entities;

public class Basket
{
    public int Id { get; set; }
    public required string BasketId { get; set; }

    public List<BasketItem> Items { get; set; } = [];

    public void RemoveItem(int productId, int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("Quanitity should be greater than zero", nameof(quantity));

        var item = FindItem(productId);
        if (item == null) return;

        item.Quantity -= quantity;
        if (item.Quantity <= 0) Items.Remove(item);
    }
    public void AddItem(Product product, int quanitity)
    {
        if (product == null) ArgumentNullException.ThrowIfNull(product);
        if (quanitity <= 0) throw new ArgumentException("Quantity should be greater than zero", nameof(quanitity));

        var existingItem = FindItem(product.Id);

        if (existingItem == null)
        {
            Items.Add(new BasketItem
            {
                Product = product,
                Quantity = quanitity
            });
        }
        else
        {
            existingItem.Quantity += quanitity;
        }
    }

    private BasketItem? FindItem(int productId)
    {
        return Items.FirstOrDefault(item => item.ProductId == productId);
    }
}
