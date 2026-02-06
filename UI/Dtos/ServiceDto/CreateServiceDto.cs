using System.ComponentModel.DataAnnotations;

namespace UI.Dtos.ServiceDto
{
    public class CreateServiceDto
    {
        [Required(ErrorMessage = "Hizmet Icon Linki Giriniz")]
        public string ServiceIcon { get; set; }
        [Required(ErrorMessage = "Hizmet Başlığı Giriniz")]
        public string ServiceTitle { get; set; }
        public string ServiceDescription { get; set; }
    }
}