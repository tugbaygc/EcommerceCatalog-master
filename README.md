# 🛒 ASP.NET Core MVC E-Ticaret Ürün Kataloğu

Bu proje, ASP.NET Core MVC mimarisi ve Entity Framework Core (Code-First) kullanılarak geliştirilmiş, ilişkisel veritabanı mantığına dayalı modüler bir E-Ticaret Ürün Kataloğu ve Yönetim Paneli uygulamasıdır. 

Sistem; ürünlerin, kategorilerin ve markaların birbiriyle ilişkili (1:N) bir şekilde yönetilmesini, doğrulanmasını ve son kullanıcıya optimize edilmiş bir vitrin üzerinden sunulmasını sağlar.

## 🚀 Kullanılan Teknolojiler ve Mimariler

* **Backend:** C#, ASP.NET Core MVC (.NET 6/7/8)
* **Veritabanı ve ORM:** MS SQL Server, Entity Framework Core (Code-First)
* **Frontend:** HTML5, CSS3, Bootstrap, Razor View Engine
* **Tasarım Prensipleri:** MVC Mimarisi, Dependency Injection (Bağımlılık Enjeksiyonu), DRY (Don't Repeat Yourself), Seperation of Concerns

## ⚙️ Öne Çıkan Mühendislik Yaklaşımları ve Özellikler

* **Gelişmiş İlişkisel CRUD Operasyonları:** Marka, Kategori ve Ürün modülleri için tam kapsamlı Create, Read, Update, Delete işlemleri.
* **Eager Loading ile Performans Optimizasyonu:** LINQ `Include()` metodu kullanılarak ürünlerin bağlı olduğu kategori ve marka verileri tek bir SQL JOIN sorgusuyla çekilmiş, olası N+1 sorgu problemi engellenmiştir.
* **Güvenli Veri Doğrulama (Server-Side Validation):** Veri tutarlılığını sağlamak için `Data Annotations` ([Required], [Range], [StringLength]) kullanılmıştır. Fiyat tutarları için `decimal(18,2)` hassasiyeti SQL şemasına yansıtılmış, mantıksız (negatif) stok ve fiyat girişleri engellenmiştir.
* **Dinamik Veri Taşıma:** Controller ile View arasındaki veri akışında Strongly-Typed Modellerin yanı sıra, formlardaki (Dropdown) açılır listeleri yönetmek için `ViewBag` ve `SelectList` yapıları aktif kullanılmıştır.
* **Vitrin (Business Logic) Filtrelemesi:** Müşteri ana sayfasında yalnızca satışı aktif (`IsActive`) ve stoğu bulunan ürünler sergilenmiş, performans için `.Take()` metodu ile veri çekimi sınırlandırılmıştır.

## 📸 Ekran Görüntüleri

> 

| Ana Sayfa (Vitrin) | Ürün Yönetim Listesi |
| :---: | :---: |
| ![Vitrin](https://github.com/user-attachments/assets/41414a93-7049-43c9-a8d4-408a887ff3b0) | ![Liste](https://github.com/user-attachments/assets/71575836-eac4-4ff0-8ce0-b30628ca977f) |

| Ürün Ekleme Formu | Silme Onay Ekranı |
| :---: | :---: |
| ![Ekleme](https://github.com/user-attachments/assets/346b34f5-a3be-4c55-a155-2ac6f2304182) | ![Silme](https://github.com/user-attachments/assets/b5565e92-a4fb-472d-9579-17b948f1a048) |

### 🖥️ Ekran Detayları ve Teknik İşlevler

* **Ana Sayfa (Vitrin):** Müşteriye dönük arayüzdür. Veritabanındaki tüm ürünler yerine, yalnızca satışı aktif olan (`IsActive == true`) ve stoğu bulunan (`StockQuantity > 0`) ürünler LINQ filtrelemesinden geçirilerek dinamik bir şekilde listelenir.
* **Ürün Yönetim Listesi:** Sistemdeki ürünlerin CRUD operasyonlarının yönetildiği merkezdir. Eager Loading (`Include`) kullanılarak her ürünün bağlı olduğu Kategori ve Marka bilgileri tek SQL sorgusuyla ekrana taşınmıştır.
* **Ürün Ekleme Formu:** `ViewBag` ve `SelectList` kullanılarak Kategori ve Marka verilerinin açılır liste (Dropdown) olarak sunulduğu form ekranıdır. Hatalı fiyat veya stok girişlerini engellemek için Model bazlı Data Annotations (Server-side validation) kuralları aktiftir.
* **Silme Onay Ekranı:** Yanlışlıkla veri kaybını (Data Loss) önlemek amacıyla tasarlanmış güvenlik adımıdır. Silinecek ürünün ilişkisel detayları ekrana getirilerek kullanıcıya son bir kontrol imkanı sunulur.


## 🛠️ Kurulum ve Çalıştırma

Projeyi kendi yerel bilgisayarınızda (Localhost) çalıştırmak için aşağıdaki adımları izleyebilirsiniz:

1. Bu depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/KULLANICI_ADIN/REPO_ADIN.git](https://github.com/KULLANICI_ADIN/REPO_ADIN.git)
