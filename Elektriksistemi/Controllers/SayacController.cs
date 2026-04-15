using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using Dapper;
using Elektriksistemi.Business.Models;

namespace Elektriksistemi.Controllers
{
    public class SayacController : Controller
    {
        private readonly IConfiguration _configuration;

        public SayacController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public IActionResult Detay()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                var sql = "SELECT * FROM sayac WHERE KullaniciId = @KullaniciId";
                var sayacBilgisi = connection.QueryFirstOrDefault<SayacBilgiModel>(sql, new { KullaniciId = kullaniciId });
                return View(sayacBilgisi);
            }
        }
        public IActionResult Bilgi()
        {
            var Kullanici_id = HttpContext.Session.GetInt32("KullaniciId");

            if (Kullanici_id == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var connectionString = _configuration.GetConnectionString("DbConnection");

            using (var connection = new SqlConnection(connectionString))
            {
                string sql = @"
            SELECT TOP 1 
                [sayac_no] AS SayacNo, 
                [baglanti_tarihi] AS BaglantiTarihi, 
                [adres] AS Adres, 
                [durum] AS Durum 
            FROM [sayac] 
            WHERE [kullanici_id] = @Kullanici_id";

                var model = connection.QueryFirstOrDefault<SayacBilgiModel>(sql, new { Kullanici_id });

                if (model == null)
                {
                    ViewBag.Hata = "Sayaç bilgisi bulunamadı.";
                    return View();
                }

                return View(model);
            }
        }

    }
}
