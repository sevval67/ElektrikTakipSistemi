namespace Elektriksistemi.Business.Models
{
    public class AylikTuketimModel
    {
        public int KullaniciId { get; set; }
        public int Yil { get; set; }
        public int Ay { get; set; }
        public decimal TuketimMiktari { get; set; }
        public decimal TuketimTutari { get; set; }
        public string? Donem { get; set; }
    }
}