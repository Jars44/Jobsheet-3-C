# Jobsheet 3 C#

> **Repo Tugas Sekolah**
>
> Repo ini dibuat untuk keperluan tugas sekolah dan dikelola terutama untuk coursework/pembelajaran, bukan untuk penggunaan produksi.

## Deskripsi

Repo ini berisi satu proyek program konsol C# untuk .NET 8 guna mengerjakan tugas Jobsheet 3. Semua kode proyek berada di folder utama repo, tanpa subfolder terpisah untuk tiap latihan. Isi proyeknya berlatih membuat class `Fighter` pada namespace `PBO`, mengisi atribut dua objek fighter, lalu menjalankan method serangan dan penyembuhan dan mencetak `Health` terakhir keduanya.

## Isi Proyek

- `Fighter.cs`: definisi class `Fighter` pada namespace `PBO`, dengan tiga field publik, yaitu `Nama` bertipe string, `Health` bertipe int, dan `Level` bertipe int.
- `Fighter.cs`: method `Attack(Fighter musuh)` menerima satu objek fighter lain sebagai parameter, memeriksa apakah penyerang masih hidup lewat `Level`-nya, lalu mengurangi `Health` lawan sebesar damage 10 dikali `Level` penyerang.
- `Fighter.cs`: method `Attack(Fighter musuh)` juga menahan `Health` lawan agar tidak turun di bawah 0, mengurangi `Level` lawan sebanyak 1 bila `Health` lawan mencapai 0, dan mencetak pesan bahwa lawan sudah mati bila `Level` lawan ikut mencapai 0.
- `Fighter.cs`: method `Heal()` menambah `Health` pemilik objek sebesar 5 dikali `Level`-nya, dengan batas atas 100, dan hanya mencetak pesan penolakan bila fighter sudah mati atau `Health`-nya sudah mencapai 100.
- `Program.cs`: titik mulai program, memakai `using PBO;` lalu membuat dua objek `Fighter` dengan nilai langsung di dalam kode, yaitu Alucard dengan `Health` 100 dan `Level` 4, serta Balmond dengan `Health` 80 dan `Level` 9.
- `Program.cs`: program tidak meminta input dari pengguna, melainkan mencetak daftar kedua hero, menjalankan `hero.Attack(hero2)`, `hero2.Attack(hero)`, dan `hero.Heal()` secara berurutan, lalu mencetak `Health` terkini keduanya.
- `Joobsheet 3 C#.csproj`: konfigurasi proyek .NET 8 dengan `TargetFramework` net8.0, `OutputType` Exe, `ImplicitUsings` aktif, dan `Nullable` aktif.
- `Joobsheet 3 C#.sln`: file solution Visual Studio yang memuat satu proyek `Joobsheet 3 C#`, dengan konfigurasi Debug|Any CPU dan Release|Any CPU.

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

Jalankan kedua perintah itu dari folder utama repo. Program tidak menunggu input dari keyboard, karena nama hero, `Health`, dan `Level` keduanya sudah ditulis langsung di `Program.cs`. Hasil akhir yang dicetak program adalah Alucard dengan `Health` 30 dan Balmond dengan `Health` 40, setelah keduanya saling menyerang dan Alucard mendapat giliran `Heal()`.

## Lisensi

Lisensi proyek ini adalah MIT. Baca berkas [LICENSE](LICENSE) untuk isi lengkapnya.
