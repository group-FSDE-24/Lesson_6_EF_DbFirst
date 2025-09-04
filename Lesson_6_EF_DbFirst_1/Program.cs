using Lesson_6_EF_DbFirst_1.Contexts;

class Program
{
    static void Main(string[] args)
    {
        var dbContext = new AppDbContext();

        foreach (var product in dbContext.Product)
            Console.WriteLine($"Name: {product.Name}, UnitPrice: {product.UnitPrice}");
        

        

        

    }
}