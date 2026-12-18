<div align="center">

# 🏛️ Efes'in Mirası

**Efes antik kenti ve Celsus Kütüphanesi üzerine birinci şahıs bir ciddi oyun (serious game)**

Kazı yap, eserleri doğru koruma alanlarına yerleştir, Celsus Kütüphanesi'nin erdem heykellerini kaidelerine taşı, öğrendiklerini ölç.

![Unity](https://img.shields.io/badge/Unity-2022.3.62f3-black?logo=unity)
![URP](https://img.shields.io/badge/Render%20Pipeline-URP%2014-blue)
![C#](https://img.shields.io/badge/C%23-MonoBehaviour-239120?logo=csharp)
![Platform](https://img.shields.io/badge/Platform-Windows%20(PC)-lightgrey)
![Dil](https://img.shields.io/badge/Dil-T%C3%BCrk%C3%A7e-red)

![Celsus Kütüphanesi](Docs/Screenshots/06_celsus_library.jpg)

</div>

> *English summary:* **Efes'in Mirası** ("The Legacy of Ephesus") is a first-person educational game built in Unity. Players excavate archaeological finds, sort them into the correct conservation storage, return the four virtue statues (Sophia, Arete, Ennoia, Episteme) to the façade of the Library of Celsus, and take a pre/post assessment that measures what they learned. The game is in Turkish.

---

## 📖 İçindekiler

- [Oyun Hakkında](#-oyun-hakkında)
- [Ekran Görüntüleri](#-ekran-görüntüleri)
- [Oynanış Akışı](#-oynanış-akışı)
- [Kontroller](#-kontroller)
- [Öğrenme Hedefleri](#-öğrenme-hedefleri)
- [Kurulum ve Çalıştırma](#-kurulum-ve-çalıştırma)
- [Proje Yapısı](#-proje-yapısı)
- [Teknik Mimari](#-teknik-mimari)
- [Bilinen Kısıtlamalar ve Yol Haritası](#-bilinen-kısıtlamalar-ve-yol-haritası)
- [Kullanılan Varlıklar](#-kullanılan-varlıklar)

---

## 🎮 Oyun Hakkında

**Efes'in Mirası**, kültürel miras farkındalığını oyun yoluyla kazandırmayı amaçlayan bir eğitsel oyun prototipidir. Oyuncu, Efes'teki Celsus Kütüphanesi'nin önünde bir arkeolog olarak dolaşır:

- 🪏 **Kazı yapar:** Kazı alanlarındaki toprak katmanlarını kaldırarak gizli eserleri açığa çıkarır.
- 🏺 **Sınıflandırır:** Seramik vazo, cam şişe ve taş yazıt parçasını, malzemesine uygun koruma alanına yerleştirir.
- 🗿 **Restore eder:** Kütüphane cephesindeki dört erdem heykelini (Sophia, Arete, Ennoia, Episteme) doğru nişlere taşır.
- 📝 **Değerlendirilir:** Oyun öncesi ve sonrası aynı testi çözer; gelişimi sonuç ekranında görür.

Her eser ve heykel alındığında, tarihî bağlamını ve neden o şekilde korunması gerektiğini anlatan bir bilgi paneli açılır. Yanlış yerleştirmelerde oyuncuya açıklayıcı geri bildirim verilir.

---

## 📸 Ekran Görüntüleri

| Ana Menü | Ön Test |
| :---: | :---: |
| ![Ana Menü](Docs/Screenshots/01_main_menu.jpg) | ![Ön Test](Docs/Screenshots/02_pre_test.jpg) |
| **Kazı Alanları — açığa çıkan eserler** | **Eser bilgi paneli ve koruma alanları** |
| ![Kazı Alanları](Docs/Screenshots/03_dig_sites.jpg) | ![Eser Bilgisi](Docs/Screenshots/04_artifact_info.jpg) |
| **Heykel yerleştirme görevi** | **Final butonu — Celsus Kütüphanesi içi** |
| ![Heykel Görevi](Docs/Screenshots/05_statue_quest.jpg) | ![Final Butonu](Docs/Screenshots/07_end_button.jpg) |
| **Değerlendirme sonucu** | **Duraklatma menüsü** |
| ![Sonuç](Docs/Screenshots/08_results.jpg) | ![Duraklatma](Docs/Screenshots/09_pause_menu.jpg) |

---

## 🗺️ Oynanış Akışı

```mermaid
flowchart LR
    A[Ana Menü] --> B[Ön Test<br/>4 soru]
    B --> C[Görev 1<br/>Kazı ve eser sınıflandırma]
    C --> D[Görev 2<br/>Heykelleri kaidelere yerleştir]
    D -->|Celsus kapıları açılır| E[Görev 3<br/>Kütüphanedeki butona bas]
    E --> F[Son Test]
    F --> G[Sonuç ekranı<br/>İlk skor / Son skor / Gelişim]
    G --> A
```

1. **Ana Menü** (`MainMenu.unity`): `Başlat` ile oyun sahnesi yüklenir.
2. **Ön Test**: Dört soruluk çoktan seçmeli test. Test sırasında oyuncu kontrolü kilitlidir.
3. **Görev 1, Arkeolojik Buluntular**: Üç kazı alanında `E` ile kazı yapılır. Çıkan **seramik vazo**, **cam şişe** ve **taş yazıt parçası** uygun koruma alanlarına taşınır.
4. **Görev 2, Heykeller**: İlk görev bitince heykeller ve kaideleri aktifleşir. **Sophia, Arete, Ennoia, Episteme** doğru nişlere yerleştirilince Celsus kapıları ses efektiyle açılır.
5. **Görev 3, Final**: Kütüphane içindeki **"OYUNU BİTİR!"** butonuna basılır.
6. **Son Test ve Sonuç**: Aynı test tekrar çözülür; ilk skor, son skor ve gelişim farkı gösterilir.

Aktif görev sol üstteki kompakt panelde ilerleme sayacıyla gösterilir; tamamlanan görevler `Tab` basılı tutulunca listelenir.

---

## ⌨️ Kontroller

| Tuş | İşlev |
| --- | --- |
| `W` `A` `S` `D` | Hareket |
| Mouse | Etrafa bakma |
| `Left Shift` | Koşma |
| `Space` | Zıplama |
| `E` | Kazı yapma, nesne alma/bırakma/yerleştirme, final butonu |
| Sol tık | Eldeki nesneyi bırakma / yerleştirmeyi deneme |
| `R` | Eldeki nesneyi döndürme |
| `Tab` (basılı) | Tamamlanan görevleri gösterme |
| `Esc` | Duraklatma menüsü (Devam Et / Ana Menüye Dön) |

---

## 🎯 Öğrenme Hedefleri

- Celsus Kütüphanesi cephesindeki **Sophia** (bilgelik), **Arete** (erdem), **Ennoia** (düşünce/kavrayış) ve **Episteme** (bilgi) figürlerinin temsil ettiği kavramları tanımak.
- **Seramik, cam ve taş** buluntuların farklı koruma ihtiyaçlarını ayırt etmek.
- Kazı → çıkarma → tanıma → sınıflandırma sürecini deneyimleyerek pekiştirmek.
- **Ön test / son test** karşılaştırmasıyla öğrenme kazanımını ölçmek.

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler

- **Unity 2022.3.62f3** (LTS), Unity Hub üzerinden kurulması önerilir
- Windows 10/11
- Git ve [Git LFS](https://git-lfs.com/) (büyük model/doku dosyaları için önerilir)

### Adımlar

```powershell
git clone https://github.com/kidaled2/Efes-Serious-Game.git
```

1. Unity Hub → **Add project from disk** → klonlanan klasörü seçin.
2. Proje Unity 2022.3.62f3 ile açılır; ilk açılışta paket ve asset import işlemi birkaç dakika sürebilir.
3. `Assets/MainMenu.unity` sahnesini açın ve **Play**'e basın.

> 💡 Oynanış sahnesini doğrudan test etmek için `Assets/Efes_Scene.unity` sahnesini açabilirsiniz; ön test otomatik başlar.

### Build Alma

`File → Build Settings` içinde sahne sırası hazırdır:

| Index | Sahne |
| :---: | --- |
| 0 | `Assets/MainMenu.unity` |
| 1 | `Assets/Efes_Scene.unity` |

Hedef platformu **PC, Mac & Linux Standalone** seçip **Build** deyin.

---

## 📁 Proje Yapısı

```
Efes-Serious-Game/
├── Assets/
│   ├── MainMenu.unity              # Ana menü sahnesi
│   ├── Efes_Scene.unity            # Ana oynanış sahnesi
│   ├── Scripts/
│   │   ├── Player/                 # Birinci şahıs kontrolcü
│   │   ├── Interaction/            # Kazı, alma/taşıma, snap zone, ipuçları
│   │   ├── Gameplay/               # Görev sırası ve bulmaca yöneticileri
│   │   └── UI/                     # Menüler, görev paneli, test, bilgi paneli
│   ├── Data/StatueInfo/            # Eser/heykel açıklamaları (ScriptableObject)
│   ├── Prefabs/                    # Player, ArchaeologyDigSite vb.
│   ├── Efes/, Gate_Assets/, DigSite Game Model/   # 3B modeller
│   ├── Materials/, VFX/, Sound Effects/, Images/
│   └── Terrain/, ProceduralTerrainPainter/
├── Docs/
│   ├── GAME_DESIGN_DOCUMENT.md     # Güncel oyun tasarım dokümanı
│   └── Screenshots/                # README görselleri
├── Packages/
└── ProjectSettings/
```

---

## 🧩 Teknik Mimari

Oyun, manager + event tabanlı bir yapı üzerine kuruludur. Görev aşamaları birbirini olaylar (event) üzerinden tetikler:

```mermaid
flowchart TD
    QSM[QuestSequenceManager]
    APM[ArchaeologicalPlacementPuzzleManager] -- ProgressChanged / Completed --> QSM
    SPM[StatuePlacementPuzzleManager] -- ProgressChanged / Completed --> QSM
    WEB[WorldEndGameButton] -- Pressed --> QSM
    QSM --> QUI[QuestListUI]
    QSM -- aktive eder --> SPM
    QSM -- aktive eder --> WEB
    WEB --> AQM[AssessmentQuizManager]
    AQM --> AQP[AssessmentQuizPanel]
    MSZ[MouseSnapZone] -- OnSnapped --> APM
    MSZ -- OnSnapped --> SPM
    MPI[MousePickupInteractor] --> MPO[MousePickupObject]
    MPI --> ADS[ArchaeologyDigSite]
    MPI --> MSZ
```

### Başlıca Script'ler

| Script | Sorumluluk |
| --- | --- |
| `KeyboardMouseFirstPersonController` | `CharacterController` tabanlı yürüme, koşma, zıplama, mouse bakış ve cursor kilidi |
| `MousePickupInteractor` | Kameradan raycast ile kazı, alma, bırakma, döndürme ve snap girişleri |
| `MousePickupObject` | Alınabilir nesnenin taşıma/snap/bırakma durumu ve fizik ayarları |
| `MouseSnapZone` | Tag/referans bazlı kabul kuralları, yerleştirme yarıçapı, `UnityEvent<GameObject>` |
| `ArchaeologyDigSite` | Katman katman kazı, eser reveal ve partikül efektleri |
| `DigToolAnimator` | Kazı sırasında birinci şahıs kazma sallama animasyonu |
| `ArchaeologicalPlacementPuzzleManager` | Eser doğru/yanlış yerleşimi, ilerleme ve geri bildirim |
| `StatuePlacementPuzzleManager` | Heykel yerleşimi, kapı açma ve ses |
| `QuestSequenceManager` | Görev sırası ve aşama aktivasyonu |
| `WorldEndGameButton` | Final butonu etkileşimi ve son testi tetikleme |
| `AssessmentQuizManager` / `AssessmentQuizPanel` | Ön/son test, skor hesaplama, sonuç ekranı |
| `QuestListUI` | Kompakt aktif görev paneli |
| `StatueInfoPanel` | Eser bilgisi ve yerleştirme geri bildirim paneli |
| `StatuePuzzleHint` / `SnapZonePuzzleHint` | World-space ipucu metinleri ve glow/pulse efektleri |
| `PauseMenuManager` | `Esc` ile duraklatma menüsü |
| `MainMenuController` | Ana menü Başlat/Çıkış |
| `SceneLightingRefreshOnLoad` | Sahne geçişinden sonra ortam ışığını yenileme |

### Veri

Eser ve heykel açıklamaları `StatueInfoData` ScriptableObject'lerinde tutulur (`Assets/Data/StatueInfo/`). Yeni bir eser eklemek için yeni bir `StatueInfoData` asset'i oluşturup `MousePickupObject` bileşenine bağlamak yeterlidir.

### Kullanılan Paketler

- Universal Render Pipeline 14
- TextMeshPro, Unity UI (uGUI)
- Visual Effect Graph, Timeline
- [MCP for Unity](https://github.com/CoplayDev/unity-mcp) ve Coplay (geliştirme sırasında AI destekli editör otomasyonu için)

Ayrıntılı tasarım ve uygulama notları için: **[Docs/GAME_DESIGN_DOCUMENT.md](Docs/GAME_DESIGN_DOCUMENT.md)**

---

## 🛣️ Bilinen Kısıtlamalar ve Yol Haritası

**Mevcut kısıtlamalar**

- Kayıt (save/load) sistemi yok; skorlar yalnızca oturum boyunca tutulur.
- Test soruları ve görev metinleri kod içinde sabit.
- Input, klasik `UnityEngine.Input` API'si ile okunur; tuş atama ekranı yok.

**Planlananlar**

- [ ] Daha fazla buluntu türü ve koruma kategorisi
- [ ] Test soru havuzunun veri dosyasına taşınması ve genişletilmesi
- [ ] Ek keşif noktaları ve bağlamsal bilgi panelleri
- [ ] Farklı çözünürlükler için UI iyileştirmeleri
- [ ] Skorların kalıcı olarak kaydedilmesi / dışa aktarılması

---

## 🎨 Kullanılan Varlıklar

Projede şu üçüncü taraf paketler kullanılmıştır:

- Fantasy Skybox FREE (gökyüzü)
- GPVFX Potions Pack (partikül efektleri)
- Procedural Terrain Painter (arazi boyama)
- BrokenVector ve GVOZDY (çevre modelleri)

Tüm üçüncü taraf varlıklar kendi lisans koşullarına tabidir.

---

<div align="center">

*Efes'in Mirası, kültürel mirasın oyunla öğretilmesi amacıyla geliştirilmiş bir ciddi oyun prototipidir.*

</div>
