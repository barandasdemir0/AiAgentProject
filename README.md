# 🤖 AIAgentProject

**AIAgentProject**, .NET ekosistemi üzerinde **Microsoft Agent Framework** kullanılarak geliştirilen, yapay zeka ajanlarının (AI Agents) nasıl oluşturulacağını ve projelere nasıl entegre edileceğini gösteren örnek bir çalışmadır.

Projenin temel amacı, büyük dil modellerinin (LLM) yalnızca metin üretmekle sınırlı kalmayıp, uygulama içerisindeki metotları (Tools) çağırarak gerçek işlemler gerçekleştirebilmesini göstermektir.

---

## 🚀 Proje Hakkında

Bu proje, yapay zeka modellerinin uygulama içerisindeki fonksiyonları kullanarak kullanıcı isteklerini yerine getirebildiği basit bir Agent mimarisi sunmaktadır.

Örneğin kullanıcı bir müşterinin sipariş sayısını sorduğunda, model doğrudan cevap üretmek yerine tanımlanmış Tool'u çağırarak ilgili metodu çalıştırır ve dönen sonucu kullanıcıya iletir.

Bu yaklaşım sayesinde AI modelleri;

* Veritabanı işlemleri gerçekleştirebilir.
* Servis katmanındaki metotları çalıştırabilir.
* Harici API'lerle iletişim kurabilir.
* Gerçek zamanlı verilere erişebilir.

---

## 🛠️ Kullanılan Teknolojiler

* .NET (C#)
* Microsoft Agent Framework
* Microsoft.Extensions.AI
* OpenAI SDK
* GitHub Models / OpenAI API
* Dependency Injection
* Tool Calling (Function Calling)

---

## 💡 Projede Öğrenilen Konular

* Microsoft Agent Framework ile AI Agent geliştirme
* Tool (Function Calling) entegrasyonu
* `ChatClient` yapılandırması
* AI Agent oluşturma ve yönetimi
* System Instructions (Prompt Engineering)
* GitHub Models kullanımı
* API anahtarlarının **User Secrets** ile güvenli şekilde yönetilmesi

---

## 📂 Çalışma Mantığı

Uygulama bir Console Application olarak çalışmaktadır.

1. Kullanıcı AI Agent'a bir soru yöneltir.
2. Agent, isteği analiz eder.
3. Gerekli gördüğü durumda tanımlı Tool'ları değerlendirir.
4. İlgili metodu otomatik olarak çalıştırır.
5. Dönen sonucu doğal dilde kullanıcıya iletir.

Bu yapı sayesinde AI modeli yalnızca sohbet etmek yerine uygulamanın bir parçası olarak görev yapabilmektedir.

---

## ⚙️ Kurulum

1. Projeyi indirin.

2. Gerekli NuGet paketlerini yükleyin.

3. GitHub Models veya OpenAI API anahtarınızı **User Secrets** içerisine ekleyin.

Örnek:

```json
{
  "GitHubModels": {
    "Token": "YOUR_GITHUB_TOKEN",
    "Endpoint": "https://models.github.ai/inference",
    "Model": "gpt-4.1-mini"
  }
}
```

> API anahtarınızı doğrudan proje içerisine eklemek yerine **User Secrets** veya ortam değişkenleri (Environment Variables) kullanmanız önerilir.

---

## 🎯 Amaç

Bu proje, .NET geliştiricilerinin Microsoft Agent Framework ile tanışmasını ve AI destekli uygulamalarda Tool Calling, Agent mimarisi ve LLM entegrasyonlarını öğrenmesini amaçlayan bir eğitim ve pratik çalışmasıdır.

---

## 📄 Lisans

Bu proje eğitim ve örnek amaçlı geliştirilmiştir.


<img width="1852" height="860" alt="image" src="https://github.com/user-attachments/assets/7bf05394-77b0-4844-8124-6fa809282eba" />

