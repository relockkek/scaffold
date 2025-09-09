using System;
using System.Collections.Generic;

namespace scaffold.DB;

public partial class Discipline
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int Hours { get; set; }

    public int? IdPrepod { get; set; }

    public virtual Prepod? IdPrepodNavigation { get; set; }

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    
}
