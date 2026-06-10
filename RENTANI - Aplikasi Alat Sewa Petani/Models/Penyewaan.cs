using System;

namespace RENTANI.Models
{
    public class Penyewaan
    {
        public int IdPenyewaan { get; set; }
        public int IdPenyewa { get; set; }
        public int IdAlat { get; set; }
        public DateTime TglMulai { get; set; }
        public DateTime TglSelesai { get; set; }
        public int DurasiHari { get; set; }
        public decimal TotalHarga { get; set; }
        public string Status { get; set; }
        public string Catatan { get; set; }

        public int? IdRating { get; set; }
        public string KomentarUlasan { get; set; }
        public DateTime? TglUlasan { get; set; }

        public Rating DetailRating { get; set; }
        public Alat DetailAlat { get; set; }

        public Penyewaan() { }


        public decimal HitungTotal(decimal hargaPerHariAlat)
        {
            TimeSpan selisih = TglSelesai.Date - TglMulai.Date;
            this.DurasiHari = selisih.Days <= 0 ? 1 : selisih.Days;
            this.TotalHarga = this.DurasiHari * hargaPerHariAlat;
            return this.TotalHarga;
        }


        public void BeriUlasan(int idRating, string komentar)
        {
            if (this.Status != "Selesai")
                throw new Exception("Belum bisa memberi ulasan sebelum status sewa 'Selesai'!");

            this.IdRating = idRating;
            this.KomentarUlasan = komentar;
            this.TglUlasan = DateTime.Now;
        }

        public void Verifikasi(bool ok)
        {
            this.Status = ok ? "Disetujui" : "Ditolak";
        }

        public void Batalkan()
        {
            this.Status = "Dibatalkan";
        }
    }
}