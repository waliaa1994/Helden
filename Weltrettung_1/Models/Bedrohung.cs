namespace Weltrettung_1.Models
{
    public class Bedrohung
    {
        public int ID { get; set; }
        public string BedrohungsName { get; set; }
        public bool Existiert {  get; set; }
        public int AggressorID { get; set; }
        public Aggressor? Aggressor { get; set; }
        public int? HeldID { get; set; }
        
        public ICollection<Bedrohung>? Bedrohungs { get; set; }
    }
}
