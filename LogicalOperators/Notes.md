# Mantıksal Operatörler (Logical Operators)

Bit düzeyinde operatörler olan `&`, `|`, `^` ile mantıksal operatörler olan `&&`, `||`, `!` birbirinden tamamen farklıdır.

* `&&` (AND): İlk operandın değeri `false` ise ikinci operand değerlendirilmez.
* `||` (OR): İlk operandın değeri `true` ise ikinci operand değerlendirilmez. Buna "short-circuit evaluation" denir.
* `!` (NOT): Operandın değeri `true` ise sonuç `false` olur, operandın değeri `false` ise sonuç `true` olur.

**Short-circuit evaluation:** Programın performansını artırmak ve gereksiz hesaplamaları önlemek için kullanılır. Özellikle karmaşık koşullar içeren ifadelerde, bu özellik sayesinde program daha hızlı çalışabilir.
