# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

| Öğrenci numarası | Adı soyadı | Ders grubu | GitHub |
| --- | --- | --- | --- |
| B231200044 | Ad soyad eklenecek | Ders grubu eklenecek | [GitHub deposu](https://github.com/MrTopraKK/veteriner-klinigi-randevu-takip) |

Karataş Veteriner Kliniği için geliştirilen web uygulamasında ziyaretçiler boş randevu saatlerini arar, üyeler hayvanları ve randevularını yönetir. Hekimler kendilerine atanan randevuları değerlendirir ve muayene notu girer. Yönetici klinik saatlerini, hizmetleri, hekimleri ve aşı kayıtlarını yönetir. MCP istemcisi aynı servisleri kullanarak uygun saatleri sorgular, üyenin hayvanına ait aşı takvimini getirir ve randevu oluşturur.

## Ödev analizi

| Alan | Gereksinim ve uygulanacak davranış | Durum |
| --- | --- | --- |
| Klinik | Ödev tek klinik seçeneğine izin veriyor. Klinik çalışma saatleri ve hizmetlerin ad, açıklama, süre ve ücret bilgileri tutulur. Birden fazla klinik seçilirse klinik için de tam CRUD gerekir. | Tek klinik, haftalık çalışma saati yönetimi ve hizmet CRUD hazır. Yeni saatler ana sayfaya ve randevu aramasına yansır. |
| Veteriner | Yönetici veteriner ekler, listeler, düzenler ve siler. Her hekim için uzmanlıklar, verebildiği hizmetler ve müsaitlik aralıkları yönetilir. | Yönetici hekimleri ekler, düzenler ve kaldırır. Randevu kaydı olan hekim arşivlenir ve yeni randevu aramalarından çıkar. |
| Üyelik ve roller | ASP.NET Core Identity ile kayıt ve giriş. Admin yönetim ekranlarına erişir, Veteriner kendisine atanan randevularda işlem yapar, Üye kendi hayvan ve randevularını yönetir. | Üyelik, giriş, üç rol ve yönetici paneli hazır. Yönetici, kayıtlı bir hesabı hekim profiline bağlayabilir. |
| Evcil hayvan | Her üye birden fazla hayvan kaydedebilir. Ad, tür, ırk, doğum tarihi ve kilo tutulur. Fotoğraf yüklemesi ödevde isteğe bağlıdır. | Üye kendi hayvanını ekleyebilir, listeleyebilir, düzenleyebilir ve arşivleyerek aktif listesinden kaldırabilir. |
| Aşı ve muayene | Hayvana ait aşı kaydında aşı adı, uygulama tarihi ve varsa sonraki doz tarihi bulunur. İlgili hekim tamamladığı randevuya muayene notu girer. Aşı kayıtlarında tam CRUD sağlanır. | Yönetici aşı kayıtlarını yönetir, üye kendi hayvanının aşı geçmişini görür. Atanan hekim tamamlanmış randevunun muayene notunu kaydedebilir ve düzenleyebilir. |
| Randevu | Üye kendi hayvanını, hizmeti, uygun hekimi ve saati seçer. Klinik ve hekim saatleri ile hizmet süresini kapsayan çakışma denetimi yapılır. Randevuda hizmet, süre ve ücretin işlem anındaki değerleri saklanır. Yeni kayıt Bekliyor durumundadır. Yönetici veya ilgili hekim onaylar ya da reddeder. Randevunun tam CRUD akışında değişiklik ve silme yetkileri durum ve role göre uygulanır. | Üye kendi gelecekteki bekleyen ve onaylanan randevularını düzenler. Bekleyen randevuyu silebilir, onaylanan randevuyu iptal edebilir. Yönetici ve hekim değerlendirmesi, hekimin randevuyu tamamlaması ve üyelerin durum takibi hazır. |
| Doğrulama ve yetki | Formlar hem istemcide hem sunucuda doğrulanır. Hayvan ve randevu sorguları kimliği doğrulanmış kullanıcıya göre sınırlandırılır. Hekim yalnızca kendisine atanan randevuları yönetir. | Yönetici yetkisi, üye kayıt sahipliği ve hekime göre randevu erişim denetimi hazır. |
| REST API | Veritabanından LINQ ile filtreleme yapılır. Varlıklar yerine DTO döner, uygun HTTP durum kodları kullanılır. | Hizmet listeleme, süre filtresi, hizmet detayı ve hekimlere göre uygun saat sorgusu hazır. |
| MCP | Yetkili bir MCP istemcisi en az üç araç çağırır. Araçlar çağıran kullanıcının yetkisiyle çalışır ve iş kurallarını MVC ve REST API ile paylaşır. | `uygun_saatler`, `asi_takvimi` ve veri yazan `randevu_olustur` MCP Inspector 2.20.0 ile doğrulandı. |

**Teknolojiler.** ASP.NET Core MVC ve C# (.NET 10 LTS), SQLite, EF Core Code First ve migration, LINQ, ASP.NET Core Identity, Bootstrap 5, HTML5, CSS3, JavaScript/jQuery ve `ModelContextProtocol.AspNetCore`.

## Veritabanı modeli

ER diyagramı SQLite veritabanındaki klinik tablolarını ve ASP.NET Core Identity'nin kullanıcı, rol ve kullanıcı rolü tablolarını gösterir. Tek kliniğin adı uygulama ayarındadır. Haftalık klinik saatleri bağımsız tutulur ve gün başına bir açık saat aralığı kaydedilebilir.

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : atanir
    AspNetRoles ||--o{ AspNetUserRoles : tanimlar
    AspNetUsers ||..o{ Pets : sahip
    AspNetUsers o|..o| Veterinarians : profil
    Veterinarians ||--o{ VeterinarianSpecialties : uzmanlik
    Veterinarians ||--o{ VeterinarianServices : sunar
    ClinicServices ||--o{ VeterinarianServices : atanir
    Veterinarians ||..o{ VeterinarianHours : calisir
    Pets ||..o{ Vaccinations : asi_gecmisi
    Pets ||..o{ Appointments : alir
    Veterinarians ||..o{ Appointments : yonetir
    ClinicServices o|..o{ Appointments : secilir
    Appointments ||--o| ExaminationNote : icerir

    AspNetUsers {
        string Id PK
        string Email
    }
    AspNetRoles {
        string Id PK
        string Name
    }
    AspNetUserRoles {
        string UserId PK, FK
        string RoleId PK, FK
    }
    ClinicHours {
        int Id PK
        int Day UK
        time OpensAt
        time ClosesAt
    }
    ClinicServices {
        int Id PK
        string Name
        string Description
        int DurationMinutes
        int FeeInKurus
    }
    Veterinarians {
        int Id PK
        string UserId FK, UK "Istege bagli hesap"
        string Name
        bool IsArchived
    }
    VeterinarianSpecialties {
        int VeterinarianId PK, FK
        string Name PK
    }
    VeterinarianServices {
        int VeterinarianId PK, FK
        int ClinicServiceId PK, FK
    }
    VeterinarianHours {
        int Id PK
        int VeterinarianId FK
        int Day
        time StartsAt
        time EndsAt
    }
    Pets {
        int Id PK
        string OwnerId FK
        string Name
        string Species
        string Breed
        date BirthDate
        decimal WeightKg
        bool IsArchived
    }
    Vaccinations {
        int Id PK
        int PetId FK
        string Name
        date GivenOn
        date NextDoseOn "Istege bagli"
    }
    Appointments {
        int Id PK
        int PetId FK
        int VeterinarianId FK
        int ClinicServiceId FK "Istege bagli"
        string ServiceName
        int DurationMinutes
        int FeeInKurus
        date Date
        time StartsAt
        time EndsAt
        int Status
    }
    ExaminationNote {
        int AppointmentId PK, FK
        string Content
    }
```

Üye hesabı birden fazla hayvanın sahibi olabilir. Hekim profili en fazla bir Identity hesabına bağlanır. Hekim ve hizmet arasındaki çoktan çoğa ilişki `VeterinarianServices` üzerinden kurulur. Randevuya en fazla bir muayene notu bağlanır. Katalogdan kaldırılan hizmetin randevu bağlantısı boşalabilir. Randevunun hizmet adı, süre ve ücret kaydı saklanır.

MVC, REST ve MCP aynı müsaitlik servisini kullanır. Aynı hekim için çakışma kuralı `mevcutBaşlangıç < yeniBitiş && mevcutBitiş > yeniBaşlangıç` biçimindedir. Ardışık aralıklar uç uca gelebilir. Bekleyen, onaylanan ve tamamlanan kayıtlar ilgili saati tutar. Yeni randevu yazılırken müsaitlik SQLite işlemi içinde yeniden kontrol edilir.

## Uygulama ekranları

**Ana sayfa.** Ziyaretçi klinik bilgilerine ve randevu aramasına ulaşır.

![Karataş Veteriner Kliniği ana sayfası](docs/screenshots/ana-sayfa.jpg)

**Uygun randevu saatleri.** Giriş yapmadan hizmet ve tarihe göre hekimlerin boş saatleri görüntülenir.

![Hekimlere göre gruplanmış boş randevu saatleri](docs/screenshots/uygun-randevular.jpg)

**Yönetim paneli.** Yönetici bekleyen randevu isteklerini değerlendirir.

![Örnek verilerle yönetim panelindeki bekleyen randevular](docs/screenshots/yonetim-randevulari.jpg)

**Üye randevusu.** Inspector üzerinden oluşturulan örnek randevu üyenin hesabında **Bekliyor** durumunda görünür.

![Inspector ile oluşturulan 13.00 randevusunun üye ayrıntı ekranı](docs/screenshots/uye-randevusu.jpg)

## Yerel çalıştırma

.NET 10 SDK yüklüyken depo kökünde çalıştır.

```powershell
dotnet run
```

Uygulama [localhost:5073](http://localhost:5073) adresinde açılır. İlk başlatma SQLite migration'larını uygular ve örnek klinik saatlerini, hizmetleri ve hekimleri yükler. Veritabanı `App_Data/veteriner.db` konumunda oluşur.

Yönetici hesabını ilk kez hazırlamak için aynı PowerShell oturumunda `SeedAdmin__Email` ve `SeedAdmin__Password` ortam değişkenlerini ayarlayıp uygulamayı Development profilinde başlat. E-postada ödevin `öğrencinumarası@sakarya.edu.tr` biçimini, parolada PDF'deki değerlendirme değerini kullan. Başarılı ilk başlatmanın ardından değişkenleri kaldırabilirsin. Normal üyelik her zaman Identity parola kurallarını kullanır.

### Klinik çalışma saatlerini yönetme

Yönetici haftanın her günü için açılış ve kapanış saati girebilir veya günü kapalı olarak işaretleyebilir. Kayıt sonrası ana sayfadaki çalışma saatleri, uygun saat araması ve REST API güncel programı kullanır. Daha önce kaydedilmiş randevular kendi tarih ve saatleriyle kalır. [Çalışma saatleri yönetimi](http://localhost:5073/yonetim/calisma-saatleri)

İlk kurulumda Toprak Karataş, Adnan Karadağ, Rana Kaya ve Celal Düzgün profilleri yer alır. Rana Kaya ve Celal Düzgün için genel muayene hizmeti ve örnek haftalık müsaitlik tanımlıdır.

### Hekimlerin müsaitliğini yönetme

Yönetici hesabıyla [Yönetim paneli → Hekimler](http://localhost:5073/yonetim/hekimler) sayfasını aç. Bir hekim ekle veya düzenle. Sunduğu hizmetleri işaretle ve haftalık saat aralıklarını kaydet. Aynı güne öğle arası gibi bir boşluk bırakacak şekilde birden fazla aralık ekleyebilirsin. Çakışan aralıklar kaydedilmez.

Ana sayfa ve REST API yeni aramalarda kaydedilen çalışma aralıklarını okur. Saatler klinik çalışma süresiyle kesiştirilir, hizmetin tamamı aralığa sığmalı ve mevcut randevularla çakışmamalıdır.

Hekimler listesindeki **Sil** işlemi, randevusu bulunmayan profili kalıcı olarak siler. Randevu kaydı olan profili arşivler. Arşivlenen hekim yeni randevu aramalarında görünmez ve eski randevuları ile muayene notları erişilebilir kalır. Bağlı hekim hesabı mevcut randevularındaki işlemlere devam edebilir. [Hekim yönetimi](http://localhost:5073/yonetim/hekimler)

### Randevuları değerlendirme ve takip etme

Yönetici, [Yönetim paneli → Randevular](http://localhost:5073/yonetim/randevular) sayfasında bekleyen istekleri onaylar veya reddeder. Karar yalnızca Bekliyor durumundaki bir randevuya uygulanır. Onaylanan randevu saati tutmaya devam eder. Reddedilen randevu, sonraki aramalarda saati bloke etmez.

Üye, [Randevularım](http://localhost:5073/randevular) sayfasında kendi kayıtlarını ve her randevunun güncel durumunu görür.

Üye, randevu ayrıntılarından gelecekteki bekleyen veya onaylanan randevusunun hayvanını, hizmetini, hekimini ve saatini değiştirebilir. Kaydederken yeni seçimin müsaitliği tekrar hesaplanır ve düzenlenen randevunun mevcut saati çakışma hesabına katılmaz. Aynı hizmet için kayıtlı süre ve ücret kullanılır. Değiştirilen randevu **Bekliyor** durumuna gelir.

Gelecekteki bekleyen istek silinebilir. Onaylanan randevu iptal edildiğinde geçmişte **İptal edildi** olarak görünür. Her iki işlem de randevunun tuttuğu saati serbest bırakır. Geçmiş, reddedilmiş, iptal edilmiş ve tamamlanmış randevular görüntülenebilir.

### Hekim hesabı ve paneli

Hekim önce kendi e-posta adresiyle bir hesap açar. Yönetici, Hekimler listesindeki **Hesap** ekranından bu e-posta adresini ilgili profile bağlar. Her hesap tek bir hekim profiline bağlanabilir. Hekim yeniden giriş yaptığında menüde **Hekim paneli** bağlantısı görünür. [Hekim yönetimi](http://localhost:5073/yonetim/hekimler)

Hekim paneli sadece o hekime atanmış randevuları listeler. Hekim bekleyen isteği onaylar veya reddeder, onaylanan randevuyu tamamlar. Tamamlanan randevuya bir muayene notu kaydedebilir ve sonradan düzenleyebilir. [Hekim paneli](http://localhost:5073/hekim/randevular)

### Evcil hayvanlar ve aşı geçmişi

Üye [Hayvanlarım](http://localhost:5073/hayvanlar) ekranında kendi hayvanlarını ekler ve düzenler. Arşivlenen hayvanın aşı geçmişi arşivden, eski randevuları Randevularım ekranından açılır. Yeni randevu için aktif hayvanlar seçilir. Yönetici [Aşı kayıtları](http://localhost:5073/yonetim/asilar) bölümünde aşı adı, uygulama tarihi ve sonraki doz tarihini yönetir.

## REST API

- `GET /api/hizmetler` kataloğu döndürür. `enFazlaDakika` sorgu parametresiyle süre üst sınırı verilebilir.
- `GET /api/hizmetler/{id}` hizmeti döndürür. Kayıt bulunamazsa `404`, geçersiz parametrede `400` döner.
- `GET /api/uygun-saatler?hizmetId=1&tarih=YYYY-AA-GG` seçilen hizmet ve gün için boş saatleri hekimlere göre gruplar. `hekimId` isteğe bağlıdır. İstemci geçmiş tarih veya geçersiz parametre gönderirse `400`, hizmet bulunamazsa `404` döner.

```http
GET /api/hizmetler/1
```

```json
{
  "id": 1,
  "ad": "Genel muayene",
  "aciklama": "Genel sağlık kontrolü ve fiziksel muayene.",
  "sureDakika": 30,
  "ucret": 900
}
```

## MCP sunucusu

Yerel sunucu `http://localhost:5073/mcp` adresinde Streamable HTTP kullanır. Üye hesabının erişim belirteci her istekte `Authorization: Bearer <accessToken>` başlığıyla gönderilir. Uygulamada oturum açmak için kullanılan tarayıcı çerezi MVC ekranlarında geçerlidir. [MCP C# SDK taşımaları](https://csharp.sdk.modelcontextprotocol.io/v1/concepts/transports/transports.html)

| Araç | Parametreler | Sonuç |
| --- | --- | --- |
| `uygun_saatler` | `hizmetId`, `tarih`, isteğe bağlı `hekimId` | Hekime göre gruplanmış boş saatler |
| `asi_takvimi` | `hayvanId` | Üyenin kendi hayvanının aşı geçmişi ve bugünden itibaren planlanan dozları |
| `randevu_olustur` | `hayvanId`, `hizmetId`, `tarih`, `hekimId`, `saat` | Başarılıysa yeni randevunun kimliği ve **Bekliyor** durumu |

Tarihi `YYYY-AA-GG`, kliniğin yerel saatini `HH:mm` biçiminde gönder. Hizmet ve hekim kimliklerini uygun saat sonucundan, hayvan kimliğini **Hayvanlarım** sayfasındaki ayrıntı adresinden al. Randevu yazılırken müsaitlik veritabanı işlemi içinde yeniden denetlenir.

### MCP Inspector ile yerel deneme

Uygulamayı çalıştır ve kayıtlı bir üye hesabıyla 30 dakikalık erişim belirteci al. Örnek etkileşimli olarak hesap bilgilerini okur.

```powershell
$clinicCredential = Get-Credential -Message 'Klinik üye e-postası ve parolası'
$clinicToken = Invoke-RestMethod -Method Post -Uri 'http://localhost:5073/api/mcp/token' `
    -ContentType 'application/json' -Body (@{
        email = $clinicCredential.UserName
        password = $clinicCredential.GetNetworkCredential().Password
    } | ConvertTo-Json)
npx -y @modelcontextprotocol/inspector@2.20.0 --cli http://localhost:5073/mcp --transport http `
    --method tools/list --header "Authorization: Bearer $($clinicToken.accessToken)"
```

Grafik arayüzü aynı belirteçle açmak için aşağıdaki komutu çalıştır. Sunucu kartındaki bağlantıyı açtıktan sonra **Tools** bölümünde bir araç seç ve **Execute Tool** düğmesini kullan. Belirteç süresi dolunca aynı üye hesabıyla yeni bir belirteç al. [MCP Inspector bağlantı seçenekleri](https://github.com/modelcontextprotocol/inspector/blob/main/clients/web/README.md)

```powershell
npx -y @modelcontextprotocol/inspector@2.20.0 --web http://localhost:5073/mcp --transport http `
    --header "Authorization: Bearer $($clinicToken.accessToken)"
```

### Inspector çağrı sonuçları

Görüntüler ayrı bir SQLite test veritabanındaki örnek kayıtlarla alındı.

**Uygun saatler.** Genel muayene için seçili hekimin açık saatleri döndü.

![MCP Inspector uygun_saatler çağrısı ve hekimin boş saatleri](docs/screenshots/mcp-uygun-saatler.jpg)

**Aşı takvimi.** Üyenin hayvanı Pamuk için aşı geçmişi ve sonraki doz tarihi döndü. Aynı hesapla başka üyeye ait hayvan sorgusu denendiğinde araç erişimi reddetti.

![MCP Inspector asi_takvimi çağrısı ve Pamuk'un aşı kaydı](docs/screenshots/mcp-asi-takvimi.jpg)

**Randevu oluşturma.** Araç yeni randevunun kimliğini ve **Bekliyor** durumunu döndürdü. Aynı saate ikinci kayıt isteği reddedildi.

![MCP Inspector randevu_olustur çağrısı ve kaydedilen randevu](docs/screenshots/mcp-randevu-olustur.jpg)

Inspector iki araç için boş değer kabul eden alanlara ilişkin şema taşınabilirliği uyarısı gösterir. Üç çağrı da Inspector'da başarıyla tamamlandı.

## Teslim için kalanlar

- [ ] README'nin başına ad soyadı ve ders grubunu ekle.
- [x] Herkese açık GitHub deposu oluşturuldu ve bağlantısı README'ye eklendi. İlk commit proje açıklamasını içeren README'yi kapsıyor.
- [ ] Commit şartını tamamla. Bireysel projede en az 10 farklı günde 10 commit gerekir. İki kişilik ekipte toplam 20 commit ve dengeli katkı gerekir.
- [ ] SABİS'teki teslim tarihini kontrol et. Öğrenci numarası, ad soyad ve açık GitHub depo adresini bu sırayla üç satıra yazıp tek bir `.txt` dosyası olarak yükle. Yüklenen dosyayı ve bağlantıyı kontrol et.
- [ ] Son haftaki yüz yüze sunuma hazırlan.

## Değerlendirme ve teslim

- Proje bireysel veya en fazla iki kişilik, aynı ders grubundan ekip olarak yapılabilir. Proje özgün olmalı. Son hafta yüz yüze sunum yapılır. Sunuma katılmayan ya da projeyi yüklemeyen öğrenci puan alamaz. Açıklanamayan kod puanlanmaz. Ekip üyelerinin sunum puanları farklı olabilir.
- Herkese açık GitHub deposunun ilk commit'inde proje açıklaması içeren `README.md` yer alır. Bireysel projede en az 10 farklı günde 10 commit gerekir. İki kişilik ekipte toplam 20 commit ve dengeli katkı gerekir. Bağlantı parolaları ve API anahtarları depoya konmaz.
- Rapor depo kökündeki bu README'dir. Öğrenci bilgileri ve GitHub bağlantısı başta olmalı. Proje tanıtımı, uygulanan ER modeli, ekran görüntüleri, REST uçları ve örnek istek/cevap, MCP araç listesi ve bir MCP istemcisinden çağrı görüntüsü rapora eklenir.
- Son tarih SABİS ödev bölümündedir. Her öğrenci kendi hesabından tek bir TXT yükler. Dosya sırasıyla öğrenci numarası, ad soyad ve GitHub depo adresi olmak üzere üç satırdır. Yüklemeyi ve bağlantıyı kontrol et. Son teslimden sonra depoda değişiklik yapma.
