# Gyakorló feladat – Reszponzív heti edzésterv (grid gyakorlás)

Ugyanazok a készségek, mint az órarendnél, csak más téma. A HTML **kész**
(`index.html`), neked a **`style.css`-t kell megírnod** a TODO pontok alapján.
Ha elakadsz / ellenőrizni akarod magad: `MEGOLDAS/` mappa.

## Amit el kell készíteni: heti edzésterv

- **6 nap**: Hétfő – Szombat
- minden nap több **gyakorlat** blokkal

### 1. Mobile-first + Grid
Alapból (mobilon) **1 oszlop** legyen: a napok egymás alatt, a gyakorlatok a
napon belül egymás alatt. Használj **CSS gridet** (`display: grid`).

### 2. Töréspontok
- `@media (min-width: 700px)` → **2 oszlop**
- `@media (min-width: 1100px)` → **3 oszlop**

### 3. Színezés
Minden **gyakorlattípus** kapjon külön színt:
`kardio`, `ero` (erősítés), `nyujtas`, `piheno`.

### 4. Animáció
**Csak a `kardio` típusú** blokkokon legyen animáció (pl. finom lebegés vagy
hover nagyítás).

### 5. Összevont blokkok (span)
Néhány gyakorlat hosszabb (lásd a HTML-ben a `.span2` osztályt). Ezek
`grid-row: span 2`-vel legyenek **magasabbak**. Ehhez a napon belül állítsd be a
`grid-auto-rows`-t is!

### 6. Extra design
- lekerekített sarkok
- árnyék
- egységes térközök (`gap`)

---

## Önellenőrző lista
- [ ] Mobilon 1 oszlop, minden egymás alatt
- [ ] 700px-nél 2 oszlop, 1100px-nél 3 oszlop
- [ ] Minden gyakorlattípusnak más színe van
- [ ] Animáció CSAK a kardio blokkokon
- [ ] A `.span2` blokkok magasabbak
- [ ] Lekerekített sarok + árnyék + egységes gap mindenhol

> Segédlet a parancsokhoz: `../GRID_segedlet.md`
