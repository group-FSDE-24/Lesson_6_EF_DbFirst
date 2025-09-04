using Lesson_6_EF_DbFirst_1.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main(string[] args)
    {
        //   var dbContext = new AppDbContext();
        //
        //   foreach (var product in dbContext.Product)
        //       Console.WriteLine($"Name: {product.Name}, UnitPrice: {product.UnitPrice}");


        var libraryContext = new LibraryContext();

        foreach (var author in libraryContext.Authors.Include(x=>x.Books))
        {
            Console.WriteLine($"\nFirstName: {author.FirstName}, LastName: {author.LastName}");

            foreach (var book in author.Books)
            {
                Console.WriteLine($"\n\n\t\tBookName: {book.Name}, BookYearPress: {book.YearPress}");
            }
            Console.WriteLine("\n\n\n\n");
        }



    }
}