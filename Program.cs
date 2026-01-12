using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace LINQ3
{
    internal class Program
    {
        class Client
        {
            public int ClientId { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public DateTime RegisterDate { get; set; }
        }

        class Order
        {
            public int OrdId { get; set; }
            public int ClientId { get; set; }
            public string OrdName { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
            public decimal TotalSum { get; set; }
            public DateTime OrderDate { get; set; }
        }

        static void Main(string[] args)
        {
            List<Client> clients = new List<Client>
            {
                new Client { ClientId = 1, Name = "Leonardo", Email = "leonardo@gmail.com", RegisterDate = new DateTime(2024, 1, 25) },
                new Client { ClientId = 2, Name = "John", Email = "john@gmail.com", RegisterDate = new DateTime(2023, 4, 1) },
                new Client { ClientId = 3, Name = "Margo", Email = "margo@gmail.com", RegisterDate = new DateTime(2022, 5, 2) },
                new Client { ClientId = 4, Name = "Dima", Email = "dmytro@gmail.com", RegisterDate = new DateTime(2021, 3, 2) }
            };

            List<Order> orders = new List<Order>
            {
                new Order
                {
                    OrdId = 1,
                    ClientId = 1,
                    OrdName = "Laptop",
                    Quantity = 1,
                    Price = 25000,
                    TotalSum = 25000,
                    OrderDate = new DateTime(2022, 1, 10)
                },
                new Order
                {
                    OrdId = 2,
                    ClientId = 1,
                    OrdName = "Mouse",
                    Quantity = 2,
                    Price = 500,
                    TotalSum = 1000,
                    OrderDate = new DateTime(2022, 2, 15)
                },
                new Order
                {
                    OrdId = 3,
                    ClientId = 2,
                    OrdName = "Phone",
                    Quantity = 1,
                    Price = 15000,
                    TotalSum = 15000,
                    OrderDate = new DateTime(2023, 2, 5)
                },
                new Order
                {
                    OrdId = 4,
                    ClientId = 2,
                    OrdName = "Tablet",
                    Quantity = 1,
                    Price = 12000,
                    TotalSum = 12000,
                    OrderDate = new DateTime(2023, 3, 10)
                },
                new Order
                {
                    OrdId = 5,
                    ClientId = 3,
                    OrdName = "Keyboard",
                    Quantity = 3,
                    Price = 800,
                    TotalSum = 2400,
                    OrderDate = new DateTime(2022, 6, 20)
                },
                new Order
                {
                    OrdId = 6,
                    ClientId = 4,
                    OrdName = "Monitor",
                    Quantity = 2,
                    Price = 8000,
                    TotalSum = 16000,
                    OrderDate = new DateTime(2021, 5, 5)
                }
            };


            /*1*/
            var totalSum = orders
           .GroupBy(order => order.ClientId)
           .Select(group => new
           {
               ClientId = group.Key,
               Name = clients.First(c => c.ClientId == group.Key).Name,
               TotalSum = group.Sum(order => order.TotalSum),
               Quantity = group.Count()
           })
            .OrderByDescending(x => x.TotalSum);
            Console.WriteLine("1 task");
            foreach (var item in totalSum)
            {
                Console.WriteLine("ClientId: {0}", item.ClientId);
                Console.WriteLine("Name: {0}", item.Name);
                Console.WriteLine("TotalSum: {0}", item.TotalSum);
                Console.WriteLine("Quantity: {0}", item.Quantity);
                Console.WriteLine("------------------------");
            }


            /*2*/
            var richestClient = orders
           .GroupBy(order => order.ClientId)
            .Select(group => new
            {
                ClientId = group.Key,
                TotalSpent = group.Sum(x => x.TotalSum)
            })
           .Join(clients,
           spending => spending.ClientId,
           client => client.ClientId,
           (spending, client) => new
           {
               Name = client.Name,
               TotalSpent = spending.TotalSpent
           })
           .OrderByDescending(x => x.TotalSpent)
           .First();
            Console.WriteLine("2 task");
            Console.WriteLine("Найбагатший клієнт: {0}", richestClient.Name);
            Console.WriteLine("Витратив: {0}", richestClient.TotalSpent);



            /*4*/
            var mostExpensiveOrders = orders
            .GroupBy(o => o.ClientId)
            .Select(g => g
            .OrderByDescending(o => o.TotalSum)
            .First()
            );
            Console.WriteLine("4 task");
            foreach (var order in mostExpensiveOrders)
            {
                Console.WriteLine("ClientId: {0}, OrderId: {1}, Sum: {2}",
                    order.ClientId, order.OrdId, order.TotalSum);
            }

            /*5*/
            var result = orders
            .GroupBy(o => o.ClientId)
            .Where(g => g.Sum(o => o.TotalSum) > 1000 && g.Count() >= 2)
            .Join(clients,
            g => g.Key,
            c => c.ClientId,
            (g, c) => new
            {
                Name = c.Name,
                TotalSum = g.Sum(o => o.TotalSum),
                OrdersCount = g.Count()
            });
            Console.WriteLine("5 task");
            foreach (var item in result)
            {
                Console.WriteLine("{0}: {1} грн, замовлень: {2}",
                    item.Name, item.TotalSum, item.OrdersCount);
            }
        }
    }
};

        
    
