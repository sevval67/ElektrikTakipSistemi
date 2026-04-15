using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using Elektriksistemi.Business.Models;

namespace ElektrikSistemi.Business.Services
{
    public class TuketimService
    {
        private readonly IConfiguration _configuration;

        public TuketimService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

     
        public void TuketimEkle(KullaniciBilgiModel model)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection")))
            {
                var sql = @"
                    INSERT INTO tuketim (kullanici_id, donem, tuketim_miktari, tuketim_tutari, sayac_no, son_odeme_tarihi, fatura_no, odeme_durumu)
                    VALUES (@KullaniciId, @Donem, @TuketimMiktari, @TuketimTutari, @SayacNo, @SonOdemeTarihi, @FaturaNo, @OdemeDurumu)";

                connection.Execute(sql, new
                {
                    KullaniciId = model.KullaniciId,
                    Donem = model.Donem,
                    TuketimMiktari = model.TuketimMiktari,
                    TuketimTutari = model.TuketimTutari,
                    SayacNo = model.SayacNo,
                    SonOdemeTarihi = model.SonOdemeTarihi,
                    FaturaNo = model.FaturaNo,
                    OdemeDurumu = model.OdemeDurumu
                });
            }
        }

      
        public List<KullaniciBilgiModel> TuketimleriGetir(int kullaniciId)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection")))
            {
                var sql = "SELECT * FROM tuketim WHERE kullanici_id = @KullaniciId ORDER BY donem DESC";
                return connection.Query<KullaniciBilgiModel>(sql, new { KullaniciId = kullaniciId }).AsList();
            }
        }

       

        
        public void TuketimGuncelle(KullaniciBilgiModel model)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DbConnection")))
            {
                var sql = @"
                    UPDATE tuketim SET
                        tuketim_miktari = @TuketimMiktari,
                        tuketim_tutari = @TuketimTutari,
                        sayac_no = @SayacNo,
                        son_odeme_tarihi = @SonOdemeTarihi,
                        fatura_no = @FaturaNo,
                        odeme_durumu = @OdemeDurumu
                    WHERE Id = @Id";

                connection.Execute(sql, new
                {
                    Id = model.Id,
                    TuketimMiktari = model.TuketimMiktari,
                    TuketimTutari = model.TuketimTutari,
                    SayacNo = model.SayacNo,
                    SonOdemeTarihi = model.SonOdemeTarihi,
                    FaturaNo = model.FaturaNo,
                    OdemeDurumu = model.OdemeDurumu
                });
            }
        }

      
    }
}
