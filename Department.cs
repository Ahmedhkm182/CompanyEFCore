using System;
using System.Collections.Generic;

namespace CompanyEFCore;

public partial class Department
{
    public int Dnum { get; set; }

    public string Dname { get; set; } = null!;

    public string MgrSsn { get; set; } = null!;

    public DateOnly MgrStartDate { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
