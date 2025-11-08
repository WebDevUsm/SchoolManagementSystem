using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webappp.Models;
[Table("Email_Log", Schema = "Email")]
public partial class EmailLog
{
    [Key]
    [Column("Email_Log_Seq")]
    public long EmailLogSeq { get; set; }

    [Column("Reference_Key")]
    [StringLength(200)]
    public string? ReferenceKey { get; set; }

    [Column("From_Address")]
    [StringLength(500)]
    public string? FromAddress { get; set; }

    [Column("To_Address")]
    [StringLength(1000)]
    public string? ToAddress { get; set; }

    [Column("Subject")]
    [StringLength(500)]
    public string? Subject { get; set; }

    [Column("Body")]
    public string? Body { get; set; }

    [Column("Email_Status")]
    [StringLength(100)]
    public string? EmailStatus { get; set; }

    [Column("Error_Message")]
    [StringLength(2000)]
    public string? ErrorMessage { get; set; }

    [Column("Created_Date", TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    [Column("Created_By")]
    public long? CreatedBy { get; set; }
}
