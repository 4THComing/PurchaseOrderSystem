namespace PurchaseOrderSystem.Models;

// Represents an item in a purchase order
public class PurchaseOrderItem
{
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    // Calculates the total price for the item
    public decimal TotalPrice => Quantity * UnitPrice;
}
