# .NET Nedir?

> .NET, Microsoft tarafından geliştirilen bir yazılım geliştirme platformudur. Aşağıdaki özelliklere sahiptir:

* Ortak bir çalışma zamanı (runtime <-> CLR) barındırır.
* Zengin kütüphaneler (dosya, veritabanı, ağ, web, UI vb.) sunar.
* Birden fazla dili destekler (C#, F# vb.).
* Yazdığımız kodun derlenmesini, çalıştırılmasını; güvenli, hızlı ve taşınabilir olmasını sağlayan bir yazılım geliştirme ekosistemidir.

Daha detaylı anlatmak gerekirse;

* C# diliyle ekrana bir yazı yazdırdığınızı düşünün:
  ```csharp
  Console.WriteLine("Hello World");
  ```
* C# kodu -> IL (Intermediate Language)'a çevrilir.
* CLR (Common Language Runtime) bu kodu çalıştırır.
* Garbage Collector (GC) -> Çöp Toplayıcı bellek yönetimini üstlenir.
* .NET Class Library -> Hazır dev kütüphaneler sağlar.
* Platform bağımsızlık (Cross-Platform) sunar.
