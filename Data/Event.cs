using System.ComponentModel.DataAnnotations;

namespace asp_project.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public decimal Price { get; set; }

        // Relationship
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}