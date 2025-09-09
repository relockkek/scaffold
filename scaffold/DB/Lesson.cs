using System;
using System.Collections.Generic;

namespace scaffold.DB;

public partial class Lesson
{
 

    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int IdDiscipline { get; set; }

    public DateOnly? Date { get; set; }

    public virtual Discipline IdDisciplineNavigation { get; set; } = null!;

}
