using Lesson_6_EF_DbFirst_2.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main(string[] args)
    {
        // Loglama, TagWith
        // var dbContext = new LibraryContext();

        // foreach (var author in dbContext.Authors.TagWith("Program.cs"))
        // {
        //     Console.WriteLine($"\nFirstName: {author.FirstName}, LastName: {author.LastName}");
        // }
        //
        //
        // foreach (var author in dbContext.Authors.TagWith("UserController.cs"))
        // {
        //     Console.WriteLine($"\nFirstName: {author.FirstName}, LastName: {author.LastName}");
        // }


        // Loading -> Table icerisinde olan Naviqation Property-lerin istifade edilmesidir

        // // 1. Eager loading     -> Evvelceden ilk muracietde cek getir
        // // 2. Explicit loading
        // // 3. Lazy loading

        //////////////////////////////////////////
        // 1. Eager loading
        {

            // var dbContext = new LibraryContext();
            // 
            // 
            // var authors = dbContext.Authors
            //                        .Include(a => a.Books)
            //                             .ThenInclude(b => b.SCards)
            //                        .Include(a => a.Books)
            //                             .ThenInclude(b => b.TCards);
            // 
            // 
            // foreach (var author in authors)
            // {
            //     Console.WriteLine($"\nFirstName: {author.FirstName}, LastName: {author.LastName}");
            // 
            //     foreach (var book in author.Books)
            //     {
            //         Console.WriteLine($"\n\n\t\tBookName: {book.Name}, BookYearPress: {book.YearPress}");
            // 
            //         Console.WriteLine($"Tcard Count: {book.TCards.Count}");
            //         Console.WriteLine($"SCards Count: {book.SCards.Count}");
            //     }
            // }
        }

        //////////////////////////////////////////
        /// 2. Explicit loading -> Sene lazim olan yerde loading

        // var dbContext = new LibraryContext();
        // 
        // 
        // var author = dbContext.Authors.First();
        // 
        // 
        // if (true)
        // {
        //     dbContext.Entry(author).Collection(x => x.Books).Load();
        //     Console.WriteLine(author.Books.FirstOrDefault().Id);
        // }

        //////////////////////////////////////////
        // 3. Lazy loading -> Full olaraq ne varsa hamsini getirir

        var dbContext = new LibraryContext();

        var authors = dbContext.Authors;

        // n + 1


        foreach (var author in authors)
        {
            Console.WriteLine($"\nFirstName: {author.FirstName}, LastName: {author.LastName}");

            foreach (var book in author.Books)
            {
                Console.WriteLine($"\n\n\t\tBookName: {book.Name}, BookYearPress: {book.YearPress}");

                Console.WriteLine($"Tcard Count: {book.TCards.Count}");
                Console.WriteLine($"SCards Count: {book.SCards.Count}");
            }
        }

    }
}