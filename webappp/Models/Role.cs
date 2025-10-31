using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace webappp.Models;

[Table("Role", Schema = "LU")]
public partial class Role
{
    [Key]
    [Column("Role_Seq")]
    public int RoleSeq { get; set; }

    [Column("Role_Name")]
    [StringLength(100)]
    public string RoleName { get; set; } = null!;

    [Column("Role_Description")]
    [StringLength(100)]
    public string RoleDescription { get; set; } = null!;

    [Column("is_Active")]
    public bool? IsActive { get; set; }

    [Column("Created_by")]
    public int? CreatedBy { get; set; }

    [Column("Created_Date", TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    [Column("Modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("Modified_Date", TypeName = "datetime")]
    public DateTime? ModifiedDate { get; set; }
}
