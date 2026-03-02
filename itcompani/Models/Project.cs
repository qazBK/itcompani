using System;
using System.Collections.Generic;

namespace itcompani.Models;

public partial class Project
{
    public int Id { get; set; }

    public string ProjectName { get; set; } = null!;

    public string ProjectOpis { get; set; } = null!;

    public short IdProjectStatus { get; set; }

    public DateOnly DateStart { get; set; }

    public int IdMenedger { get; set; }

    public virtual User IdMenedgerNavigation { get; set; } = null!;

    public virtual ProjectStatus IdProjectStatusNavigation { get; set; } = null!;

    public virtual ICollection<ProjectUser> ProjectUsers { get; set; } = new List<ProjectUser>();
}
