namespace MuhelyNaploVizsaremek.Models
{
    public class RegisztracioKeres
    {
        public string Nev { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefonszam { get; set; } = "";
        public string Jelszo { get; set; } = "";
        public string Szerepkor { get; set; } = "ugyfel";
        public string? SzereloKod { get; set; }
    }
}