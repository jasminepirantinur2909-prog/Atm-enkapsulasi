using System.ComponentModel.Design;
using System.Globalization;

string PIN = "12345";
decimal saldoawal = 10000000;
int percobaan = 0;
bool login = false;
while (percobaan < 3)
{
    Console.WriteLine("ATM MOKLET \n\n");
    Console.Write("Masukkan PIN Anda: ");
    string pin2 = (Console.ReadLine());
    if (PIN == pin2)
    {
        Console.WriteLine("Login Berhasil ");
        login = true;
        break;
    }
    else
    {
        percobaan++;
        Console.WriteLine("PIN Salah: Silahkan Coba Lagi \n");
    }

}
if (percobaan >= 3)
{
    Console.WriteLine("Percobaan Habis, Program Mati");
    return;


}


int pilihan;
do
{
    Console.WriteLine("Menu Utama ");
    Console.WriteLine("1. Cek Saldo ");
    Console.WriteLine("2. Tarik Tunai ");
    Console.WriteLine("3. Setor Tunai ");
    Console.WriteLine("4. Keluar ");
    Console.Write("Pilih Menu: ");
    pilihan = int.Parse(Console.ReadLine());

    switch (pilihan)
    {
        case 1:
            Console.WriteLine("Saldo Anda Saat Ini: " + saldoawal.ToString("C0", new CultureInfo("id-ID")));
            break;

        case 2:
            Console.Write("Masukan Nilai Nominal Uang Yang Ingin ditarik: ");
            decimal narikuang = decimal.Parse(Console.ReadLine());

            if (narikuang % 50000 != 0)
            {
                Console.WriteLine("Maaf ATM Hanya Mengeluarkan Kelipatan Rp 50.000 ");
            }
            else if (narikuang > saldoawal)
            {
                Console.WriteLine("Saldo Tidak Cukup");
            }
            else
            {
                saldoawal -= narikuang;
                Console.WriteLine("Tarik Tunai Berhasil, Sisa Saldo Anda: " + saldoawal.ToString("C0", new CultureInfo("id-ID")));
            }
            break;
        case 3:
            Console.Write("Masukan Nominal Setor uang Tunai");
            decimal setor = decimal.Parse(Console.ReadLine());
            saldoawal += setor;
            Console.WriteLine("Setor Tunai Berhasil. Saldo Anda Saat ini: " + saldoawal.ToString("C0", new CultureInfo("id-ID")));
            break;
        case 4:
            Console.WriteLine("Terima Kasih Telah Menggunakkan ATM Kami: ");
            break;

        default:
            Console.WriteLine("Pilihan Tidak Valid");
            break;
    }

}
while (pilihan != 4);
