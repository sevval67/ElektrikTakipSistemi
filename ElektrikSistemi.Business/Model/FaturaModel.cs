namespace Elektriksistemi.Business.Models
{
    public class FaturaModel
    {
        public int Id { get; set; }
        public int kullanici_id { get; set; }
        public string Donem { get; set; }
        public decimal tuketim_tutari { get; set; } 
        public DateTime SonOdemeTarihi { get; set; }
        public bool OdemeDurumu { get; set; }
        public string fatura_no { get; set; }
    }
}
