using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Umbraco.Content.Trace.Models;

[Table("activity_log")]
public class ActivityLog
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("user_id")]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [Column("user_name")]
    public string UserName { get; set; } = string.Empty;

    [Column("content_node_id")]
    public int ContentNodeId { get; set; }

    [Required]
    [MaxLength(36)]
    [Column("content_node_key")]
    public string ContentNodeKey { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    [Column("content_node_name")]
    public string ContentNodeName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("action")]
    public string Action { get; set; } = string.Empty;

    [Column("timestamp")]
    public DateTime Timestamp { get; set; }
}
