using System;

namespace RENTANI.Models
{
    public class Penyewa : User
    {
        public int IdPenyewa { get; set; }
        public string Nik { get; set; }
        public string Pekerjaan { get; set; }

        public Penyewa() { }

        public override string GetRole()
        {
            return "Penyewa";
        }

        public void AjukanSewa(Alat a, DateTime t) { }
        public void BatalkanSewa(int id) { }
    }
}