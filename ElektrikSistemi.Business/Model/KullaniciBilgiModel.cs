using System;

namespace Elektriksistemi.Business.Models
{
    public class KullaniciBilgiModel
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }            
        public DateTime Donem { get; set; }            
        public int TuketimMiktari { get; set; }
        public int? TuketimTutari { get; set; }
        public string SayacNo { get; set; }              
        public DateTime? SonOdemeTarihi { get; set; }   
        public string FaturaNo { get; set; }            
        public string OdemeDurumu { get; set; }         
        public string KullaniciAdi { get; set; }
    }
}
