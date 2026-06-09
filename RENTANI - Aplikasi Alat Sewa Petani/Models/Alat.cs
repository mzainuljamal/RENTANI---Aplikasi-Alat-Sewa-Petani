namespace RENTANI.Models
{
    public class Alat
    {
        public int IdAlat { get; set; }
        public int IdPemilik { get; set; }
        public int? IdKategori { get; set; } // Berhubungan dengan KategoriAlat
        public string NamaAlat { get; set; }
        public string Deskripsi { get; set; }
        public decimal HargaPerHari { get; set; }
        public int Stok { get; set; }
        public string Kondisi { get; set; } // 'Baik', 'Rusak', 'Perbaikan'
        public string GambarPath { get; set; }
        public string Status { get; set; } // 'Tersedia', 'Disewa', 'Tidak Tersedia'

        // Relasi Objek (OOP Asosiasi)
        public KategoriAlat Kategori { get; set; }

        public Alat() { }

        public bool CekKetersediaan()
        {
            return this.Stok > 0 && this.Status == "Tersedia";
        }

        public void UpdateStok(int jumlah)
        {
            this.Stok += jumlah;
            this.Status = this.Stok <= 0 ? "Disewa" : "Tersedia";
        }
    }
}