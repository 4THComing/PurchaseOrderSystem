// See https://aka.ms/new-console-template for more information

using System;
using PurchaseOrderSystem.Models;
using PurchaseOrderSystem.Services;

class Program
{
    static PurchaseOrderService service = new();
    static void Main()
    {
        while (true)
        {
          Console.Clear();
          Console.WriteLine("==== Purchase Order System ====");
          Console.WriteLine("1. Create Purchase Order");
          Console.WriteLine("2. Add item to Purchase Order");
          Console.WriteLine("3. Submit Purchase Order");
          Console.WriteLine("4. Approve Purchase Order");
          Console.WriteLine("5. Reject Purchase Order");
          Console.WriteLine("6. View All Purchase Orders");
          Console.WriteLine("7. Exit");
          Console.Write("Select an option: ");

          var choice = Console.ReadLine();

          try
          {
              switch (choice)
              {
                  case "1":
                  CreatePo();
                  break;

                  case "2":
                  AddItem();
                  break;

                  case "3":
                  SubmitPo();
                  break;

                  case "4":
                  ApprovePo();
                  break;

                  case "5":
                  RejectPo();
                  break;

                  case "6":
                  ViewAll();
                  break;

                  case "7":
                  return;
              }
          }

          catch (Exception ex)
          {
              Console.WriteLine($"Error: {ex.Message}");
          }

          Console.WriteLine("\nPress Enter to continue...");
          Console.ReadLine();
        }   
    }
        static void CreatePo()
        {
            var po = service.CreatePurchaseOrder();
            Console.WriteLine($"Created Purchase Order with Id: {po.Id}");
        }

        static void AddItem()
        {
            Console.Write("Enter Purchase Order Id: ");
            var poId = Guid.Parse(Console.ReadLine()!);

            Console.Write("Enter Item Description: ");
            var desc = Console.ReadLine()!;

            Console.Write("Enter Quantity: ");
            var qty = int.Parse(Console.ReadLine()!);

            Console.Write("Enter Unit Price: ");
            var price = decimal.Parse(Console.ReadLine()!);

            var item = new PurchaseOrderItem
            {
                Description = desc,
                Quantity = qty,
                UnitPrice = price
            };

            service.AddItem(poId, item);
            Console.WriteLine("Item added successfully.");
        }
        

        static void SubmitPo()
        {
            Console.Write("Enter Purchase Order Id: ");
            var poId = Guid.Parse(Console.ReadLine()!);

            service.Submit(poId);
            Console.WriteLine("Purchase Order submitted successfully.");
        }

        static void ApprovePo()
        {
           Console.Write("Enter Purchase Order Id: ");
            var poId = Guid.Parse(Console.ReadLine()!);

            service.Approve(poId);
            Console.WriteLine("Purchase Order approved successfully.");   
        }

        static void RejectPo()
        {
            Console.Write("Enter Purchase Order Id: ");
            var poId = Guid.Parse(Console.ReadLine()!);

            service.Reject(poId);
            Console.WriteLine("Purchase Order rejeted successfully.");
        }

        static void ViewAll()
    {
            var orders = service.GetAll();

            if (orders.Count == 0)
        {
            Console.WriteLine("No purchase orders found.");
            return;
        }

        foreach (var po in orders)
        {
            Console.WriteLine("-------------------------------");
            Console.WriteLine($"ID: {po.Id}");
            Console.WriteLine($"Status: {po.Status}");
            Console.WriteLine($"Date Created: {po.CreatedDate}");
            Console.WriteLine($"Total Amount: R{po.TotalAmount}");

            foreach (var item in po.Items)
            {
                Console.WriteLine($"\t- {item.Description} | {item.Quantity} | {item.UnitPrice} | R{item.TotalPrice}");
            }
        }
    }
}

