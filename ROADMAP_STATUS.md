# Crown of Ashes — Status terhadap Roadmap Master

Pembaruan: 15 Desember 2026. Dokumen master yang dirujuk berada di folder Downloads dan tetap menjadi acuan cerita/desain.

Status berikut membedakan kode yang sudah ada dari fitur yang sudah dimainkan dan diverifikasi. Build Windows berhasil dibuat, tetapi ini belum memenuhi definisi game selesai pada dokumen master.

## Implementasi yang sudah masuk

- **Login scene terpisah:** scene Login menjadi entry point; tersedia alur akun lokal/offline dan Unity Player Accounts.
- **Akun lokal:** penyimpanan kredensial menggunakan PBKDF2, bukan password mentah.
- **Akun online:** kode memakai Unity Authentication / Player Accounts dan Cloud Save. Tersedia pemilihan save lokal atau cloud saat keduanya berbeda.
- **Penyimpanan progres lokal:** health, mana, gold, inventory, equipment, relic, area, quest, dan story disertakan dalam save; ada autosave dan pemulihan saat player siap.
- **Catalog item:** item dapat dipulihkan memakai ID stabil, serta equipment dan relic menyediakan capture/restore.
- **Siklus menu:** New Game mereset progres player dan Continue memuat area terakhir melalui bootstrapper persisten.
- **Quest awal:** New Game kini menerima QUEST_001 secara otomatis; quest pertama memakai teks Indonesia, targetnya sesuai trigger/encounter hutan, dan assetnya tidak lagi bernama template.
- **Progress bab pertama:** kemenangan BATTLE_001 kini menandai CHAPTER_01 selesai dan membuka chapter berikutnya, tetapi alur Chapter 2 belum dibuat dan perubahan ini belum diuji dalam game.
- **Scene release:** komponen debug untuk menghapus save, memaksa quest/chapter, dialog, dan encounter dinonaktifkan pada MainMenu/ForsakenWoods.
- **Dialog awal:** tiga dialog Liem yang sudah ada dirapikan ke bahasa Indonesia tanpa mengubah garis besar cerita.
- **Boss safety:** pemeriksaan diagnostik panel kemenangan kini tidak dereferensiasi panel yang kosong saat boss mati.
- **Lifecycle:** Bootstrapper mengangkat manager inti dari Canvas ke root persisten; UI gameplay dibuat hanya ketika belum ada.
- **Combat patch M09.5:** melee memakai jarak konfigurasi dan satu target tidak menerima hit ganda dari beberapa collider; Heavy Slash memiliki telegraph 0,45 detik dan memeriksa ulang jarak sebelum damage.
- **Nilai prefab awal:** nilai combat/player yang jelas salah sudah dibetulkan, termasuk HP awal, gold, infusion, dan fireball.
- **Build:** Windows x64 terakhir berhasil dibuat sebelum perubahan quest/dialog di atas; log ada di `Logs/save-foundation-build.log`. Build ulang untuk perubahan terbaru tertahan karena Unity Licensing Client gagal tersambung dalam batch mode. Kode/asset patch terbaru belum dikompilasi atau dimainkan, dan executable yang ada belum memuat patch itu.

## Status milestone

| Phase roadmap | Status | Batas verifikasi |
| --- | --- | --- |
| 0 Audit dan stabilisasi | PARTIAL | Proyek dibuka dan dibuild; audit menyeluruh seluruh scene/runtime belum tuntas. |
| 1 Persistent foundation dan UI | IMPLEMENTED, PLAYTEST NEEDED | Lifecycle sudah diperbaiki di kode; perpindahan scene berulang dan duplikasi UI belum diuji dalam sesi gameplay. |
| 2 Core gameplay | PARTIAL | Perbaikan hit detection/telegraph sudah dibuild; seluruh musuh, sihir, wave, boss, dan encounter belum dimainkan sampai selesai. |
| 3 Progression dan item economy | PARTIAL | Save/capture/restore serta catalog tersedia; transaksi/shop/reward dan load berulang perlu QA. |
| 4 Story, quest, save integration | PARTIAL | QUEST_001 sekarang diterima pada New Game dan objective-nya terhubung ke dialog/musuh/lokasi; build dan alur quest belum diverifikasi. Cerita lengkap belum tersambung. |
| 5 Party/companion | BLOCKED ON DESIGN | Jumlah anggota, cara kontrol, perilaku AI, dan roster masih TBD dalam master roadmap. |
| 6 Seluruh chapter | NOT COMPLETE | Ada beberapa scene dan dua chapter data; jalur cerita prologue sampai epilogue belum dapat dimainkan sebagai satu permainan. |
| 7 Akun/database/online-offline | CODE PARTIAL, DASHBOARD BLOCKED | Provider Unity sudah dipilih sebelumnya dan kode SDK ada; Dashboard belum dikonfigurasi/ditautkan dan login email/Google serta Cloud Save belum diuji dengan akun nyata. Jika cloud gagal, save lokal tetap dipakai tetapi retry/conflict recovery saat koneksi kembali belum diverifikasi. |
| 8 UI/UX/audio/visual polish | NOT COMPLETE | Belum ada review polish dan resolusi PC menyeluruh. |
| 9 QA dan balancing | NOT STARTED | Belum ada full playtest New Game sampai epilogue atau pengujian sistematis seluruh save/scene/combat. |
| 10 Release preparation | BLOCKED ON BUILD | Executable dari build sukses sebelumnya ada, tetapi belum diperbarui dengan patch quest/dialog terbaru karena layanan lisensi Unity batch gagal. QA, konten, layanan, dan konfigurasi release juga belum beres. |

## Penghalang untuk menyelesaikan game sesuai definisi roadmap

1. Unity Dashboard project perlu mengaktifkan Player Accounts (email dan Google) serta Cloud Save. Konfigurasi ini memerlukan akses ke project/account Unity yang terhubung.
2. Keputusan party/companion belum ada. Jangan menentukan sendiri roster, batas anggota, atau model kontrol.
3. Beberapa jembatan cerita yang ditandai TBD pada master roadmap perlu diputuskan: bagaimana Prince 2 melakukan reformasi setelah ditangkap, serta nasib akhir Liem dan Hwan.
4. Konten wajib per chapter (objective, dialog/cutscene, encounter, reward, checkpoint, dan transisi) masih harus diproduksi dan disatukan.
5. Seluruh alur utama harus dimainkan pada build Windows, termasuk login yang dikonfigurasi, save/load, transisi berulang, boss akhir, dan epilogue.

## Langkah berikutnya

- Selesaikan QA interaksi scene dan sistem inti setelah konfigurasi Unity tersedia.
- Kunci keputusan desain yang masih TBD, lalu produksi chapter linear berdasarkan lore master.
- Lengkapi sinkronisasi online yang dapat pulih dari gangguan jaringan tanpa menimpa save yang belum dipilih saat konflik.
- Playtest build dari login/New Game sampai ending, perbaiki blocker, lalu buat build release final.
- Pulihkan koneksi Unity Licensing Client, lalu build ulang agar executable memuat patch quest/dialog terbaru.
