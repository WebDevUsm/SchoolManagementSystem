using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace webappp.Models;

[Table("users", Schema = "security")]
public partial class User
{
    [Key]
    [Column("SMS_User_ID")]
    public int SmsUserId { get; set; }

    [StringLength(100)]
    public string? Username { get; set; } = null;

    [StringLength(100)]
    public string Email { get; set; } = null!;

    [StringLength(255)]
    public string Password { get; set; } = null!;

    [StringLength(255)]
    public string? ConfirmPassword { get; set; }

    [Column("is_Active")]
    public bool? IsActive { get; set; }

    [Column("is_Verified")]
    public bool? IsVerified { get; set; }

    [Column("is_Blocked")]
    public bool? IsBlocked { get; set; }

    [Column("is_Change_Password")]
    public bool? IsChangePassword { get; set; }

    [Column("Password_Change_Date", TypeName = "datetime")]
    public DateTime? PasswordChangeDate { get; set; }

    [Column("Invalid_Attempts")]
    public int? InvalidAttempts { get; set; }

    [Column("FK_Role_Seq")]
    public int? FkRoleSeq { get; set; }

    [Column("FK_Faculty_Seq")]
    public int? FkFacultySeq { get; set; }

    [Column("Created_by")]
    public int? CreatedBy { get; set; }

    [Column("Created_Date", TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    [Column("Modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("Modified_Date", TypeName = "datetime")]
    
    public DateTime? ModifiedDate { get; set; }
    [Column("Email_Token")]
    public string? EmailToken { get; set; }
}
