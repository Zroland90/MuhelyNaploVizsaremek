namespace MuhelyNaploVizsaremek.Models
{
    public class Auto
    {
        public int Id { get; set; }
        public int FelhasznaloId { get; set; }
        public string Rendszam { get; set; } = "";
        public string Marka { get; set; } = "";
        public string Tipus { get; set; } = "";
    }
}