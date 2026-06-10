using Npgsql;
using RENTANI;
using RENTANI.Helpers;
using System.Windows.Forms;

try
{
    using var conn = DatabaseHelper.GetConnection();
    conn.Open();

    using var cmd = new NpgsqlCommand(
        "SELECT current_database();",
        conn);

    string dbName = cmd.ExecuteScalar()?.ToString() ?? "";

    MessageBox.Show(
        $"Berhasil terhubung ke database: {dbName}",
        "Sukses");
}
catch (Exception ex)
{
    MessageBox.Show(
        ex.Message,
        "Gagal Koneksi");
}

Application.Run(new RENTANI___Aplikasi_Alat_Sewa_Petani.Views.LoginViews());