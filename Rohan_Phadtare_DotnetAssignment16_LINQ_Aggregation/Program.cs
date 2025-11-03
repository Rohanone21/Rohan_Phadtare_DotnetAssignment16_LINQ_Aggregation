using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rohan_Phadtare_DotnetAssignment16_LINQ_Aggregation
{
    internal class Program
    {
        public class Person
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }
            public string Email { get; set; }
        }

        public class Order
        {
            public int OrderId { get; set; }
            public int PersonId { get; set; }
            public double Amount { get; set; }
            public DateTime OrderDate { get; set; }
        }
        static void Main(string[] args)
        {
            List<Person> people = new List<Person>
            {
                new Person { Id = 1, Name = "Alice", Age = 30, Email = "alice@example.com" },
                new Person { Id = 2, Name = "Bob", Age = 25, Email = "" },
                new Person { Id = 3, Name = "Charlie", Age = 35, Email = "charlie@example.com" },
                new Person { Id = 4, Name = "Diana", Age = 40, Email = "diana@example.com" }
            };

            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 1, PersonId = 1, Amount = 100, OrderDate = new DateTime(2025, 1, 15) },
                new Order { OrderId = 2, PersonId = 2, Amount = 50,  OrderDate = new DateTime(2025, 2, 20) },
                new Order { OrderId = 3, PersonId = 1, Amount = 75,  OrderDate = new DateTime(2025, 3, 5) },
                new Order { OrderId = 4, PersonId = 3, Amount = 120, OrderDate = new DateTime(2025, 3, 15) },
                new Order { OrderId = 5, PersonId = 4, Amount = 200, OrderDate = new DateTime(2025, 4, 10) }
            };

            // -------------------------------------------------------------
            Console.WriteLine("===== 1. AGGREGATION OPERATIONS =====");

            var orderSummary = from p in people
                               join o in orders
                               on p.Id equals o.PersonId into personOrders
                               select new
                               {
                                   Person=p.Name,
                                   TotalOrders=personOrders.Count(),
                                   TotalAmount=personOrders.Sum(o => o.Amount)
                               };

            Console.WriteLine("\nTotal Orders and Amount per Person:");
            foreach (var item in orderSummary)
            {
                Console.WriteLine($"{item.Person,-10} | Orders: {item.TotalOrders,-2} | Total Amount: {item.TotalAmount}");
            }


            // (b) Average order amount for people older than 30
         
            var avgForOlderThan30 = (from p in people
                                     join o in orders
                                     on p.Id equals o.PersonId
                                     where p.Age > 30
                                     select o.Amount).Average();
            Console.WriteLine($"\nAverage Order Amount for People older than 30: {avgForOlderThan30}");

            // (c) Min, Max, Average per person
            Console.WriteLine("\nMin, Max, Avg Order Amount per Person:");

      
            var statsPerPerson = from p in people
                                 join o in orders
                                 on p.Id equals o.PersonId into personOrders
                                 select new
                                 {
                                     Person = p.Name,
                                     Min = personOrders.Any() ? personOrders.Min(a => a.Amount) : 0,
                                     Max = personOrders.Any() ? personOrders.Max(a => a.Amount) : 0,
                                     Avg = personOrders.Any() ? personOrders.Average(a => a.Amount) : 0
                                 };
            foreach (var s in statsPerPerson)
            {
                Console.WriteLine($"{s.Person,-10} | Min: {s.Min,-5} | Max: {s.Max,-5} | Avg: {s.Avg:F2}");
            }

            // -------------------------------------------------------------
            Console.WriteLine("\n===== 2. ELEMENT OPERATORS =====");

            // (a) Single order placed on a specific date (March 5, 2025)
        
            DateTime specificDate = new DateTime(2025, 3, 5);
            
            var specificOrder=orders.SingleOrDefault(o=>o.OrderDate==specificDate);
            if (specificOrder != null)
            {
                Console.WriteLine($"Order found on {specificDate.ToShortDateString()}: ID {specificOrder.OrderId}, Amount {specificOrder.Amount}");
            }
            else
            {
                Console.WriteLine($"No order found on {specificDate.ToShortDateString()}");
            }

            // (b) First order with amount > 150

       
            var firstHighOrder = orders.FirstOrDefault(a => a.Amount > 150);
            if (firstHighOrder != null)
            {
                Console.WriteLine($"First order > 150: ID {firstHighOrder.OrderId}, Amount {firstHighOrder.Amount}");
            }
            else
            {
                Console.WriteLine("No order found with amount greater than 150.");
            }

            // -------------------------------------------------------------
            Console.WriteLine("\n===== 3. QUANTIFIER OPERATORS =====");

            // (a) Check if all people have placed at least one order
            bool allHaveOrders = people.All(p => orders.Any(o => o.PersonId == p.Id));
            Console.WriteLine($"All people have at least one order: {allHaveOrders}");

            // (b) Check if any order > 250
         
            bool anyOrderAbove250 = orders.Any(o => o.Amount > 250);
            Console.WriteLine($"Any order amount greater than 250: {anyOrderAbove250}");

            // -------------------------------------------------------------
            Console.WriteLine("\n===== 4. COLLECTION CONVERSION =====");

            // Convert to Dictionary<string, List<Order>>
   

            var orderDict = (from p in people
                             join o in orders
                             on p.Id equals o.PersonId into personOrders
                             select new { p.Name, Orders = personOrders.ToList() }).ToDictionary(x=>x.Name,x=>x.Orders);

            foreach (var kvp in orderDict)
            {
                Console.WriteLine($"{kvp.Key,-10} has {kvp.Value.Count} order(s).");
            }

            Console.WriteLine("\n===== END OF PROGRAM =====");
        }
    }
    }

