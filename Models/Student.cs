using System;
using System.Collections.Generic;

namespace fintech.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string StudentName { get; set; } = null!;

    public int? MajorId { get; set; }

    public decimal? AverageGrade { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual Major? Major { get; set; }
}
