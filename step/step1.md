# Step 1 — Project Foundation & Arsitektur Data

**Fase PRD:** Fase 1 (Project Foundation)  
**Prasyarat:** Project Unity 6.2 (6000.2) 2D URP sudah terbuka (`d:\Unity Project\FortressOfNations2D`).

---

## Prompt untuk Dijalankan

```text
Baca prd.md bagian 7, 8, 9, dan 11 (Fase 1). Kerjakan Step 1: Project Foundation untuk Fortress of Nations di Unity 6.2 (2D URP).

Tugas yang harus dikerjakan:
1. Cek struktur folder Assets dan buat struktur modular di bawah `Assets/_Project/`:
   - `Assets/_Project/Scripts/Core/`
   - `Assets/_Project/Scripts/Data/`
   - `Assets/_Project/Scripts/Enemies/`
   - `Assets/_Project/Scripts/Towers/`
   - `Assets/_Project/Scripts/Economy/`
   - `Assets/_Project/Scripts/Waves/`
   - `Assets/_Project/Scripts/UI/`
   - `Assets/_Project/Scripts/Audio/`
   - `Assets/_Project/Scripts/Editor/` (untuk CSV importer)
   - `Assets/_Project/Tests/EditMode/` (untuk unit test)
   - `Assets/_Project/Data/` (untuk aset ScriptableObject)
   - `Assets/_Project/Scenes/`
   - `Assets/_Project/Prefabs/`
   - `Assets/_Project/Art/` (tambahkan file `LICENSES.md`)

2. Buat ScriptableObject data-driven di `Assets/_Project/Scripts/Data/` (tanpa angka balancing hard-coded di gameplay):
   - `EnemyStats.cs`: nama, tipe (darat/udara), HP, Damage, Speed, Cooldown, Armor (0..0.9), Cost, RangeMult, deskripsi, counter.
   - `TowerStats.cs`: nama tower, kategori build (Seimbang, Anti-Kerumunan, Anti-Armor, Anti-Udara), Damage, Range, Cooldown, bisa target udara (bool), harga bangun, sprite/ikon.
   - `UpgradeConfig.cs`: nama upgrade (Tower Lv2, Riset Lv1, Tower Lv3, Riset Lv2), biaya, multiplier efek, level pembelian target.
   - `LevelConfig.cs`: nomor level (1-5), spawn per menit, persentase Scout/Carrier/Drone, bonus wave, bonus boss, daftar 3 `WaveConfig` (terpisah dari `EnemyStats` sesuai FR-36).
   - `BalanceParams.cs`: kenaikan HP (+6%), damage (+4%), reward (+8%) per level, efisiensi kill (0.90), durasi level (3 menit), koefisien speed Threat (0.10), speed dasar (2.0), zona flow (0.90-1.15), TTE sehat (1.5-6.0 menit), ambang rasio efisiensi upgrade (1.5).
   - `BuildEffectiveness.cs`: matriks efektivitas build vs musuh (Seimbang, Anti-Kerumunan, Anti-Armor, Anti-Udara terhadap Scout, Carrier, Drone).

3. Buat kelas murni `BalanceCalculator.cs` (tanpa MonoBehaviour) di `Assets/_Project/Scripts/Data/` dengan rumus persis dari `prd.md` bagian 7:
   - `CalculateDPS(damage, cooldown)` = `Damage / Cooldown`
   - `CalculateEffectiveHP(hp, armor)` = `HP / (1 - Armor)` (armor dibatasi 0..0.9)
   - `CalculatePowerScore(dps, effectiveHP)` = `DPS * EffectiveHP`
   - `CalculateThreat(powerScore, rangeMult, speed)` = `PowerScore * RangeMult * (1 + 0.10 * (Speed - 2.0))`
   - `CalculateReward(cost)` = `Math.Round(cost * 0.4, MidpointRounding.AwayFromZero)`
   - `CalculateEffectiveDamage(damage, armor)` = `damage * (1 - Clamp(armor, 0, 0.9))`
   - `CalculateThreatPerCost(threat, cost)` dan pengecekan status "Seimbang" (deviasi <= 15% dari rata-rata)
   - `CalculateTTE(upgradeCost, incomePerMinute)`

4. Buat EditMode Unit Test untuk `BalanceCalculator` di `Assets/_Project/Tests/EditMode/BalanceCalculatorTests.cs` untuk memverifikasi:
   - Infantry Scout: Threat = 417, Reward = 6
   - Armored Carrier: Threat = 3564, Reward = 46
   - Attack Drone: Threat = 809, Reward = 11
   - Rata-rata Threat/Cost ~ 29.9 dan deviasi maksimum <= 15% ("Seimbang")
   - Rumus Effective Damage, TTE, dan pembulatan `AwayFromZero`.

5. Buat alat impor CSV sederhana di `Assets/_Project/Scripts/Editor/` untuk mengimpor/membuat aset `EnemyStats` dari data tabel bagian 7, dan siapkan 3 aset `EnemyStats` awal (Infantry Scout, Armored Carrier, Attack Drone) + `BalanceParams` + 4 `UpgradeConfig` + 5 `LevelConfig`.

6. Buat kerangka scene terpisah di `Assets/_Project/Scenes/`: `MainMenu.unity`, `LevelSelect.unity`, `Gameplay.unity`, `DevPanel.unity`, dan daftarkan ke Build Settings.

7. Pastikan semua kode memakai standar Unity 6.2 (`Rigidbody2D.linearVelocity`, `FindFirstObjectByType`, tanpa script raksasa). Jalankan unit test dan laporkan hasilnya.
```

---

## Checklist Verifikasi Step 1
- [ ] Folder `Assets/_Project/...` rapi dan `LICENSES.md` tersedia.
- [ ] Semua 6 ScriptableObject (`EnemyStats`, `TowerStats`, `UpgradeConfig`, `LevelConfig`/`WaveConfig`, `BalanceParams`, `BuildEffectiveness`) bebas error kompilasi.
- [ ] Unit test `BalanceCalculatorTests` lulus 100% (Scout 417, Carrier 3564, Drone 809).
- [ ] 4 Scene (`MainMenu`, `LevelSelect`, `Gameplay`, `DevPanel`) terdaftar di Build Settings.
