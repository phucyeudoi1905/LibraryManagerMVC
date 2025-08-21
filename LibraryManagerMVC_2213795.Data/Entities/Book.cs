using System.ComponentModel.DataAnnotations;

namespace LIBRARYMANAGERMVC_2213795.Data.Entities
{
    public class Book
    {
        public int BookId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        public string? Author { get; set; }
        public string? ISBN { get; set; }
        [Range(0, 3000)]
        public int PublishedYear { get; set; }

        [Required]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}


