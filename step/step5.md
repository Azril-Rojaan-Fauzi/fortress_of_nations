# Step 5 — Game Flow, Save System & Developer Panel

**Fase PRD:** Fase 5 (Game Flow)  
**Prasyarat:** Step 4 selesai.

---

## Prompt untuk Dijalankan

```text
Baca prd.md bagian 6.1, 6.2, 6.6, 6.7, 6.8, 9, dan 12 (R-12, R-18). Kerjakan Step 5: Game Flow & Developer Panel di Unity 6.2.

Tugas yang harus dikerjakan:
1. Implementasikan `SceneFlowManager.cs` (alur antar scene `MainMenu`, `LevelSelect`, `Gameplay`, `DevPanel`) dan `SaveManager.cs`:
   - `SaveManager` menyimpan dan memuat: level terbuka (default Level 1 terbuka), koin kumulatif & upgrade yang dimiliki (dibawa antar level sesuai R-18), serta pengaturan volume musik & SFX.

2. Lengkapi scene `MainMenu.unity` (FR-01 s/d FR-07):
   - Logo game & latar medan perang.
   - Tombol **Play Game** (ke `LevelSelect`), **How to Play** (panel tutorial singkat), **Enemy Codex** (panel informasi 3 musuh dibaca langsung dari `EnemyStats`: ilustrasi, HP, Armor, Speed, Threat, Cost, karakteristik, dan counter), **Settings** (slider volume musik & SFX), **Exit** (`Application.Quit()`).
   - Tombol **Developer Panel** hanya muncul/dapat diakses jika **Developer Mode** aktif (FR-07, R-12).

3. Lengkapi scene `LevelSelect.unity` (FR-10 s/d FR-13):
   - 5 kartu level (Level 1 terbuka; Level 2–5 terbuka setelah level sebelumnya dimenangkan).
   - Setiap kartu menampilkan pratinjau medan, indikator kesulitan, deskripsi, komposisi musuh & boss (jika ada), status terkunci/terbuka, serta tombol **Start Battle** dan **Back**.

4. Lengkapi panel **Pause**, **Victory**, dan **Defeat** di `Gameplay.unity` (bagian 6.6):
   - **Pause:** membekukan waktu (`Time.timeScale = 0`), tombol Resume, Restart, Settings, Main Menu.
   - **Victory:** muncul setelah 3 wave pada level selesai; menampilkan total musuh dikalahkan, total koin didapat, statistik, tombol **Continue** (membuka & lanjut ke level berikutnya / simpan progress) dan **Main Menu**.
   - **Defeat:** muncul saat HP benteng habis; menampilkan statistik, tombol **Retry**, dan **Main Menu**.

5. Lengkapi scene/panel **Developer Data Balancing Panel** (`DevPanel.unity`, FR-60 s/d FR-65):
   - Tabel perbandingan otomatis dari `EnemyStats`: HP, Damage, Speed, Cooldown, Armor, Cost, DPS, EffHP, PowerScore, Threat, Threat per Cost.
   - Penjelasan/contoh Coin Reward (`Cost × 0.4`).
   - Status balance per musuh: **"Seimbang"** bila deviasi Threat per Cost <= 15% dari rata-rata ketiganya, selain itu tampilkan peringatan.
   - Grafik perbandingan Threat per Cost (bar chart sederhana di UI).
   - Indikator **TTE per upgrade** (status sehat bila 1.5 sampai 6 menit).
   - Tombol simulasi: **Kalahkan Scout / Carrier / Drone**, **Beli Upgrade**, **Reset Demo**, dan baris status live.
```

---

## Checklist Verifikasi Step 5
- [ ] Navigasi penuh MainMenu → LevelSelect → Gameplay → Victory/Defeat → Level berikutnya terbuka berfungsi tanpa tombol palsu.
- [ ] `SaveManager` menyimpan progress level, koin/upgrade, dan volume audio dengan benar.
- [ ] Enemy Codex membaca data langsung dari `EnemyStats` (bukan teks hard-coded).
- [ ] Developer Data Balancing Panel menampilkan ketiga musuh berstatus **"Seimbang"** dan TTE berada di rentang 1.5–6 menit.
