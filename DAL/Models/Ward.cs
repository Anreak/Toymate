using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Ward
{
    public int Id { get; set; }

    public int DistrictId { get; set; }

    public string Name { get; set; } = null!;

    public virtual District District { get; set; } = null!;

    public virtual ICollection<Useraddress> Useraddresses { get; set; } = new List<Useraddress>();
}
