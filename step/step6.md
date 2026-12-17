# Step 6 — Polish (Animasi, VFX, SFX & Aset Final)

**Fase PRD:** Fase 6 (Polish)  
**Prasyarat:** Step 5 selesai dan seluruh alur game berjalan lancar.

---

## Prompt untuk Dijalankan

```text
Baca prd.md bagian 10 dan 11 (Fase 6). Kerjakan Step 6: Polish untuk Fortress of Nations di Unity 6.2.

Tugas yang harus dikerjakan:
1. Implementasikan `AudioManager.cs` di `Assets/_Project/Scripts/Audio/`:
   - Kontrol terpisah untuk BGM (Main Menu & Gameplay) dan SFX (menyerang, musuh terkena hit, musuh kalah, koin terkumpul, klik tombol, konfirmasi upgrade, Victory, Defeat).
   - Terhubung ke slider Settings dan tersimpan di `SaveManager`.

2. Tambahkan VFX wajib (gunakan `ObjectPool<ParticleSystem>` atau pooling prefab efek):
   - Efek koin terkumpul (`#F2A33A`) + animasi `FloatingCoinText` `+N`.
   - Efek musuh terkena serangan (hit flash / partikel impact).
   - Efek/animasi musuh kalah (`#D64545` atau ledakan/fade out).
   - Efek konfirmasi saat upgrade tower/riset berhasil.
   - Animasi sederhana latar medan perang di Main Menu (FR-01) dan animasi saat Victory/Defeat.

3. Pastikan kualitas visual & UX:
   - Semua tombol memiliki feedback visual & audio saat hover, pressed, dan disabled.
   - Pastikan **tidak ada kotak polos** yang tersisa sebagai aset final (ganti semua placeholder sementara dengan sprite kartun 2D yang rapi untuk Scout, Carrier, Drone, 2 Boss, 5 Tower, Benteng, dan Latar sesuai palet PRD).
   - Perbarui `Assets/_Project/Art/LICENSES.md` untuk seluruh aset audio/visual eksternal yang dipakai.
```

---

## Checklist Verifikasi Step 6
- [ ] Semua efek wajib (koin terkumpul, hit musuh, musuh kalah, feedback tombol, konfirmasi upgrade) aktif dan di-pool.
- [ ] `AudioManager` memutar BGM dan SFX sesuai pengaturan volume yang tersimpan.
- [ ] Tidak ada kotak polos sebagai aset final; `LICENSES.md` lengkap.
