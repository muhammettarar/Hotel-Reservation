using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DtoLayer.Dtos.RoomDto
{
    public class UpdateRoomDto
    {
        public int RoomId { get; set; }
        [Required(ErrorMessage = "Lütfen Oda Numarasını Yazınız")]
        public string RoomNumber { get; set; }
        public string RoomCoverImage { get; set; }
        [Required(ErrorMessage = "Lütfen Fiyat Bilgisi Giriniz")]
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen 0'Dan farklı bir değer giriniz Veya Boş Bırakmayınız")]
        public int RoomPrice { get; set; }
        [StringLength(50, ErrorMessage = "Lütfen Max 50 Karakter Giriniz", MinimumLength = 3)]
        public string RoomTitle { get; set; }
        public string RoomBedCount { get; set; }
        public string RoomBathCount { get; set; }
        public bool RoomWifi { get; set; }
        public string RoomDescription { get; set; }
    }
}
