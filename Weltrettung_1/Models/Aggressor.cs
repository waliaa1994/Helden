namespace Weltrettung_1.Models
{
    public class Aggressor
    {
        public int ID { get; set; }
        public string Vorname { get; set; }
        public string Nachname { get; set; }
        public string Spezialgebiet { get; set; }

        public ICollection<Bedrohung>? Bedrohungs { get; set; }
    }
}
