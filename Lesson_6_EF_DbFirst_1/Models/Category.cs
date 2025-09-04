using System;
using System.Collections.Generic;

namespace Lesson_6_EF_DbFirst_1.Models;

public partial class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
