# EMA-NET-11 — EmailManagmentAttachment en .NET 11

Migración del proyecto de consola **EmailManagmentAttachment** (originalmente
.NET Framework 4.6.1 con formato de proyecto antigo `packages.config`) al
formato de proyecto SDK moderno con **TargetFramework `net11.0`**.

## Funcionalidad

La aplicación descarga y organiza los archivos adjuntos de correos electrónicos
provenientes de dos fuentes:

1. **Outlook / Hotmail (IMAP)** — mediante `MailKit` (`ImapClient`), recorre las
   carpetas personales y extrae los adjuntos (incluidos los `.msg` anidados).
2. **Gmail (API de Google)** — mediante `Google.Apis.Gmail.v1`, autentica con
   OAuth 2.0, lista los mensajes con `has:attachment` y descarga cada adjunto.

Los adjuntos se guardan temporalmente y luego `AttachController` los reubica en
`Documentos/emailmanagmentattachment/iblanquelhotmailcom/dist/<extension>/`
renombrándolos con el marca de tiempo actual en milisegundos.

## Estructura

```
EMA-NET-11/
├── global.json                        # Fija el SDK de .NET (11.0.101, rollForward latestFeature)
├── EmailManagmentAttachment.sln       # Solución de Visual Studio / dotnet CLI
├── .gitignore
├── Readme.md
└── EmailManagmentAttachment/
    ├── EmailManagmentAttachment.csproj  # Proyecto SDK, net11.0
    ├── Program.cs                        # Punto de entrada (Main asíncrono)
    ├── config/
    │   └── client_secret.example.json    # Plantilla del cliente OAuth 2.0 de Google
    └── Controllers/
        ├── IAttach.cs                    # Contrato para guardar/mover adjuntos
        ├── AttachController.cs           # Implementación: crea carpetas y mueve adjuntos
        ├── IGmail.cs                     # Contrato del cliente Gmail
        ├── GmailController.cs            # Listado de mensajes y descarga de adjuntos (Gmail API)
        └── OutlookController.cs          # Lectura IMAP con MailKit y extracción de adjuntos
```

## Requisitos

- [.NET SDK 11](https://dotnet.microsoft.com/download) (o superior con `rollForward`).
- Credenciales OAuth 2.0 de Google (API de Gmail habilitada) para el flujo de Gmail.
- Servidor IMAP y credenciales para el flujo de Outlook (ver `OutlookController.Read`).

## Configuración

1. Copie la plantilla OAuth y colóquela como `EmailManagmentAttachment/config/client_secret.json`
   (descargado desde la consola de Google Cloud):
   ```
   cp EmailManagmentAttachment/config/client_secret.example.json EmailManagmentAttachment/config/client_secret.json
   ```
   > El archivo real `client_secret.json` y la carpeta `.credentials/` están
   > excluidos por el `.gitignore`; nunca se versionan secretos.
2. En `Controllers/OutlookController.cs`, active la conexión IMAP real
   (`client.Connect(...)` / `client.Authenticate(...)`) con sus credenciales.

## Compilación y ejecución

```bash
cd EMA-NET-11
dotnet restore
dotnet build -c Release
dotnet run --project EmailManagmentAttachment
```

## Cambios realizados durante la migración

| Aspecto | Antes (.NET Framework 4.6.1) | Ahora (.NET 11) |
|---|---|---|
| Formato del proyecto | `csproj` antiguo con `packages.config` y referencias `HintPath` | Proyecto SDK con `PackageReference` |
| Framework | `v4.6.1` | `net11.0` |
| MailKit / MimeKit | 2.0.1 | 4.18.2 (MimeKit se incluye como dependencia) |
| Google APIs | 1.32.1 / Gmail 1.32.1.1104 | Google.Apis.Auth 1.79.0 / Google.Apis.Gmail.v1 1.79.0.4352 |
| `Main` | Síncrono con `.Result` (riesgo de deadlock) | `static async Task Main` con `await` en `AuthorizeAsync` |
| Rutas | Concatenación con `\` (Windows-only) | `Path.Combine` (multiplataforma) |
| Código muerto | `throw new Exception("")` después de `Read()` que abortaba el flujo de Gmail | Eliminado; ahora se ejecutan ambos flujos (Outlook y Gmail) |
| Campos sin uso | `indice` en `OutlookController` | Eliminados |
| Comentarios rotos | Cadenas con comillas mal cerradas en `OutlookController` | Comentarios saneados |

### Dependencias eliminadas

`AutoMapper`, `EntityFramework` y `Newtonsoft.Json` estaban referenciadas pero
no se usaban en el código: no se migraron.

### Notas de comportamiento

- La aplicación **no incluye credenciales**; el flujo de Gmail falla hasta que se
  proporcione `config/client_secret.json` y el flujo IMAP requiera configurar el
  servidor/credenciales en `OutlookController`.
- `OutlookController` conserva la validación de certificados deshabilitada
  (`ServerCertificateValidationCallback = true`) que existía en el original, solo
  apta para pruebas; en producción debe eliminarse.
- El comportamiento de negocio (rutas de destino, nombres de archivo basados en
  timestamp, carpetas excluidas `.before attachs` / `.before heart`) se conserva
  intacto del proyecto original.