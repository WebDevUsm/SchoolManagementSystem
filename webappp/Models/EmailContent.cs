using System;
using System.Collections.Generic;

namespace webappp.Models;

public partial class EmailContent
{
    public long EmailContentSeq { get; set; }

    public string EmailSubject { get; set; } = null!;

    public string EmailBody { get; set; } = null!;

    public string? EmailType { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedDate { get; set; }

    public long? CreatedBy { get; set; }
}
