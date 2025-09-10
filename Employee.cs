using System;
using System.Collections.Generic;

namespace CompanyEFCore;

public partial class Employee
{
    public string Ssn { get; set; } = null!;

    public string Fname { get; set; } = null!;

    public string Lname { get; set; } = null!;

    public DateOnly BirthDate { get; set; }

    public string? Gender { get; set; }

    public int Dno { get; set; }

    public string? SupervisorSsn { get; set; }

    public virtual ICollection<Dependent> Dependents { get; set; } = new List<Dependent>();

    public virtual Department DnoNavigation { get; set; } = null!;

    public virtual ICollection<Employee> InverseSupervisorSsnNavigation { get; set; } = new List<Employee>();

    public virtual Employee? SupervisorSsnNavigation { get; set; }

    public virtual ICollection<WorksOn> WorksOns { get; set; } = new List<WorksOn>();
}
