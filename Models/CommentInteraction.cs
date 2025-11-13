using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealTimeCollaborativeApp.Models
{
    [Table("CommentInteraction")]
    public class CommentInteraction : Interaction
    {
        [ForeignKey(nameof(Models.Comment))]
        public Guid CommentId { get; set; }


        // Navigation properties
        public Comment Comment { get; set; } = null!;
    }
}