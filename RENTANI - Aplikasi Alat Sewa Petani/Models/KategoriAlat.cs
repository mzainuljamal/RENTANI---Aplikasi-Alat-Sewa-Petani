namespace RENTANI.Models
{
    public class KategoriAlat
    {
        public int IdKategori { get; set; }
        public string NamaKategori { get; set; } // Contoh: 'Traktor', 'Sprayer', Pompa Air'

        public KategoriAlat() { }

        public KategoriAlat(int id, string nama)
        {
            IdKategori = id;
            NamaKategori = nama;
        }
    }
}