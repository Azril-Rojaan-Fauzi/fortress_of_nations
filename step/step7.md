# Step 7 — Testing, Verifikasi Balancing & Definition of Done

**Fase PRD:** Fase 7 (Testing)  
**Prasyarat:** Step 6 selesai.

---

## Prompt untuk Dijalankan

```text
Baca prd.md bagian 2, 7, 8, dan 13 (Definition of Done). Kerjakan Step 7: Verifikasi Menyeluruh & Testing untuk Fortress of Nations.

Tugas yang harus dikerjakan:
1. Jalankan seluruh EditMode Unit Test (dan buat PlayMode Test jika diperlukan) untuk memastikan:
   - `BalanceCalculator` lulus 100% (Scout 417, Carrier 3564, Drone 809, Reward 6/46/11, pembulatan `AwayFromZero`).
   - Simulasi Income dan TTE sesuai tabel bagian 7 (misalnya Tower Lv2: 1.90 menit, Riset Lv1: 1.93 menit, Tower Lv3: 2.51 menit, Riset Lv2: 1.77 menit).
   - Tidak ada angka balancing yang di-hardcode di script gameplay (semua dari ScriptableObject).

2. Lakukan audit fungsional berdasarkan **Definition of Done** (`prd.md` bagian 13):
   - Verifikasi seluruh layar di bagian 6 berfungsi tanpa tombol palsu.
   - Verifikasi Testing Mode (klik damage 20, koin bertambah, Reset Demo).
   - Verifikasi Panel Data Balancing menampilkan ketiga musuh berstatus "Seimbang" dan grafik Threat/Cost sesuai sheet.
   - Verifikasi upgrade mengubah stat di gameplay dan pembelian ditolak saat koin tidak cukup.
   - Verifikasi Pause (`Time.timeScale = 0`), Victory, dan Defeat menampilkan statistik yang benar.
   - Verifikasi performa: jalankan profil/pengujian untuk memastikan stabil di 60 FPS dengan Object Pooling aktif dan bebas memory leak / NullReferenceException.

3. Buat laporan ringkas hasil uji (termasuk temuan bug yang sudah diperbaiki dan panduan singkat skenario playtest untuk minimal 5 penguji, khususnya menguji efektivitas build Anti-Armor vs Armored Carrier).
```

---

## Checklist Verifikasi Step 7 (Definition of Done)
- [ ] Semua 10 poin Definition of Done di `prd.md` bagian 13 terpenuhi.
- [ ] Unit test & pengujian 5 level (15 wave + 2 boss) berjalan lancar tanpa error di Console.
- [ ] Build Windows (`.exe`) berhasil dibuat dan siap untuk playtest 20 sesi.
