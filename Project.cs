using System;
using System.Collections.Generic;

namespace CompanyEFCore;

public partial class Project
{
    public int Pnumber { get; set; }

    public string Pname { get; set; } = null!;

    public string Location { get; set; } = null!;

    public int Dnum { get; set; }

    public virtual Department DnumNavigation { get; set; } = null!;

    public virtual ICollection<WorksOn> WorksOns { get; set; } = new List<WorksOn>();
}
