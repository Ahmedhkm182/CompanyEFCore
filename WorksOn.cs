using System;
using System.Collections.Generic;

namespace CompanyEFCore;

public partial class WorksOn
{
    public string Essn { get; set; } = null!;

    public int Pnumber { get; set; }

    public decimal? Hours { get; set; }

    public virtual Employee EssnNavigation { get; set; } = null!;

    public virtual Project PnumberNavigation { get; set; } = null!;
}
