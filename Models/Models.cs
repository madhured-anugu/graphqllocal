using System.ComponentModel.DataAnnotations;

namespace GraphQLApp.Models
{
    public class AppStatus
    {
        [Key]
        public int Id { get; set; } = 1; // Single record
        public string Companion { get; set; } = "inactive";
        public string CurrentStreaming { get; set; } = "";
        public string Bwo24 { get; set; } = "inactive";
        public string Bwo25 { get; set; } = "inactive";
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
