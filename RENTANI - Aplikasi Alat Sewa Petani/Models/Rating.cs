namespace RENTANI.Models
{
    public class Rating
    {
        public int IdRating { get; set; }
        public int Bintang { get; set; } // Nilai angka 1 sampai 5
        public string Keterangan { get; set; } // Contoh: 'Sangat Buruk', 'Sangat Baik'

        public Rating() { }
    }
}