using crud1.Data;
using crud1.Model;
using Microsoft.Identity.Client;

namespace crud1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext context = new ApplicationDbContext();

            List<User> users = new List<User>
            {
                new User { Name = "John", Price = 10.5 },
                new User { Name = "Jane", Price = 20.0 },
                new User { Name = "Bob", Price = 15.75 },
                new User { Name = "Ali", Price = 13.75 },
                new User { Name = "Ahmad", Price = 13.75 },
                new User { Name = "Sara", Price = 35.75 },
                new User { Name = "Amal", Price = 25.75 },
                new User { Name = "Safaa", Price = 45.75 }
             };
            users.Add(new User { Name = "Masa", Price = 20.99 });

            if (!context.Users.Any())
            {
                context.Users.AddRange(users);
                context.SaveChanges();
                Console.WriteLine("--- The User is added Successfully ---");
            }

            var userToDelete = context.Users.FirstOrDefault(u => u.Name == "Bob");
            if (userToDelete != null)
            {
                context.Users.Remove(userToDelete);
                Console.WriteLine("---The Data is deleted Successfully ---");
            }

            var userToUpdate = context.Users.FirstOrDefault(u => u.Name == "Ali");
            if (userToUpdate != null)
            {
                userToUpdate.Price = 91.75;
                Console.WriteLine("---The Price is updated Successfully---");
            }

            context.SaveChanges();

            var filteredUsers = context.Users.Where(u => u.Price <= 25.75).ToList();

            foreach (var item in filteredUsers)
            {
                Console.WriteLine($"Id: {item.Id}, Name: {item.Name}, Price: {item.Price}");
            }


        }


    }
}
