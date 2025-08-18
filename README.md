# Backend (.NET) Assessment

Bu proje, .NET üzerinde geliştirilmiş, mikroservis mimarisine sahip basit bir telefon rehberi uygulamasıdır. Proje, `ContactService` ve `ReportService` olmak üzere iki ana servisten oluşur ve bu servisler birbirleriyle asenkron olarak RabbitMQ üzerinden haberleşir.

## Mimari ve Teknolojiler

- **Mimari:** Mikroservis, Clean Architecture, CQRS
- **Teknolojiler:**
  - .NET 9
  - Docker & Docker Compose
  - PostgreSQL (Veritabanı)
  - RabbitMQ (Mesajlaşma Kuyruğu)
  - Entity Framework Core (ORM)
  - MediatR (CQRS Implementasyonu)
  - AutoMapper (Nesne Eşleme)
  - MassTransit (RabbitMQ Abstraction)
  - xUnit & Moq (Unit Testing)

### Servisler

1.  **ContactService (Port: 5001):**
    - Kişi ve iletişim bilgilerinin (telefon, email, konum) yönetiminden sorumludur.
    - Temel CRUD operasyonlarını içerir.
    - Rapor taleplerini dinler, istatistikleri hesaplar ve sonuçları RabbitMQ üzerinden geri gönderir.

2.  **ReportService (Port: 5002):**
    - Konum bazlı istatistik raporu taleplerini oluşturur.
    - Rapor taleplerini RabbitMQ üzerinden `ContactService`'e iletir.
    - Tamamlanan raporları ve detaylarını veritabanında saklar.

## Projeyi Çalıştırma

Projeyi yerel makinenizde çalıştırmak için **Docker Desktop**'ın kurulu olması gerekmektedir.

1.  Bu repository'yi klonlayın.
2.  Projenin ana dizininde bir terminal açın.
3.  Aşağıdaki komutu çalıştırın:
    ```bash
    docker-compose up --build
    ```
Bu komut, tüm servislerin imajlarını oluşturacak, veritabanlarını ve mesaj kuyruğunu ayağa kaldıracak ve tüm sistemi çalışır hale getirecektir.

## API Kullanımı

Sistem ayağa kalktıktan sonra, servislerin OpenAPI arayüzlerine aşağıdaki adreslerden ulaşabilirsiniz:

-   **ContactService API:** `http://localhost:5001/openapi`
-   **ReportService API:** `http://localhost:5002/openapi`
-   **RabbitMQ Yönetim Arayüzü:** `http://localhost:15672` (Kullanıcı: `guest`, Şifre: `guest`)

### Örnek Akış: Rapor Oluşturma

1.  **ContactService API** (`/openapi`) üzerinden birkaç kişi ve bu kişilere "Konum" tipinde iletişim bilgileri ekleyin.
2.  **ReportService API** (`/openapi`) üzerinden `POST /api/reports` endpoint'ine bir istek atarak yeni bir rapor talebi oluşturun.
3.  Bu talep RabbitMQ'ya gönderilecek ve `ContactService` tarafından işlenecektir.
4.  Bir süre sonra **ReportService API**'sindeki `GET /api/reports/{id}` endpoint'i ile raporunuzun durumunu kontrol edebilirsiniz. Durum "Completed" olduğunda rapor detayları da görünecektir.

### Lisans

[Apache 2.0](LICENSE) ile lisanslanmıştır.
