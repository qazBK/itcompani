using System;
using System.Collections.Generic;

namespace itcompani.Models;

public partial class Tasc
{
    public int Id { get; set; }

    public string TascName { get; set; } = null!;

    public string TascOpis { get; set; } = null!;

    public short IdTascStatus { get; set; }

    public short IdPrioritet { get; set; }

    public int IdProjectUsers { get; set; }

    public DateOnly DateCreate { get; set; }

    public DateOnly DateResult { get; set; }

    public virtual Prioritet IdPrioritetNavigation { get; set; } = null!;

    public virtual ProjectUser IdProjectUsersNavigation { get; set; } = null!;

    public virtual TascStatus IdTascStatusNavigation { get; set; } = null!;
}
