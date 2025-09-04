using System;
using System.Collections.Generic;

namespace Lesson_6_EF_DbFirst_2.Models;

public partial class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
