# Mare YT Downloader v0.4.3

![A Mare YT Downloader alkalmazásikonja](MareYTDownloader.png)

Windows asztali alkalmazás videók és hanganyagok letöltéséhez yt-dlp használatával. A felület angol, szerb (latin betűs) és magyar nyelven érhető el. A nyelv a **Beállítások → Felület nyelve** menüben választható ki, és az alkalmazás megjegyzi.

**Útmutatók:** [English](README.md) · [Srpski](README.sr.md) · [Magyar](README.hu.md)

## Gyors indítás

1. Töltsd le a hordozható ZIP-et a tároló Releases oldaláról, és csomagold ki egy írható mappába.
2. Indítsd el a `Start-MareYTDownloader.cmd` fájlt vagy a `MareYTDownloader.exe` programot.
3. Első indításkor az alkalmazás letölti a hivatalos Windows `yt-dlp.exe` fájlt a `%LOCALAPPDATA%\MareYTDownloader\tools` mappába.
4. Illessz be egy videó- vagy lejátszásilista-URL-t, válaszd az Alap vagy Speciális módot és a formátumot, majd add a sorhoz.

Nincs szükség Pythonra, telepítőre vagy rendszergazdai jogosultságra. Windows 10/11 és .NET Framework 4.8 ajánlott. Az yt-dlp telepítéséhez és frissítéséhez internetkapcsolat szükséges.

## Funkciók

- Angol, szerb és magyar felület; a kiválasztott nyelv megmarad.
- Alap minőségi beállítások és Speciális videó/hang formátumok az yt-dlp metaadataiból.
- Lejátszási listák felismerése, letöltési sor, folyamatjelzés, megszakítás, újrapróbálás és egyedi elemek eltávolítása.
- Vágólapról beillesztés és a letöltési mappa megjegyzése.
- Indításkori frissítésellenőrzés, opcionális automatikus yt-dlp-frissítés, kézi ellenőrzés, Stable/Nightly csatornák. Frissítés csak elemzés és letöltések befejezése után történik.
- Diagnosztika yt-dlp-hez, JavaScript-futtatókörnyezetekhez, FFmpeg-hez és FFprobe-hoz.
- Egyedi ikon az alkalmazásablakban, a tálcán és az értesítési területen.
- A mappa- és eszközútvonal-mezők ablakátméretezéskor is jól olvasható szélességűek maradnak.

## yt-dlp, JavaScript és FFmpeg

Az alkalmazás a grafikus felülettől függetlenül frissíti az yt-dlp-et a hivatalos csatornán és az yt-dlp saját frissítőjével. A YouTube kihívásainak megoldásához támogatott JavaScript-futtatókörnyezet is kell; az alkalmazás felismeri a Deno, Node.js, Bun és QuickJS programokat. A Deno ajánlott. Az aktuális követelményeket a [hivatalos EJS útmutatóban](https://github.com/yt-dlp/yt-dlp/wiki/EJS) ellenőrizd.

Az FFmpeg és az FFprobe külön videó- és hangfolyamok egyesítéséhez, valamint MP3-hoz hasonló hangkonverzióhoz szükséges. Telepítsd őket külön, vagy add meg az elérési útjukat a Beállításokban. Részletek az [yt-dlp függőségi dokumentációban](https://github.com/yt-dlp/yt-dlp#dependencies).

A grafikus alkalmazás nem frissíti önmagát. Új GUI-verzió megjelenésekor cseréld le az alkalmazás mappáját. Az yt-dlp és a beállítások a Windows-profilodban maradnak.

## Fordítás és tesztek

A .NET Framework C# fordítóval a PowerShellből futtasd a `build.ps1` fájlt. A tesztek fordításához és futtatásához használd a `Test.ps1` fájlt. A tesztek formátumfeldolgozást, lejátszásilista-összefoglalót, nyelvi fordításokat, verzió-összehasonlítást és Windows-argumentum-escapinget ellenőriznek; médiafájlokat nem töltenek le.

Az angol és szerb útmutató: [README.md](README.md), [README.sr.md](README.sr.md).
