using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs
{
    public class CreateServerDto
    {
        [Required(ErrorMessage = "Назва обов'язкова")]
        public string Name { get; set; }

        [Required(ErrorMessage = "IP обов'язковий")]
        public string IpAddress { get; set; }
    }
}