using System;
using System.Collections.Generic;

namespace itcompani.Models;

public partial class Post
{
    public short Id { get; set; }

    public string PostName { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
