# Desain: SceneLoader dan SceneNames

## Tujuan

Scene mudah dipanggil dari script game, dan nama scene terdaftar otomatis. Developer tidak menulis string nama scene, dan rename scene tidak merusak kode pemanggil.

**Di luar cakupan:** transisi fade, UI loading screen, preload isi scene, Addressables, dan pengubahan otomatis pada script pengguna.

## Pendekatan

| Pilihan | Untung | Rugi |
|---|---|---|
| **A. Konstanta dari Build Settings (dipilih)** | Satu daftar, typo tertangkap saat kompilasi, tanpa pencarian saat runtime | Butuh alias agar rename aman |
| B. Aset registry manual | Alias bebas | String rawan typo, daftar harus dijaga sama dengan Build Settings |

## SceneLoader (`Runtime/`)

Assembly baru `com.widwickyy.sceneswitcher.runtime`, namespace `SceneSwitcher`, ikut ke build.

| Method | Perilaku |
|---|---|
| `Load(scene)` | Mengganti scene aktif |
| `LoadAsync(scene, onProgress, onComplete)` | Mengembalikan `AsyncOperation`. Kedua callback opsional. Progres bernilai 0 sampai 1 |
| `LoadAdditive(scene)` | Menambahkan scene tanpa menutup yang lain |
| `Unload(scene)` | Menutup scene yang sedang dimuat |
| `Reload()` | Memuat ulang scene aktif |
| `LoadNext()` / `LoadPrevious()` | Mengikuti urutan Build Settings |

- Scene yang tidak bisa dimuat: tulis error berisi nama scene, lalu tidak melakukan apa-apa. `LoadAsync` mengembalikan `null` dan tidak memanggil callback.
- `LoadNext` di scene terakhir dan `LoadPrevious` di scene pertama: tulis warning, tetap di scene yang sama.
- Tidak membuat GameObject tersembunyi.

## SceneNames (kode hasil generate)

- `Assets/SceneSwitcher/SceneNames.cs` dibuat otomatis setelah package terpasang, tanpa menu atau langkah manual.
- Kalau Build Settings belum berisi scene aktif, file dibuat saat scene pertama ditambahkan.
- Kalau file dihapus, package membuatnya lagi. Alias lama tidak ikut kembali.
- File boleh dipindah, misalnya ke folder dengan asmdef sendiri. Generator memperbarui file di lokasi barunya.
- Isinya satu `const string` berisi path untuk setiap scene yang aktif di Build Settings. GUID scene dicatat di file yang sama, sehingga ikut version control.
- Pemicu: editor dibuka atau script selesai dikompilasi, Build Settings berubah, atau scene diganti nama atau dipindah di Unity. File hanya ditulis kalau isinya berubah.

### Aturan nama

- Karakter yang tidak sah menjadi `_`: `Level 1` menjadi `Level_1`.
- Nama yang diawali angka, keyword C#, atau sama dengan nama class diberi awalan `_`.
- Nama kembar diberi awalan nama folder: `World1_Main` dan `World2_Main`. Kalau masih kembar, ditambah nomor.

### Alias

- Kalau nama konstanta untuk suatu GUID berubah, nama lama tetap ada sebagai `[Obsolete]` yang menunjuk ke nama baru. Pemanggil mendapat warning, bukan error.
- Rename beruntun: semua nama lama menunjuk ke nama terbaru.
- Nama dikembalikan seperti semula: alias untuk nama itu hilang.
- Scene lain memakai nama lama: scene itu yang menang, alias dihapus, dan Console menampilkan warning.
- Scene dihapus atau dinonaktifkan di Build Settings: konstanta dan aliasnya hilang.
- Alias dibersihkan dengan menghapus barisnya dari file.

## Pengujian

- Tes EditMode untuk aturan nama dan alias, tanpa bergantung pada aset proyek.
- Kompilasi dan perilaku di Unity 2022.3 harus dites manual, karena Unity tidak tersedia di lingkungan pengembangan ini.

## Dokumentasi dan rilis

README (penggunaan, referensi asmdef, dan klaim "Editor only" yang tidak lagi benar), CHANGELOG, dan versi `1.1.0`.

## Diserahkan ke pembuat

Format pencatatan GUID di file, pembagian file di `Editor/`, dan teks pesan log.
