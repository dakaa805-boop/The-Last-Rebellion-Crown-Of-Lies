# The Last Rebellion, Crown of Lies

## Jalankan di Unity

Gunakan Unity `6000.6.4f1`, lalu buka scene `Assets/Project/Scenes/Login.unity`. Login dan menu utama adalah scene terpisah; Login menjadi scene pertama untuk build Windows.

## Akun dan penyimpanan

Gunakan **MASUK DENGAN EMAIL / GOOGLE** untuk membuka Unity Player Accounts. Login dikelola Unity Authentication dan progres online disimpan dengan Cloud Save. Versi package yang dipakai: Authentication `3.8.1`, Cloud Save `3.4.2`.

Mode lokal/offline tersedia lewat **MASUK LOKAL** atau **BUAT AKUN LOKAL**. Nama akun lokal 3–16 karakter (huruf, angka, dan garis bawah); password minimal 6 karakter. Password disimpan sebagai hash PBKDF2. Akun lokal tersimpan hanya di perangkat ini dan tidak disinkronkan.

Sebelum login online digunakan, aktifkan **Unity Player Accounts** di Unity Dashboard untuk project yang sudah terhubung, sertakan platform PC, dan aktifkan provider email/password serta Google. Aktifkan juga **Cloud Save**. Unity Player Accounts menyediakan alur login lewat browser; Cloud Save menyimpan data pemain melalui SDK. [Panduan Unity Player Accounts](https://docs.unity.com/en-us/authentication/unity-player-accounts), [panduan Cloud Save](https://docs.unity.com/en-us/cloud-save/get-started).

## Build Windows

Buka project dengan Unity lalu gunakan menu **Tools > Build Windows x64**. Hasil build dibuat di `Builds/Windows/` bersama folder data dan DLL yang dibutuhkan executable.
