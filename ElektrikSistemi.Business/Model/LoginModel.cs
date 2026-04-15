using System.ComponentModel.DataAnnotations;

namespace Elektriksistemi.Business.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Kullanıcı adı boş olamaz.")]
        public string kullanici_adi { get; set; }

        [Required(ErrorMessage = "Şifre boş olamaz.")]
        public string sifre { get; set; }
    }
}
