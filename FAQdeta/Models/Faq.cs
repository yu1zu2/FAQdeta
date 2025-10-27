using System.ComponentModel.DataAnnotations;

namespace FAQdeta.Models
{
    public class Faq
    {
        public int Id { get; set; }　　　//1
        public string? Question { get; set; }

        public string? Answer { get; set; }

        public int? Vector { get; set; }
    }
}
