# Film Yönetim Sistemi (Movie Manager System)

Bu proje, filmleri, kategorileri ve kullanıcı yorumlarını yönetmek için geliştirilmiş modern bir **ASP.NET Core MVC** web uygulamasıdır. 
Sistem hem ziyaretçiler için şık ve salt okunur bir **Kullanıcı Portalı** hem de yöneticiler için gelişmiş veri yönetim yeteneklerine sahip bir **Admin Kontrol Paneli** (CRM) sunmaktadır.

## Özellikler

### 1. Kullanıcı Portalı (Salt Okunur)
* **Modern Film Arayüzü:** Filmleri zengin görseller, IMDB puanları, kategoriler ve format bilgileriyle modern bir kart yapısında görüntüler.
* **Arama ve Filtreleme:** Film adına göre arama yapma ve kategorilere göre anlık listeleme.
* **Detay Sayfası:** Filmin tüm detaylarını, formatını ve o filme yapılmış tüm kullanıcı yorumlarını/puanlarını listeler.
* **Hızlı Yönlendirme:** Üst menüde yer alan "Admin Girişi" butonu ile yönetici paneline geçiş.

### 2. Admin Kontrol Paneli (CRM)
* **Film Yönetimi:** Film ekleme, düzenleme ve silme. Film listesini Excel ve PDF olarak indirme.
* **Kategori Yönetimi:** Kategorileri ekleme, güncelleme ve silme. Excel/PDF raporları alma.
* **Yorum Yönetimi:** Kullanıcı yorumlarını inceleme, düzenleme ve silme. Excel/PDF raporları alma.
* **Gelişmiş Raporlama:** Sistem geneli özet metrikler (toplam film, kategori, yorum sayıları), kategori puan ortalamaları (ilerleme çubuğu ile), teknoloji/format filtreli analizler ve IMDB puanı 8.0 ve üzeri olan yapımlara ait detaylı tablolar. Raporları tek tıkla Excel ve PDF formatında indirme imkanı.

## Teknolojik Altyapı
* **Backend:** .NET 10.0, C#, ASP.NET Core MVC
* **Veritabanı:** Entity Framework Core & SQL Server (LocalDB)
* **Tasarım:** Custom Modern CSS (Glassmorphic kartlar, gradyan geçişleri, modern yazı tipleri ve temiz düzen) ve Bootstrap
* **Raporlama:** QuestPDF (PDF çıktısı için) & EPPlus (Excel çıktısı için)

## Nasıl Çalıştırılır?

### Gereksinimler
* .NET SDK (v9.0 veya üzeri)
* SQL Server LocalDB

### Adımlar
1. Projeyi bilgisayarınıza klonlayın veya zip dosyasını açın.
2. Terminali `MovieManagerSystem/MovieManagerSystem` dizininde açın.
3. NuGet paketlerini geri yüklemek ve projeyi derlemek için şu komutu çalıştırın:
   ```bash
   dotnet build
   ```
4. Projeyi ayağa kaldırmak için şu komutu çalıştırın:
   ```bash
   dotnet run
   ```
5. Tarayıcınızda terminalde belirtilen adrese (genellikle `https://localhost:5001` veya `http://localhost:5000`) giderek Kullanıcı Portalı'nı kullanmaya başlayabilirsiniz.


---

## 📸 Uygulama Görselleri

### Kullanıcı Portalı

<p align="center">
<img width="1567" height="527" alt="image" src="https://github.com/user-attachments/assets/23d27728-d53c-4c0f-a001-7337913f6560" />
<img width="1563" height="882" alt="image" src="https://github.com/user-attachments/assets/7f508ec3-a84e-44bc-972a-554c30bb2bb2" />
</p>

---

### Arayüz

<p align="center">
<img width="1535" height="876" alt="image" src="https://github.com/user-attachments/assets/e5a52840-8292-4313-a38a-871cb57c1bf4" />
</p>

---

### Admin Panel Giriş Ekranı

<p align="center">
<img width="1582" height="898" alt="image" src="https://github.com/user-attachments/assets/12635317-b314-4769-8c84-1fb90b17e5b5" />
</p>

---

### Film Yönetim Ekranı

<p align="center">
<img width="1577" height="892" alt="image" src="https://github.com/user-attachments/assets/c02c6636-f419-4b1e-a45a-ed9ede7a00cd" />
</p>

---

### Kategori Yönetim Ekranı

<p align="center">
<img width="1582" height="887" alt="image" src="https://github.com/user-attachments/assets/cd040c83-3733-485c-b2e2-b4c9b38f111d" />
</p>

---

### Yorum Yönetim Ekranı

<p align="center">
<img width="1568" height="892" alt="image" src="https://github.com/user-attachments/assets/0177e06e-2b0f-44c1-994a-171b87f2a920" />
</p>


---

### Sistem Raporu Ekranı

<p align="center">
<img width="1580" height="890" alt="image" src="https://github.com/user-attachments/assets/b7f68157-73fc-4e5d-814f-dcaa551f102d" />
</p>


