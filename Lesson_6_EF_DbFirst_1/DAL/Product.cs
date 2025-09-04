namespace Lesson_6_EF_DbFirst_1.DAL;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Description { get; set; }
}
