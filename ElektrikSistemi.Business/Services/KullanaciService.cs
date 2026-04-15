using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using Elektriksistemi.Business.Models;

namespace ElektrikSistemi.Business.Services
{
    public class KullaniciService
    {
        private readonly IConfiguration _configuration;

        public KullaniciService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public int KullaniciOlustur(KullaniciModel model)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection")))
            {
                var sql = @"INSERT INTO kullanici (kullanici_adi, email, sifre)
            OUTPUT INSERTED.Id
            VALUES (@KullaniciAdi, @Email, @Sifre)";


                var parametreler = new
                {
                    KullaniciAdi = model.KullaniciAdi,
                    Email = model.Email,
                    Sifre = model.Sifre
                };

                return connection.ExecuteScalar<int>(sql, parametreler);
            }
        }

        public KullaniciModel KullaniciGirisYap(string kullaniciAdi, string sifre)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection")))
            {
                var sql = @"
                    SELECT * FROM kullanici
                    WHERE kullanici_adi = @KullaniciAdi AND sifre = @Sifre";

                var parametreler = new
                {
                    KullaniciAdi = kullaniciAdi,
                    Sifre = sifre
                };

                return connection.QueryFirstOrDefault<KullaniciModel>(sql, parametreler);
            }
        }

        public void IlkTuketimEkle(int kullaniciId)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection")))
            {
                var sqlTuketim = @"
                    INSERT INTO tuketim (kullanici_id, donem, tuketim_miktari, tuketim_tutari, odeme_durumu)
                    VALUES (@kullanici_id, @donem, @miktar, @tutar, @odeme);";

                connection.Execute(sqlTuketim, new
                {
                    kullanici_id = kullaniciId,
                    donem = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1),
                    miktar = 0m,
                    tutar = 0m,
                    odeme = false
                });
            }
        }

        public KullaniciBilgiModel KullaniciBilgiGetir(int kullaniciId)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection")))
            {
                var sql = @"
                    SELECT TOP 1 
                        k.Kullanici_Adi as kullanici_adi,
                        t.donem,
                        t.tuketim_miktari,
                        t.tuketim_tutari,
                        t.sayac_no,
                        t.son_odeme_tarihi,
                        t.fatura_no,
                        t.odeme_durumu
                    FROM kullanici k
                    LEFT JOIN tuketim t ON k.Id = t.kullanici_id
                    WHERE k.Id = @kullaniciId
                    ORDER BY t.donem DESC";

                return connection.QueryFirstOrDefault<KullaniciBilgiModel>(sql, new { kullaniciId });
            }
        }

        public int KullaniciGuncelle(KullaniciModel model)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection")))
            {
                string sql = @"UPDATE kullanici 
                               SET kullanici_adi = @KullaniciAdi, sifre = @Sifre, email = @Email 
                               WHERE id = @Id";
                return connection.Execute(sql, model);
            }
        }

        public int KullaniciSil(int id)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection")))
            {
                string sql = "DELETE FROM kullanici WHERE id = @id";
                return connection.Execute(sql, new { id });
            }
        }
    }
}
