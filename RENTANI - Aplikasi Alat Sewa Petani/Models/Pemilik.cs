using System;
using System.Collections.Generic; // WAJIB ada untuk mendukung tipe data List<>

namespace RENTANI.Models
{
    public class PemilikRental : User
    {
        public int IdPemilik { get; set; }
        public string NamaUsaha { get; set; }
        public string Rekening { get; set; }
        public string AlamatUsaha { get; set; }

        public PemilikRental() { }

        public override string GetRole()
        {
            return "Pemilik";
        }

        // PENTING: Pastikan memanggil properti 'NamaAlat', bukan 'Nama'
        public void TambahAlat(Alat a)
        {
            Console.WriteLine($"Alat {a.NamaAlat} berhasil ditambahkan ke inventaris.");
        }

        public void UbahAlat(Alat a)
        {
            Console.WriteLine($"Data alat {a.NamaAlat} berhasil diperbarui.");
        }

        public void HapusAlat(int id)
        {
            Console.WriteLine($"Alat dengan ID {id} berhasil dihapus.");
        }

        public void VerifikasiSewa(int id, bool ok) { }

        public void KonfirmasiBayar(int id) { }

        public decimal LihatPendapatan() => 0;

        // Ditambahkan agar sesuai 100% dengan Class Diagram laporan kamu
        public void CetakLaporan(DateTime d1, DateTime d2) { }

        // Mengembalikan daftar transaksi penyewaan yang berisi ulasan data rating master
        public List<Penyewaan> LihatUlasan()
        {
            return new List<Penyewaan>();
        }
    }
}