# Kaçış Karakterleri (Escape Characters)

C#'da metinsel bir ifade yazmak istediğimizde çift tırnak kullanırız. Ancak, metin içinde çift tırnak kullanmak istediğimizde, bu tırnakların metnin sonunu belirtmediğini C#'a bildirmemiz gerekir. Bunu yapmak için kaçış karakteri olan ters eğik çizgi (`\`) kullanılır.

| Karakter | İsim | Açıklama |
| --- | --- | --- |
| `\"` | Çift Tırnak | C#'da çift tırnak arasına çift tırnak kullanmak isterseniz `\"` şeklinde yazmalısınız. |
| `\0` | Null Karakteri | Metinsel ifadeyi sonlandırır ya da boş bir karakter ekler. Genellikle metin sonunu belirtmek için kullanılır. |
| `\'` | Tek Tırnak | Metinsel ifade içinde tek tırnak kullanmak için kullanılır. |
| `\\` | Ters Eğik Çizgi | Metin içinde ters eğik çizgi kullanmak için kullanılır. |
| `\n` | Yeni Satır | İmleci bir alt satıra indirir. |
| `\r` | Satır Başı | İmleci satırın başına getirir. |
| `\t` | Tab | Yatay olarak bir tab boşluğu bırakır. |
| `\v` | Dikey Sekme | Dikey olarak bir alt satıra geçer. |
| `\b` | Geri Silme | İmlecin solundaki bir karakteri siler. |
| `\a` | Uyarı Sesi | Sistemden bir bip sesi çıkarır. |
