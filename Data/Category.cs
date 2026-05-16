using System.ComponentModel.DataAnnotations;

namespace asp_project.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public List<Event> Events { get; set; }
            = new List<Event>();
    }
}