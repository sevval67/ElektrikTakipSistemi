using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using Dapper;
using Elektriksistemi.Business.Models;

namespace Elektriksistemi.Controllers
{
    public class OdemeController : Controller
    {
        private readonly IConfiguration _configuration;

        public OdemeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: /Odeme/FaturaSec
        [HttpGet]
        public IActionResult FaturaSec()

        {
            var KullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (KullaniciId == null)
                return RedirectToAction("Login", "Home");

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection")))
            {
                var faturalar = connection.Query<FaturaModel>(
                    "SELECT * FROM tuketim WHERE kullanici_id = @kId AND odeme_durumu = 0",
                    new { kId = KullaniciId }).ToList();

                if (!faturalar.Any())
                {
                    ViewBag.Mesaj = "Ödenecek fatura bulunamadı.";
                }
                if (faturalar.Count == 1)
                {

                    TempData["SecilenFaturaId"] = faturalar[0].Id;
                    return RedirectToAction("Yap");
                }

                return View(faturalar);

            }
        }

        // POST: /Odeme/FaturaOde
        [HttpPost]
        public IActionResult FaturaOde(int fatura_no)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection")))
            {
                string sql = "UPDATE tuketim SET odeme_durumu = 1 WHERE Id = @Id";
                connection.Execute(sql, new { Id = fatura_no });


            }

            return RedirectToAction("Yap");
        }

        // GET: /Odeme/Yap tek fatura  için
        [HttpGet]
        public IActionResult Yap()
        {
            var kullanici_id = HttpContext.Session.GetInt32("KullaniciId");
            if (kullanici_id == null)
                return RedirectToAction("Login", "Home");

            ViewBag.Test = kullanici_id;

            var connectionString = _configuration.GetConnectionString("DbConnection");

            using (var connection = new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT TOP 1 tuketim_tutari
                    FROM tuketim
                    WHERE kullanici_id = @kullanici_id AND odeme_durumu = 0
                    ORDER BY son_odeme_tarihi DESC";

                var tutar = connection.QueryFirstOrDefault<decimal?>(sql, new { kullanici_id });

                if (tutar == null)
                {
                    ViewBag.Tutar = null;
                    ViewBag.Mesaj = "Ödenecek fatura bulunamadı.";
                    return View();
                }

                ViewBag.Tutar = tutar.Value;
                return View();
            }
        }

        // POST: /Odeme/Yap
        [HttpPost]
        public IActionResult Yap(string kartNo, string adSoyad, string sonKullanma, string cvv)
        {
            var kullanici_id = HttpContext.Session.GetInt32("KullaniciId");
            if (kullanici_id == null)
                return RedirectToAction("Login", "Home");

            var connectionString = _configuration.GetConnectionString("DbConnection");

            using (var connection = new SqlConnection(connectionString))
            {
                string sql = @"
                    UPDATE tuketim
                    SET odeme_durumu = 1
                    WHERE Id = (
                        SELECT TOP 1 Id
                        FROM tuketim
                        WHERE kullanici_id = @kullanici_id AND odeme_durumu = 0
                        ORDER BY son_odeme_tarihi DESC
                    );";

                connection.Execute(sql, new { kullanici_id });
            }

            return RedirectToAction("Tamamlandi");
        }

        // GET: /Odeme/Tamamlandi
        public IActionResult Tamamlandi()
        {
            return View();
        }
    }
}
