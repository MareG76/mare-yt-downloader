# Mare YT Downloader v0.4.3

![Ikonica aplikacije Mare YT Downloader](MareYTDownloader.png)

Windows desktop aplikacija za preuzimanje video i audio sadržaja pomoću yt-dlp-a. Interfejs je dostupan na engleskom, srpskom (latinica) i mađarskom. Jezik se bira u **Podešavanja → Jezik interfejsa** i čuva se nakon zatvaranja aplikacije.

**Uputstva:** [English](README.md) · [Srpski](README.sr.md) · [Magyar](README.hu.md)

## Brzo pokretanje

1. Preuzmi prenosivi ZIP sa stranice Releases i raspakuj ga u fasciklu u koju možeš da upisuješ.
2. Pokreni `Start-MareYTDownloader.cmd` ili `MareYTDownloader.exe`.
3. Pri prvom pokretanju aplikacija preuzima zvanični Windows `yt-dlp.exe` u `%LOCALAPPDATA%\MareYTDownloader\tools`.
4. Nalepi URL video-snimka ili plejliste, izaberi Osnovni ili Napredni režim i format, pa dodaj stavku u red.

Nisu potrebni Python, instalacioni program ni administratorska prava. Preporučuje se Windows 10/11 sa .NET Framework 4.8. Internet je potreban za instalaciju i ažuriranje yt-dlp-a.

## Mogućnosti

- Interfejs na engleskom, srpskom i mađarskom; izbor se pamti.
- Osnovni kvaliteti i Napredni izbor video/audio formata iz yt-dlp metapodataka.
- Prepoznavanje plejlista, red preuzimanja, napredak, otkazivanje, ponovni pokušaj i uklanjanje pojedinačnih stavki.
- Lepljenje iz privremene memorije i pamćenje fascikle za preuzimanje.
- Provera ažuriranja pri pokretanju, opcionalno automatsko ažuriranje yt-dlp-a, ručna provera i kanali Stable/Nightly. Ažuriranje čeka da se završe analiza i preuzimanja.
- Dijagnostika za yt-dlp, JavaScript runtime, FFmpeg i FFprobe.
- Prilagođena ikonica u prozoru aplikacije, traci zadataka i sistemskoj traci.
- Polja za folder i putanje alata zadržavaju preglednu širinu pri promeni veličine prozora.

## yt-dlp, JavaScript i FFmpeg

Aplikacija ažurira yt-dlp nezavisno od grafičkog programa, koristeći zvanični kanal i ugrađeni yt-dlp updater. YouTube-u je potreban podržan JavaScript runtime za rešavanje izazova; aplikacija prepoznaje Deno, Node.js, Bun i QuickJS. Deno se preporučuje. Aktuelne zahteve proveri u [zvaničnom EJS uputstvu](https://github.com/yt-dlp/yt-dlp/wiki/EJS).

FFmpeg i FFprobe su potrebni za spajanje odvojenih video/audio tokova i konverziju zvuka, na primer u MP3. Instaliraj ih odvojeno ili podesi putanje u Podešavanjima. Detalji su u [yt-dlp dokumentaciji o zavisnostima](https://github.com/yt-dlp/yt-dlp#dependencies).

Sam grafički program se ne ažurira automatski. Kada izađe novija verzija, zameni fasciklu aplikacije. yt-dlp i podešavanja ostaju u Windows korisničkom profilu.

## Izgradnja i provere

U PowerShell-u pokreni `build.ps1` za izgradnju pomoću .NET Framework C# kompajlera. Pokreni `Test.ps1` da kompajlira i izvrši provere. One obuhvataju parsiranje formata, rezime plejlista, prevode jezika, poređenje verzija i Windows citiranje argumenata; ne preuzimaju medije.

Za engleska ili mađarska uputstva pogledaj [README.md](README.md) ili [README.hu.md](README.hu.md).
