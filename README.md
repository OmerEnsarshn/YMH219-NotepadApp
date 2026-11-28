# YMH219-NotepadApp

Windows Forms üzerinde geliştirilen, notları JSON dosyasına serileştirerek kalıcı biçimde saklayan basit bir not defteri uygulaması.

## Proje amacı

Bu proje; `File` işlemleri, `System.Text.Json` ile serileştirme, `List<Not>` koleksiyonu, Windows Forms olayları ve dosya hatalarının kullanıcıya bildirilmesini göstermektedir. Uygulama kapatılıp tekrar açıldığında kayıtlı notları otomatik olarak yükler.

## Kullanılan teknoloji / NuGet paketleri

- C#
- .NET 10 Windows Forms
- `System.Text.Json` (yerleşik .NET kütüphanesi)
- `System.IO` (yerleşik .NET kütüphanesi)
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve çalıştırma

1. `YMH219.NotepadApp/YMH219.NotepadApp.csproj` dosyasını Visual Studio ile açın.
2. Projeyi derleyip çalıştırın.
3. `Yeni Not` düğmesiyle boş bir not oluşturun.
4. Başlık ve içerik yazıp `Kaydet` düğmesine basın.
5. Sol listeden not seçerek düzenleyin veya `.txt Dışa Aktar` ile düz metin olarak kaydedin.
6. `Yükle` düğmesiyle JSON dosyasındaki güncel kayıtları tekrar okuyun.

Notlar, uygulamanın çalışma klasörü altındaki `Data/notes.json` dosyasında tutulur. `Data/` klasörü kullanıcı verisidir ve Git’e dahil edilmez.

## Temel özellikler

- Başlık ve içerik ile not oluşturma
- Notları listeleme ve seçerek düzenleme
- Not silme
- JSON serileştirme ile kaydetme
- Uygulama açılışında otomatik yükleme
- Elle `Yükle` ve `Kaydet` işlemleri
- Notu `.txt` olarak dışa aktarma
- Oluşturulma ve düzenlenme tarihlerini gösterme
- Eksik, bozuk veya erişilemeyen dosyalarda kullanıcıya durum mesajı

## Ekran görüntüleri

![Not listesi ve düzenleme ekranı](docs/screenshots/notepad-editor.svg)

![Kaydedilmiş not ekranı](docs/screenshots/notepad-saved.svg)

## Bilinen sınırlamalar / geliştirme notları

- Notlar uygulamanın çalışma klasöründeki `Data/` dizininde saklanır; bulut eşitlemesi yoktur.
- Zengin metin biçimlendirme yerine düz metin içerik kullanılır.
- Arama ve kategori özellikleri bu temel ödev sürümüne dahil edilmemiştir.

## Öğrenci bilgisi

- Ad-soyad: Ömer Ensar Şahin
- Öğrenci numarası: 250542022
