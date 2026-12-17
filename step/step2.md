# Step 2 — Visual Foundation & Tata Letak UI

**Fase PRD:** Fase 2 (Visual Foundation)  
**Prasyarat:** Step 1 selesai dan unit test `BalanceCalculator` lulus.

---

## Prompt untuk Dijalankan

```text
Baca prd.md bagian 6, 8, dan 10. Kerjakan Step 2: Visual Foundation untuk Fortress of Nations di Unity 6.2 (2D URP).

Tugas yang harus dikerjakan:
1. Terapkan palet warna konsisten dari PRD sebagai aset/konfigurasi UI (misalnya `UITheme.cs` atau ScriptableObject tema warna):
   - Latar & panel: `#1B2430`
   - Koin & reward: `#F2A33A`
   - Pertahanan pemain: `#4AA3DF`
   - HP bar & efek kalah: `#D64545`

2. Siapkan Canvas & UI Foundation di scene `Gameplay.unity` (dan template reusable prefab UI):
   - Gunakan `CanvasScaler` dengan mode `Scale With Screen Size`, reference resolution `1920x1080`.
   - Buat komponen UI modular yang mendukung state tombol **Normal, Hover, Pressed, Disabled**.

3. Bangun tata letak medan tempur di `Gameplay.unity` sesuai FR-20, FR-21, FR-26:
   - Benteng pemain di sisi kiri layar.
   - Jalur musuh satu baris lurus dari kanan ke kiri (dengan titik spawn di kanan dan batas benteng di kiri).
   - Area penempatan slot tower di sepanjang area pertahanan.
   - **Top Bar:** tampilan Coin (`#F2A33A`), indikator Wave (mis. `Wave 1/3`), tombol Pause, dan tombol toggle Developer Panel (hanya aktif saat Developer Mode).
   - **Bottom Bar:** area pilih tower (5 slot/kartu tower: Sentinel, Air Defense, Artillery, EMP, Rail Sniper) beserta panel kontrol Upgrade (`Tower Lv2`, `Riset Lv1`, `Tower Lv3`, `Riset Lv2`).

4. Buat sprite placeholder 2D yang rapi dan jelas siluetnya (jangan kotak polos sebagai aset final; bedakan bentuk Scout, Carrier, Drone, Benteng, dan 5 Tower dengan warna & siluet kontras, atau siapkan sprite vektor/PNG sementara yang terstruktur di `Assets/_Project/Art/`).
   - Pastikan Drone berada di jalur/ketinggian udara yang jelas berbeda dari unit darat (Scout & Carrier).
   - Catat sumber aset eksternal (jika ada dari Kenney/CC0) ke `Assets/_Project/Art/LICENSES.md`.

5. Buat prefab UI untuk:
   - `EnemyWorldUI` (menampilkan Nama, HP, Armor, Cost, dan HP bar `#D64545` di atas musuh sesuai FR-22).
   - `FloatingCoinText` (efek `+N` melayang warna `#F2A33A` sesuai FR-24).
   - `TowerCardUI` (ikon, nama, level, Damage, Range, Cooldown, harga, tombol Build/Upgrade sesuai FR-43).
```

---

## Checklist Verifikasi Step 2
- [ ] Resolusi referensi `1920x1080` terpasang pada semua Canvas.
- [ ] Tata letak `Gameplay.unity` sesuai PRD (benteng kiri, jalur lurus, Top Bar, Bottom Bar).
- [ ] Prefab `EnemyWorldUI`, `FloatingCoinText`, dan `TowerCardUI` siap dipakai di Step 3 & 4.
- [ ] Tidak ada kotak polos tak berbentuk; semua aset eksternal tercatat di `LICENSES.md`.
