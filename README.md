# QR Koda Veidotājs

Vienkārša web lietotne, kas ģenerē QR kodus, izmantojot ārēju API
([api.qrserver.com](https://goqr.me/api/)) — nav nepieciešamas nekādas
QR koda ģenerēšanas bibliotēkas, viss darbs notiek uz servera puses.

## Lietošana

1. Atveriet `index.html` pārlūkprogrammā (vai palaidiet lokālu serveri,
   piemēram, `python3 -m http.server`).
2. Ievadiet tekstu, URL vai citu informāciju, ko vēlaties kodēt.
3. Izvēlieties izmēru un nospiediet **"Ģenerēt QR kodu"**.
4. Ģenerētais QR kods parādās uzreiz, un to var lejupielādēt.

## Struktūra

- `index.html` — lapas struktūra
- `css/style.css` — noformējums
- `js/app.js` — loģika, kas veido pieprasījumu uz QR ģenerēšanas API un
  parāda rezultātu vai kļūdu
