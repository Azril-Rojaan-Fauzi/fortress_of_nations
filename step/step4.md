# Step 4 — Defense System (Tower, Upgrade & Boss)

**Fase PRD:** Fase 4 (Defense System)  
**Prasyarat:** Step 3 selesai.  
**Catatan PRD (Risiko Terbuka R-07, R-15, R-16, R-17):** Stat detail 5 tower, harga bangun awal, arti Riset Lv1/Lv2, dan stat Boss (Iron Colossus & Skyhammer) belum tercantum angka pastinya di `prd.md`. Simpan semuanya di `ScriptableObject` agar mudah di-tuning.

---

## Prompt untuk Dijalankan

```text
Baca prd.md bagian 3.3, 6.5, 7 (Upgrade & Efektivitas build), 9, dan 12 (R-07, R-15, R-16, R-17). Kerjakan Step 4: Defense System di Unity 6.2.

Tugas yang harus dikerjakan:
1. Buat 5 aset `TowerStats` di `Assets/_Project/Data/Towers/` beserta nilai awal yang masuk akal (tersimpan di ScriptableObject agar mudah diubah):
   - **Sentinel** (Seimbang, serang darat & udara jarak menengah)
   - **Air Defense** (Anti-Udara, prioritas/khusus Drone & unit udara)
   - **Artillery** (Anti-Kerumunan, damage area / AoE efektif melawan Scout)
   - **EMP** (Support/Control, efek slow atau stun area + efektivitas terhadap Carrier/Drone)
   - **Rail Sniper** (Anti-Armor, single-target damage tinggi / armor-piercing khusus melawan Armored Carrier sesuai FR-46)
   - Catatan: Terapkan matriks `BuildEffectiveness` atau karakteristik tiap tower agar segitiga build (Anti-Kerumunan vs Scout, Anti-Armor vs Carrier, Anti-Udara vs Drone, Seimbang) terasa nyata di gameplay.

2. Implementasikan sistem tower di `Assets/_Project/Scripts/Towers/`:
   - `TowerManager.cs`: menangani penempatan tower pada slot di medan, validasi koin lewat `CoinManager.TrySpendCoins`, dan daftar tower aktif.
   - `TowerController.cs`: deteksi target dalam `Range` (membedakan target darat vs udara sesuai `canTargetAir`), cooldown serangan, dan menembakkan proyektil (gunakan `ObjectPool<Projectile>`).
   - `Projectile.cs`: bergerak ke target, memberi damage ke `EnemyHealth` (termasuk efek AoE untuk Artillery, slow/EMP untuk EMP, atau bonus/penetrasi armor untuk Rail Sniper).

3. Implementasikan `TowerUpgradeSystem.cs` sesuai FR-42, FR-44, FR-45, dan tabel Upgrade `prd.md` bagian 7:
   - **Tower Lv2:** Biaya `160`, Efek `×1.50`
   - **Riset Lv1:** Biaya `230`, Efek `×1.55`
   - **Tower Lv3:** Biaya `420`, Efek `×1.48`
   - **Riset Lv2:** Biaya `420`, Efek `×1.34`
   - Saat koin tidak cukup: tombol upgrade non-aktif (disabled) dan pembelian ditolak.
   - Saat upgrade berhasil: stat tower di gameplay langsung berubah (Damage/efektivitas meningkat) dan muncul konfirmasi visual/UI.

4. Hubungkan `TowerCardUI` di Bottom Bar `Gameplay.unity` (FR-43): menampilkan ikon, nama, level, Damage, Range, Cooldown, harga, dan tombol Build/Upgrade.

5. Siapkan Boss untuk rilis penuh (FR-35):
   - Buat 2 aset `EnemyStats` khusus Boss: **Iron Colossus** (muncul di Wave 10 / Level 4) dan **Skyhammer** (muncul di Wave 15 / Level 5), lengkap dengan pemberian `Bonus Boss` (120 koin di Level 4, 250 koin di Level 5) saat dikalahkan.
```

---

## Checklist Verifikasi Step 4
- [ ] Semua 5 tower dapat dibangun dan menyerang otomatis sesuai target (darat/udara) dengan pooling proyektil.
- [ ] Rail Sniper efektif melawan Armored Carrier; Air Defense fokus unit udara (Drone).
- [ ] Upgrade `Tower Lv2 (160)`, `Riset Lv1 (230)`, `Tower Lv3 (420)`, `Riset Lv2 (420)` memengaruhi stat gameplay dan ditolak jika koin kurang.
- [ ] Boss Iron Colossus (Wave 10) dan Skyhammer (Wave 15) muncul sesuai jadwal dan memberi Bonus Boss.
