using System;
using System.Collections.Generic;

namespace CompanyEFCore;

public partial class Dependent
{
    public string Essn { get; set; } = null!;

    public string DependentName { get; set; } = null!;

    public string? Gender { get; set; }

    public DateOnly BirthDate { get; set; }

    public virtual Employee EssnNavigation { get; set; } = null!;
}
