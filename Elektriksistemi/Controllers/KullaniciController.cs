using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using Dapper;
using Elektriksistemi.Business.Models;

using Microsoft.Extensions.Configuration;
using ElektrikSistemi.Business.Services;

namespace Elektriksistemi.Controllers
{
    public class KullaniciController : Controller
    {
        private readonly IConfiguration _configuration;

        public KullaniciController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Kayit()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Kayit(KullaniciModel model)
        {
            if (!ModelState.IsValid)
                return View(model);


            var kullaniciServis = new KullaniciService(_configuration);
            var kullaniciId = kullaniciServis.KullaniciOlustur(model);
            //  Session'a kullanıcıyı al 
            HttpContext.Session.SetInt32("KullaniciId", kullaniciId);
            // Kayıt sonrası index paneline yönlendir
            return RedirectToAction("Index");


        }

        public IActionResult Index()
        {
            int? kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login", "Home");

            var kullaniciServis = new KullaniciService(_configuration);
            var model = kullaniciServis.KullaniciBilgiGetir(kullaniciId.Value);

            return View("~/Views/Home/Index.cshtml", model);
        }
         
        
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var kullaniciServis = new KullaniciService(_configuration);
            var kullanici = kullaniciServis.KullaniciBilgiGetir(id);
            if (kullanici == null)
                return NotFound();

            return View(kullanici);
        }

       

        [HttpPost]
        public IActionResult Edit(KullaniciModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var kullaniciServis = new KullaniciService(_configuration);
            int guncellendi = kullaniciServis.KullaniciGuncelle(model);

            if (guncellendi > 0)
                return RedirectToAction("Index");
            else
                return BadRequest("Güncelleme başarısız.");

        }



        [HttpPost]
        public int KullaniciSil(int kullaniciId)
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            string sql = "DELETE FROM kullanici WHERE Id = @Id";
            return connection.Execute(sql, new { Id = kullaniciId });
        }


    }
}

