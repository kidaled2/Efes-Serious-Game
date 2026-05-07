# Efes'in Mirası - Oyun Tasarım Dokümanı

Son güncelleme: 2026-05-04  
Kaynak proje: `E:\Unity Projects\Efesin Mirası\Efes-Serious-Game`

## Eski GDD Referansı

Mevcut eski GDD PDF dosyası şu konumda korunmaktadır:

`E:\Unity Projects\Efesin Mirası\Efes_Mirasi_GDD.pdf`

Bu Markdown belge, PDF dosyasının yerine geçmek için değil, Unity projesinde şu anda uygulanmış olan oyun sürümünü dokümante etmek için oluşturulmuştur. Eski PDF'in düzenlenebilir kaynak dosyası repoda bulunamadığı için bu belge mevcut implementasyona dayalı güncel kaynak GDD olarak ele alınmalıdır.

## Mevcut Oyun Özeti

`Efes'in Mirası`, Efes antik kenti ve Celsus Kütüphanesi bağlamında arkeolojik koruma, kültürel miras farkındalığı ve sembolik bilgi aktarımı üzerine kurulu bir ciddi oyundur. Oyuncu birinci şahıs bakış açısıyla sahnede dolaşır, kazı alanlarından eserleri çıkarır, buluntuları doğru koruma alanlarına yerleştirir, ardından Celsus Kütüphanesi önündeki heykelleri doğru kaidelere taşır.

Oyunun uygulanmış ana akışı şu şekildedir:

1. `Assets/MainMenu.unity` sahnesinde ana menü açılır.
2. `Başlat` butonu `Assets/Efes_Scene.unity` sahnesini yükler.
3. Oyun başlamadan önce dört soruluk ön test gösterilir.
4. Oyuncu arkeolojik buluntuları çıkarır ve doğru saklama alanlarına yerleştirir.
5. Bu görev tamamlanınca heykel yerleştirme görevi aktif olur.
6. Heykeller doğru kaidelere yerleştirilince kapı açılır ve final butonu görevi aktif olur.
7. Oyuncu Celsus Kütüphanesi içindeki butona basar.
8. Son test ve sonuç ekranı gösterilir.
9. Oyuncu sonuç ekranından ana menüye döner.

## Hedef Kitle ve Öğrenme Hedefleri

### Hedef Kitle

- Kültürel miras, arkeoloji ve antik kentler üzerine temel farkındalık kazanması hedeflenen oyuncular.
- Celsus Kütüphanesi'ndeki figürlerin sembolik anlamlarını öğrenmesi beklenen öğrenciler.
- Arkeolojik buluntuların korunması ve sınıflandırılması konusunda giriş seviyesinde bilgi edinmesi hedeflenen kullanıcılar.

### Öğrenme Hedefleri

- Sophia, Arete, Ennoia ve Episteme figürlerinin temsil ettiği kavramları tanımak.
- Seramik, cam ve taş buluntular için uygun koruma alanlarını ayırt etmek.
- Arkeolojik kazı sonrası eser çıkarma, tanıma ve sınıflandırma fikrini oyun yoluyla pekiştirmek.
- Oyun öncesi ve sonrası testlerle öğrenme kazanımını ölçmek.

## Uygulanmış Temel Oyun Döngüsü

Uygulanmış oyun döngüsü görev sırasına dayalıdır:

1. **Ön Test**
   - `AssessmentQuizManager` ve `AssessmentQuizPanel` tarafından yönetilir.
   - Oyuncu kontrolü test sırasında kapatılır.
   - Test tamamlanınca oyun kontrolü geri verilir.

2. **Arkeolojik Buluntu Görevi**
   - Oyuncu kazı alanlarında `E` tuşu ile kazı yapar.
   - Gizli eserler açığa çıkar.
   - Eserler alınır ve doğru koruma alanlarına yerleştirilir.

3. **Heykel Yerleştirme Görevi**
   - Arkeoloji görevi tamamlanmadan heykeller ve heykel snap zone'ları aktif değildir.
   - Görev açılınca Sophia, Arete, Ennoia ve Episteme heykelleri doğru kaidelere taşınır.
   - Görev tamamlanınca `Celsus_Gates` açılır.

4. **Final Butonu Görevi**
   - Heykel görevi tamamlanmadan `EndGameButton` aktif değildir.
   - Oyuncu butona bakıp `E` tuşuna basınca final görev tamamlanmış sayılır.

5. **Son Test ve Sonuç**
   - Aynı test tekrar gösterilir.
   - İlk skor, son skor ve gelişim farkı gösterilir.
   - Sonuç ekranındaki buton ana menüye döner.

## Kontroller ve Input Sistemi

Input sistemi mevcut projede klasik Unity input yaklaşımıyla, `Input.GetAxis`, `Input.GetKey`, `Input.GetKeyDown` ve mouse girişleri üzerinden çalışır.

Ana kontroller:

| Girdi | İşlev |
| --- | --- |
| `W`, `A`, `S`, `D` | Hareket |
| Mouse hareketi | Kamera bakışı |
| `Left Shift` | Koşma |
| `Space` | Zıplama |
| `E` | Kazma, nesne alma/bırakma, snap deneme, final butonu etkileşimi |
| Sol mouse | Elde tutulan nesneyi bırakma/snap deneme |
| `R` | Elde tutulan nesneyi döndürme |
| `Escape` | Cursor kilidini açma |
| Sol mouse tıklama | Cursor kilidi açıkken tekrar kilitleme |
| `Tab` | Tamamlanmış görevleri görev panelinde basılı tutulduğu sürece gösterme |

İlgili dosyalar:

- `Assets/Scripts/Player/KeyboardMouseFirstPersonController.cs`
- `Assets/Scripts/Interaction/MousePickupInteractor.cs`
- `Assets/Scripts/Gameplay/WorldEndGameButton.cs`
- `Assets/Scripts/UI/QuestListUI.cs`

## Oyuncu Mekanikleri ve Etkileşimler

### Birinci Şahıs Hareket

`KeyboardMouseFirstPersonController`, `CharacterController` tabanlı hareketi yönetir. Oyuncu yürüyebilir, koşabilir, zıplayabilir ve mouse ile kamerayı döndürebilir.

### Kazı Mekaniği

`ArchaeologyDigSite`, kazı alanlarındaki toprak katmanlarını yönetir. Oyuncu uygun kazı alanına bakıp `E` tuşuna bastığında katmanlar sırayla kaldırılır. Gerekli kazı sayısı tamamlandığında gizli eser aktif olur.

İlgili prefab:

- `Assets/Prefabs/Interaction/ArchaeologyDigSite.prefab`

### Nesne Alma ve Taşıma

`MousePickupInteractor`, kameradan raycast ile alınabilir nesneleri veya kazı alanlarını bulur. `MousePickupObject` bileşeni olan nesneler elde taşınabilir, döndürülebilir, bırakılabilir veya snap zone'a yerleştirilebilir.

### Snap ve Yerleştirme

`MouseSnapZone`, eldeki nesnenin uygun tag veya referansa göre bir hedef noktaya snaplenmesini sağlar. Arkeoloji ve heykel yerleştirme görevleri bu sistemin üzerine kuruludur.

### Level Design Dostu Anchor Sistemi

Arkeoloji snap noktalarında `SnapZonePlacementAuthoring` kullanılır. Bu bileşen runtime davranışı değiştirmez; sahne düzenleme sırasında snap merkezi, radius ve glow alanını görselleştirmek için kullanılır.

## Savaş, NPC ve Engel Sistemleri

Projede uygulanmış savaş sistemi bulunmamaktadır. Düşman, NPC yapay zekası veya saldırı/hasar döngüsü bulunmamaktadır.

Uygulanmış engel mantığı görev kapıları ve erişim sırası üzerinden kuruludur:

- Heykeller ve heykel snap zone'ları arkeoloji görevi tamamlanana kadar pasiftir.
- Final butonu heykel görevi tamamlanana kadar pasiftir.
- Heykel görevi tamamlanınca `Celsus_Gates` açılır.

## Bulmaca ve Görev İlerlemesi

Görev sırası `QuestSequenceManager` tarafından yönetilir.

Uygulanmış görevler:

1. **Arkeolojik kazı alanlarındaki eserleri çıkar ve doğru saklama alanlarına yerleştir**
   - Seramik vazo, cam şişe ve taş parça doğru saklama alanlarına yerleştirilir.

2. **Celsus Kütüphanesi önündeki heykelleri doğru kaidelere yerleştir**
   - Sophia, Arete, Ennoia ve Episteme figürleri doğru kaidelere yerleştirilir.

3. **Celsus Kütüphanesi içinde butona basarak oyunu bitir**
   - Final butonu son test akışını başlatır.

İlgili dosyalar:

- `Assets/Scripts/Gameplay/QuestSequenceManager.cs`
- `Assets/Scripts/Gameplay/ArchaeologicalPlacementPuzzleManager.cs`
- `Assets/Scripts/Gameplay/StatuePlacementPuzzleManager.cs`
- `Assets/Scripts/Gameplay/WorldEndGameButton.cs`

## Sahne ve Level Yapısı

### Build Settings

Sahne sırası `ProjectSettings/EditorBuildSettings.asset` içinde tanımlıdır:

1. `Assets/MainMenu.unity`
2. `Assets/Efes_Scene.unity`

### MainMenu

`Assets/MainMenu.unity`, oyunun giriş ekranıdır. Arka plan görseli ve başlık resmi şu dosyalardan gelir:

- `Assets/Images/MainMenu_Background.png`
- `Assets/Images/Efesin_Mirası_Title.png`

`MainMenuController`, `Başlat` ve `Çıkış` butonlarını yönetir:

- `Başlat`: `Efes_Scene` sahnesini yükler.
- `Çıkış`: build içinde uygulamayı kapatır, Editor içinde Play Mode'u durdurur.

### Efes_Scene

`Assets/Efes_Scene.unity`, ana oynanış sahnesidir. Sahne şunları içerir:

- Oyuncu karakteri ve kamera.
- Efes/Celsus Kütüphanesi çevresi.
- Arkeolojik kazı alanları.
- Arkeolojik yerleştirme alanları.
- Heykel pickup objeleri ve snap zone'ları.
- Görev paneli, bilgi paneli ve ölçme-değerlendirme UI'ı.
- Final butonu.
- Kapı açılma davranışı.

### SampleScene

`Assets/Scenes/SampleScene.unity` dosyası projede bulunmaktadır, ancak build settings içinde aktif oyun akışına dahil değildir. Kullanım amacı onay gerektirir.

## UI, HUD, Menü ve Ölçme-Değerlendirme Akışı

### Ana Menü

`Assets/Scripts/UI/MainMenuController.cs`, ana menü buton davranışlarını yönetir. Arka plan için blur materyali kullanılmaktadır:

- `Assets/Materials/MainMenu_BackgroundBlur.mat`
- `Assets/Materials/MainMenuSpriteBlur.shader`

### Görev Listesi

`QuestListUI`, ekranda aktif görevi kompakt biçimde gösterir. Tamamlanmış görevler yalnızca `Tab` tuşu basılı tutulduğunda açılır. Bu panel oyuncunun o anki hedefini açık tutarken ekran alanını sınırlı kullanacak şekilde düzenlenmiştir.

### Bilgi ve Geri Bildirim Paneli

`StatueInfoPanel`, alınan objenin bilgi metnini veya doğru/yanlış yerleştirme geri bildirimlerini gösterir. Mesajlar kısa süre sonra otomatik kapanabilir.

### Ön Test ve Son Test

`AssessmentQuizManager` ve `AssessmentQuizPanel`, dört soruluk çoktan seçmeli ölçme-değerlendirme akışını yönetir.

Uygulanmış test davranışı:

- Ön test oyun başlamadan gösterilir.
- Test açıkken oyuncu hareketi ve etkileşimleri kapatılır.
- Son test final butonundan sonra gösterilir.
- Sonuç ekranında ilk skor, son skor ve gelişim farkı gösterilir.
- Sonuç ekranından `MainMenu` sahnesine dönülür.

## Ses, Görsel Geri Bildirim ve İpuçları

### Ses

Uygulanmış ses varlığı:

- `Assets/Sound Effects/Prison Cell Door.mp3`

Bu ses, heykel görevi tamamlanıp kapı açılırken `StatuePlacementPuzzleManager` tarafından çalınır.

### Görsel İpuçları

İpucu sistemleri:

- `StatuePuzzleHint`: alınabilir heykel ve arkeolojik eserlerin world-space ipuçlarını ve glow efektlerini yönetir.
- `SnapZonePuzzleHint`: snap zone ipuçlarını, pulse/emission efektlerini ve hint arka planlarını yönetir.

İlgili materyaller:

- `Assets/Materials/MouseKeyboard_HintBackground.mat`
- `Assets/Materials/MouseKeyboard_PickupBlue.mat`
- `Assets/Materials/MouseKeyboard_SnapGreen.mat`
- `Assets/Materials/MouseKeyboard_SnapNavyPulse.mat`

### Işık Yenileme

`SceneLightingRefreshOnLoad`, `MainMenu` sahnesinden `Efes_Scene` sahnesine geçiş sonrası ortam ışığını günceller. `RenderSettings.sun`, skybox ambient modu ve dynamic environment update çağrıları bu bileşen tarafından tazelenir.

## Implementation Summary / Uygulama Özeti

### Tamamlanmış Ana Özellikler

- Ana menü sahnesi.
- Birinci şahıs hareket ve kamera kontrolü.
- Mouse/klavye tabanlı pickup, taşıma, bırakma ve snap sistemi.
- Arkeolojik kazı ve eser çıkarma sistemi.
- Arkeolojik eser sınıflandırma ve feedback sistemi.
- Celsus Kütüphanesi heykel yerleştirme sistemi.
- Sıralı görev akışı.
- Kompakt görev listesi ve `Tab` ile tamamlanan görevleri gösterme.
- Ön test ve son test ölçme-değerlendirme akışı.
- Sonuç ekranı ve ana menüye dönüş.
- Final butonu.
- Kapı açılma ve ses feedback'i.
- World-space hint metinleri ve siyah saydam arka planlar.
- Arkeoloji snap noktaları için level design dostu anchor sistemi.

### Kısmen Uygulanmış veya Sınırlı Özellikler

- Görev sistemi runtime içinde çalışır, ancak kalıcı kayıt tutmaz.
- Ölçme-değerlendirme skoru yalnızca aktif oyun oturumunda karşılaştırılır.
- Görsel polish ve UI responsive davranışı temel seviyededir.
- GDD PDF üretimi için repo içinde otomatik pipeline bulunmamaktadır.

### Kodda Bulunan Fakat Tam Entegre Olmayabilecek Sistemler

- `Assets/Scenes/SampleScene.unity` build akışında kullanılmamaktadır.
- `Assets/Prefabs/Interaction/ArchaeologyDigSite.prefab` reusable bir prefab olarak mevcuttur; sahnedeki tüm kazı alanı varyasyonlarının bu prefabdan türeyip türemediği onay gerektirir.
- `SnapZonePlacementAuthoring` editor/authoring kolaylığı sunar; runtime oyun kuralı üretmez.

### Eski GDD'de Anlatılmış Olup Uygulamada Görülmeyen Sistemler

Eski PDF'in düzenlenebilir metni mevcut olmadığı için eski GDD'deki tüm özellikleri birebir karşılaştırmak mümkün değildir. Mevcut repoda şu sistemlerin uygulanmış karşılığı görülmemiştir:

- Save/load sistemi.
- Envanter sistemi.
- Ekonomi, para, mağaza veya ödül sistemi.
- Savaş veya hasar sistemi.
- Düşman, NPC veya yapay zeka sistemi.
- Kaybetme, can, süre sınırı veya yeniden başlatma döngüsü.

### Orijinal Tasarım ile Mevcut Implementasyon Arasındaki Farklar

Onay gerektirir. Eski GDD PDF'i korunmuştur, ancak bu güncel Markdown dosyası mevcut Unity projesinin uygulanmış halini esas alır.

## Technical Implementation Details / Teknik Uygulama Detayları

### Sahne Listesi

| Sahne | Amaç |
| --- | --- |
| `Assets/MainMenu.unity` | Ana menü, başlatma ve çıkış akışı |
| `Assets/Efes_Scene.unity` | Ana oynanış, görevler, testler, etkileşimler |
| `Assets/Scenes/SampleScene.unity` | Build akışında kullanılmayan örnek/test sahnesi; onay gerektirir |

### Ana MonoBehaviour Script'leri

| Script | Sorumluluk |
| --- | --- |
| `KeyboardMouseFirstPersonController` | Oyuncu hareketi, zıplama, koşma, mouse bakışı, cursor lock |
| `MousePickupInteractor` | Raycast ile kazı, pickup, drop ve snap girişlerini yönetme |
| `MousePickupObject` | Alınabilir nesne durumu, elde taşıma, snap/drop fizik ayarları |
| `MouseSnapZone` | Snap kuralları, accepted tag/object, radius ve snap event |
| `ArchaeologyDigSite` | Kazı katmanları, eser reveal, fallback particle efektleri |
| `ArchaeologicalPlacementPuzzleManager` | Arkeolojik eser doğru/yanlış yerleşimi, progress ve feedback |
| `StatuePlacementPuzzleManager` | Heykel doğru/yanlış yerleşimi, progress, kapı açma ve ses |
| `QuestSequenceManager` | Görev sırası, heykel/final aşaması aktivasyonu |
| `WorldEndGameButton` | Final butonu raycast etkileşimi ve son test tetikleme |
| `AssessmentQuizManager` | Ön test/son test skorları, input kilidi, sonuç akışı |
| `AssessmentQuizPanel` | Test UI'ı, şık seçimi, skor hesaplama ve sonuç ekranı |
| `QuestListUI` | Aktif görev, progress ve tamamlanan görevler UI'ı |
| `StatueInfoPanel` | Bilgi ve feedback paneli |
| `MainMenuController` | Ana menü başlat/çıkış butonları |
| `SceneLightingRefreshOnLoad` | Sahne yükleme sonrası ışık ortamı yenileme |

### Veri Modelleri ve ScriptableObject'ler

`StatueInfoData`, pickup objelerine bağlanan açıklama verisini taşır. Varlıklar:

- `Assets/Data/StatueInfo/SophiaInfo.asset`
- `Assets/Data/StatueInfo/AreteInfo.asset`
- `Assets/Data/StatueInfo/EnnoiaInfo.asset`
- `Assets/Data/StatueInfo/EpistemeInfo.asset`
- `Assets/Data/StatueInfo/CeramicVaseInfo.asset`
- `Assets/Data/StatueInfo/GlassBottleInfo.asset`
- `Assets/Data/StatueInfo/StoneFragmentInfo.asset`

### Prefab ve Reusable Component'ler

- `Assets/Prefabs/Player.prefab`: oyuncu prefabı.
- `Assets/Prefabs/Interaction/ArchaeologyDigSite.prefab`: kazı alanı prefabı.
- `MousePickupObject`, `MouseSnapZone`, `StatuePuzzleHint`, `SnapZonePuzzleHint` farklı sahne objelerinde tekrar kullanılabilir component'lerdir.

### UI Mimarisi

UI, Unity UGUI ve TextMeshPro üzerine kuruludur. Oyun içi UI yapıları:

- Ana menü canvas'ı.
- `StatueInfoCanvas`: bilgi paneli, görev paneli ve oyun içi HUD elemanları.
- `AssessmentQuizCanvas`: ön test, son test ve sonuç ekranı.

### Input Handling Yaklaşımı

Input doğrudan Unity `Input` API'si ile scriptler içinde okunur. Ayrı bir input action asset veya rebinding sistemi mevcut değildir.

### Save/Load Yaklaşımı

Uygulanmış save/load sistemi bulunmamaktadır. Skor ve görev ilerlemesi sahne oturumu boyunca runtime değişkenlerde tutulur.

### Event ve Manager Pattern Kullanımı

Projede manager tabanlı bir akış vardır:

- `QuestSequenceManager`, görev aşamalarını event'lerle takip eder.
- `ArchaeologicalPlacementPuzzleManager` ve `StatuePlacementPuzzleManager`, progress ve completed event'leri yayınlar.
- `WorldEndGameButton`, basıldığında event yayınlar ve son test akışını açar.
- `MouseSnapZone`, `UnityEvent<GameObject>` ile snap olayını dışarı açar.

### Kurulu Temel Unity Sistemleri ve Paketler

`Packages/manifest.json` içinde görülen ve mevcut proje altyapısında kullanılan/kurulu olan başlıca sistemler:

- Universal Render Pipeline `com.unity.render-pipelines.universal`
- TextMeshPro `com.unity.textmeshpro`
- Unity UI `com.unity.ugui`
- Timeline `com.unity.timeline`
- Visual Scripting `com.unity.visualscripting`
- Coplay editor eklentisi `com.coplaydev.coplay`

## Bilinen Kısıtlamalar, Riskler ve Teknik Borçlar

- Save/load sistemi yoktur.
- Skorlar kalıcı değildir.
- Test soruları kod içinde sabittir; dış veri dosyasından yönetilmez.
- Görev metinleri `QuestSequenceManager` içinde sabittir.
- Düşman, NPC, savaş, ekonomi ve envanter sistemleri yoktur.
- Bazı sahne/asset kaynaklarının nihai üretim amacı onay gerektirir.
- PDF üretim pipeline'ı yoktur.
- Eski PDF'in düzenlenebilir kaynağı repoda bulunmamaktadır.
- `Assets/Resources`, `Assets/Addressables`, `Assets/UI`, `Assets/Audio`, `Assets/Animations` klasörleri mevcut değildir.
- `Assets/Sound Effects` klasörü ses varlıkları için kullanılmaktadır.
- Console geçmişinde bazı asset/shader ve render texture uyarıları görülmüştür; bunların release öncesi ayrıca ayıklanması önerilir.

## Next Development Milestones / Sonraki Geliştirme Kilometre Taşları

### MVP Tamamlama Görevleri

- Görev akışının baştan sona manuel QA testini yapmak.
- Ön test ve son test sorularını eğitim hedefleriyle son kez doğrulamak.
- Final butonuna erişim ve kapı açılma akışını farklı oyuncu rotalarıyla test etmek.
- Main menu, oyun sahnesi ve ana menüye dönüş akışını build içinde doğrulamak.

### Polish / İyileştirme Görevleri

- Görev paneli, test paneli ve feedback paneli için görsel tutarlılığı artırmak.
- Hint metinlerinin tüm kameraya bakma ve okunabilirlik durumlarını tekrar kontrol etmek.
- Yerleştirme alanları ve glow efektlerini level design açısından son konumlarına almak.
- Arkeolojik kazı ve reveal particle efektlerini görsel olarak iyileştirmek.

### İçerik Genişletme Görevleri

- Daha fazla arkeolojik buluntu ve koruma kategorisi eklemek.
- Ek öğrenme metinleri ve bağlamsal bilgi panelleri eklemek.
- Celsus Kütüphanesi ve Efes çevresi için ek keşif noktaları tasarlamak.
- Test soru havuzunu genişletmek ve veri tabanlı hale getirmek.

### Test ve QA Görevleri

- Compile, Play Mode smoke test ve build testlerini düzenli hale getirmek.
- Yanlış/eksik snap durumlarını test etmek.
- Farklı ekran çözünürlüklerinde UI taşmalarını kontrol etmek.
- Console warning/error listesini temizlemek.
- Performans profilinde yüksek poligonlu objeleri ve memory kullanımını incelemek.

### Build / Release Hazırlık Görevleri

- Build target, kalite ayarları ve render ayarlarını netleştirmek.
- Build settings sahne listesini doğrulamak.
- Kullanılmayan demo/test assetlerini ayıklamak.
- README ve GDD bağlantılarını güncellemek.
- GDD Markdown dosyasından PDF üretim adımını release sürecine eklemek.

## Onay Gerektiren Konular

- Eski PDF'teki uygulanmamış özelliklerin tam listesi için düzenlenebilir kaynak veya PDF metin çıkarımı gerekir.
- `Assets/Scenes/SampleScene.unity` dosyasının korunup korunmayacağı.
- Test sorularının ileride kod dışı veri dosyasına taşınıp taşınmayacağı.
- Skorların kalıcı olarak saklanmasının istenip istenmediği.
- Build platformu ve release hedefleri.
- Görev metinlerinin eğitim uzmanı tarafından son onayı.

## PDF Dışa Aktarma Notları

Bu repoda otomatik PDF üretim aracı veya script'i bulunmamaktadır. Yerel ortamda `pandoc`, `wkhtmltopdf` veya LaTeX tabanlı bir araç da tespit edilmemiştir. Bu nedenle güncel kaynak teslimatı Markdown dosyasıdır:

`Docs/GAME_DESIGN_DOCUMENT.md`

PDF üretmek için önerilen örnek komut:

```powershell
pandoc Docs/GAME_DESIGN_DOCUMENT.md -o Docs/GAME_DESIGN_DOCUMENT.pdf
```

Alternatif olarak Markdown dosyası bir doküman editörüne aktarılıp PDF olarak dışa aktarılabilir.
