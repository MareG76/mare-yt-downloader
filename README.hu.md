# Mare YT Downloader v0.5.2

![A Mare YT Downloader alkalmazásikonja](MareYTDownloader.png)

Windows asztali alkalmazás videók és hanganyagok letöltéséhez yt-dlp használatával. A felület angol, szerb (latin betűs) és magyar nyelven érhető el. A nyelv a **Beállítások → Felület nyelve** menüben választható ki, és az alkalmazás megjegyzi.

**Útmutatók:** [English](README.md) · [Srpski](README.sr.md) · [Magyar](README.hu.md)

## Gyors indítás

1. Töltsd le a hordozható ZIP-et a tároló Releases oldaláról, és csomagold ki egy írható mappába.
2. Indítsd el a `Start-MareYTDownloader.cmd` fájlt vagy a `MareYTDownloader.exe` programot.
3. Első indításkor az alkalmazás letölti a hivatalos Windows yt-dlp és Deno verziókat, valamint az FFmpeg-et és az FFprobe-ot a `%LOCALAPPDATA%\MareYTDownloader\tools` mappába.
4. Illessz be egy videó- vagy lejátszásilista-URL-t, válaszd az Alap vagy Speciális módot és a formátumot, majd add a sorhoz.

A hordozható ZIP kicsi. Az első indításhoz internetkapcsolat kell; az FFmpeg csomag körülbelül 200 MiB. Nincs szükség Pythonra, telepítőre vagy rendszergazdai jogosultságra. Windows 11 és .NET Framework 4.8 ajánlott.

## Funkciók

- Angol, szerb és magyar felület; a kiválasztott nyelv megmarad.
- Alap minőségi beállítások és Speciális videó/hang formátumok az yt-dlp metaadataiból.
- Lejátszási listák felismerése, letöltési sor, folyamatjelzés, megszakítás, újrapróbálás, egyedi elemek eltávolítása és a befejezettek törlése.
- Beillesztés a vágólapról és a letöltési mappa megjegyzése.
- Indításkori és kézi ellenőrzés az yt-dlp, Deno, FFmpeg és az alkalmazás frissítéseihez.
- Opcionális automatikus frissítések az yt-dlp-hez, Deno-hoz, FFmpeg-hez és magához a Mare YT Downloaderhez.
- SHA-256 ellenőrzés a GitHub kiadási adatai alapján, minden frissítés telepítése előtt.
- A frissítés megvárja az elemzés és a letöltési sor befejezését.
- Diagnosztika az yt-dlp-hez, JavaScript-futtatókörnyezetekhez, FFmpeg-hez és FFprobe-hoz.
- Egyéni Deno- és FFmpeg-útvonalak; a kiválasztott egyéni eszközt az alkalmazás nem cseréli le.
- Egyedi ikon az alkalmazásablakban, a tálcán és az értesítési területen.

## Frissítések és eszközök

Nyisd meg a **Beállítások → Szoftverfrissítések** oldalt. A **Frissítések keresése indításkor** kapcsolja be az új verziók ellenőrzését. A két automatikus frissítési lehetőség határozza meg, hogy az alkalmazás kattintás nélkül telepítse-e az elérhető verziókat. Az **Ellenőrzés / frissítés most** gomb azonnal ellenőrzi és telepíti a frissítéseket.

Az indításkori ellenőrzés, valamint az eszközök és az alkalmazás automatikus frissítése alapértelmezetten be van kapcsolva. A Beállításokban kikapcsolható.

Ha frissítés közben elemzést, sorba állítást vagy újrapróbálást indítasz, egy üzenet jelzi, melyik eszköz ellenőrzése vagy frissítése zajlik. A folyamat befejezése után próbáld újra.

Az alkalmazás az yt-dlp-et a hivatalos Stable vagy Nightly kiadásból, a Denót a hivatalos Deno GitHub-kiadásokból, az FFmpeg-et pedig az yt-dlp-hez fenntartott kiadásokból tölti le. Az eszközfájlok és a frissítési jegyzékek a Windows felhasználói profilban maradnak, külön az alkalmazás hordozható mappájától. Ha egyéni Deno- vagy FFmpeg-útvonalat választasz, azt az eszközt használja az alkalmazás, és nem cseréli le.

A Mare YT Downloader a saját GitHub Releases oldalát ellenőrzi. Bekapcsolt automatikus alkalmazásfrissítésnél letölti és ellenőrzi a hordozható kiadást, bezárul, lecseréli az alkalmazás és a frissítő segédprogram fájljait, majd újraindul. Az alkalmazás mappájának írhatónak kell lennie. Ha a Windows nem engedi a cserét, csomagold ki az új ZIP-et egy írható mappába, és onnan indítsd el. Frissítés nem indul elemzés vagy letöltés közben.

A Deno segít az yt-dlp-nek a YouTube JavaScript-kihívásainak megoldásában. Az FFmpeg és az FFprobe egyesíti a különálló video-/hangfolyamokat, és hangot konvertál, például MP3-ba. Részletek a [hivatalos yt-dlp EJS útmutatóban](https://github.com/yt-dlp/yt-dlp/wiki/EJS) és a [függőségi dokumentációban](https://github.com/yt-dlp/yt-dlp#dependencies).

A letöltési forrásokat és licencinformációkat lásd a [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) fájlban.

## Fordítás és tesztek

A .NET Framework C# fordítóval a PowerShellből futtasd a `build.ps1` fájlt az alkalmazás és frissítő segédprogram lefordításához. A tesztek fordításához és futtatásához használd a `Test.ps1` fájlt. A tesztek formátumokat, lejátszási listákat, nyelveket, verziókat, GitHub-kiadási adatokat, SHA-256-ot, eszközarchívumokat és Windows-argumentumokat ellenőriznek. Médiafájlokat nem töltenek le, és nem csatlakoznak a GitHubhoz.

Az angol és szerb útmutató: [README.md](README.md), [README.sr.md](README.sr.md).
