# QR Koda Veidotājs — C# Console Aplikācija

Vienkārša C# konsoles programma, kas ģenerē QR kodus, izmantojot
[qrserver.com API](https://goqr.me/api/).

## Prasības

- .NET 8 SDK vai jaunāks ([lejupielādēt](https://dotnet.microsoft.com/download))
- Interneta savienojums

### .NET instalācija

Ja vēl nav instalēts .NET:

- **Visual Studio**: lejupielāde ietver .NET SDK
- **VSCode**: lejupielādējiet no https://dotnet.microsoft.com/download

## Palaišana

### Visual Studio

1. Atveriet `QrCodeGenerator.csproj` failā Visual Studio
2. Nospiediet `Ctrl+F5` vai atlasiet **Debug → Start Without Debugging**
3. Programma atvērs konsoli

### Visual Studio Code

```bash
cd csharp-console
dotnet run
```

### Komandrinda (.NET CLI)

```bash
cd csharp-console
dotnet run
```

## Lietošana

1. Ievadiet tekstu, URL vai citu informāciju
2. Izvēlieties vēlamo izmēru
3. Programma lejupielādē QR attēlu un saglabā to failā (piemēram, `qr-code-20250701-134500.png`)

## Izmērs opcijas

- 150x150
- 250x250 (noklusējums)
- 350x350
- 500x500
