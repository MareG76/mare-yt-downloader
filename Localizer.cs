using System;
using System.Collections.Generic;

namespace MareYTDownloader
{
    internal static class Localizer
    {
        private static readonly Dictionary<string, string[]> Texts = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            { "software", new[] { "softver", "szoftver" } },
            { "Update in progress", new[] { "Ažuriranje je u toku", "Frissítés folyamatban" } },
            { "Please wait. {0} is being checked or updated. Try again when it finishes.", new[] { "Molim sačekajte. Proverava se ili ažurira {0}. Pokušajte ponovo kada se završi.", "Kérjük, várjon. A(z) {0} ellenőrzése vagy frissítése folyamatban van. Próbálja újra, ha befejeződött." } },
            { "A simple desktop front end for yt-dlp", new[] { "Jednostavan desktop program za yt-dlp", "Egyszerű asztali felület az yt-dlp-hez" } },
            { "Download", new[] { "Preuzimanje", "Letöltés" } },
            { "Queue", new[] { "Red", "Sor" } },
            { "Settings", new[] { "Podešavanja", "Beállítások" } },
            { "Video or playlist URL", new[] { "URL video-snimka ili plejliste", "Videó vagy lejátszási lista URL-je" } },
            { "Paste", new[] { "Nalepi", "Beillesztés" } },
            { "Analyze", new[] { "Analiziraj", "Elemzés" } },
            { "Paste a link to get started", new[] { "Nalepi vezu da počneš", "Kezdéshez illessz be egy hivatkozást" } },
            { "Video details and available formats will appear here.", new[] { "Ovde će se prikazati detalji i dostupni formati.", "Itt jelennek meg a videó adatai és az elérhető formátumok." } },
            { "Download options", new[] { "Opcije preuzimanja", "Letöltési beállítások" } },
            { "Mode", new[] { "Režim", "Mód" } },
            { "Basic", new[] { "Osnovni", "Alap" } },
            { "Advanced", new[] { "Napredni", "Speciális" } },
            { "Media", new[] { "Medij", "Média" } },
            { "Video", new[] { "Video", "Videó" } },
            { "Audio", new[] { "Audio", "Hang" } },
            { "Quality / format", new[] { "Kvalitet / format", "Minőség / formátum" } },
            { "Save to", new[] { "Sačuvaj u", "Mentés ide" } },
            { "Browse", new[] { "Izaberi…", "Tallózás…" } },
            { "Add to queue and start", new[] { "Dodaj u red i pokreni", "Hozzáadás a sorhoz és indítás" } },
            { "Open download folder", new[] { "Otvori fasciklu", "Letöltési mappa megnyitása" } },
            { "Ready", new[] { "Spremno", "Kész" } },
            { "Activity", new[] { "Aktivnosti", "Tevékenység" } },
            { "Title", new[] { "Naslov", "Cím" } },
            { "Type", new[] { "Tip", "Típus" } },
            { "Status", new[] { "Status", "Állapot" } },
            { "Progress", new[] { "Napredak", "Folyamat" } },
            { "Retry selected", new[] { "Pokušaj ponovo", "Újrapróbálás" } },
            { "Cancel selected", new[] { "Otkaži", "Mégse" } },
            { "Clear completed", new[] { "Ukloni završene", "Befejezettek törlése" } },
            { "Remove selected", new[] { "Ukloni iz reda", "Kijelölt eltávolítása" } },
            { "Cancelling and removing the active download…", new[] { "Otkazujem i uklanjam aktivno preuzimanje…", "Az aktív letöltés megszakítása és eltávolítása…" } },
            { "Download cancelled and removed from the queue.", new[] { "Preuzimanje je otkazano i uklonjeno iz reda.", "A letöltés megszakadt, és eltávolítottuk a sorból." } },
            { "yt-dlp updates", new[] { "Ažuriranja yt-dlp-a", "yt-dlp-frissítések" } },
            { "Software updates", new[] { "Ažuriranje softvera", "Szoftverfrissítések" } },
            { "Check for updates on startup", new[] { "Proveri ažuriranja pri pokretanju", "Frissítések keresése indításkor" } },
            { "Automatically update yt-dlp, FFmpeg and Deno", new[] { "Automatski ažuriraj yt-dlp, FFmpeg i Deno", "Az yt-dlp, FFmpeg és Deno automatikus frissítése" } },
            { "Automatically update Mare YT Downloader from GitHub", new[] { "Automatski ažuriraj Mare YT Downloader sa GitHub-a", "A Mare YT Downloader automatikus frissítése a GitHubról" } },
            { "Checks and updates yt-dlp, FFmpeg, Deno and this app.", new[] { "Proverava i ažurira yt-dlp, FFmpeg, Deno i ovu aplikaciju.", "Ellenőrzi és frissíti az yt-dlp-t, az FFmpeg-et, a Denót és az alkalmazást." } },
            { "Mare YT Downloader could not complete its update. Your previous app files were kept or restored.", new[] { "Mare YT Downloader nije uspela da završi ažuriranje. Prethodni fajlovi aplikacije su sačuvani ili vraćeni.", "A Mare YT Downloader nem tudta befejezni a frissítést. Az előző alkalmazásfájlokat megőriztük vagy visszaállítottuk." } },
            { "If the app folder is read-only, extract the portable ZIP to a folder you can write to and try again.", new[] { "Ako fascikla aplikacije ne dozvoljava upis, raspakuj prenosivi ZIP u fasciklu u koju možeš da upisuješ i pokušaj ponovo.", "Ha az alkalmazás mappája nem írható, csomagold ki a hordozható ZIP-et egy írható mappába, és próbáld újra." } },
            { "Update could not be installed", new[] { "Ažuriranje nije moglo da se instalira", "A frissítés telepítése nem sikerült" } },
            { "Interface language", new[] { "Jezik interfejsa", "Felület nyelve" } },
            { "Check for yt-dlp updates when the app starts", new[] { "Proveri ažuriranja yt-dlp-a pri pokretanju", "yt-dlp-frissítések ellenőrzése indításkor" } },
            { "Install updates automatically after checking", new[] { "Automatski instaliraj pronađena ažuriranja", "Frissítések automatikus telepítése ellenőrzés után" } },
            { "Update channel", new[] { "Kanal ažuriranja", "Frissítési csatorna" } },
            { "Check / update now", new[] { "Proveri / ažuriraj sada", "Ellenőrzés / frissítés most" } },
            { "yt-dlp updates on its own, independently of this app.", new[] { "yt-dlp se ažurira nezavisno od ove aplikacije.", "Az yt-dlp frissítése ettől az alkalmazástól függetlenül történik." } },
            { "Runtime and media tools", new[] { "Runtime i medijski alati", "Futtatókörnyezet és médiaeszközök" } },
            { "yt-dlp: checking…", new[] { "yt-dlp: provera…", "yt-dlp: ellenőrzés…" } },
            { "JavaScript runtime: checking…", new[] { "JavaScript runtime: provera…", "JavaScript-futtatókörnyezet: ellenőrzés…" } },
            { "FFmpeg: checking…", new[] { "FFmpeg: provera…", "FFmpeg: ellenőrzés…" } },
            { "Refresh", new[] { "Osveži", "Frissítés" } },
            { "Deno setup", new[] { "Deno instalacija", "Deno telepítése" } },
            { "FFmpeg site", new[] { "FFmpeg sajt", "FFmpeg weboldal" } },
            { "Optional custom tool paths", new[] { "Opcione putanje do alata", "Egyéni eszközútvonalak (nem kötelező)" } },
            { "FFmpeg", new[] { "FFmpeg", "FFmpeg" } },
            { "Deno", new[] { "Deno", "Deno" } },
            { "Analyzing link…", new[] { "Analiziram vezu…", "Hivatkozás elemzése…" } },
            { "Fetching video details and available formats.", new[] { "Preuzimam detalje i dostupne formate.", "Videóadatok és elérhető formátumok lekérése." } },
            { "Could not analyze this link", new[] { "Nije moguće analizirati ovu vezu", "A hivatkozás nem elemezhető" } },
            { "Check that the link is public and try again. See Activity for the full error.", new[] { "Proveri da je veza javna. Detalje greške vidi u Aktivnostima.", "Ellenőrizd, hogy a hivatkozás nyilvános-e. A részletek a Tevékenységnél láthatók." } },
            { "Link analyzed", new[] { "Veza je analizirana", "Hivatkozás elemezve" } },
            { "Playlist • best available", new[] { "Plejliste • najbolji dostupni", "Lejátszási lista • legjobb elérhető" } },
            { "The selected quality applies to every playlist item.", new[] { "Izabrani kvalitet važi za sve stavke plejliste.", "A kiválasztott minőség a lejátszási lista minden elemére érvényes." } },
            { "Playlist analyzed. Add it to the queue to download the playlist.", new[] { "Plejliste je analizirana. Dodaj je u red za preuzimanje.", "A lejátszási lista elemzése kész. Add a sorhoz a letöltéshez." } },
            { "Analysis complete. Choose a format and add it to the queue.", new[] { "Analiza je završena. Izaberi format i dodaj ga u red.", "Az elemzés kész. Válassz formátumot, majd add a sorhoz." } },
            { "Could not read the video details", new[] { "Nije moguće pročitati detalje video-snimka", "A videó adatai nem olvashatók" } },
            { "Video details loaded.", new[] { "Detalji video-snimka su učitani.", "A videó adatai betöltve." } },
            { "format", new[] { "format", "formátum" } },
            { "video formats", new[] { "video-formata", "videoformátum" } },
            { "audio formats", new[] { "audio-formata", "hangformátum" } },
            { "Best available audio", new[] { "Najbolji dostupni audio", "Legjobb elérhető hang" } },
            { "MP3 • best quality (FFmpeg required)", new[] { "MP3 • najbolji kvalitet (potreban je FFmpeg)", "MP3 • legjobb minőség (FFmpeg szükséges)" } },
            { "Best available quality", new[] { "Najbolji dostupni kvalitet", "Legjobb elérhető minőség" } },
            { "Up to 2160p (4K)", new[] { "Do 2160p (4K)", "Legfeljebb 2160p (4K)" } },
            { "Up to 1440p", new[] { "Do 1440p", "Legfeljebb 1440p" } },
            { "Up to 1080p", new[] { "Do 1080p", "Legfeljebb 1080p" } },
            { "Up to 720p", new[] { "Do 720p", "Legfeljebb 720p" } },
            { "Up to 480p", new[] { "Do 480p", "Legfeljebb 480p" } },
            { "Playlist", new[] { "Plejliste", "Lejátszási lista" } },
            { "Untitled playlist", new[] { "Plejliste bez naziva", "Névtelen lejátszási lista" } },
            { "items", new[] { "stavki", "elem" } },
            { "size unknown", new[] { "nepoznata veličina", "ismeretlen méret" } },
            { "Waiting", new[] { "Čeka", "Várakozik" } },
            { "Starting", new[] { "Pokreće se", "Indítás" } },
            { "Downloading", new[] { "Preuzima se", "Letöltés folyamatban" } },
            { "Queued", new[] { "U redu", "Sorba állítva" } },
            { "Completed", new[] { "Završeno", "Befejezve" } },
            { "Cancelled", new[] { "Otkazano", "Megszakítva" } },
            { "Failed", new[] { "Neuspešno", "Sikertelen" } },
            { "Done", new[] { "Gotovo", "Kész" } },
            { "ETA", new[] { "Preostalo", "Hátralévő" } },
            { "Paste a complete http or https link before adding it to the queue.", new[] { "Nalepi ispravnu http ili https vezu pre dodavanja u red.", "A sorhoz adás előtt illessz be teljes http vagy https hivatkozást." } },
            { "Enter a complete http or https link first.", new[] { "Prvo unesi ispravnu http ili https vezu.", "Először adj meg egy teljes http vagy https hivatkozást." } },
            { "Link needed", new[] { "Potrebna je veza", "Hivatkozás szükséges" } },
            { "Folder error", new[] { "Greška sa fasciklom", "Mappahiba" } },
            { "The selected download folder cannot be used.\r\n\r\n", new[] { "Izabrana fascikla za preuzimanje nije dostupna.\r\n\r\n", "A kiválasztott letöltési mappa nem használható.\r\n\r\n" } },
            { "Analysis failed.", new[] { "Analiza nije uspela.", "Az elemzés nem sikerült." } },
            { "Analysis failed: ", new[] { "Analiza nije uspela: ", "Sikertelen elemzés: " } },
            { "Metadata error: ", new[] { "Greška u metapodacima: ", "Metaadat-hiba: " } },
            { "The video returned metadata the app could not read.", new[] { "Video je vratio metapodatke koje aplikacija ne može da pročita.", "A videó olyan metaadatot adott vissza, amelyet az alkalmazás nem tudott beolvasni." } },
            { "Added to queue. Downloads run in the background while the app stays open.", new[] { "Dodato u red. Preuzimanje se nastavlja dok je aplikacija otvorena.", "Hozzáadva a sorhoz. A letöltés az alkalmazás futása közben a háttérben folytatódik." } },
            { "yt-dlp is not installed yet. Checking for the official Windows build…", new[] { "yt-dlp još nije instaliran. Proveravam zvaničnu Windows verziju…", "Az yt-dlp még nincs telepítve. A hivatalos Windows-verzió keresése…" } },
            { "Starting download: ", new[] { "Pokrećem preuzimanje: ", "Letöltés indítása: " } },
            { "Download started: ", new[] { "Preuzimanje je počelo: ", "Letöltés elindult: " } },
            { "Download cancelled.", new[] { "Preuzimanje je otkazano.", "A letöltés megszakítva." } },
            { "Cancelling the active download…", new[] { "Otkazujem aktivno preuzimanje…", "Aktív letöltés megszakítása…" } },
            { "Download complete: ", new[] { "Preuzimanje je završeno: ", "Letöltés befejezve: " } },
            { "Download failed. ", new[] { "Preuzimanje nije uspelo. ", "A letöltés sikertelen. " } },
            { "Queued: ", new[] { "Dodato u red: ", "Sorba állítva: " } },
            { "Analyzed: ", new[] { "Analizirano: ", "Elemezve: " } },
            { "Installing yt-dlp before analyzing the link…", new[] { "Instaliram yt-dlp pre analize veze…", "Az yt-dlp telepítése a hivatkozás elemzése előtt…" } },
            { "Wait for the yt-dlp update check to finish before analyzing the link.", new[] { "Sačekaj da se provera ažuriranja yt-dlp-a završi.", "Várd meg az yt-dlp frissítésellenőrzésének végét." } },
            { "Clipboard is unavailable: ", new[] { "Privremena memorija nije dostupna: ", "A vágólap nem érhető el: " } },
            { "Could not save settings: ", new[] { "Podešavanja nisu sačuvana: ", "A beállítások mentése nem sikerült: " } },
            { "An update check is already running.", new[] { "Provera ažuriranja je već pokrenuta.", "A frissítésellenőrzés már folyamatban van." } },
            { "Updates wait until analysis and the download queue are idle.", new[] { "Ažuriranje čeka da se završe analiza i preuzimanja.", "A frissítés megvárja az elemzés és a letöltési sor befejezését." } },
            { "Downloads are active", new[] { "Preuzimanja su aktivna", "Aktív letöltések" } },
            { "Checking the official yt-dlp release channel…", new[] { "Proveravam zvanični kanal yt-dlp izdanja…", "A hivatalos yt-dlp kiadási csatorna ellenőrzése…" } },
            { "Installing yt-dlp from the official release…", new[] { "Instaliram yt-dlp iz zvaničnog izdanja…", "Az yt-dlp telepítése a hivatalos kiadásból…" } },
            { "Checking yt-dlp updates…", new[] { "Proveravam ažuriranja yt-dlp-a…", "Az yt-dlp frissítéseinek ellenőrzése…" } },
            { "yt-dlp is up to date", new[] { "yt-dlp je ažuriran", "Az yt-dlp naprakész" } },
            { "Update available: ", new[] { "Dostupno je ažuriranje: ", "Frissítés érhető el: " } },
            { "Use Check / update now to install it.", new[] { "Izaberi „Proveri / ažuriraj sada“ da ga instaliraš.", "Telepítéshez válaszd az „Ellenőrzés / frissítés most” lehetőséget." } },
            { "Could not check or update yt-dlp: ", new[] { "Nije moguće proveriti ili ažurirati yt-dlp: ", "Az yt-dlp ellenőrzése vagy frissítése nem sikerült: " } },
            { "Could not open the download folder.\r\n\r\n", new[] { "Nije moguće otvoriti fasciklu za preuzimanje.\r\n\r\n", "A letöltési mappa nem nyitható meg.\r\n\r\n" } },
            { "Could not open the link", new[] { "Nije moguće otvoriti vezu", "A hivatkozás nem nyitható meg" } },
            { "A download is active. Exit and cancel it?", new[] { "Preuzimanje je u toku. Izaći i otkazati ga?", "A letöltés folyamatban van. Kilépsz és megszakítod?" } },
            { "Download in progress", new[] { "Preuzimanje u toku", "Letöltés folyamatban" } },
            { "Downloads will continue. Double-click the tray icon to return.", new[] { "Preuzimanje se nastavlja. Dvaput klikni na ikonu pored sata da se vratiš.", "A letöltés folytatódik. A visszatéréshez kattints duplán a tálcaikonra." } },
            { "Open Mare YT Downloader", new[] { "Otvori Mare YT Downloader", "Mare YT Downloader megnyitása" } },
            { "Exit", new[] { "Izađi", "Kilépés" } },
            { "yt-dlp not installed yet", new[] { "yt-dlp još nije instaliran", "Az yt-dlp még nincs telepítve" } },
            { "yt-dlp will be installed when you check for updates or analyze a link.", new[] { "yt-dlp će se instalirati kada proveriš ažuriranja ili analiziraš vezu.", "Az yt-dlp a frissítések ellenőrzésekor vagy egy hivatkozás elemzésekor települ." } },
            { "No supported JavaScript runtime detected", new[] { "Nije pronađen podržan JavaScript runtime", "Nem található támogatott JavaScript-futtatókörnyezet" } },
            { "Deno 2.3+ recommended for YouTube; yt-dlp-ejs is bundled in the official exe.", new[] { "Za YouTube se preporučuje Deno 2.3+; yt-dlp-ejs je uključen u zvanični exe.", "YouTube-hoz a Deno 2.3+ ajánlott; az yt-dlp-ejs benne van a hivatalos exe-ben." } },
            { "FFmpeg not detected • needed to merge separate audio and video", new[] { "FFmpeg nije pronađen • potreban za spajanje odvojenog zvuka i slike", "FFmpeg nem található • külön hang és videó egyesítéséhez szükséges" } },
            { "ffprobe not found", new[] { "ffprobe nije pronađen", "ffprobe nem található" } },
            { "ffprobe available", new[] { "ffprobe je dostupan", "ffprobe elérhető" } },
            { "Could not open the download folder.", new[] { "Nije moguće otvoriti fasciklu za preuzimanje.", "A letöltési mappa nem nyitható meg." } },
            { "Could not open the link.", new[] { "Nije moguće otvoriti vezu.", "A hivatkozás nem nyitható meg." } },
            { "Choose where downloaded videos and audio should be saved.", new[] { "Izaberi gde će se čuvati preuzeti video i audio-snimci.", "Válaszd ki a letöltött videók és hangfájlok mentési helyét." } },
            { "Choose ", new[] { "Izaberi ", "Válaszd ki: " } },
            { "Executable files (*.exe)|*.exe|All files (*.*)|*.*", new[] { "Izvršne datoteke (*.exe)|*.exe|Sve datoteke (*.*)|*.*", "Futtatható fájlok (*.exe)|*.exe|Minden fájl (*.*)|*.*" } },
            { "Mare YT Downloader could not start.\r\n\r\n", new[] { "Mare YT Downloader ne može da se pokrene.\r\n\r\n", "A Mare YT Downloader nem indítható el.\r\n\r\n" } },
            { "Startup error", new[] { "Greška pri pokretanju", "Indítási hiba" } }
        };

        private static readonly KeyValuePair<string, string[]>[] Prefixes = new KeyValuePair<string, string[]>[]
        {
            new KeyValuePair<string, string[]>("Download failed. ", new[] { "Preuzimanje nije uspelo. ", "A letöltés sikertelen. " }),
            new KeyValuePair<string, string[]>("Downloading • ", new[] { "Preuzima se • ", "Letöltés • " }),
            new KeyValuePair<string, string[]>("yt-dlp is up to date", new[] { "yt-dlp je ažuriran", "Az yt-dlp naprakész" }),
            new KeyValuePair<string, string[]>("Deno is up to date", new[] { "Deno je ažuriran", "A Deno naprakész" }),
            new KeyValuePair<string, string[]>("FFmpeg is up to date", new[] { "FFmpeg je ažuriran", "Az FFmpeg naprakész" }),
            new KeyValuePair<string, string[]>("Mare YT Downloader is up to date", new[] { "Mare YT Downloader je ažuriran", "A Mare YT Downloader naprakész" }),
            new KeyValuePair<string, string[]>("Checking software updates…", new[] { "Proveravam ažuriranja softvera…", "Szoftverfrissítések ellenőrzése…" }),
            new KeyValuePair<string, string[]>("Checking yt-dlp, Deno, FFmpeg and app updates…", new[] { "Proveravam ažuriranja yt-dlp-a, Deno-a, FFmpeg-a i aplikacije…", "Az yt-dlp, a Deno, az FFmpeg és az alkalmazás frissítéseinek ellenőrzése…" }),
            new KeyValuePair<string, string[]>("Deno 2.3+ recommended for YouTube; yt-dlp-ejs is bundled in the official exe.", new[] { "Za YouTube se preporučuje Deno 2.3+; yt-dlp-ejs je uključen u zvanični exe.", "YouTube-hoz a Deno 2.3+ ajánlott; az yt-dlp-ejs benne van a hivatalos exe-ben." }),
            new KeyValuePair<string, string[]>("Could not check or update yt-dlp: ", new[] { "Nije moguće proveriti ili ažurirati yt-dlp: ", "Az yt-dlp ellenőrzése vagy frissítése nem sikerült: " }),
            new KeyValuePair<string, string[]>("Clipboard is unavailable: ", new[] { "Privremena memorija nije dostupna: ", "A vágólap nem érhető el: " }),
            new KeyValuePair<string, string[]>("Starting download: ", new[] { "Pokrećem preuzimanje: ", "Letöltés indítása: " }),
            new KeyValuePair<string, string[]>("Download complete: ", new[] { "Preuzimanje je završeno: ", "Letöltés befejezve: " }),
            new KeyValuePair<string, string[]>("Download started: ", new[] { "Preuzimanje je počelo: ", "Letöltés elindult: " }),
            new KeyValuePair<string, string[]>("Queued: ", new[] { "Dodato u red: ", "Sorba állítva: " }),
            new KeyValuePair<string, string[]>("Analyzed: ", new[] { "Analizirano: ", "Elemezve: " }),
            new KeyValuePair<string, string[]>("Analysis failed: ", new[] { "Analiza nije uspela: ", "Sikertelen elemzés: " }),
            new KeyValuePair<string, string[]>("Analysis failed. ", new[] { "Analiza nije uspela. ", "Az elemzés nem sikerült. " }),
            new KeyValuePair<string, string[]>("Download failed ", new[] { "Preuzimanje nije uspelo ", "Sikertelen letöltés " }),
            new KeyValuePair<string, string[]>("FFmpeg not detected • needed to merge separate audio and video", new[] { "FFmpeg nije pronađen • potreban za spajanje odvojenog zvuka i slike", "FFmpeg nem található • külön hang és videó egyesítéséhez szükséges" }),
            new KeyValuePair<string, string[]>("FFmpeg • ", new[] { "FFmpeg • ", "FFmpeg • " }),
            new KeyValuePair<string, string[]>("Deno • ", new[] { "Deno • ", "Deno • " }),
            new KeyValuePair<string, string[]>("Node.js • ", new[] { "Node.js • ", "Node.js • " }),
            new KeyValuePair<string, string[]>("Bun • ", new[] { "Bun • ", "Bun • " }),
            new KeyValuePair<string, string[]>("QuickJS found • ", new[] { "QuickJS je pronađen • ", "QuickJS megtalálva • " }),
            new KeyValuePair<string, string[]>("yt-dlp ", new[] { "yt-dlp ", "yt-dlp " }),
        };

        public static string Normalize(string language)
        {
            return language == "sr" || language == "hu" ? language : "en";
        }

        public static string Translate(string text, string language)
        {
            if (String.IsNullOrEmpty(text)) return text;
            string code = Normalize(language);
            int index = code == "sr" ? 0 : code == "hu" ? 1 : -1;
            if (index < 0) return text;
            string[] translated;
            if (Texts.TryGetValue(text, out translated)) return translated[index];
            string guide = "Deno 2.3+ recommended for YouTube; yt-dlp-ejs is bundled in the official exe.";
            string ffprobeMissing = "ffprobe not found";
            string ffprobeReady = "ffprobe available";
            if (text.IndexOf(guide, StringComparison.Ordinal) >= 0)
                text = text.Replace(guide, Translate(guide, code));
            if (text.IndexOf(ffprobeMissing, StringComparison.Ordinal) >= 0)
                text = text.Replace(ffprobeMissing, Translate(ffprobeMissing, code));
            if (text.IndexOf(ffprobeReady, StringComparison.Ordinal) >= 0)
                text = text.Replace(ffprobeReady, Translate(ffprobeReady, code));
            foreach (var prefix in Prefixes)
            {
                if (text.StartsWith(prefix.Key, StringComparison.Ordinal)) return prefix.Value[index] + text.Substring(prefix.Key.Length);
            }
            return text;
        }
    }
}
