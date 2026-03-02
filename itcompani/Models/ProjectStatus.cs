using System;
using System.Collections.Generic;

namespace itcompani.Models;

public partial class ProjectStatus
{
    public short Id { get; set; }

    public string ProjectStatus1 { get; set; } = null!;

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
