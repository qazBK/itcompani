using System;
using System.Collections.Generic;

namespace itcompani.Models;

public partial class Prioritet
{
    public short Id { get; set; }

    public string PrioritetName { get; set; } = null!;

    public virtual ICollection<Tasc> Tascs { get; set; } = new List<Tasc>();
}
