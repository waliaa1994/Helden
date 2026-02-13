using System.ComponentModel.DataAnnotations;

namespace Weltrettung_1.Models
{
    public class Weltenretter
    {
        public int ID { get; set; }
        public string Vorname { get; set; }
        public string Nachname { get; set; }
        public string Email { get; set; }
        public string Fähigkeit { get; set; }
        public bool IstVollJährig {  get; set; }

    }
}
