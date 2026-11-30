namespace MuhelyNaploVizsaremek.Models
{
    public class Munkalap
    {
        public int Id { get; set; }
        public int AutoId { get; set; }
        public string HibaLeiras { get; set; } = "";
        public string? ElvegzettMunka { get; set; }
        public int? Osszeg { get; set; }
        public string Statusz { get; set; } = "felveve";
        public DateTime Letrehozva { get; set; }
    }
}