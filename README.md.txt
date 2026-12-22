# Kariyer ATS (Aday Takip ve Başvuru Yönetim Sistemi)

**Kariyer ATS**, ASP.NET Core MVC, Entity Framework Core ve SQL Server kullanılarak geliştirilmiş modern bir iş ilanı ve aday başvuru takip sistemidir. Proje, **toz pembe (pastel)** temalı duyarlı (responsive) arayüzü, rol bazlı yetkilendirme hiyerarşisi, çoklu dinamik filtreleme altyapısı ve **Soft Delete (Çöp Kutusu)** mekanizmasıyla uçtan uca işe alım süreçlerini yönetmeyi amaçlar.

## Özellikler

* **Karşılama Ekranı (Dashboard):** Canlı veritabanı istatistikleri (`DashboardViewModel`), Hero tanıtım alanı, modül yönlendirme kartları ve son eklenen ilan/başvuru özetleri.
* **Rol Tabanlı Yetkilendirme:**
  * **Kurucu:** Sistemdeki en üst yetki. Korumalıdır; silinemez ve rolü değiştirilemez. Adayları Admin yapabilir, Adminleri Aday rolüne düşürebilir ve silebilir.
  * **Admin:** İlan ve başvuru yönetimi, Excel/PDF rapor alma, adayları Admin yapma ve Çöp Kutusu yönetimi.
  * **Aday:** Açık ilanlara CV yükleyerek başvurma, başvuru durumunu takip etme, bilgi güncelleme (Kabul edilmemişse) ve başvuruyu geri çekme.
* **Çoklu Dinamik Filtreleme (`IQueryable`):** `Ilan`, `Basvuru` ve `RolPaneli` listeleme ekranlarında `GET` metoduyla çalışan metin araması, departman/rol/durum filtreleri, seçili değerlerin korunması, kayıt sayısı göstergesi ve boş durum (Empty State) yönetimi.
* **Soft Delete & Merkezi Çöp Kutusu:** `Kullanicilar`, `Ilanlar` ve `Basvurular` tablolarında `SilindiMi` alanı ile kalıcı silme yerine mantıksal silme yapılır. Yöneticiler **Çöp Kutusu** sayfasından silinen tüm kayıtları tek tıkla geri yükleyebilir.
* **Raporlama:** Yöneticilere özel **Excel (ClosedXML)** ve **PDF (QuestPDF)** başvuru raporu çıktıları.

## Kullanılan Teknolojiler

* **Backend:** ASP.NET Core MVC (.NET), Entity Framework Core, LINQ
* **Veritabanı:** Microsoft SQL Server (SSMS)
* **Frontend:** HTML5, CSS3, Bootstrap 5, Bootstrap Icons
* **Raporlama Kütüphaneleri:** ClosedXML (Excel), QuestPDF (PDF)

## Kurulum

1. Bu depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin.
2. `.sln` dosyasını Visual Studio ile açın.
3. `appsettings.json` dosyasındaki `ConnectionStrings` alanını kendi SQL Server bağlantınıza göre güncelleyin.
4. Veritabanı tablolarını oluşturun / güncelleyin (`Update-Database` veya SSMS üzerinden).
5. Projeyi **`F5`** ile başlatın.

## Varsayılan Geliştirici Hesabı

* **Kurucu:** `kurucu` / `123`