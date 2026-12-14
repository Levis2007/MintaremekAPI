using System;
using System.Collections.Generic;

namespace MintaremekAPI.Models;

public partial class Userrole
{
    public int UserId { get; set; }

    public int RoleId { get; set; }

    public DateTime Kezdet { get; set; }

    public virtual Role? Role { get; set; } = null!;

    public virtual User? User { get; set; } = null!;
}
