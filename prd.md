# PRD: Fortress of Nations

Product Requirements Document · Game 2D Unity 6.2 · **Versi 0.3** (18 Desember 2026)

Tim: Adam Bani Khairil Anam, Azril Rojaan Fauzi, Haidir Ahmad Gumelar, Naufal Arizal Fiqri

Sumber: GDD final, Tugas 4 Bagian A (Balancing), gambar mockup UI, dan Master Game Development Prompt.

Perubahan dari v0.2: data musuh, rumus Threat, level, dan ekonomi sekarang diambil dari dokumen Balancing (bukan dari mockup); cakupan berubah menjadi 5 level dan 15 wave; risiko R-01, R-02, R-03, R-10 selesai.

## 1. Ringkasan Produk

Fortress of Nations adalah game tower defense 2D bertampilan samping. Pemain bertahan dari musuh darat dan udara, mendapat koin hanya dari mengalahkan musuh, lalu memakai koin untuk membangun dan meningkatkan pertahanan. Dibuat dengan **Unity 6.2 (6000.2), template 2D (URP)**.

Loop inti: **Musuh muncul → Pemain menyerang → Musuh kalah → Koin diberikan → Upgrade pertahanan → Musuh lebih kuat.**

### Dua mode gameplay

| Mode | Isi | Status |
|---|---|---|
| **Prototype / Testing Mode** | Musuh lurus ke kiri, klik musuh = damage uji 20, koin bertambah, Beli Upgrade, Reset Demo, panel Data Balancing | Sudah ada (GDD). Harus dipertahankan |
| **Tower Defense Mode** | Tower menyerang otomatis, 5 level (15 wave), Upgrade Center, Victory/Defeat | Usulan (GDD: fitur masa depan; dokumen Balancing mendefinisikan isinya) |

### Label sumber

- **[GDD]** tertulis di GDD.
- **[BAL]** dari dokumen Balancing (Tugas 4 Bagian A dan sheet-nya).
- **[MOCK]** hanya ada di mockup.
- **[MASTER]** diminta Master Prompt, belum ada di GDD. Berstatus usulan.

Bila sumber bertentangan, urutan prioritas: **[GDD] > [BAL] > [MASTER] > [MOCK]**.

## 2. Tujuan dan Metrik Keberhasilan

1. Loop Action → Reward → Upgrade menyenangkan dan seimbang.
2. Tiga musuh menuntut strategi berbeda; pemain memilih build, bukan satu build dominan.
3. Semua angka balancing dibaca dari data (ScriptableObject yang sinkron dengan sheet), bukan kode.

| Metrik | Target | Sumber |
|---|---|---|
| Threat per Cost | Deviasi maksimal 15% dari rata-rata ketiga musuh | [GDD] [BAL] |
| TTE per upgrade | 1,5 sampai 6 menit | [GDD] [BAL] |
| Rasio Player Power / Difficulty | 0,90 sampai 1,15 (zona flow) | [BAL] |
| Selisih efektivitas rata-rata antar build | Maksimal 5% | [BAL] |
| Rasio efisiensi upgrade Tower vs Riset | Di bawah 1,5 | [BAL] |
| Sesi penuh tanpa crash; 60 FPS | 20 dari 20 uji | usulan |

Semua target [BAL] masih asumsi desain dan harus dibuktikan di playtest.

## 3. Kesesuaian Sumber

### 3.1 Dokumen Balancing terhadap GDD

| Item | GDD | Balancing | Status |
|---|---|---|---|
| Scout | HP 60, Speed 3 | HP 60, Speed 3 | Sesuai |
| Carrier | HP 240, Armor 40% | HP 240, Armor 40% | Sesuai |
| Drone | Speed 2,5, Threat 809, Cost 28 | Speed 2,5, Threat 809, Cost 28 | Sesuai |
| Range Mult | Scout 1,0; Carrier 1,1; Drone 1,3 | Cocok dengan rumus Threat | Sesuai |
| Toleransi Threat per Cost | 15% | 15% terhadap rata-rata (deviasi maksimum 3,7%) | Sesuai |
| TTE | 1,5 sampai 6 menit | 1,77 sampai 2,51 menit | Sesuai |
| Reward | Cost × 0,4 | Cost × 0,4, efisiensi kill 90% | Sesuai |
| Level, wave, boss, banyak tower | Tidak ada (wave dan tower: fitur masa depan) | 5 level, 15 wave, 2 boss, 5 jenis tower | **Perluasan** |

### 3.2 Mockup menyimpang dari Balancing

Mockup memuat angka yang tidak cocok dengan sheet. Angka sheet yang dipakai. Mockup perlu dibuat ulang atau angkanya dikoreksi.

| Item | Mockup | Sheet (dipakai) |
|---|---|---|
| Scout | Armor 0%, Threat 150, Cost 12 | Armor 5%, Threat 417, Cost 14 |
| Carrier | Speed 1,5, Threat 412, Cost 20 | Speed 1,0, Threat 3.564, Cost 115 |
| Drone | HP 120, Armor 0% | HP 80, Armor 10% |
| Contoh reward | Carrier 20 → 8 koin | Carrier 115 → 46 koin |
| Harga upgrade | Basic 100, Rail Sniper 250 | Tower Lv2 160, Riset Lv1 230, Tower Lv3 420, Riset Lv2 420 |
| Jumlah wave | Wave 1/10 | 15 wave dalam 5 level |

Hanya Drone (Speed, Threat, Cost) yang sama di mockup, sheet, dan GDD.

### 3.3 Tambahan di luar GDD

| Item | Perlakuan |
|---|---|
| Level Selection, How to Play, Settings, Exit, Enemy Codex, Pause, Victory, Defeat, SaveManager | [MASTER] usulan |
| 5 level dan 15 wave | [BAL] diterima sebagai isi level |
| Boss Iron Colossus (wave 10) dan Skyhammer (wave 15) | [BAL], stat belum ada (R-15) |
| Tower Sentinel, Air Defense, Artillery, EMP, Rail Sniper | [BAL], stat belum ada kecuali multiplier upgrade (R-16) |
| Riset (Riset Lv1 dan Lv2) | [BAL], arti dan efek belum dijelaskan (R-17) |

## 4. Ruang Lingkup

### Termasuk

- Semua layar di bagian 6.
- Tiga musuh dan stat dari sheet, dengan skala per level.
- Testing Mode dan Developer Data Balancing Panel.
- 5 level, masing-masing 3 wave (sekitar 1 menit per wave).
- Tower dan upgrade (Tower Lv2/Lv3, Riset Lv1/Lv2) dengan efek yang memengaruhi gameplay.
- Ekonomi koin, bonus wave, dan bonus boss.
- Sprite, animasi, VFX, dan SFX dasar.

### Pengiriman bertahap

| Tahap | Isi | Syarat |
|---|---|---|
| **Vertical slice** | Level 1 sampai 3, tanpa boss, tower yang statnya sudah jelas | Stat tower dikonfirmasi (R-16) |
| **Rilis penuh** | Level 4 dan 5 dengan dua boss | Stat boss ada (R-15) |

### Tidak termasuk

- Jalur musuh selain lurus ke kiri.
- Multiplayer, akun online, pembelian uang asli.
- Level di luar lima level.

## 5. Pengalaman Inti dan Target Pemain

Platform utama PC Windows (mouse); mobile menyusul. Audiens: pemain kasual remaja ke atas (rekomendasi).

Alur: Menu utama → Level Selection → Start Battle → 3 wave → Victory atau Defeat → level berikutnya terbuka. Koin dan upgrade dibawa ke level berikutnya (asumsi dari "gold kumulatif" di [BAL], R-18).

Segitiga build yang diharapkan [BAL]: Anti-Kerumunan unggul atas Scout, Anti-Armor atas Carrier, Anti-Udara atas Drone, dan build Seimbang tanpa titik lemah fatal.

## 6. Layar dan Kebutuhan Fungsional

Semua tombol harus berfungsi dengan state normal, hover, pressed, dan disabled.

### 6.1 Main Menu [MASTER]

| ID | Kebutuhan |
|---|---|
| FR-01 | Logo dan latar medan perang beranimasi |
| FR-02 | Play Game membuka Level Selection |
| FR-03 | How to Play membuka tutorial singkat |
| FR-04 | Enemy Codex membuka informasi musuh |
| FR-05 | Settings (volume musik dan SFX) |
| FR-06 | Exit menutup aplikasi |
| FR-07 | Developer Panel hanya lewat Developer Mode |

### 6.2 Level Selection [MASTER + BAL]

| ID | Kebutuhan |
|---|---|
| FR-10 | Lima kartu level: pratinjau medan, indikator kesulitan, deskripsi, status terkunci/terbuka |
| FR-11 | Level 1 terbuka; level berikutnya terbuka setelah level sebelumnya dimenangkan |
| FR-12 | Start Battle dan Back |
| FR-13 | Kartu menampilkan komposisi musuh dan boss bila ada |

### 6.3 Main Gameplay

| ID | Kebutuhan | Sumber |
|---|---|---|
| FR-20 | Medan tempur luas, benteng di kiri, jalur satu baris | [MOCK] |
| FR-21 | Bar atas: koin, indikator wave (misalnya Wave 1/3 dalam level), Pause | [MOCK] |
| FR-22 | Musuh menampilkan nama, HP, Armor, Cost, dan HP bar | [GDD] |
| FR-23 | Damage feedback dan animasi kalah | [MASTER] |
| FR-24 | Koin bertambah saat musuh kalah, efek "+N" melayang | [GDD] [MOCK] |
| FR-25 | Bonus wave dan bonus boss ditampilkan saat diterima | [BAL] |
| FR-26 | Area pilih tower dan kontrol upgrade di bawah layar | [MOCK] |
| FR-27 | Testing Mode: klik musuh memberi damage 20 | [GDD] |

### 6.4 Musuh dan Wave

| ID | Kebutuhan | Sumber |
|---|---|---|
| FR-30 | Satu `EnemyStats` per musuh, sinkron dengan baris sheet | [GDD] |
| FR-31 | Damage efektif = Damage × (1 − Armor); Armor dibatasi 0 sampai 0,9 | [GDD] |
| FR-32 | Stat musuh naik per level: HP +6%, damage +4%, reward +8% | [BAL] |
| FR-33 | Wave spawn sesuai spawn per menit dan komposisi level (bagian 7) | [BAL] |
| FR-34 | Drone adalah unit udara | [GDD] |
| FR-35 | Boss di wave 10 dan 15 | [BAL], stat menunggu (R-15) |
| FR-36 | Konfigurasi wave di `WaveConfig`, terpisah dari `EnemyStats` | [MASTER] |

### 6.5 Tower dan Upgrade

| ID | Kebutuhan | Sumber |
|---|---|---|
| FR-40 | Lima tower: Sentinel, Air Defense, Artillery, EMP, Rail Sniper (Anti-Armor) | [BAL] |
| FR-41 | Efektivitas tiap build mengikuti matriks di bagian 7 | [BAL] |
| FR-42 | Upgrade: Tower Lv2, Riset Lv1, Tower Lv3, Riset Lv2 dengan biaya dan efek di bagian 7 | [BAL] |
| FR-43 | Kartu tower: ikon, nama, level, Damage, Range, Cooldown, harga, tombol Upgrade | [MASTER] [MOCK] |
| FR-44 | Koin tidak cukup membuat tombol non-aktif dan pembelian ditolak | [MASTER] |
| FR-45 | Upgrade benar-benar mengubah stat di gameplay dan menampilkan konfirmasi | [MASTER] |
| FR-46 | Rail Sniper dirancang melawan Armored Carrier | [GDD] |

### 6.6 Pause, Victory, Defeat [MASTER]

- **Pause:** Resume, Restart, Settings, Main Menu; game berhenti (`Time.timeScale = 0`).
- **Victory:** animasi, total musuh dikalahkan, total koin didapat, statistik, Continue, Main Menu.
- **Defeat:** animasi, statistik, Retry, Main Menu.

### 6.7 Enemy Codex [MASTER]

Tiga entri berisi ilustrasi, HP, Armor, Speed, Threat, Cost, karakteristik, dan counter, dibaca dari `EnemyStats`. Counter dari [BAL]: Scout (Anti-Kerumunan), Carrier (Anti-Armor), Drone (Anti-Udara).

### 6.8 Developer Data Balancing Panel [GDD + BAL]

| ID | Kebutuhan |
|---|---|
| FR-60 | Tabel perbandingan: HP, Damage, Speed, Cooldown, Armor, Cost, DPS, EffHP, PowerScore, Threat, Threat per Cost |
| FR-61 | Coin Reward = Cost × 0,4 dengan contoh dari data |
| FR-62 | Status balance per musuh: "Seimbang" bila Threat per Cost berada dalam ±15% dari rata-rata ketiganya, selain itu peringatan |
| FR-63 | Grafik perbandingan Threat per Cost |
| FR-64 | Tombol Kalahkan Scout / Carrier / Drone, Beli Upgrade, Reset Demo, dan baris status |
| FR-65 | Indikator TTE per upgrade (sehat bila 1,5 sampai 6 menit) |

## 7. Data dan Rumus

### Rumus [GDD] [BAL]

- DPS = Damage / Cooldown
- Effective HP = HP / (1 − Armor)
- PowerScore = DPS × Effective HP
- **Threat = PowerScore × Range Mult × (1 + 0,10 × (Speed − 2,0))**
- Reward = Cost × 0,4, dibulatkan (sheet memakai nilai tak dibulatkan; lihat R-04)
- TTE = biaya upgrade / income per menit pada level sebelum upgrade dibeli
- Status "Seimbang": deviasi Threat per Cost terhadap rata-rata ≤ 15%

### Stat musuh dasar (Level 1) [BAL]

| Musuh | HP | Damage | Speed | Cooldown | Armor | Cost | DPS | EffHP | PowerScore | Threat | Threat/Cost | Reward |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Infantry Scout | 60 | 6 | 3,0 | 1,0 | 5% | 14 | 6,00 | 63,2 | 379 | 417 | 29,8 | 6 |
| Armored Carrier | 240 | 18 | 1,0 | 2,0 | 40% | 115 | 9,00 | 400,0 | 3.600 | 3.564 | 31,0 | 46 |
| Attack Drone | 80 | 10 | 2,5 | 1,5 | 10% | 28 | 6,67 | 88,9 | 593 | 809 | 28,9 | 11 |

Range Mult: Scout 1,0; Carrier 1,1; Drone 1,3. Rata-rata Threat per Cost 29,9, deviasi maksimum 3,7%.

### Skala per level [BAL]

| Level | HP Scout | HP Carrier | HP Drone | Spawn/menit | Scout / Carrier / Drone | Bonus wave | Bonus boss |
|---|---|---|---|---|---|---|---|
| 1 | 60,0 | 240,0 | 80,0 | 8 | 90% / 10% / 0% | 15 | 0 |
| 2 | 63,6 | 254,4 | 84,8 | 10 | 80% / 10% / 10% | 20 | 0 |
| 3 | 67,4 | 269,7 | 89,9 | 12 | 73% / 12% / 15% | 25 | 0 |
| 4 | 71,5 | 285,8 | 95,3 | 14 | 60% / 15% / 25% | 30 | 120 |
| 5 | 75,7 | 303,0 | 101,0 | 16 | 53% / 22% / 25% | 35 | 250 |

Satu level = 3 wave, sekitar 3 menit. Level 1 sampai 5 mencakup wave 1-3, 4-6, 7-9, 10-12, 13-15. Boss: Iron Colossus (wave 10, Level 4) dan Skyhammer (wave 15, Level 5).

### Ekonomi [BAL]

| Level | Rata-rata koin per musuh | Income per menit | Koin di level | Koin kumulatif |
|---|---|---|---|---|
| 1 | 9,64 | 84,4 | 253 | 253 |
| 2 | 11,02 | 119,1 | 357 | 611 |
| 3 | 13,17 | 167,2 | 502 | 1.112 |
| 4 | 16,45 | 237,3 | 832 | 1.944 |
| 5 | 21,62 | 346,3 | 1.289 | 3.233 |

Income per menit = spawn per menit × koin rata-rata × efisiensi kill 90% + bonus wave per menit.

| Upgrade | Biaya | Efek | Dibeli di level | TTE (menit) | Gain per 100 koin |
|---|---|---|---|---|---|
| Tower Lv2 | 160 | ×1,50 | 2 | 1,90 | 31,3% |
| Riset Lv1 | 230 | ×1,55 | 3 | 1,93 | 23,9% |
| Tower Lv3 | 420 | ×1,48 | 4 | 2,51 | 11,4% |
| Riset Lv2 | 420 | ×1,34 | 5 | 1,77 | 8,1% |

### Efektivitas build [BAL] (asumsi desain, belum playtest)

| Build | vs Scout | vs Carrier | vs Drone | Rata-rata |
|---|---|---|---|---|
| Seimbang (Sentinel + Air Defense + Artillery) | 1,05 | 1,00 | 1,00 | 1,027 |
| Anti-Kerumunan (Artillery + EMP) | 1,20 | 0,95 | 0,70 | 1,020 |
| Anti-Armor (Rail Sniper + EMP) | 0,90 | 1,35 | 0,95 | 1,012 |
| Anti-Udara (Air Defense + Sentinel) | 0,95 | 0,85 | 1,30 | 1,016 |

### Parameter tuning [BAL]

Kenaikan HP 6%, damage 4%, reward 8% per level; efisiensi kill 90%; durasi level 3 menit; koefisien speed pada Threat 0,10; speed dasar 2,0; zona flow 0,90 sampai 1,15; TTE sehat 1,5 sampai 6 menit; ambang rasio efisiensi upgrade 1,5. Semua parameter disimpan sebagai data yang dapat diubah.

Rekomendasi tuning [BAL]: bila pemain terlalu cepat kaya, turunkan reward atau efisiensi kill; bila Level 2-3 terasa sulit, turunkan biaya Tower Lv2 atau naikkan bonus wave.

## 8. Kebutuhan Non-Fungsional

| Area | Kebutuhan |
|---|---|
| Performa | 60 FPS; object pooling (`ObjectPool<T>`) untuk musuh, proyektil, efek |
| Data-driven | Stat musuh, tower, upgrade, wave, dan parameter tuning di ScriptableObject; alat impor CSV dari sheet |
| UI | Tipografi dan tombol konsisten, Canvas Scaler (acuan 1920×1080) |
| Kode | Modular, tanpa script raksasa, tanpa nilai hard-coded |
| Input | Mouse/sentuh lewat Input System |
| Etika | Koin tidak bisa dibeli dengan uang asli |

## 9. Arsitektur Unity 2D

Sistem: GameManager, SceneManager (alur scene), EnemyManager, EnemyController, EnemyHealth, TowerManager, TowerController, TowerUpgradeSystem, CoinManager, WaveManager, UIManager, AudioManager, SaveManager.

| Data (ScriptableObject) | Isi |
|---|---|
| `EnemyStats` | Satu aset per baris sheet |
| `TowerStats` | Damage, Range, Cooldown, kemampuan target udara, kategori build |
| `UpgradeConfig` | Biaya, efek, level pembelian |
| `LevelConfig` | Spawn/menit, komposisi musuh, bonus wave, bonus boss, skala per level |
| `BalanceParams` | Parameter tuning bagian 7 |
| `BuildEffectiveness` | Matriks efektivitas build vs musuh |

Prinsip: komunikasi lewat event, `BalanceCalculator` sebagai kelas murni yang di-unit test, `CoinManager` satu-satunya pintu perubahan koin, scene terpisah (MainMenu, LevelSelect, Gameplay, DevPanel).

Catatan Unity 6.2: URP renderer 2D; uGUI + Canvas Scaler; `Rigidbody2D.linearVelocity` (bukan `velocity`); `FindFirstObjectByType` (bukan `FindObjectOfType`).

`SaveManager` menyimpan: level terbuka, upgrade yang dimiliki, koin, dan pengaturan volume.

## 10. Arah Visual dan Audio

- Kartun 2D cerah tetapi profesional, UI bersih, siluet musuh jelas.
- Referensi: Line Rangers, Bloons TD 6, Plants vs Zombies, Kingdom Rush, dan gambar mockup.
- Palet: #1B2430 (latar, panel), #F2A33A (koin, reward), #4AA3DF (pertahanan pemain), #D64545 (HP bar, efek kalah).
- Efek wajib: koin terkumpul, musuh terkena serangan, musuh kalah, feedback tombol, konfirmasi upgrade.
- Kotak polos tidak boleh menjadi aset final.

| Aset | Sumber |
|---|---|
| Musuh, tower, benteng, boss, logo | Dibuat khusus mengikuti mockup (sketsa AI boleh, dirapikan manual) |
| Ikon UI, efek umum | Paket gratis berlisensi CC0 (misalnya Kenney) |
| SFX dan musik | Paket gratis berlisensi bebas pakai |
| Latar | Layer sederhana dengan palet GDD |

Setiap aset eksternal dicatat di `Assets/_Project/Art/LICENSES.md`. Mockup hanya acuan gaya.

## 11. Fase Pengerjaan

Setiap fase diuji dan menunggu persetujuan sebelum lanjut.

| Fase | Cakupan |
|---|---|
| 1 Project Foundation | Cek proyek, struktur, scene, arsitektur inti, impor data sheet |
| 2 Visual Foundation | Warna, komponen UI, tata letak medan, sprite |
| 3 Core Gameplay | Spawn, gerak, HP dan armor, damage, koin, skala level |
| 4 Defense System | Penempatan tower, targeting, serangan, upgrade, Rail Sniper |
| 5 Game Flow | Menu, Level Selection, Pause, Victory, Defeat, SaveManager |
| 6 Polish | Animasi, VFX, SFX, transisi |
| 7 Testing | Balance, koin, upgrade, TTE, navigasi, bug |

Estimasi 74 jam di GDD tidak lagi memadai untuk 5 level, lima tower, dan dua boss. Perlu estimasi ulang setelah R-15 sampai R-17 terjawab; vertical slice (Level 1-3) lebih dulu.

## 12. Risiko dan Pertanyaan Terbuka

### Selesai

| ID | Item | Hasil |
|---|---|---|
| R-01 | Threat per Cost tidak seimbang | **Selesai.** Angka di mockup salah; di sheet deviasi maksimum 3,7% |
| R-02 | Range Mult melingkar | **Selesai.** Rumus Threat terdokumentasi dan Range Mult (1,0 / 1,1 / 1,3) cocok |
| R-03 | Tower anti-udara | **Selesai.** Air Defense adalah tower Anti-Udara [BAL] |
| R-10 | Jumlah wave | **Selesai.** 15 wave dalam 5 level [BAL] |
| R-11 | Versi Unity | **Selesai.** Unity 6.2; perbarui teks GDD |

### Terbuka

| ID | Risiko / pertanyaan | Rencana |
|---|---|---|
| R-04 | Sheet memakai reward tak dibulatkan; GDD menyatakan reward dibulatkan | Pakai `Math.Round(x, MidpointRounding.AwayFromZero)` di Unity; hitung ulang rata-rata koin di sheet dengan nilai bulat atau pakai reward desimal secara konsisten |
| R-05 | Efektivitas Rail Sniper dan seluruh matriks build masih asumsi | Playtest terjadwal |
| R-06 | Mockup punya empat tombol tower, sedangkan [BAL] punya lima tower | Mockup disesuaikan dengan daftar tower final |
| R-07 | Harga membangun tower tidak ada di [BAL] (hanya harga upgrade); harga di mockup tidak cocok | Tentukan harga bangun dan koin awal |
| R-08 | Target audiens dan platform belum ditentukan di GDD | Rekomendasi PC Windows, kasual remaja ke atas; konfirmasi |
| R-09 | Kurva kesulitan per wave di dalam level belum dirinci | Tentukan komposisi per wave dari komposisi level |
| R-12 | Tombol Data di mockup versus Developer Panel di Master Prompt | Sembunyikan di Developer Mode |
| R-13 | Sumber sprite | Hibrida (bagian 10) |
| R-15 | Stat Iron Colossus dan Skyhammer tidak ada | Ambil dari dokumen Tugas 3 atau tentukan |
| R-16 | Stat Sentinel, Air Defense, Artillery, EMP, dan Rail Sniper (Damage, Range, Cooldown, harga) tidak ada | Ambil dari dokumen Tugas 3 atau tentukan |
| R-17 | Arti "Riset Lv1/Lv2" dan apa yang dilipatgandakan oleh efek ×1,55 / ×1,34 | Jelaskan sebelum fase 4 |
| R-18 | Apakah koin dan upgrade dibawa antar level | Asumsi: dibawa (sesuai "gold kumulatif") |
| R-19 | Istilah "gold" di sheet dan "koin/coin" di GDD | Samakan: UI memakai "Coin" |
| R-20 | Mockup memakai angka lama; Reset Demo di mockup perlu cocok dengan data baru | Perbarui mockup dan panel Data Balancing |
| R-21 | GDD belum memuat level, boss, dan banyak tower | Perbarui GDD agar sinkron dengan dokumen Balancing |

## 13. Definition of Done

1. Semua layar di bagian 6 berfungsi tanpa tombol palsu.
2. Testing Mode berperilaku sama dengan prototipe GDD (klik, damage 20, koin, Reset Demo).
3. Semua stat dan parameter dibaca dari ScriptableObject, tanpa angka balancing di kode.
4. Unit test `BalanceCalculator` lulus: EHP, DPS, PowerScore, Threat (Scout 417, Carrier 3.564, Drone 809), reward, dan pembulatan.
5. Panel Data Balancing menunjukkan ketiga musuh "Seimbang" dengan angka sheet.
6. Income dan TTE hasil simulasi cocok dengan sheet (mis. Tower Lv2: 1,90 menit).
7. Upgrade mengubah gameplay; pembelian ditolak saat koin kurang.
8. Pause, Victory, dan Defeat berfungsi dengan statistik benar.
9. Playtest minimal 5 orang, termasuk Anti-Armor melawan Carrier; hasil dibandingkan dengan matriks [BAL].
10. Tanpa crash pada 20 sesi, 60 FPS, dan tanpa kotak polos sebagai aset final.
