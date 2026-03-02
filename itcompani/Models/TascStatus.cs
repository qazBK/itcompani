using System;
using System.Collections.Generic;

namespace itcompani.Models;

public partial class TascStatus
{
    public short Id { get; set; }

    public string TascStatus1 { get; set; } = null!;

    public virtual ICollection<Tasc> Tascs { get; set; } = new List<Tasc>();
}
