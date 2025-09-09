using System;
using System.Collections.Generic;

namespace scaffold.DB;

public partial class Prepod
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string? SecondName { get; set; }

    public string LastName { get; set; } = null!;

    public DateOnly Birthday { get; set; }

    public virtual ICollection<Discipline> Disciplines { get; set; } = new List<Discipline>();
}
