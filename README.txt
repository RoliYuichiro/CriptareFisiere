CRIPTARE FISIERE — C# Windows Forms / .NET Framework 4.8

1. Extrage arhiva ZIP integral.
2. Deschide CriptareFisiere.sln in Visual Studio 2022 (Windows).
3. Este necesara componenta .NET desktop development si .NET Framework 4.8 targeting pack.
4. Apasa F5 sau Ctrl+F5 pentru rulare. Nu sunt necesare pachete NuGet.

TEST RAPID
- Input File: exemplu.txt; Output File: exemplu.enc (alta cale decat input).
- Alege AES, CBC si PKCS7. Cheia si IV sunt generate la pornire.
- Apasa Encrypt. Copiaza si pastreaza cheia si IV pentru decriptare.
- Input File: exemplu.enc; Output File: exemplu_decriptat.txt.
- Lasa neschimbate algoritmul, modul, padding, Key si IV. Apasa Decrypt.
- Compara fisierele exemplu.txt si exemplu_decriptat.txt.

OBSERVATII
- Valorile Key si IV sunt octeti zecimali 0-255 separati prin spatii (se accepta si virgule).
- La schimbarea algoritmului, genereaza o cheie si un IV compatibile pentru o criptare noua.
  Pentru decriptare nu genera valori noi: foloseste-le pe cele de la criptare.
- DES: 8 octeti cheie, 8 IV; TripleDES: 16/24 cheie, 8 IV;
  AES/Rijndael: 16/24/32 cheie, 16 IV (bloc implicit 128 biti);
  RC2: lungimea cheii este limitata de furnizorul .NET, IV 8 octeti.
- ECB nu foloseste IV. CBC este alegerea implicita. CFB foloseste feedback de 8 biti,
  daca furnizorul il accepta. OFB si CTS sunt afisate, dar nu sunt implementate aici.
  Alte combinatii neacceptate afiseaza eroarea furnizorului.
- None necesita o lungime compatibila cu dimensiunea blocului de transformare.
- Zeros poate lasa octeti zero la decriptare; lungimea initiala nu este stocata.
- Fisierul rezultat contine doar textul cifrat, fara metadate si fara autentificare.
  Cheia, IV, algoritmul, modul si padding trebuie pastrate separat.
- Aplicatia este educationala, nu pentru protectia datelor sensibile. DES, TripleDES,
  RC2 si ECB sunt optiuni istorice; pentru aplicatii reale se foloseste criptare autentificata.
- Nu reutiliza acelasi IV la criptari noi; genereaza valori noi si pastreaza-le in siguranta.
- Codul nu a putut fi compilat sau rulat in mediul Linux de generare.

FISIERE SURSA
Program.cs — punct de intrare.
MainForm.cs — evenimente, validari, interactiunea cu utilizatorul.
MainForm.Designer.cs — interfata Windows Forms.
FileCrypto.cs — algoritmi, chei si CryptoStream.
