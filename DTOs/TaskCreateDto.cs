using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.DTOs
{
    public class TaskCreateDto
    {
        [Required] public string Title { get; set; }
        public string Description { get; set; }
    }
}
