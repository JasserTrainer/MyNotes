using System;
using System.Collections.Generic;

namespace MyNotes.Models;

public partial class Mission
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public DateTime? DeadLine { get; set; }

    public bool? IsDone { get; set; }
}
