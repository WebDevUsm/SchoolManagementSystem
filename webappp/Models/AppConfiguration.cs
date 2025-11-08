using System;
using System.Collections.Generic;

namespace webappp.Models;

public partial class AppConfiguration
{
    public int ConfigurationId { get; set; }

    public string Key { get; set; } = null!;

    public string? Value { get; set; }

    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedDate { get; set; }
}
