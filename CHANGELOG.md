# Changelog

**[English](#english) · [Magyar](#magyar)**

Format: [Keep a Changelog](https://keepachangelog.com/). Versions follow the plugin assembly version.

---

## English

### [0.6.0] – 2026-11-29
#### Added
- **Statistics** page. IndexJelly now stores the state of every library once a day and every finished indexing or library task (in Jellyfin's data folder, `data/indexjelly`). The page shows, for 7 / 30 / 90 days or everything: the indexed percentage now and its change, the items added and the task runs; a line per library of the indexed percentage over time; the items added per day (per week for long periods), stacked by library; every check across all libraries, with a tip for the one with the most missing; and per task the number of runs, the average and last duration, the failures and the last runs.
- **Tips**: the library page explains, for every check with missing items, what usually causes it and how to fix it. Where a task fills the check in (trickplay, chapter images, library scan), a *Run now* button starts it.
- **Server load**: the header shows the server's CPU use (with a small curve of the last minutes) and memory use; the ffmpeg / ffprobe processes of a job show their own CPU and memory.
- The library page shows the library's indexed percentage over the last 30 days.
- Settings: how long to keep the statistics (365 days by default, 0 keeps everything) and a button that deletes them.
- API: `GET /IndexJelly/Stats?days=<n>` and `DELETE /IndexJelly/Stats`.

#### Changed
- New layout, as in StreamJelly 2: pill navigation (*Overview*, *Statistics*, *Settings*). The overview shows the running jobs as large landscape cards with the backdrop of the item being processed, and the library tiles.
- Clicking a job opens its own page: the item in a large header with the task, the operation, the elapsed time and the load, then the libraries being scanned and everything else the job works on.
- Clicking a library opens its own page instead of a panel below the tiles: header with the indexed percentage and *Scan library*, the check cards with the missing list, tips, the 30-day curve and the item counts. *Back* or Esc returns to the overview.
- *Recount* and *Scan all libraries* moved to the Libraries heading; *Recently processed* and *Library tasks* are folding panels.
- The settings are a page of their own, with an explanation under every setting.

### [0.5.1] – 2026-11-24
#### Fixed
- Items listed as missing something (e.g. an overview) while their page in Jellyfin shows it. The count reads all items of a library in one database query; an item that fails a check there is now checked once more on the instance Jellyfin itself hands out (the one the item page shows), and counts as done when that has it. The server log says how many results were corrected this way.
- A missing list no longer shows items that have been fixed since the last count: each listed item is checked again on its current state when the list opens. How many were left out is shown under the list, and a recount starts so the numbers catch up.
- A count that never finishes no longer freezes the numbers: after 20 minutes (or ten times the last count's duration) a new count may start, and the late result of the old one is thrown away. A trickplay lookup that does not answer within 10 seconds is skipped.
- The header says how long a running count has been going when it takes more than a minute.

### [0.5.0] – 2026-11-22
#### Changed
- New look, borrowed from SeeJelly as in StreamJelly 1.8: glass panels with soft blur and rounded corners on a slowly drifting violet / cyan glow, the IndexJelly jellyfish and a gradient wordmark in the page header, totals as glass tiles, pill-shaped buttons (an open one is white), switches instead of checkboxes in the settings, cyan accent.
- Progress bars and the small bars on the library tiles in the brand gradient (violet → pink → cyan → blue), green once complete; running bars have a light running over them.
- Library tiles, check cards and item cards lift and get a light sheen when hovered; the selected library has a gradient ring.
- Labels are filled with a ring of their own colour; *N missing* turns solid when its list is open.
- On a phone the totals sit side by side and the buttons are smaller.
- Motion is off when the system asks for reduced motion.

### [0.4.0] – 2026-11-21
#### Changed
- Libraries: an overview row of tiles, one per library, with its image, the indexed percentage, a small bar per check and how many are missing; a running scan shows on the tile. Clicking a tile opens that library below. The selected library is remembered in the browser.
- The checks of the selected library are cards with an icon, a large percentage, a bar, the counts and a *complete* or *N missing* label, in a grid instead of rows.
- The missing list opens as a framed panel under the cards, with the check's icon and name, a close button, posters, titles with season / episode, the date added and the file path.
- Header: IndexJelly logo and icons on the buttons.
- On a phone: two tiles and two check cards per row, more compact.
- A job without a matching library item no longer shows an empty poster.

### [0.3.0] – 2026-11-10
#### Changed
- New look, in line with StreamJelly: Jellyfin blue, quiet colours, large posters and backdrops, chips and pill labels.
- Every running job is a card like an expanded StreamJelly session: the item it works on in the header (backdrop, poster, clickable title, operation, elapsed time), the job's progress below, then the other items it works on in parallel as small cards. A library scan also lists the libraries being scanned.
- Library cards: library image in the header with the indexed percentage, one row per check with a *complete* or *N missing* label (click it for the list), and the item counts at the bottom.
- The missing lists show small posters and the season / episode under the title.
- Library tasks and *Recently processed* are folded into one panel; task results are coloured labels.
- On a phone the check rows are compact, and file paths are left out of the missing lists.

### [0.2.1] – 2026-11-07
#### Changed
- The page refreshes every 2 seconds while something is being indexed (setting: *while indexing*) and at the normal interval otherwise. Elapsed times and the "counted … ago" line tick every second in the browser.
- The library counts are recounted right after an indexing task or library scan finishes, and at most every minute while one runs (longer only if counting itself is slow), instead of every 5 minutes.
- *Other activity* is now called *Outside scheduled tasks*, with a short explanation (manual refresh, real-time monitoring of new files, other ffmpeg work).
- The library cards are only rebuilt when they change, so they no longer flicker on every refresh.

### [0.2.0] – 2026-11-07
#### Added
- Job details, Plex style: under every running task, the items it is working on right now, with a thumbnail, a clickable title that opens the item's page, what is being done (reading media info, generating trickplay images, extracting an image, extracting keyframes, measuring loudness…) and the elapsed time. Folders being scanned (e.g. a series) show their own progress.
- *Other activity* (*Outside scheduled tasks* since 0.2.1): work that does not belong to a running task, e.g. a manual metadata refresh.
- *Recently processed* feed: the last items added, refreshed, updated or removed, with links.
- API: `activity` in `GET /IndexJelly/Status` (`refreshing`, `processes`, `recent`).

#### Notes
- The current items come from Jellyfin's refresh and library events (attached at server start, so restart once after installing) and from the running ffmpeg / ffprobe processes, matched to library items by file path. Reading the processes works on Linux (Docker) only. Playback transcodes are left out.

### [0.1.0] – 2026-11-07
#### Added
- First version for Jellyfin 12.4 (.NET 10).
- Admin dashboard page *IndexJelly*: running library scans and indexing tasks with live progress; per library the share of items with metadata refresh, media info, primary image, overview, provider ids, trickplay and chapter images.
- Missing lists per library and check, with links to the items.
- Buttons to recount, scan one library, scan all libraries and run library tasks.
- Background counting with a configurable cache age; trickplay and chapter data read through runtime lookups, with graceful fallback.
- `GET /IndexJelly/Status` and `GET /IndexJelly/Missing` JSON endpoints (admin only).
- English and Hungarian interface, following the Jellyfin display language.
- Build and release scripts, plugin repository manifest.

---

## Magyar

### [0.6.0] – 2026-11-29
#### Új
- **Statisztika** oldal. Az IndexJelly mostantól naponta egyszer elmenti minden könyvtár állapotát, és minden befejezett indexelési vagy könyvtári feladatot (a Jellyfin adatmappájában, `data/indexjelly`). Az oldal 7 / 30 / 90 napra vagy a teljes időszakra mutatja: a jelenlegi indexeltséget és a változását, az új elemeket és a feladatfutásokat; könyvtáranként egy görbét az indexeltség alakulásáról; a naponta (hosszabb időszaknál hetente) hozzáadott elemeket könyvtárak szerint halmozva; az összes könyvtár ellenőrzéseit, a legtöbb hiánnyal rendelkezőhöz tippel; feladatonként pedig a futások számát, az átlagos és az utolsó futási időt, a hibákat és az utolsó futásokat.
- **Tippek**: a könyvtár oldala minden hiányos ellenőrzésnél elmondja, mi szokott az oka lenni, és hogyan javítható. Ahol egy feladat pótolja (trickplay, fejezetképek, könyvtárszkennelés), ott *Futtatás most* gombbal indítható.
- **Szerverterhelés**: a fejlécben a szerver CPU-használata (az elmúlt percek kis görbéjével) és memóriahasználata; egy feladat ffmpeg / ffprobe folyamatai a saját CPU- és memóriahasználatukat is mutatják.
- A könyvtár oldalán látszik az indexeltség alakulása az elmúlt 30 napban.
- Beállítások: meddig őrizze a statisztikát (alapból 365 nap, 0 esetén mindent megtart), és egy gomb a törlésére.
- API: `GET /IndexJelly/Stats?days=<n>` és `DELETE /IndexJelly/Stats`.

#### Változott
- Új elrendezés a StreamJelly 2 mintájára: tabletta alakú navigáció (*Áttekintés*, *Statisztika*, *Beállítások*). Az áttekintő nagy, fekvő kártyákon mutatja a futó feladatokat a feldolgozott elem háttérképével, alatta a könyvtárcsempéket.
- Egy feladatra kattintva saját oldal nyílik: nagy fejlécben az elem a feladattal, a művelettel, az eltelt idővel és a terheléssel, alatta a szkennelt könyvtárak és minden más, amin a feladat dolgozik.
- Egy könyvtárra kattintva a csempék alatti panel helyett saját oldal nyílik: fejléc az indexeltséggel és a *Könyvtár szkennelése* gombbal, az ellenőrzések kártyái a hiánylistával, tippek, a 30 napos görbe és az elemszámok. A *Vissza* gomb vagy az Esc visszavisz az áttekintőre.
- Az *Újraszámolás* és az *Összes könyvtár szkennelése* a Könyvtárak címsorba került; a *Nemrég feldolgozva* és a *Könyvtári feladatok* lenyitható panelek.
- A beállítások saját oldalra kerültek, minden beállítás alatt magyarázattal.

### [0.5.1] – 2026-11-24
#### Javítva
- Előfordult, hogy egy elem hiányzóként szerepelt valamire (például leírásra), miközben a Jellyfin adatlapja mutatta. A számolás egy könyvtár összes elemét egyetlen adatbázis-lekérdezéssel olvassa be. Ha egy elem ott nem felel meg egy ellenőrzésnek, a plugin most még egyszer megnézi azon a példányon, amelyet a Jellyfin maga ad ki (az adatlap is ezt mutatja), és ha ott megvan, késznek számolja. A szerver naplója jelzi, hány eredményt javított így.
- A hiánylista már nem mutatja azokat az elemeket, amelyek a legutóbbi számolás óta rendbe jöttek: megnyitáskor minden listázott elemet újra ellenőriz a jelenlegi állapota szerint. Hogy hányat hagyott ki, az a lista alatt látszik, és újraszámolás indul, hogy a számok is utolérjék.
- Egy soha be nem fejeződő számolás nem fagyasztja be többé a számokat: 20 perc után (vagy ha az több, az előző számolás idejének tízszerese után) új számolás indulhat, a régi késői eredménye pedig elvész. A 10 másodpercen belül nem válaszoló trickplay-lekérdezést kihagyja.
- Ha egy számolás egy percnél tovább tart, a fejléc kiírja, mióta fut.

### [0.5.0] – 2026-11-22
#### Változott
- Új megjelenés a SeeJelly mintájára, ahogy a StreamJelly 1.8-ban: üvegpanelek lágy elmosással és lekerekített sarkokkal, lassan mozgó lila–cián fényen; a fejlécben az IndexJelly medúza és színátmenetes felirat, az összesítők üvegcsempéken, pill alakú gombok (a nyitott fehér), kapcsolók a beállításokban jelölőnégyzetek helyett, cián kiemelőszín.
- A haladásjelzők és a könyvtár-csempék kis sávjai a márka színátmenetében (lila → rózsaszín → cián → kék), készre zöldek; a futó sávokon fény fut végig.
- A könyvtár-csempék, az ellenőrzés- és elemkártyák rámutatáskor kissé megemelkednek és felcsillannak; a kiválasztott könyvtárat színátmenetes keret jelöli.
- A címkék kitöltöttek, saját színű kerettel; az *N hiányzik* teli színű lesz, amikor a listája nyitva van.
- Telefonon az összesítők egymás mellett vannak, a gombok kisebbek.
- Ha a rendszer csökkentett mozgást kér, az animációk kikapcsolnak.

### [0.4.0] – 2026-11-21
#### Változott
- Könyvtárak: felül egy csempesor, könyvtáranként egy csempe a könyvtár képével, az indexeltségi aránnyal, ellenőrzésenként egy kis sávval és a hiányzók számával; a futó szkennelés is látszik rajta. Egy csempére kattintva alatta megnyílik a könyvtár. A böngésző megjegyzi, melyik könyvtár volt kiválasztva.
- A kiválasztott könyvtár ellenőrzései kártyák rácsban, sorok helyett: ikon, nagy százalék, sáv, számok és *kész* vagy *N hiányzik* címke.
- A hiánylista keretes panelként nyílik a kártyák alatt: az ellenőrzés ikonja és neve, bezárás gomb, poszterek, címek évaddal és résszel, a hozzáadás dátuma és a fájl útvonala.
- Fejléc: IndexJelly logó és ikonok a gombokon.
- Telefonon: soronként két csempe és két kártya, tömörebben.
- Ha egy feladathoz nem tartozik könyvtárelem, nem jelenik meg üres poszter.

### [0.3.0] – 2026-11-10
#### Változott
- Új megjelenés a StreamJelly stílusában: Jellyfin-kék, visszafogott színek, nagy poszterek és háttérképek, chipek és pill-címkék.
- Minden futó feladat egy kártya, mint egy kinyitott StreamJelly-munkamenet. Fent az éppen feldolgozott elem (háttérkép, poszter, kattintható cím, művelet, eltelt idő), alatta a feladat haladása, lent kis kártyákon a párhuzamosan feldolgozott elemek. A könyvtárszkennelés a szkennelt könyvtárakat is felsorolja.
- Könyvtár-kártyák: fent a könyvtár képe és az indexeltség aránya, ellenőrzésenként egy sor *kész* vagy *N hiányzik* címkével (kattintásra lenyílik a lista), lent az elemszámok.
- A hiánylistákban kis poszter látszik, a cím alatt az évad és a rész.
- A könyvtári feladatok és a *Nemrég feldolgozva* lista egy összecsukható panelbe került, a feladatok eredménye színes címke.
- Telefonon tömörebbek az ellenőrzések sorai, és a hiánylistákból kimarad a fájlútvonal.

### [0.2.1] – 2026-11-07
#### Változott
- Indexelés közben az oldal 2 másodpercenként frissül (beállítás: *indexelés közben*), egyébként a megadott gyakorisággal. Az eltelt idők és a „számolva … ezelőtt” sor a böngészőben másodpercenként frissül.
- A könyvtári számok egy indexelési feladat vagy szkennelés befejezése után azonnal újraszámolódnak, futás közben pedig legfeljebb percenként (hosszabb időközzel csak akkor, ha maga a számolás lassú), az eddigi 5 perc helyett.
- Az *Egyéb tevékenység* új neve *Feladaton kívüli munka*, rövid magyarázattal (kézi frissítés, új fájlok valós idejű figyelése, egyéb ffmpeg munka).
- A könyvtár-kártyák csak akkor épülnek újra, ha változtak, így nem villognak minden frissítéskor.

### [0.2.0] – 2026-11-07
#### Új
- Feladat-részletek a Plexhez hasonlóan: minden futó feladat alatt látszik, mely elemeken dolgozik éppen. Mindegyiknél ott a bélyegkép, a kattintható cím (az elem adatlapjára visz), a végzett művelet (mediainfó olvasása, trickplay képek készítése, kép kinyerése, keyframe-ek kinyerése, hangerő mérése…) és az eltelt idő. A szkennelt mappák (pl. egy sorozat) saját haladást is mutatnak.
- *Egyéb tevékenység*: olyan munka, amely nem tartozik futó feladathoz, például egy kézi metaadat-frissítés.
- *Nemrég feldolgozva* lista: az utoljára hozzáadott, frissített, módosított vagy törölt elemek, linkkel.
- API: `activity` a `GET /IndexJelly/Status` válaszban (`refreshing`, `processes`, `recent`).

#### Megjegyzés
- Az éppen feldolgozott elemeket a Jellyfin frissítési és könyvtári eseményeiből, valamint a futó ffmpeg / ffprobe folyamatokból olvassa ki, utóbbiakat fájlútvonal alapján párosítja a könyvtár elemeivel. Az eseményekre a szerver indulásakor iratkozik fel, ezért telepítés után egyszer újra kell indítani a szervert. A folyamatok olvasása csak Linuxon (Dockerben) működik. A lejátszáshoz tartozó átkódolások nem jelennek meg.

### [0.1.0] – 2026-11-07
#### Új
- Első verzió Jellyfin 12.4-hez (.NET 10).
- *IndexJelly* vezérlőpult oldal: futó könyvtárszkennelések és indexelési feladatok élő haladással; könyvtáranként a metaadat-frissítéssel, mediainfóval, elsődleges képpel, leírással, provider azonosítóval, trickplay-jel és fejezetképekkel rendelkező elemek aránya.
- Hiánylisták könyvtáranként és ellenőrzésenként, linkkel az elemekre.
- Gombok: újraszámolás, egy könyvtár szkennelése, összes könyvtár szkennelése, könyvtári feladatok futtatása.
- Háttérben futó számolás állítható gyorsítótár-idővel; a trickplay- és fejezetadatok futásidejű kereséssel, hiba esetén nélkülük is működik.
- `GET /IndexJelly/Status` és `GET /IndexJelly/Missing` JSON végpont (csak rendszergazdának).
- Angol és magyar felület, a Jellyfin megjelenítési nyelve szerint.
- Fordító és kiadó szkriptek, plugin-adattár manifest.
