using System;
using System.Collections.Generic;

namespace Lesson_6_EF_DbFirst_2.Models;

public partial class TestTransaction
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? Age { get; set; }
}
