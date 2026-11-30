using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using MuhelyNaploVizsaremek.Models;

namespace MuhelyNaploVizsaremek.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutokController : ControllerBase
    {
        private readonly string _connectionString;

        public AutokController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("MuhelynaploDB")!;
        }

        // GET: api/autok
        [HttpGet]
        public IActionResult Osszes()
        {
            List<Auto> lista = new List<Auto>();

            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "SELECT id, felhasznalo_id, rendszam, marka, tipus FROM autok ORDER BY rendszam";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Auto a = new Auto();
                a.Id = reader.GetInt32("id");
                a.FelhasznaloId = reader.GetInt32("felhasznalo_id");
                a.Rendszam = reader.GetString("rendszam");
                a.Marka = reader.GetString("marka");
                a.Tipus = reader.GetString("tipus");
                lista.Add(a);
            }

            return Ok(lista);
        }

        // GET: api/autok/felhasznalo/5
        [HttpGet("felhasznalo/{felhasznaloId}")]
        public IActionResult FelhasznaloAutoi(int felhasznaloId)
        {
            List<Auto> lista = new List<Auto>();

            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "SELECT id, felhasznalo_id, rendszam, marka, tipus FROM autok WHERE felhasznalo_id = @felhasznaloId";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@felhasznaloId", felhasznaloId);
            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Auto a = new Auto();
                a.Id = reader.GetInt32("id");
                a.FelhasznaloId = reader.GetInt32("felhasznalo_id");
                a.Rendszam = reader.GetString("rendszam");
                a.Marka = reader.GetString("marka");
                a.Tipus = reader.GetString("tipus");
                lista.Add(a);
            }

            return Ok(lista);
        }

        // POST: api/autok
        [HttpPost]
        public IActionResult UjAuto(Auto auto)
        {
            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "INSERT INTO autok (felhasznalo_id, rendszam, marka, tipus) " +
                         "VALUES (@felhasznaloId, @rendszam, @marka, @tipus)";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@felhasznaloId", auto.FelhasznaloId);
            cmd.Parameters.AddWithValue("@rendszam", auto.Rendszam);
            cmd.Parameters.AddWithValue("@marka", auto.Marka);
            cmd.Parameters.AddWithValue("@tipus", auto.Tipus);
            cmd.ExecuteNonQuery();

            return Ok("Az autó rögzítve!");
        }
    }
}