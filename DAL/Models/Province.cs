using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Province
{
    public uint Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<District> Districts { get; set; } = new List<District>();

    public virtual ICollection<Useraddress> Useraddresses { get; set; } = new List<Useraddress>();
}
