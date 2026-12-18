# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

- Hayvan sahipleri uygun randevu saatlerini bulur, kendi hayvanları adına randevu alır ve aşı geçmişlerini takip eder.
- Veterinerler kendilerine atanan randevuları değerlendirir, tamamlanan muayenelerin notlarını girer.
- Klinik yöneticisi hizmetleri, çalışma saatlerini, hekimleri ve randevuları yönetir.

## Product Purpose

Tek bir veteriner kliniğinin hizmet, randevu, muayene ve aşı kayıtlarını ortak bir sistemde yönetmek. Uygulama Web Programlama dersi için geliştiriliyor ve yüz yüze proje sunumunda kullanılacak.

## Operating Context

Hayvan sahibi hizmeti ve tarihi seçip önce uygun saatlere bakar. Randevu kaydedilirken üyelik veya giriş gerekir. Girişten sonra seçilen saat korunur ve kullanıcı kendi kayıtlı hayvanlarından birini seçer. Uygun saat ekranı hizmet, hekim ve saat bilgilerini gösterir.

## Capabilities and Constraints

- Klinik ve hekim çalışma saatleri ile hizmet süresi birlikte değerlendirilir.
- Yeni randevu Bekliyor durumunda açılır. Yönetici veya ilgili hekim randevuyu onaylar veya reddeder.
- Her üye birden fazla evcil hayvan kaydedebilir. Aşı geçmişi ve bir sonraki doz tarihi hayvan kaydına bağlıdır.
- Hayvan kayıtları, aşı takvimleri ve randevular rol ve kayıt sahipliğine göre korunur. Muayene notunu tamamlanan randevunun hekimi girer.
- Yetkili MCP istemcisi uygun saatleri ve çağıran üyenin aşı takvimini sorgulayabilir, uygun bir saat için randevu oluşturabilir.
- ASP.NET Core MVC (.NET 10), EF Core, SQLite, Identity ve Bootstrap 5 kullanılır. MVC, REST API ve MCP iş kurallarını servis katmanında paylaşır.
- Arayüz Türkçedir. İlk kurulumdaki hizmetler, hekimler ve ücretler örnek veridir.

## Brand Commitments

Kliniğin adı Karataş Veteriner Kliniği.

## Product Principles

- Giriş gerektiren adımı randevunun kaydedildiği noktaya bırak.
- Hizmet, hekim, saat, süre ve ücreti seçim sırasında açıkça göster.
- Randevu durumunu ve onu kimin değiştirebildiğini anlaşılır kıl.
