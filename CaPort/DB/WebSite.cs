using System.ComponentModel.DataAnnotations;
namespace CaPort.DB
{
    public class WebSite
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string name { get; set; }
        [Required]
        public string Description { get; set; }

        [Required]
        public string Category { get; set; }


        public byte[]? Image { get; set; }

    }
}
