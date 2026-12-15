# Hafta 3 - Bildirim Sistemi

## CihazYoneticisi neden oluşturuldu?
Hafta 2'de cihaz listesini tutma, arama, açma, kapatma, ayarlama ve menü işlerinin hepsi `Program` içindeydi.
Cihaz yönetimi ayrı bir sınıfa (`CihazYoneticisi`) taşındı; böylece `Program` / `Menu` yalnızca kullanıcıyla
konuşuyor, cihazlarla ilgili kurallar tek bir yerde duruyor (Single Responsibility).

## CihazYoneticisi neden doğrudan KonsolBildirimServisine bağlı değildir?
Bildirim yöntemi ileride SMS, e-posta vb. olabilir. `CihazYoneticisi` yalnızca `IBildirimServisi` arayüzünü
bilir; hangi sınıfın kullanıldığını bilmez. Yeni bir servis eklendiğinde `CihazYoneticisi` değişmez
(Open/Closed ve Dependency Inversion).

## Bildirim servisi neden constructor üzerinden verilmektedir?
Servisi sınıfın içinde `new KonsolBildirimServisi()` ile oluşturmak sınıfı o somut sınıfa bağlar.
Constructor'dan verildiğinde (Dependency Injection) hangi servisin kullanılacağına `Program` karar verir,
sınıf daha esnek olur ve test sırasında sahte (mock) bir servis verilebilir.

## Kullanılan SOLID prensipleri ve amaçları
- **S - Single Responsibility:** `Lamba`/`Klima`/`GuvenlikSistemi` yalnızca kendi durumunu, `CihazYoneticisi`
  cihaz yönetimini, `KonsolBildirimServisi` bildirimi, `Menu` kullanıcı etkileşimini yönetir.
- **O - Open/Closed:** Yeni bildirim yöntemi, `CihazYoneticisi` değiştirilmeden yeni bir `IBildirimServisi`
  sınıfı yazılarak eklenir.
- **L - Liskov Substitution:** `Lamba`, `Klima`, `GuvenlikSistemi` her yerde `Cihaz` yerine kullanılabilir.
- **I - Interface Segregation:** `IAyarlanabilir` küçük bir arayüzdür; yalnızca ayarlanabilen cihazlar uygular,
  `GuvenlikSistemi` gereksiz metotlara zorlanmaz. `IBildirimServisi` de tek amaçlıdır.
- **D - Dependency Inversion:** `CihazYoneticisi`, somut sınıf yerine `IBildirimServisi` soyutlamasına bağlıdır.
