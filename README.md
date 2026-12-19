# SauceDemo - Playwright + C# UI tests

Automatyczne testy UI [SauceDemo](https://www.saucedemo.com) w **C# / .NET 8 / NUnit / Playwright**, zbudowane w oparciu o **Page Object Model**.

## Struktura

```
SauceDemo.Tests/
├── Config/       # konfiguracja (BASE_URL)
├── Components/   # współdzielone fragmenty UI (HeaderComponent)
├── Data/         # dane testowe: Credentials, Products, CheckoutInfo, SortOption
├── Pages/        # Page Objecty (akcje + locatory, bez asercji biznesowych)
└── Tests/        # testy; BaseTest -> AuthenticatedTest -> *Tests
```

## Zasady

- Page Object zwraca **kolejną stronę** po nawigacji (`LoginAsync` -> `InventoryPage`), locatory są prywatne, a publiczne tylko te, na których test robi `Expect`.
- Asercje żyją w testach. Strony mają jedynie guard `ExpectLoadedAsync`.
- Locatory: `GetByTestId` (atrybut `data-test`) i `GetByRole` - zero XPath, zero `Thread.Sleep`; czekanie zapewniają auto-waiting i web-first assertions.
- Każdy test ma własny `BrowserContext` -> izolacja i równoległe uruchamianie (`LevelOfParallelism(4)`).
- Padnięty test zapisuje **trace** (`traces/*.zip`) - otwierasz przez `playwright show-trace`.

## Uruchomienie

```bash
dotnet build
pwsh SauceDemo.Tests/bin/Debug/net8.0/playwright.ps1 install chromium

dotnet test                                      # wszystko
dotnet test --filter "Category=Smoke"            # tylko smoke
dotnet test --filter "Category=Checkout"
BASE_URL=https://inne.srodowisko dotnet test     # inne środowisko

# podgląd przeglądarki
HEADED=1 dotnet test
```

Trace: `pwsh SauceDemo.Tests/bin/Debug/net8.0/playwright.ps1 show-trace <plik.zip>`

## CI

GitHub Actions (`.github/workflows/tests.yml`) buduje, instaluje Chromium, odpala testy i wrzuca wyniki + trace jako artefakty.


## Raport

[![e2e-tests](https://github.com/SzymonKadziela/saucedemo-playwright-csharp/actions/workflows/tests.yml/badge.svg)](https://github.com/SzymonKadziela/saucedemo-playwright-csharp/actions/workflows/tests.yml)

**Raport Allure:** https://szymonkadziela.github.io/saucedemo-playwright-csharp/

## Decyzje i wnioski
- Testy idą sekwencyjnie (LevelOfParallelism(1)), bo publiczne demo gubiło zawartość strony pod równoległym obciążeniem. Na własnym środowisku testowym podniósłbym liczbę workerów.
- Logowanie przez ciasteczko w setupie skraca testy i oddziela je od logowania, które ma własne/osobe testy.
- ExpectLoadedAsync sprawdza zawartość, nie tylko URL, bo SauceDemo zostawia adres chronionej strony nawet wtedy, gdy pokazuje logowanie.
- Pairwise (L9) zamiast 27 kombinacji daje 9 przypadków z pokryciem każdej pary.
- Joby w CI idą po kolei (max-parallel: 1) z tego samego powodu co lokalnie.
