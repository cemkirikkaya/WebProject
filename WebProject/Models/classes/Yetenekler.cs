using System.ComponentModel.DataAnnotations;

namespace WebProject.Models.classes
{
    public class Yetenekler
    {
        [Key]
        public int ID { get; set; }
        public string Aciklama { get; set; }
        public int Deger { get; set; }

    }
}
