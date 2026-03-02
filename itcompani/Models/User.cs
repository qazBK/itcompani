using System;
using System.Collections.Generic;

namespace itcompani.Models;

public partial class User
{
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public short IdPost { get; set; }

    public string Email { get; set; } = null!;

    public string Passvord { get; set; } = null!;

    public virtual Post IdPostNavigation { get; set; } = null!;

    public virtual ICollection<ProjectUser> ProjectUsers { get; set; } = new List<ProjectUser>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
