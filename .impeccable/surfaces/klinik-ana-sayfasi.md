# Karataş Veteriner Kliniği ana sayfası

**Uygulama referansı:** [C. Muayeneden bir an](../mocks/karatas-fotograf-c.png). Son istekte tarif edilen, başı sevilen yatan köpek görseli kullanılır.

- **Karşılama.** Ana sayfanın ilk bölümü klinik adı, başı sevilen yatan köpeğin fotoğrafı ve “Uygun saatleri gör” çağrısıyla açılır. Koyu petrol yeşili fotoğrafa karışır. Kum tonları randevu bölümünü, kayısı tonu işlem düğmelerini tanımlar. Çağrı, karşılama alanının altındaki hizmet ve tarih aramasına götürür.
- **Arama ve seçim.** Varsayılan kapsam tüm uygun hekimlerdir. İsteğe bağlı hekim filtresi sonuçları daraltır. Bir saatin seçimi hekimi, tarihi, hizmeti, süreyi ve ücreti birlikte gösterir. Ziyaretçi devam ettiğinde giriş yapar veya üye olur. Dönüşte seçim korunur ve ziyaretçi kendi hayvanlarından birini seçer.
- **Sonuçların düzeni.** Ziyaretçi hizmet ve tarih seçip giriş yapmadan arar. Uygun saatler her hekimin kendi satırında gösterilir. Taslaktaki hekim adları ve saatler örnektir. Karşılama fotoğrafı temsili olarak üretildi.
- **Durumlar.** Seçim öncesi hizmet ve tarih istenir. Sorgu sırasında yüklenme durumu gösterilir. Boş sonuçta tarih değiştirme veya hekim filtresini kaldırma yolu sunulur. Sorgu hatasında seçimler korunur. Saat giriş sırasında dolmuşsa son durum gösterilir ve ziyaretçi yeni bir saat seçebilir.
- **Yerleşim ve erişim.** Arama, sonuç ve devam adımı telefonda tek sütun halinde okunur. Türkçe tarih ve saat biçimi kullanılır. Etiketler ve klavye odağı görünür olur. Seçili saat renk dışında bir işaretle de ayırt edilir. Klinik hizmetleri ve çalışma saatleri arama alanının ardından gelir.

### Karşılama fotoğrafı seçenekleri

- [A. Gün ışığında köpek](../mocks/karatas-fotograf-a.png)
- [B. Meraklı kedi](../mocks/karatas-fotograf-b.png)
- [C. Muayeneden bir an](../mocks/karatas-fotograf-c.png)

## Direction contract

**THESIS.** Fotoğraflı bir klinik karşılaması doğrudan girişsiz randevu aramasına açılır. Her hekim ve boş saatleri aynı satırda okunur.

**OWN-WORLD.** Petrol yeşili karşılama, kum tonlu randevu bölümü, kayısı işlem düğmeleri ve krem serif başlık. Yatan köpek ve hekimin eli karşılama fotoğrafını oluşturur.

**STORY.** Ziyaretçi hizmet ve tarih seçer, isterse hekimleri filtreler. Saat, hekim, süre ve ücret birlikte gösterilir. Seçilen saat üyelik adımından sonra yeniden doğrulanır.

**FIRST VIEWPORT.** Dar koyu üst menü, sol tarafta başlık ve çağrı, sağda köpek ve el. İlk ekranın altına yakın krem randevu alanının başlangıcı görünür.

**FORM.** Hekimlere göre sonuç düzeni, 5. aday, seed:c321a1792a5b1ec5. Son istek karşılama fotoğrafını yatan köpek olarak belirledi.

**FINISH.** "unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance"
