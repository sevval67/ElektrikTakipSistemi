using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Elektriksistemi.Business.Models;

namespace Elektriksistemi.Business.Services
{
    public class HomeService
    {
        private readonly IConfiguration _configuration;

        public HomeService(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public KullaniciBilgiModel? GetKullaniciBilgi(string kullaniciAdi)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi))
                return null;

            using var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection"));
            string sql = @"
                SELECT TOP 1 
                    k.kullanici_adi AS KullaniciAdi,
                    t.donem AS Donem,
                    t.tuketim_miktari AS TuketimMiktari,
                    t.tuketim_tutari AS TuketimTutari,
                    t.sayac_no AS SayacNo,
                    t.son_odeme_tarihi AS SonOdemeTarihi,
                    t.fatura_no AS FaturaNo,
                    t.odeme_durumu AS OdemeDurumu
                FROM kullanici k
                INNER JOIN tuketim t ON k.Id = t.kullanici_id
                WHERE k.kullanici_adi = @kullaniciAdi
                ORDER BY t.donem DESC";

            return connection.QueryFirstOrDefault<KullaniciBilgiModel>(sql, new { kullaniciAdi });
        }

        public bool KullaniciVarMi(string kullaniciAdi, string sifre)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
                return false;

            using var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection"));
            string sql = "SELECT COUNT(1) FROM kullanici WHERE kullanici_adi = @kullaniciAdi AND sifre = @sifre";

            var sonuc = connection.ExecuteScalar<int>(sql, new { kullaniciAdi, sifre });
            return sonuc > 0;
        }

        public int GetKullaniciId(string kullaniciAdi)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi))
                return 0;

            using var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection"));
            string sql = "SELECT Id FROM kullanici WHERE kullanici_adi = @kullaniciAdi";

            return connection.QuerySingleOrDefault<int>(sql, new { kullaniciAdi });
        }

        public List<KullaniciBilgiModel> GetFaturalar(int kullaniciId, string? donem = null, bool? odemeDurumu = null, string? faturaNo = null)
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection"));

            string sql = @"
                SELECT 
                    k.kullanici_adi AS KullaniciAdi,
                    t.donem AS Donem,
                    t.tuketim_miktari AS TuketimMiktari,
                    t.tuketim_tutari AS TuketimTutari,
                    t.sayac_no AS SayacNo,
                    t.son_odeme_tarihi AS SonOdemeTarihi,
                    t.fatura_no AS FaturaNo,
                    t.odeme_durumu AS OdemeDurumu
                FROM tuketim t
                INNER JOIN kullanici k ON k.Id = t.kullanici_id
                WHERE t.kullanici_id = @kullaniciId
            ";

            var parameters = new DynamicParameters();
            parameters.Add("kullaniciId", kullaniciId);

            if (!string.IsNullOrWhiteSpace(donem))
            {
                sql += " AND FORMAT(t.donem, 'yyyy-MM') = @donem";
                parameters.Add("donem", donem);
            }

            if (odemeDurumu.HasValue)
            {
             
                parameters.Add("odemeDurumu", odemeDurumu.Value ? 1 : 0);
                sql += " AND t.odeme_durumu = @odemeDurumu";
            }

            if (!string.IsNullOrWhiteSpace(faturaNo))
            {
                sql += " AND t.fatura_no LIKE @faturaNo";
                parameters.Add("faturaNo", $"%{faturaNo}%");
            }

            sql += " ORDER BY t.donem DESC";

            return connection.Query<KullaniciBilgiModel>(sql, parameters).ToList();
        }
    }
}
