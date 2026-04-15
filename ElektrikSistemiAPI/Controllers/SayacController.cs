using Dapper;
using Elektriksistemi.Business.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ElektrikSistemiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SayacController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public SayacController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

     
        [HttpGet("{kullaniciId}")]
        public IActionResult GetSayaclar(int kullaniciId)
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection"));
            string sql = "SELECT * FROM sayac WHERE kullanici_id = @id";
            var sayaclar = connection.Query<SayacBilgiModel>(sql, new { id = kullaniciId }).ToList();

            return Ok(sayaclar);
        }
        [HttpPost]
        public IActionResult PostSayac([FromBody] SayacBilgiModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            using var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection"));
            string sql = "INSERT INTO sayac (kullanici_id, sayac_no, adres) VALUES (@KullaniciId, @SayacNo, @Adres)";

            var sonuc = connection.Execute(sql, model);

            if (sonuc > 0)
                return Ok("Sayaç başarıyla eklendi.");
            else
                return BadRequest("Sayaç eklenemedi.");
        }
    }
}
