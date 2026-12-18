# 🏨 Otel Rezervasyon ve Yönetim Sistemi (Hotel Management System)

![C#](https://img.shields.io/badge/C%23-.NET%2010-512BD4?style=for-the-badge&logo=csharp&logoColor=white)
![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![OOP](https://img.shields.io/badge/Mimari-OOP%20%26%20SOLID-2ea44f?style=for-the-badge)
![Status](https://img.shields.io/badge/Durum-Tamamland%C4%B1-brightgreen?style=for-the-badge)

> **BGY203 / YBS223 – Nesne Tabanlı Programlama Dersi Final Projesi**  
> 👨‍🏫 **Öğretim Elemanı:** Dr. Öğr. Üyesi Tohid YOUSEFİ  
> 👨‍💻 **Geliştirici:** Sefa Yusuf Kütük — **25905007**  
> 🔗 **GitHub Deposu:** [25905007_SefaYusufK-t-k_HotelManagemnetSystem](https://github.com/SeFaYuSuFk/25905007_SefaYusufK-t-k_HotelManagemnetSystem)

---

## 🎯 Proje Amacı ve Kapsamı
Bu proje, bir otel işletmesinin oda türleri, odalar, müşteriler, rezervasyonlar, check-in/check-out süreçleri, ödeme takibi ve raporlama işlemlerini tek bir masaüstü uygulaması üzerinden yönetmek amacıyla **C# ve Windows Forms** kullanılarak geliştirilmiştir.

Uygulama, yalnızca çalışan ekranlar üretmek yerine **Nesne Tabanlı Programlama (OOP)** ilkelerinin (Kapsülleme, Kalıtım, Çok Biçimlilik, Soyutlama, Interface, Delegate/Event) ve **SOLID** tasarım prensiplerinin her birinin kod üzerinde somut olarak uygulanmasına odaklanır.

---

## ✨ Temel Özellikler ve Uygulama Modülleri

| Modül | Açıklama |
|---|---|
| 📊 **1. Ana Sayfa (Dashboard)** | Toplam oda, müsait oda, dolu oda, toplam müşteri, aktif rezervasyon, bugünkü giriş/çıkış sayıları ve `Event` tabanlı canlı işlem bildirim akışı. |
| 🏷️ **2. Oda Türü Yönetimi** | Standart, Deluxe, Suite gibi oda türlerinin ekleme, listeleme, güncelleme ve bağlı oda kontrolüyle güvenli silme işlemleri. |
| 🛏️ **3. Oda Yönetimi** | Benzersiz oda numarasıyla oda ekleme/güncelleme/silme; `Musait`, `Rezerve`, `Dolu`, `Bakimda` durum takibi ve aktif rezervasyon koruma kuralı. |
| 👥 **4. Müşteri Yönetimi** | Standart ve VIP (%10 indirimli) müşteri ekleme, anlık arama, telefon/e-posta doğrulama ve seçili müşterinin rezervasyon geçmişini görüntüleme. |
| 📅 **5. Rezervasyon Yönetimi** | Tarih aralığı ve konuk sayısına göre uygun odaları filtreleme, tarih çakışması ve kapasite kontrolü, polimorfik ücret hesaplama, oluşturma ve iptal. |
| 🔑 **6. Check-in / Check-out** | Aktif rezervasyona check-in yapıp odayı `Dolu` duruma alma; ek ücret ekleyerek check-out tamamlama ve odayı `Musait` veya `Bakimda` yapma. |
| 💳 **7. Ödeme / Ücret Takibi** | Rezervasyon bazlı toplam, ödenen ve kalan borç takibi; Nakit / Kredi Kartı / Havale ile kısmi veya tam ödeme kaydı (`Odenmedi`, `KismiOdeme`, `TamOdeme`). |
| 📈 **8. Raporlama** | Tarih aralığına göre rezervasyonlar (`Where`/`OrderBy`), oda türlerine ve durumlarına göre dağılım (`GroupBy`/`Count`/`Average`) ve gelir özeti (`Sum`). |

---

## 🛠️ Kullanılan Teknolojiler ve Geliştirme Ortamı
- 💻 **Programlama Dili:** C#
- 🖼️ **Kullanıcı Arayüzü:** Windows Forms (WinForms / .NET 10 Windows)
- 🧰 **IDE:** Visual Studio
- 📦 **Veri Yönetimi:** Bellek içi generic `List<T>` koleksiyonları (`HotelDataStore`)
- 🔀 **Sürüm Kontrolü:** Git & GitHub

---

## 🧩 OOP ve SOLID Mimari Özeti
- 🔒 **Kapsülleme (Encapsulation):** Tüm modellerde `private` alanlar ve `property` setter doğrulamaları (`ValidationHelper`, kapasite/ücret/tarih kontrolleri).
- 🧬 **Kalıtım & Soyutlama (Inheritance & Abstraction):** `abstract class Person` (`abstract GetSummary()`) &rarr; `Customer` &rarr; `VipCustomer`.
- 🎭 **Çok Biçimlilik (Polymorphism):** `Customer.GetDiscountRate()` (`0%`) ve `VipCustomer.GetDiscountRate()` (`10%`) metodu rezervasyon ücret hesaplamasında aktif olarak kullanılır.
- 🔔 **Delegate & Event:** `ReservationEventHandler` ve `ReservationChanged` olayı ile rezervasyon/check-in/ödeme işlemlerinde Dashboard ve bildirim listesi otomatik güncellenir.
- 🧱 **SOLID:**
  - **S:** Arayüz (`Forms`), veri deposu (`HotelDataStore`), doğrulama (`Helpers`) ve iş kuralları (`Services`) ayrı sınıflardadır.
  - **O:** `IPricingStrategy` ile `StandardPricingStrategy` ve `LongStayPricingStrategy` genişletilebilir tasarlanmıştır.
  - **L:** `VipCustomer`, `Customer` beklenen her yerde (`List<Customer>` dahil) sorunsuz çalışır.
  - **I:** `IRoomService`, `ICustomerService`, `IReservationService`, `IPricingStrategy` küçük ve odaklı arayüzlerdir.
  - **D:** `MainForm` somut servislere değil arayüzlere bağımlıdır; bağımlılıklar `Program.cs` içinde enjekte edilir.

---

## 🌱 Başlangıç Ayarları ve Örnek Kayıtlar
Uygulama ilk açıldığında `HotelDataStore.SeedData()` metodu otomatik çalışarak test ve sunum için hazır veriler oluşturur:
- **3 Oda Türü:** Standart (1.500 TL), Deluxe (2.500 TL), Suite (4.000 TL)
- **6 Oda:** `101` (Müsait), `102` (Rezerve), `201` (Dolu), `202` (Müsait), `301` (Müsait), `302` (Bakımda)
- **3 Müşteri:** Ahmet Yılmaz (Standart), Ayşe Demir (VIP - %10 İndirim), Mehmet Kaya (Standart)
- **2 Örnek Rezervasyon, 1 Aktif Konaklama (Check-in) ve 1 Kısmi Ödeme Kaydı (3.000 TL)**

---

## 🚀 Visual Studio ile Açma ve Çalıştırma Adımları
1. Depoyu klonlayın veya ZIP dosyasını bir klasöre çıkarın.
2. `01_SourceCode/HotelManagementSystem.sln` dosyasını **Visual Studio** ile açın.
3. Üst menüden **Build &rarr; Build Solution** (`Ctrl + Shift + B`) ile projeyi derleyin.
4. **Start** (`F5`) tuşuna basarak uygulamayı başlatın.
5. Alternatif olarak derlenmiş uygulamayı doğrudan `02_Application/Release/HotelManagementSystem.exe` dosyasından çalıştırabilirsiniz.

---

## 📂 Proje Klasör ve Dosya Yapısı
```text
25905007_SefaYusufK-t-k_HotelManagemnetSystem/
├── 01_SourceCode/
│   ├── HotelManagementSystem.sln
│   └── HotelManagementSystem/
│       ├── Models/          # Enums, Person (abstract), Customer, VipCustomer, RoomType, Room, Reservation, Stay, Payment
│       ├── Interfaces/      # IPricingStrategy, IRoomService, ICustomerService, IReservationService
│       ├── Services/        # HotelDataStore, PricingStrategies, RoomService, CustomerService, ReservationService
│       ├── Helpers/         # ValidationHelper
│       ├── Forms/           # MainForm (8 sekmeli WinForms arayüzü)
│       └── Program.cs       # Uygulama başlangıcı ve Dependency Injection
├── 02_Application/
│   └── Release/             # Çalıştırılabilir Release çıktısı (.exe)
├── 03_Report/
│   └── Proje_Raporu.pdf     # Detaylı proje raporu ve ekran görüntüleri
├── 04_GitHub/
│   └── Repository_Link.txt  # GitHub depo bağlantısı
├── screenshots/             # Uygulama ekran görüntüleri
└── README.md
```

---

## 📸 Uygulama Ekran Görüntüleri

### 📊 1. Ana Sayfa (Dashboard)
![Ana Sayfa Dashboard](screenshots/01_dashboard.png)

### 🏷️ 2. Oda Türü Yönetimi
![Oda Türleri](screenshots/02_room_types.png)

### 🛏️ 3. Oda Yönetimi
![Odalar](screenshots/03_rooms.png)

### 👥 4. Müşteri Yönetimi ve Rezervasyon Geçmişi
![Müşteriler](screenshots/04_customers.png)

### 📅 5. Rezervasyon Yönetimi ve Otomatik Ücret Hesaplama
![Rezervasyonlar](screenshots/05_reservations.png)

### 🔑 6. Check-in / Check-out Süreci
![Check-in ve Check-out](screenshots/06_checkin_checkout.png)

### 💳 7. Ödeme ve Ücret Takibi
![Ödemeler](screenshots/07_payments.png)

### 📈 8. Raporlama (Tarih Aralığı, Oda Dağılımı ve Gelir Özeti)
![Raporlar](screenshots/08_reports.png)

---

## 👨‍💻 Geliştirici Bilgileri
- **Ad Soyad:** Sefa Yusuf Kütük
- **Öğrenci Numarası:** 25905007
- **Ders:** BGY203 / YBS223 – Nesne Tabanlı Programlama
- **GitHub:** [https://github.com/SeFaYuSuFk/25905007_SefaYusufK-t-k_HotelManagemnetSystem](https://github.com/SeFaYuSuFk/25905007_SefaYusufK-t-k_HotelManagemnetSystem)
