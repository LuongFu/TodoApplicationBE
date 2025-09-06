using System;
using System.Collections.Generic;

namespace TodoApp.Domain.Models;

public partial class TodoItem
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public DateTime DeadlineDate { get; set; }

    public int Priority { get; set; }

    public bool IsCompleted { get; set; }

    public bool IsExpired => !IsCompleted && DeadlineDate < DateTime.UtcNow;

    public void Complete() => IsCompleted = true;
}
