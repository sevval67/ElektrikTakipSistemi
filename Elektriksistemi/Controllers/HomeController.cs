using Elektriksistemi.Business.Models;
using Elektriksistemi.Business.Services;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace Elektriksistemi.Controllers
{
    public class HomeController : Controller
    {
        private readonly HomeService _homeService;

        public HomeController(HomeService homeService)
        {
            _homeService = homeService;
        }

        public IActionResult Index()
        {
            var kullaniciAdi = HttpContext.Session.GetString("kullanici_adi");



            if (string.IsNullOrEmpty(kullaniciAdi))
                return RedirectToAction("Login");

            var model = _homeService.GetKullaniciBilgi(kullaniciAdi);

            if (model == null)
            {
                ViewBag.Hata = "Fatura bilgisi bulunamadı.";
                return View();
            }

            if (model.OdemeDurumu == "Ödenmedi" && model.SonOdemeTarihi <= DateTime.Now.AddDays(3))
            {
                ViewBag.Uyari = "⚠️ Faturanızı " + model.SonOdemeTarihi?.ToString("dd.MM.yyyy") + " tarihine kadar ödemeniz gerekiyor!";
            }

            return View(model);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Hata = "Form verileri eksik.";
                return View();
            }

            if (_homeService.KullaniciVarMi(model.kullanici_adi, model.sifre))
            {
                var kullaniciId = _homeService.GetKullaniciId(model.kullanici_adi);

                HttpContext.Session.SetString("kullanici_adi", model.kullanici_adi);
                HttpContext.Session.SetInt32("KullaniciId", kullaniciId);

                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Hata = "Kullanıcı adı veya şifre hatalı.";
                return View();
            }
        }

        public IActionResult CikisYap()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Detay(string donem = null, string odemeDurumu = null, string faturaNo = null)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Login");

            bool? odemeDurumuBool = null;
            if (odemeDurumu == "1") odemeDurumuBool = true;
            else if (odemeDurumu == "0") odemeDurumuBool = false;

            var faturalar = _homeService.GetFaturalar(kullaniciId.Value, donem, odemeDurumuBool, faturaNo);

            if (faturalar.Count == 0)
                ViewBag.Bilgi = "Kriterlere uyan fatura bulunamadı.";

            return View(faturalar);
        }
    }
}
