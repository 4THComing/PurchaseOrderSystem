using System;
using System.Collections.Generic;

namespace PurchaseOrderSystem.Models
{  
 // Represents a purchase order
public class PurchaseOrder
 {
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    // Current status of the purchase order
    public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;

    // List of items in the purchase order
    public List<PurchaseOrderItem> Items { get; set; } = new();

    // Calculates the total amount for the purchase order
    public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
    
  }
}