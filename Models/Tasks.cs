using System.ComponentModel.DataAnnotations;

namespace ToDoListApi.Models
{
    public class Tasks
    {
        public int Id { get; set; }
        [Required]
        public required String Task { get; set; }
        [Required]
        public required String Day { get; set; }
        public DateTime DateAdded { get; set; } = DateTime.Now;


    }
}
