using System;

namespace RENTANI.Models
{
    public class Penyewaan
    {
        // 1. Atribut Utama Transaksi Sewa
        public int IdPenyewaan { get; set; }
        public int IdPenyewa { get; set; }
        public int IdAlat { get; set; }
        public DateTime TglMulai { get; set; }
        public DateTime TglSelesai { get; set; }
        public int DurasiHari { get; set; }
        public decimal TotalHarga { get; set; }
        public string Status { get; set; } // 'Menunggu', 'Disetujui', 'Selesai', 'Dibatalkan'
        public string Catatan { get; set; }

        // 2. Atribut Ulasan (Menyatu di Penyewaan sesuai struktur ERD database)
        public int? IdRating { get; set; } // Nullable, diisi kalau sudah selesai sewa
        public string KomentarUlasan { get; set; }
        public DateTime? TglUlasan { get; set; }

        // Relasi Objek Asosiasi ke Master Rating jika diperlukan di program
        public Rating DetailRating { get; set; }
        public Alat DetailAlat { get; set; }

        public Penyewaan() { }

        // METHOD 1: Menghitung finansial sewa
        public decimal HitungTotal(decimal hargaPerHariAlat)
        {
            TimeSpan selisih = TglSelesai.Date - TglMulai.Date;
            this.DurasiHari = selisih.Days <= 0 ? 1 : selisih.Days;
            this.TotalHarga = this.DurasiHari * hargaPerHariAlat;
            return this.TotalHarga;
        }

        // METHOD 2: Mengisi ulasan langsung di dalam transaksi penyewaan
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