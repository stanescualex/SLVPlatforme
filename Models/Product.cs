
using System.ComponentModel.DataAnnotations;
namespace MyApp.Models


{
    public class Product
    {
        public int Id { get; set; } 

        [Display(Name = "Pret intern  mic")]
        public string InternLowPrice { get; set; }

        [Display(Name = "Pret intern mare")]
        public string InternHighPrice { get; set; }

        [Display(Name = "Pret extern mic")]
        public string ExternLowPrice { get; set; }

        [Display(Name = "Pret extern mare")]
        public string ExternHighPrice { get; set; }

        [Display(Name = "Primul text descriptiv")]
        public string TextFirst { get; set; }

        [Display(Name = "Al doilea pret descriptiv")]
        public string TextSecond { get; set; }

        [Display(Name = "Al treilea pret descriptiv")]
        public string TextThird { get; set; }

        [Display(Name = "Numar de telefon")]
        public string TelephoneNumber { get; set; }

        [Display(Name = "Adresa de mail")]
        public string MailAddress { get; set; }

        [Display(Name = "Descriere personalizată")]
        public string Description { get; set; }

        [Display(Name = "Este activ")]
        public bool IsActive { get; set; } = false;
    }
}