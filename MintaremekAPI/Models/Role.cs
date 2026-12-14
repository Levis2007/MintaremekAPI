using System;
using System.Collections.Generic;

namespace MintaremekAPI.Models;

public partial class Role
{
    public int Id { get; set; }

    public string Megnevezes { get; set; } = null!;

    public string? Leiras { get; set; }
}
