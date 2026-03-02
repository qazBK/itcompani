using System;
using System.Collections.Generic;

namespace itcompani.Models;

public partial class RoleUser
{
    public short Id { get; set; }

    public string RoleUser1 { get; set; } = null!;

    public virtual ICollection<ProjectUser> ProjectUsers { get; set; } = new List<ProjectUser>();
}
