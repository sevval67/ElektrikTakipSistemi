using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Linq;
using System.Collections.Generic;
using Elektriksistemi.Business.Models;

namespace Elektriksistemi.Controllers
{
    public class TuketimController : Controller
    {
        private readonly IConfiguration _configuration;

        public TuketimController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public IActionResult Aylik()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login", "Home");

            using (var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection")))
            {
                string sql = @"
            SELECT 
                kullanici_id,
                FORMAT(donem, 'yyyy-MM') AS Donem,
                tuketim_miktari AS TuketimMiktari,
                tuketim_tutari AS TuketimTutari
            FROM tuketim
            WHERE kullanici_id = @kullaniciId
            ORDER BY donem";

                var liste = connection.Query<AylikTuketimModel>(sql, new { kullaniciId }).ToList();
                return View(liste);
            }
        }




    }
}
