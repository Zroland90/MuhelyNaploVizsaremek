namespace MuhelyNaploVizsaremek.Models
{
    public class Felhasznalo
    {
        public int Id { get; set; }
        public string Nev { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefonszam { get; set; } = "";
        public string JelszoHash { get; set; } = "";
        public string Szerepkor { get; set; } = "ugyfel";
    }
}