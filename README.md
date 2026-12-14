# Jobsheet 3 C#

> **Repo Tugas Sekolah**
>
> Repo ini berisi pekerjaan tugas sekolah dan dikelola terutama untuk keperluan coursework/pembelajaran, bukan untuk penggunaan produksi.

## Deskripsi

Program konsol C# (.NET 8) untuk tugas Jobsheet 3. Program ini mendemonstrasikan
class `Fighter` pada namespace `PBO`: dua objek fighter dibuat, ditampilkan
daftar atributnya, lalu saling menyerang dan menyembuhkan diri.

## Isi Proyek

- `Fighter.cs` — class `Fighter` (namespace `PBO`) dengan field `Nama`,
  `Health`, dan `Level`, serta method `Attack(Fighter)` dan `Heal()`.
- `Program.cs` — entry point program. Membuat dua objek `Fighter`
  (`Alucard` dan `Balmond`), mencetak daftar hero, menjalankan pengujian
  method `Attack`/`Heal`, lalu mencetak health terkini kedua fighter.
- `Joobsheet 3 C#.csproj` — konfigurasi proyek .NET 8 (`OutputType` Exe).
- `Joobsheet 3 C#.sln` — solution file Visual Studio/.NET.

## Struktur Proyek

```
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

Persyaratan: .NET SDK 8.

```bash
dotnet build
dotnet run
```

Jalankan perintah di atas dari root repo.

## Lisensi

Proyek ini dilisensikan di bawah [MIT License](LICENSE).
