using Dapper;
using Elektriksistemi.Business.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ElektrikSistemiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KullaniciController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public KullaniciController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        
        [HttpGet("{id}")]
        public IActionResult GetKullanici(int id)
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection"));
            string sql = "SELECT * FROM kullanici WHERE Id = @id";
            var kullanici = connection.QueryFirstOrDefault<KullaniciModel>(sql, new { id });
            if (kullanici == null)
                return NotFound();
            return Ok(kullanici);
        }

     
      

        [HttpPost]
        public IActionResult KullaniciEkle(KullaniciModel kullanici)
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection"));

            string sql = @"INSERT INTO kullanici (kullanici_adi, email, sifre)
                           VALUES (@KullaniciAdi, @Email, @Sifre)";

            var sonuc = connection.Execute(sql, kullanici);

            if (sonuc > 0)
                return Ok("Kullanıcı başarıyla eklendi.");
            else
                return BadRequest("Kullanıcı eklenemedi.");
        }
    }
}

