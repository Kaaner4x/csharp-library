# Karşılaştırma ve Veri Tipleri Notları

`==` operatörü iki değeri ya da değişkeni karşılaştırmak için kullanılır.

## 1) Karşılaştırma Operatörleri
Karşılaştırma operatörleri `bool` (`true` / `false`) değer döndürür.

* `==` : Eşit mi
* `!=` : Eşit değil mi
* `>` : Büyüktür
* `<` : Küçüktür
* `>=` : Büyük eşittir
* `<=` : Küçük eşittir

**Örnek:**
```csharp
1 == 1  // true
5 > 10  // false
```

## 2) String Karşılaştırmaları
String karşılaştırmaları varsayılan olarak büyük/küçük harfe duyarlıdır.

**Örnek:**
```csharp
"Jhonny" == "jhonny" // false
```

Daha güvenli karşılaştırma için `Equals` kullanılır. `StringComparison.OrdinalIgnoreCase` ile büyük/küçük harf farkı yok sayılabilir.

**Örnek:**
```csharp
realName.Equals(fakeName, StringComparison.OrdinalIgnoreCase)
```

## 3) Double ve Hassasiyet Problemi
`double` türü ikili (binary) sistemde çalışır. Bu yüzden bazı ondalıklı sayılar tam temsil edilemez.

**Örnek:**
```csharp
0.1 + 0.2 == 0.3 // false
```
Gerçek değeri görmek için: `ToString("R")` kullanılır.

## 4) Decimal ve Finansal Hesaplar
`decimal` türü 10 tabanlıdır ve daha hassastır. Para ve finans işlemleri için tercih edilir.

**Örnek:**
```csharp
0.1m + 0.2m == 0.3m // true
```

## 5) Özet
- Para işlemlerinde `decimal` kullan.
- String karşılaştırmalarında `Equals` tercih et.
- `double` ile `==` kullanırken dikkatli ol.
- Hassas sonuçları görmek için `"R"` formatını kullan.
