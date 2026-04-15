using Dapper;
using Elektriksistemi.Business.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ElektrikSistemiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FaturaController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public FaturaController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

       
        [HttpGet("tuketim/{kullaniciId}")]
        public IActionResult GetFaturalar(int kullaniciId)
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection"));
            string sql = "SELECT * FROM tuketim WHERE kullanici_id = @id";
            var faturalar = connection.Query<KullaniciBilgiModel>(sql, new { id = kullaniciId }).ToList();

            return Ok(faturalar);
        }
    }
}
