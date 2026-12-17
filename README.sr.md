# Mare YT Downloader v0.5.2

![Ikonica aplikacije Mare YT Downloader](MareYTDownloader.png)

Windows desktop aplikacija za preuzimanje video i audio sadržaja pomoću yt-dlp-a. Interfejs je dostupan na engleskom, srpskom (latinica) i mađarskom. Jezik se bira u **Podešavanja → Jezik interfejsa** i čuva se nakon zatvaranja aplikacije.

**Uputstva:** [English](README.md) · [Srpski](README.sr.md) · [Magyar](README.hu.md)

## Brzo pokretanje

1. Preuzmi prenosivi ZIP sa stranice Releases i raspakuj ga u fasciklu u koju možeš da upisuješ.
2. Pokreni `Start-MareYTDownloader.cmd` ili `MareYTDownloader.exe`.
3. Pri prvom pokretanju aplikacija preuzima zvanični yt-dlp i Deno za Windows, kao i FFmpeg i FFprobe, u `%LOCALAPPDATA%\MareYTDownloader\tools`.
4. Nalepi URL video-snimka ili plejliste, izaberi Osnovni ili Napredni režim i format, pa dodaj stavku u red.

Prenosivi ZIP je mali. Internet je potreban pri prvom pokretanju; FFmpeg paket je veličine oko 200 MiB. Nisu potrebni Python, instalacioni program ni administratorska prava. Preporučuje se Windows 11 sa .NET Framework 4.8.

## Mogućnosti

- Interfejs na engleskom, srpskom i mađarskom; izbor jezika se pamti.
- Osnovni kvaliteti i Napredni izbor video/audio formata iz yt-dlp metapodataka.
- Prepoznavanje plejlista, red preuzimanja, napredak, otkazivanje, ponovni pokušaj, uklanjanje pojedinačnih stavki i čišćenje završenih stavki.
- Lepljenje iz privremene memorije i pamćenje fascikle za preuzimanje.
- Provera pri pokretanju i ručna provera yt-dlp-a, Deno-a, FFmpeg-a i novih verzija aplikacije.
- Opcionalno automatsko ažuriranje yt-dlp-a, Deno-a, FFmpeg-a i same Mare YT Downloader aplikacije.
- SHA-256 provera prema podacima GitHub izdanja pre instalacije preuzetog ažuriranja.
- Ažuriranja čekaju da se završe analiza i red preuzimanja.
- Dijagnostika za yt-dlp, JavaScript runtime, FFmpeg i FFprobe.
- Opcione prilagođene putanje za Deno i FFmpeg; izabrani prilagođeni alat aplikacija ne menja.
- Prilagođena ikonica u prozoru, traci zadataka i sistemskoj traci.

## Ažuriranja i alati

Otvori **Podešavanja → Ažuriranje softvera**. **Proveri ažuriranja pri pokretanju** uključuje proveru novih verzija. Dve opcije za automatsko ažuriranje određuju da li se pronađene verzije instaliraju bez ručnog klika. Dugme **Proveri / ažuriraj sada** odmah proverava i instalira dostupna ažuriranja.

Provera pri pokretanju i automatsko instaliranje ažuriranja alata i aplikacije uključeni su podrazumevano. Mogu se isključiti u Podešavanjima.

Ako tokom ažuriranja pokreneš analizu, dodavanje u red ili ponovni pokušaj, poruka prikazuje koji se alat proverava ili ažurira. Pokušaj ponovo kada se postupak završi.

Aplikacija preuzima yt-dlp sa zvaničnog Stable ili Nightly kanala, Deno sa zvaničnih Deno izdanja na GitHub-u, a FFmpeg iz izdanja održavanih za yt-dlp. Alati i manifesti ažuriranja čuvaju se u Windows korisničkom profilu, odvojeno od fascikle prenosive aplikacije. Ako izabereš prilagođenu putanju za Deno ili FFmpeg, koristi se taj alat i aplikacija ga ne zamenjuje.

Mare YT Downloader proverava svoja izdanja na GitHub-u. Kada je automatsko ažuriranje aplikacije uključeno, preuzima i proverava ZIP izdanja, zatvara se, zamenjuje izvršne fajlove aplikacije i programa za ažuriranje, pa ponovo pokreće aplikaciju. Fascikla aplikacije mora da dozvoljava upis. Ako Windows ne dozvoli zamenu, raspakuj novi ZIP u fasciklu u koju možeš da upisuješ i pokreni novu verziju odatle. Ažuriranje se ne odvija dok traju preuzimanje ili analiza.

Deno omogućava yt-dlp-u rešavanje YouTube JavaScript izazova. FFmpeg i FFprobe spajaju odvojene video/audio tokove i konvertuju audio, na primer u MP3. Detalji su u [yt-dlp EJS uputstvu](https://github.com/yt-dlp/yt-dlp/wiki/EJS) i [dokumentaciji o zavisnostima](https://github.com/yt-dlp/yt-dlp#dependencies).

Pogledaj [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) za izvore alata i informacije o licencama.

## Izgradnja i provere

U PowerShell-u pokreni `build.ps1` da napravi aplikaciju i njen program za ažuriranje pomoću .NET Framework C# kompajlera. Pokreni `Test.ps1` za provere. One obuhvataju parsiranje formata, plejliste, jezike, poređenje verzija, GitHub metapodatke izdanja, SHA-256, proveru arhiva alata i Windows argumente. Testovi ne preuzimaju medije niti kontaktiraju GitHub.

Za engleska ili mađarska uputstva pogledaj [README.md](README.md) ili [README.hu.md](README.hu.md).
