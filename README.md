# Jobsheet 3 C#

> **Repo Tugas Sekolah**
>
> Repo ini dibuat untuk keperluan tugas sekolah dan dikelola terutama untuk coursework/pembelajaran, bukan untuk penggunaan produksi.

## Deskripsi

Program konsol C# (.NET 8) ini dibuat untuk mengerjakan tugas Jobsheet 3.
Di dalamnya terdapat class `Fighter` pada namespace `PBO`. Program membuat
dua objek fighter, menampilkan data keduanya, lalu menjalankan serangan dan
penyembuhan sebelum mencetak `Health` terakhir mereka.

## Isi Proyek

- `Fighter.cs`: berisi class `Fighter` pada namespace `PBO`, dengan field `Nama`, `Health`, dan `Level`, serta method `Attack(Fighter)` dan `Heal()`.
- `Program.cs`: file utama yang dijalankan pertama kali, membuat dua objek `Fighter` (`Alucard` dan `Balmond`), mencetak daftar hero, mencoba method `Attack` dan `Heal`, lalu mencetak `Health` terkini kedua fighter.
- `Joobsheet 3 C#.csproj`: konfigurasi proyek .NET 8 dengan `OutputType` Exe.
- `Joobsheet 3 C#.sln`: file solution untuk dibuka di Visual Studio atau alat .NET lain.

## Struktur Proyek

```text
.
├── .github/
│   └── PULL_REQUEST_TEMPLATE.md
├── .gitattributes
├── .gitignore
├── CODE_OF_CONDUCT.md
├── CONTRIBUTING.md
├── Fighter.cs
├── Joobsheet 3 C#.csproj
├── Joobsheet 3 C#.sln
├── LICENSE
├── Program.cs
├── README.md
└── SECURITY.md
```

## Cara Menjalankan

Prasyarat: .NET SDK 8.

```bash
dotnet build
dotnet run
```

Jalankan kedua perintah itu dari folder utama repo.

## Lisensi

Lisensi proyek ini adalah MIT. Baca berkas [LICENSE](LICENSE) untuk isi lengkapnya.
