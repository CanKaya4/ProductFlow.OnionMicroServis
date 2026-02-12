# 🚀 ProductFlow: Dağıtık Mikroservis & Mikro-Frontend Ekosistemi

Bu proje, **12 Faktör Uygulama** prensiplerine uygun olarak geliştirilmiş; .NET tabanlı mikroservisler, Next.js tabanlı mikro-frontend'ler ve asenkron iletişim ağından oluşan uçtan uca bir sistemdir

##  Mimari Yapı

Proje, modern yazılım mimarilerinin bir birleşimi olarak tasarlanmıştır:
*  **Backend:** Onion Mimari (Core, Application, Infrastructure, API) kullanılarak geliştirilen .NET servisleri
*  **Frontend:** Next.js kullanılarak oluşturulan, birbirinden bağımsız dağıtılabilen mikro-frontend yapısı
*  **API Gateway:** YARP (Yet Another Reverse Proxy) üzerinden merkezi istek yönetimi ve Rate Limiting 
*  **Event-Driven:** MassTransit ve RabbitMQ ile servisler arası asenkron iletişim.

---

## Teknoloji Yığını

| Bileşen | Teknoloji | Port |
| :--- | :--- | :--- |
| **API Gateway** | YARP (.NET 8) | 5000 |
| **Auth Service** | Microsoft Identity, JWT & Refresh Token | 8080 (Internal) |
| **Product Service** | CQRS, MassTransit, RabbitMQ | 8080 (Internal) |
| **Log Service** | Serilog, Structured Logging | 8080 (Internal) |
| **Home App** | Next.js (Port 3000) | 5000/ (Gateway) |
| **Cart App** | Next.js (Port 3001) | 5000/cart (Gateway) |

---

##  Kurulum 

1.  Projeyi klonlayın:
    ```bash
    git clone [https://github.com/kullaniciadi/proje-adi.git](https://github.com/kullaniciadi/proje-adi.git)
    cd proje-adi
    ```
2.  Tüm sistemi ayağa kaldırın:
    ```bash
    docker-compose up --build -d
    ```
	Eğer `docker-compose up` sonrası bazı servislerin çalışmadığını fark ederseniz, şu komutu kullanarak sadece duran servisleri tekrar tetikleyebilirsiniz:
	```bash
    docker-compose up --build -d

3.  Uygulamaya erişin:
    * **Ana Sayfa (Gateway):** [http://localhost:5000](http://localhost:5000)  
    * **Sepet Sayfası:** [http://localhost:5000/cart](http://localhost:5000/cart)
	* **Test Maili:** admin@gmail.com
	* **Test Şifresi** admin123
---

##  Uygulanan Tasarım Desenleri ve Prensipler

*  **12 Faktör Uygulama:** Çevresel değişken yönetimi, bağımlılık izolasyonu ve dev/prod uyumluluğu prensiplerine sadık kalınmıştır
*  **CQRS (Command Query Responsibility Segregation):** Product mikroservisinde okuma ve yazma modelleri birbirinden ayrılmıştır
*  **Mikro-Frontend Senkronizasyonu:** Home ve Cart uygulamaları arasında "Add to Cart" işlemi **Custom Events** ile senkronize edilmektedir
*  **Merkezi Loglama:** Tüm servislerden gelen yapısal loglar, Log mikroservisi tarafından merkezi olarak yönetilir

---

## Geliştirici
**Ali** 