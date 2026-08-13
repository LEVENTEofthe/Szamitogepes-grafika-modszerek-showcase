# 3D grafikai projekt – perspektív vetítés és transzformáció alapú kameramozgás
A szoftverrel kézileg vagy előre elkészített, pontokból és vonalakból álló 3D testeket jeleníthetünk meg, azokat bármelyik szemszögből megfigyelhetjük a térbeliség megtartása mellett, ezzel bemutatva a vetítés és térbeli testeken végzett transzformációk módszerének működését. 

https://github.com/user-attachments/assets/bc6b8d64-38df-4b74-b8b7-0c06fb68ff80

## Mit valósít meg ez a projekt?
 - 3D térben szimulált pontok és élek 2D képernyőn való megjelenítése központi/perspektív vetítéssel.
 - Forgatás és mozgatás alapú interaktív kameratranszformációk.
 - Saját megvalósítású raszteres grafika a Midpoint-körrajzoló és Bresenham-vonalrajzoló algoritmusok használatával.

## Működési folyamat
A felvett, 3 dimenzióban értelmezett pontok kamerához relatív koordinátáinak kiszámításával kiválasztódik, hogy közülük melyek szerepelnek generálisan a kamera előtt, ezáltal engedve őket tovább az alábbi műveleteknek.
A kamera koordinátarendszerébe transzformált pontokból perspektív vetítéssel számítjuk ki a képernyőkoordinátákat. A vetítés során a pont X és Y koordinátái a kamerától mért mélységgel, azaz a Z koordinátával kerülnek arányosításra, ennek köszönhető az a látvány hogy a távolabbi objektumok kisebbnek látszanak a képernyőn.
Az él rajzolás során ellenőrzésre kerül, hogy mindkét végpont szerepel-e a látómezőben, pozitív eredmény esetén a Bresenham-algoritmus segítségével raszerenként megrajzolódik a köztük húzódó vonal.
Kamera mozgatás esetén a kamera objektum mezői, névlegesen a koordinátái, dőlés és forgás szögei változnak, ezek mezők felhasználása a pontok relatív pozíciójának kiszámolásában szerepel. Ezzel a módszerrel, ha az említett mezők megváltoznak és a képernyő frissítés megtörténik, a képernyőn megjelenő pontokon azonnal megtörténik a transzformáció.

## Továbbfejlesztési lehetőségek
 - Testek lapjainak megrajzolása, kamera nézőpont szerinti rétegezése.
 - A grafika kiegészítése egy vágó (clipping) algoritmussal.
 - Kamera transzformációk szakadásmentesítése, animációszerű folytonosság elérése.
