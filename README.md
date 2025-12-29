# 🏗️ Data Structures Implementation in C# (Veri Yapıları)

Bu repo, C# programlama dili kullanılarak **hazır kütüphaneler kullanılmadan**, temelden inşa edilmiş veri yapılarını içerir. Amaç; veri yapılarının çalışma mantığını, bellek yönetimini (pointer manipulation) ve algoritmik karmaşıklıklarını (Big O Notation) derinlemesine kavramaktır.

## 🚀 İçerik

### 1. Stack (Yığın) - LIFO
- **Mimari:** Tek Yönlü Bağlı Liste (Singly Linked List) tabanlı.
- **Complexity:** Push: O(1) | Pop: O(1)
- **Özellikler:** Dinamik bellek yönetimi, generic yapıya uygun node tasarımı.

### 2. Queue (Kuyruk) - FIFO
- **Mimari:** `Head` ve `Tail` pointerları ile optimize edilmiş Bağlı Liste.
- **Complexity:** Enqueue: O(1) | Dequeue: O(1)
- **Özellikler:** Kuyruk başı ve sonu takibi, bellek sızıntısını (memory leak) önleyen referans yönetimi.

## 🛠️ Teknolojiler & Araçlar
- **Dil:** C# (.NET 8.0)
- **IDE:** JetBrains Rider
- **Konseptler:** OOP, Pointer Logic, Memory Management

## 👨‍💻 Kod Örneği (Usage)

**Kendi Stack yapımın kullanımı:**
```csharp
Stack stack = new Stack();
stack.Push("Data 1");
stack.Push("Data 2");

Console.WriteLine(stack.Pop()); // Çıktı: Data 2 (LIFO Prensibi)