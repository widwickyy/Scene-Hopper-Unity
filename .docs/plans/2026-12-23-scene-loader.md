# SceneLoader dan SceneNames: rencana implementasi

**Spec:** `.docs/specs/2026-12-23-scene-loader-design.md`

**Batasan:** Unity 2022.3, tanpa dependency baru, setiap file baru punya `.meta`, log dan komentar kode berbahasa Inggris seperti kode yang ada.

## Task 1: Generator (`Editor/SceneNamesGenerator.cs`)

- [x] Tes di `Tests/Editor/SceneNamesGeneratorTests.cs`: karakter tidak sah, keyword, nama class, nama kembar, rename, rename beruntun, rename balik, nama lama dipakai scene lain, scene dihapus, alias dihapus manual, urutan Build Settings berubah, CRLF.
- [x] `internal static string Generate(IEnumerable<(string guid, string path)> scenes, string existing, List<string> warnings)`. Fungsi murni tanpa API Unity. File lama dibaca lewat komentar `// guid:<guid>` di tiap baris.

## Task 2: Pembaruan otomatis (`Editor/SceneNamesUpdater.cs`)

- [x] Pemicu: domain reload, `EditorBuildSettings.sceneListChanged`, dan perubahan pada `.unity` atau `SceneNames.cs`.
- [x] Hanya menulis kalau isi berubah. File `SceneNames.cs` milik pengguna yang bukan hasil generate tidak ditimpa.

## Task 3: `Runtime/SceneLoader.cs`

- [x] Method sesuai tabel di spec. Validasi sebelum memuat.

## Task 4: Rilis

- [x] README, CHANGELOG, `package.json` 1.1.0.

## Fokus review

- Nama kembar tidak boleh bertukar tujuan saat urutan Build Settings berubah.
- Generate berulang tanpa perubahan harus menghasilkan isi yang sama (tidak memicu kompilasi terus-menerus).
- Checkout Git dengan CRLF tidak boleh memicu penulisan ulang.
- `LoadNext` dari scene di luar Build Settings tidak boleh memuat scene indeks 0.
- Callback progres tidak boleh dipanggil setelah scene lama hancur.
