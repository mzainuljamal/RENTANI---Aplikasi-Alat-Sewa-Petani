using System;

namespace RENTANI.Models
{
    public abstract class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Nama { get; set; }
        public string Email { get; set; }
        public string NoHp { get; set; }
        public string Alamat { get; set; }
        public DateTime CreateAt { get; set; }

        public User() { }

        public bool Login(string u, string p)
        {
            return this.Username == u && this.Password == p;
        }

        public void Logout()
        {
            Console.WriteLine($"User {Username} keluar dari sistem.");
        }

        // Polymorphism: Wajib di-override kelas anak
        public abstract string GetRole();
    }
}