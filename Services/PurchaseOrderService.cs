using System;
using System.Collections.Generic;
using System.Linq;
using PurchaseOrderSystem.Models;

namespace PurchaseOrderSystem.Services
{
    // Service to manage purchase orders
   public class PurchaseOrderService
   {
      private readonly List<PurchaseOrder> _purchaseOrders = new();
      // Creates a new purchase order
      public PurchaseOrder CreatePurchaseOrder()
        {
            var po = new PurchaseOrder();
            _purchaseOrders.Add(po);
            return po;
        }
      
      // Adds an item to a purchase order
      public void AddItem(Guid poId, PurchaseOrderItem item)
        {
            var po = GetById(poId);

            if (po.Status != PurchaseOrderStatus.Draft)
                throw new InvalidOperationException("Cannot add items to a non-draft purchase order.");

                po.Items.Add(item);
        }  
        
      // submit purchase order  
      public void Submit(Guid poId)
        {
            var po = GetById(poId);

            if (po.Status != PurchaseOrderStatus.Draft)
                throw new InvalidOperationException("Only draft purchase orders can be submitted.");

            if (!po.Items.Any())
                throw new InvalidOperationException("Cannot submit PO without items."); 

            po.Status = PurchaseOrderStatus.Submitted;      
        }  

      // approve purchase order
      public void Approve(Guid poId)
        {
            var po = GetById(poId);

            if (po.Status != PurchaseOrderStatus.Submitted)
                throw new InvalidOperationException("Only submitted purchase orders can be approved.");

            po.Status = PurchaseOrderStatus.Approved;    
        }  

      // reject purchase order
      public void Reject(Guid poId)
        {
            var po = GetById(poId);

            if (po.Status != PurchaseOrderStatus.Submitted)
                throw new InvalidOperationException("Only submitted purchase orders can be rejected.");

            po.Status = PurchaseOrderStatus.Rejected; 
        }  
        
      // get purchase order by id
      public PurchaseOrder GetById(Guid id)
        {
            var po = _purchaseOrders.FirstOrDefault(p => p.Id == id);

            if (po == null)
            throw new Exception("Purchase order not found.");

            return po;
        }  

      // get all purchase orders
      public List<PurchaseOrder> GetAll()
        {
            return _purchaseOrders;
        } 
   }    
}


