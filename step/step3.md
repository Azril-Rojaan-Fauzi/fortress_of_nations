# Step 3 — Core Gameplay, Ekonomi, Wave & Testing Mode

**Fase PRD:** Fase 3 (Core Gameplay)  
**Prasyarat:** Step 2 selesai.

---

## Prompt untuk Dijalankan

```text
Baca prd.md bagian 1 (Dua mode gameplay), 6.3, 6.4, 7, 8, dan 9. Kerjakan Step 3: Core Gameplay di Unity 6.2.

Tugas yang harus dikerjakan:
1. Implementasikan sistem inti berbasis event di `Assets/_Project/Scripts/Core/` dan `Economy/`:
   - `GameManager.cs`: mengelola state game (Playing, Paused, Victory, Defeat), mode gameplay (`TestingMode` vs `TowerDefenseMode`), dan referensi `BalanceParams`.
   - `CoinManager.cs`: satu-satunya pintu perubahan koin (event `OnCoinChanged`), mencatat total koin didapat, dan menolak transaksi jika koin tidak cukup (`TrySpendCoins`).

2. Implementasikan sistem musuh di `Assets/_Project/Scripts/Enemies/`:
   - `EnemyHealth.cs`: membaca stat dari `EnemyStats` + skala level (`LevelConfig`), menghitung damage efektif via `BalanceCalculator.CalculateEffectiveDamage(damage, armor)`, update `EnemyWorldUI` (Nama, HP, Armor, Cost, HP bar), dan memicu event kematian.
   - `EnemyController.cs`: menggerakkan musuh lurus ke kiri menggunakan `Rigidbody2D.linearVelocity` (bukan `velocity`), mendukung unit darat vs unit udara (Drone), serta memberi damage ke benteng jika mencapai batas kiri.
   - `EnemyManager.cs`: menggunakan `UnityEngine.Pool.ObjectPool<EnemyController>` untuk pooling musuh (60 FPS, tanpa instantiate/destroy berulang).

3. Implementasikan `WaveManager.cs` di `Assets/_Project/Scripts/Waves/`:
   - Membaca `LevelConfig` (Level 1–5) dan 3 `WaveConfig` per level.
   - Spawn musuh sesuai `spawn per menit` dan persentase komposisi Scout / Carrier / Drone dari `prd.md` bagian 7.
   - Terapkan skala stat per level dari `BalanceParams`: HP +6%, Damage +4%, Reward +8% per level.
   - Berikan `Bonus Wave` di akhir tiap wave dan tampilkan notifikasi saat bonus diterima (FR-25).

4. Implementasikan **Testing Mode** (FR-27, DoD #2):
   - Saat Testing Mode aktif, klik musuh (menggunakan Unity **Input System** baru) memberikan **damage uji 20** (lalu dihitung terhadap Armor musuh).
   - Saat musuh kalah, `CoinManager` menambah koin sebesar Reward musuh, dan memunculkan `FloatingCoinText` (`+N`) dengan pooling.
   - Sediakan fungsi **Reset Demo** untuk mengembalikan state uji coba seperti awal.

5. Hubungkan UI `Gameplay.unity` Top Bar (Coin, Wave `X/3`, notifikasi Bonus Wave) lewat event dari `CoinManager` dan `WaveManager`.
```

---

## Checklist Verifikasi Step 3
- [ ] Musuh bergerak lurus ke kiri memakai `Rigidbody2D.linearVelocity` dan di-pool dengan `ObjectPool<T>`.
- [ ] Testing Mode aktif: klik musuh memberi damage uji 20, Armor mengurangi damage, musuh mati memberi koin + efek `+N`.
- [ ] Skala level (HP +6%, Damage +4%, Reward +8%) dan komposisi spawn Level 1–5 sesuai `prd.md` bagian 7.
- [ ] `CoinManager` menjadi satu-satunya pengubah koin dan event UI terupdate otomatis.
