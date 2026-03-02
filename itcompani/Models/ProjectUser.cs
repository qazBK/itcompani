using System;
using System.Collections.Generic;

namespace itcompani.Models;

public partial class ProjectUser
{
    public int Id { get; set; }

    public int IdProdjekt { get; set; }

    public int IdUser { get; set; }

    public short IdRoleUser { get; set; }

    public virtual Project IdProdjektNavigation { get; set; } = null!;

    public virtual RoleUser IdRoleUserNavigation { get; set; } = null!;

    public virtual User IdUserNavigation { get; set; } = null!;

    public virtual ICollection<Tasc> Tascs { get; set; } = new List<Tasc>();
}
