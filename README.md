# Blazor.ShowCase

Soluzione didattica **.NET 10 / Blazor** che mostra le funzionalità specifiche di ciascun render mode Blazor e del modello Blazor Hybrid su .NET MAUI.

Ogni progetto è completamente autonomo e avviabile indipendentemente.

---

## Struttura della soluzione

```
Blazor.ShowCase/
├── Blazor.ShowCase.sln
└── src/
    ├── Shared/
    │   └── ShowCase.Shared/              # Razor Class Library condivisa
    ├── 01-StaticSSR/
    │   └── ShowCase.StaticSSR/           # Static Server-Side Rendering
    ├── 02-InteractiveServer/
    │   └── ShowCase.InteractiveServer/   # Interactive Server (SignalR)
    ├── 03-InteractiveWebAssembly/
    │   └── ShowCase.WASM/
    │       ├── ShowCase.WASM/            # Host WASM
    │       └── ShowCase.WASM.Client/     # Componenti eseguiti nel browser
    ├── 04-InteractiveAuto/
    │   └── ShowCase.Auto/
    │       ├── ShowCase.Auto/            # Host Auto
    │       └── ShowCase.Auto.Client/     # Componenti Server→WASM
    └── 05-MauiBlazorHybrid/
        └── ShowCase.MauiBlazor/          # App nativa MAUI con BlazorWebView
            ├── Components/               # Pagine Razor (identiche al web)
            ├── Services/                 # Implementazioni con MAUI Essentials
            ├── Platforms/                # Codice specifico per Android/iOS/macOS/Windows
            └── wwwroot/                  # HTML + CSS serviti da BlazorWebView
```

---

## Prerequisiti

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Un IDE: [Visual Studio 2027](https://visualstudio.microsoft.com/) (v17.8+), [VS Code](https://code.visualstudio.com/) con C# Dev Kit, o [JetBrains Rider](https://www.jetbrains.com/rider/)
- **Solo per il progetto MAUI (05):** workload .NET MAUI

```bash
# Installa il workload MAUI (richiede permessi amministratore)
sudo dotnet workload install maui
```

---

## Come avviare i progetti

Ogni progetto gira su una porta dedicata. Aprire un terminale nella root della soluzione:

```bash
# 01 — Static SSR  →  https://localhost:7295
dotnet run --project src/01-StaticSSR/ShowCase.StaticSSR/ShowCase.StaticSSR.csproj

# 02 — Interactive Server  →  https://localhost:7XXX
dotnet run --project src/02-InteractiveServer/ShowCase.InteractiveServer/ShowCase.InteractiveServer.csproj

# 03 — Interactive WebAssembly  →  https://localhost:7XXX
dotnet run --project src/03-InteractiveWebAssembly/ShowCase.WASM/ShowCase.WASM/ShowCase.WASM.csproj

# 04 — Interactive Auto  →  https://localhost:7XXX
dotnet run --project src/04-InteractiveAuto/ShowCase.Auto/ShowCase.Auto/ShowCase.Auto.csproj

# 05 — MAUI Blazor Hybrid (richiede workload MAUI installato)
# macOS → avvia come Mac Catalyst
dotnet build src/05-MauiBlazorHybrid/ShowCase.MauiBlazor/ShowCase.MauiBlazor.csproj \
  -f net9.0-maccatalyst && \
open -a "ShowCase.MauiBlazor" ./src/05-MauiBlazorHybrid/ShowCase.MauiBlazor/bin/Debug/net9.0-maccatalyst/

# Android (con emulatore o dispositivo connesso)
dotnet build src/05-MauiBlazorHybrid/ShowCase.MauiBlazor/ShowCase.MauiBlazor.csproj \
  -f net9.0-android -t:Run
```

> Per MAUI si consiglia l'avvio tramite **Visual Studio 2026** o **Rider** che gestiscono
> automaticamente la selezione del target (simulatore iOS, emulatore Android, ecc.).

> Le porte esatte sono visibili in `Properties/launchSettings.json` di ciascun progetto.  
> In Visual Studio / Rider è possibile avviare più progetti contemporaneamente impostando più *Startup Projects*.

---

## I 4 Render Mode a confronto

| | Static SSR | Interactive Server | Interactive WebAssembly | Interactive Auto |
|---|:---:|:---:|:---:|:---:|
| **Directive** | *(nessuna)* | `@rendermode InteractiveServer` | `@rendermode InteractiveWebAssembly` | `@rendermode InteractiveAuto` |
| **C# gira su** | Server (solo durante la request) | Server (circuito SignalR) | Browser (WASM) | Server→Browser |
| **WebSocket** | No | Sì (SignalR) | No | Solo inizialmente |
| **Interattività** | No (`@onclick` non funziona) | Sì | Sì | Sì |
| **Primo caricamento** | Velocissimo | Veloce | Lento (download runtime) | Veloce |
| **Offline** | No | No | Sì (PWA) | Parziale |
| **Accesso `HttpContext`** | Sì | No (dopo prerendering) | No | No |
| **Latenza interazioni** | — | ~50–150 ms (rete) | ~0 ms (locale) | Dipende dalla fase |
| **Stato utente** | Nessuno | Per circuito (tab) | Client-side | Dipende dalla fase |

---

## Contenuto delle demo

### 01 — Static SSR (`ShowCase.StaticSSR`)

| Pagina | Funzionalità |
|---|---|
| `/streaming-rendering` | `[StreamRendering]` — HTML inviato progressivamente via chunked transfer |
| `/form-handling` | `EditForm` + `[SupplyParameterFromForm]` + antiforgery automatico |
| `/route-parameters/{Id:int}/{Name?}` | Route constraints, parametri opzionali, catch-all |
| `/http-context` | Accesso a `IHttpContextAccessor`, header, query string, IP |
| `/enhanced-navigation` | Blazor enhanced navigation (SPA-like senza WebSocket) |

> **Vincolo chiave:** gli event handler (`@onclick`, `@oninput`, ecc.) non funzionano. Nessun circuito attivo.

---

### 02 — Interactive Server (`ShowCase.InteractiveServer`)

| Pagina | Funzionalità |
|---|---|
| `/stateful-counter` | Stato Scoped persistente per circuito; auto-increment con `System.Threading.Timer` |
| `/live-search` | `@oninput` con debounce via `CancellationTokenSource` |
| `/js-interop` | `IJSRuntime.InvokeAsync`, `InvokeVoidAsync`, `ElementReference`, `DotNetObjectReference` |
| `/dependency-injection` | Lifetime Scoped / Singleton / Transient a confronto |
| `/error-boundary` | `<ErrorBoundary>` con `ErrorContent` e `boundary.Recover()` |
| `/circuit-events` | `CircuitHandler`: `OnCircuitOpened`, `OnConnectionUp/Down`, `OnCircuitClosed` |

> **Vincolo chiave:** ogni interazione passa per WebSocket → latenza di rete. Non funziona offline.

---

### 03 — Interactive WebAssembly (`ShowCase.WASM`)

Le pagine interattive si trovano nel progetto **`ShowCase.WASM.Client`** (eseguite nel browser).

| Pagina | Funzionalità |
|---|---|
| `/wasm-counter` | Stato puro client-side; `@bind` e `@bind:event="oninput"` |
| `/local-storage` | `localStorage` / `sessionStorage` via `IJSRuntime` |
| `/browser-apis` | Geolocation, Clipboard API, `navigator.*` — con demo di `OnAfterRenderAsync` vs prerendering |
| `/js-interop-wasm` | `[JSInvokable]` per chiamate JS→.NET; benchmark latenza interop |
| `/client-validation` | `DataAnnotations` eseguita nel browser, zero round-trip |

> **Vincolo chiave:** payload iniziale pesante (download runtime WASM ~10 MB al primo accesso).  
> **Regola importante:** le chiamate `IJSRuntime` vanno in `OnAfterRenderAsync(firstRender)`, mai in `OnInitializedAsync` (che viene eseguito anche durante il prerendering SSR sul server).

---

### 04 — Interactive Auto (`ShowCase.Auto`)

Le pagine interattive si trovano nel progetto **`ShowCase.Auto.Client`**.

| Pagina | Funzionalità |
|---|---|
| `/auto-mode-demo` | Rilevamento runtime della modalità corrente (Server vs WASM) via `OperatingSystem.IsBrowser()` |
| `/persistent-state` | `PersistentComponentState`: trasferisce dati dal prerendering SSR al componente WASM senza secondo fetch |
| `/hybrid-rendering` | Componenti Static SSR e Auto nella stessa pagina; regole del rendering ibrido |

> **Come funziona:** prima visita → Interactive Server (immediato); download WASM in background → visite successive → WebAssembly (nessun WebSocket).  
> **Vincolo chiave:** i servizi devono essere registrati sia nel `Program.cs` del host sia in quello del client.

---

### 05 — MAUI Blazor Hybrid (`ShowCase.MauiBlazor`)

> **Nota:** richiede `sudo dotnet workload install maui` prima di compilare.

Blazor Hybrid **non è un render mode web** — è un modello di hosting completamente diverso.
I componenti Razor girano in-process nell'app nativa, all'interno di un controllo `BlazorWebView`.

| Pagina | Funzionalità |
|---|---|
| `/device-info` | `IDeviceInfo`, `IDeviceDisplay`, `IBattery` — info native senza JS |
| `/connectivity` | `IConnectivity` con eventi live `ConnectivityChanged` dal sistema operativo |
| `/geolocation` | `IGeolocation` — GPS nativo con permessi OS, senza browser API |
| `/file-system` | `IFileSystem` — lettura/scrittura sandbox cross-platform + bundle assets |
| `/preferences` | `IPreferences` — NSUserDefaults (iOS) / SharedPreferences (Android) / Registry (Windows) |
| `/hybrid-vs-web` | Tabella comparativa Hybrid vs tutti i render mode web + diagramma architetturale |

**Differenze chiave rispetto ai render mode web:**

| | Web (qualsiasi render mode) | MAUI Blazor Hybrid |
|---|---|---|
| Distribuzione | Web server / CDN | App Store / sideload |
| API native | Solo via JS Interop | DI diretta (`IGeolocation`, ecc.) |
| Offline | Dipende dal render mode | Sempre offline-first |
| Browser richiesto | Sì | No (usa WebView nativa) |
| Aggiornamenti | Deploy immediato | Richiede publish su store |

---

## Progetto Shared (`ShowCase.Shared`)

Razor Class Library che contiene elementi riusabili tra tutti i progetti:

| Elemento | Descrizione |
|---|---|
| `Models/WeatherForecast` | Record con Date, TemperatureC/F, Summary |
| `Models/TodoItem` | Id, Title, IsCompleted, CreatedAt |
| `Models/Product` | Id, Name, Price, Category |
| `Services/IWeatherService` | `GetForecastsAsync(int count)` |
| `Services/ITodoService` | CRUD operations |
| `Services/IProductService` | `GetProductsAsync(string? category)` |
| `Components/ShowCaseCard` | Card wrapper con titolo, badge e body |
| `Components/RenderModeDetector` | Badge che indica la modalità corrente (Server / WASM) |
| `wwwroot/showcase-shared.css` | Stili condivisi (card, badge, layout) |

---

## Note tecniche

### JS Interop e prerendering

```csharp
// ❌ SBAGLIATO — OnInitializedAsync gira anche durante il prerendering SSR
protected override async Task OnInitializedAsync()
{
    var result = await JS.InvokeAsync<string>("eval", "navigator.userAgent");
    // → InvalidOperationException durante il prerendering
}

// ✅ CORRETTO — OnAfterRenderAsync gira solo nel browser, mai sul server
protected override async Task OnAfterRenderAsync(bool firstRender)
{
    if (!firstRender) return;
    var result = await JS.InvokeAsync<string>("eval", "navigator.userAgent");
    StateHasChanged();
}

// ✅ ALTERNATIVA — disabilita il prerendering per quel componente
@rendermode new InteractiveWebAssemblyRenderMode(prerender: false)
```

### Scoped lifetime in Interactive Server

```csharp
// In Interactive Server, Scoped ≠ per request HTTP
// Scoped = per circuito SignalR (per tab del browser)
builder.Services.AddScoped<MyState>();   // un'istanza per tab
builder.Services.AddSingleton<ICache>(); // una per tutta l'app (thread-safe!)
builder.Services.AddTransient<IFoo>();   // nuova a ogni injection
```

### Servizi in modalità Auto

```csharp
// Program.cs del HOST (server):
builder.Services.AddScoped<IMyService, ServerMyService>();

// Program.cs del CLIENT (WASM):
builder.Services.AddScoped<IMyService, ClientMyService>();

// I due servizi possono avere implementazioni diverse
// (es. ClientMyService usa HttpClient, ServerMyService usa DbContext)
```

---

## Licenza

MIT
