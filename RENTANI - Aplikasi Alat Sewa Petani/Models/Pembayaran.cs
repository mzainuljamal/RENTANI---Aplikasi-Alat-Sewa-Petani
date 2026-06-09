using System;

namespace RENTANI.Models
{
    public class Pembayaran
    {
        public int IdBayar { get; set; }
        public int IdPenyewaan { get; set; }
        public int? IdMetode { get; set; }
        public decimal Jumlah { get; set; }
        public string BuktiTransfer { get; set; }
        public DateTime TglBayar { get; set; }
        public string Status { get; set; } // 'Menunggu Konfirmasi', 'Lunas', 'Ditolak'

        public Pembayaran() { }

        public void Konfirmasi(bool sah)
        {
            this.Status = sah ? "Lunas" : "Ditolak";
        }

        public void UploadBukti(string pathFile)
        {
            this.BuktiTransfer = pathFile;
            this.TglBayar = DateTime.Now;
            this.Status = "Menunggu Konfirmasi";
        }
    }
}