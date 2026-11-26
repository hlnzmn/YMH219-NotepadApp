# YMH219-NotepadApp (Not Defteri Uygulaması)

**Öğrenci Adı Soyadı:** Helin Özmen 
**Öğrenci Numarası:** 260541120  

## Proje Amacı
Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilen bu masaüstü uygulaması; kullanıcıların başlık ve içerikten oluşan notlar eklemesini, listelemesini, güncellemesini ve silmesini sağlar. Veriler JSON formatında serileştirilerek yerel diskte kalıcı olarak saklanır.

## Kullanılan Teknolojiler
* C# / .NET Windows Forms
* System.Text.Json (Serileştirme ve geri yükleme işlemleri için)
* System.IO (Dosya okuma/yazma ve .txt dışa aktarma işlemleri için)

## Kurulum ve Çalıştırma Adımları
1. Bu depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin.
2. `YMH219-NotepadApp.slnx` (veya `.sln`) dosyasını Visual Studio ile açın.
3. `F5` tuşuna basarak veya `Başlat` butonuna tıklayarak projeyi derleyip çalıştırın.

## Temel Özellikler
* Başlık, içerik ve otomatik oluşturma/güncelleme tarihi ile not ekleme, düzenleme ve silme.
* Her işlemden sonra `notlar.json` dosyasına otomatik kaydetme ve program açılışında geri yükleme.
* Seçili notu düz metin (`.txt`) formatında dışa aktarma.
* Bozuk veya eksik dosya durumlarına karşı hata yönetimi.

## Ekran Görüntüleri
<img width="424" height="277" alt="37f14987-5129-4b20-8c2c-d77ef559ce43" src="https://github.com/user-attachments/assets/96f41ff5-536a-4a5b-b45e-8c579cd1bbe7" />

<img width="587" height="485" alt="73cec094-0475-40a0-8373-c6f779a1007b" src="https://github.com/user-attachments/assets/7864391e-6efc-40db-8a99-b3b65d4fe541" />

## Bilinen Sınırlamalar / Geliştirme Notları
* Uygulama şu an için düz metin odaklı çalışmaktadır; ilerleyen sürümlerde kategori/etiket desteği ve metin biçimlendirme (kalın, italik vb.) eklenebilir.
