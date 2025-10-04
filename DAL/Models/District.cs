using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class District
{
    public uint Id { get; set; }

    public uint ProvinceId { get; set; }

    public string Name { get; set; } = null!;

    public virtual Province Province { get; set; } = null!;

    public virtual ICollection<Useraddress> Useraddresses { get; set; } = new List<Useraddress>();

    public virtual ICollection<Ward> Wards { get; set; } = new List<Ward>();
}
