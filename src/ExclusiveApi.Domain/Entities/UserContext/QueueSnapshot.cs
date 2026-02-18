// using System.ComponentModel.DataAnnotations;
// using System.ComponentModel.DataAnnotations.Schema;
// using Lojistas.Common.Domain.Base;


// namespace ExclusiveApi.Domain.Entities.UserContext;

// public class QueueSnapshot
// {
//     public int Id { get; set; }

//     [Required]
//     [MaxLength(100)]
//     public string QueueName { get; set; } = null!;

//     [Required]
//     [Column(TypeName = "nvarchar(max)")]
//     public string QueueString { get; set; } = null!;

//     [Required]
//     public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
// }