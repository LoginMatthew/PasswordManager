# Password Manager

A single-user password manager for Windows, built with WPF and .NET 8. I started the project in 2024 to practise C#, WPF and MVVM. **V0.45** adds SQLite, optional startup protection and support for six interface languages.

## Important / Fontos / Wichtig / 重要 / Importante / Important

- **English** — Use this portfolio project at your own risk. Test it with dummy data. Do not store real passwords. The interface was translated into several languages with the help of an external translation tool. Translations may contain errors.
- **Magyar** — A portfólióprojektet csak saját felelősségedre használd. Próbáld ki tesztadatokkal, és ne tárolj benne valódi jelszavakat. A kezelőfelület több nyelvi változata külső fordítóprogram segítségével készült. A fordítások hibákat tartalmazhatnak.
- **Deutsch** — Die Nutzung dieses Portfolioprojekts erfolgt auf eigene Gefahr. Verwende zum Testen nur Beispieldaten. Speichere keine echten Passwörter. Die Benutzeroberfläche wurde mithilfe eines externen Übersetzungsprogramms in mehrere Sprachen übersetzt. Die Übersetzungen können Fehler enthalten.
- **日本語** — このポートフォリオ用のアプリは、自己責任でご利用ください。テストにはダミーデータを使用し、実際のパスワードは保存しないでください。画面の表示文言は外部の翻訳ツールを使って複数の言語に翻訳したため、誤訳が含まれる場合があります。
- **Español** — Usa este proyecto de portafolio bajo tu propia responsabilidad. Utiliza datos ficticios para las pruebas y no guardes contraseñas reales. La interfaz se tradujo a varios idiomas con ayuda de una herramienta de traducción externa. Las traducciones pueden contener errores.
- **Français** — Vous utilisez ce projet de portfolio à vos risques et périls. Faites vos essais avec des données fictives et ne stockez aucun mot de passe réel. L’interface a été traduite en plusieurs langues à l’aide d’un outil de traduction externe. Les traductions peuvent contenir des erreurs.

## Features

- Store, search, edit and delete entries with a site, email, username, password and description.
- Choose **JSON**, **TXT** or **SQLite** in Settings. Applying a format change migrates the active records and preserves their identifiers and creation dates.
- Enable a **master password** in Settings. On the next launch, the password is required to unlock the application. With no master password configured, click **Start**.
- Choose **English**, **Magyar**, **Deutsch**, **日本語**, **Español** or **Français** in Settings and click **Apply**. The application switches language immediately and remembers the selection.
- Generate passwords, copy saved fields, change the theme and export or restore ZIP backups.
- The home screen tiles resize with the window. The home screen and navigation menu share outline icons, and the Passwords toolbar uses matching icons for **New entry**, **Find entries** and **Reload**.
- The redesigned startup screen shows the password field only when the vault is protected.
- Choose **Dark** under **Settings → Theme** and apply it. The selected theme also applies to the startup screen after reopening.
- Open **Help** on the Passwords or Settings page for a short guide. Settings highlights a mismatch as you enter or confirm a new master password.
- Open **Project on GitHub** on the About page to find the source code and issues.
- Use **Ctrl+F** to search, **Ctrl+N** to add an entry, **Ctrl+R** to reload and **Esc** to cancel.

## Screenshots

### Vault unlock

![Master password unlock screen showing an incorrect-password message](docs/screenshots/vault-unlock.png)

### Passwords

![Password list with masked passwords and the New entry dialog](docs/screenshots/passwords.png)

### Settings

![Settings for storage format, theme, language and master password protection](docs/screenshots/settings.png)

## Using V0.45 with an existing profile

1. Keep a backup of your V0.44 profile and extract V0.45 into a writable directory.
2. To transfer the profile manually, copy the old `Setting` and `Pwd Files` folders into the extracted folder before launching. If the old profile uses a custom data path, update that path in the copied settings first. To restore from a V0.44 ZIP instead, launch the app and open **Settings → Backup and restore**.
3. To migrate, select the new storage format and click **Apply**. To enable protection, tick **Require a master password at startup** and enter and confirm a password of at least 8 characters. Enter the same password in both fields.
4. For a protected ZIP, enter the master password that was in effect when it was exported. The app checks the backup before activating it. A protected profile accepts only protected backups. Reopen the application after a successful restore.

## Architecture

| Project | Responsibility |
| --- | --- |
| `PasswordManager` | WPF views, view models, navigation, commands and localization |
| `PasswordManager.Domain` | Models and data-access contracts |
| `PasswordManager.Data` | Legacy JSON/TXT compatibility, SQLite CRUD and transactions, vault migration, encryption, and ZIP processing |
| `PasswordManager.Tests` | xUnit tests for vault authentication, storage and ZIP restores |

The startup screen loads the settings before enabling the Start or Unlock action. The data layer requires an unlocked session for protected storage. It uses PBKDF2-HMAC-SHA256 with a per-profile random salt to derive an AES-256-GCM key. The SQLite adapter stores each encrypted record as a BLOB, with its ID outside the ciphertext. Protected JSON and TXT store an encrypted document. Settings store the salt, iteration count and an authenticated verification value. The key stays in memory during the session and the master password cannot be recovered from the app.

A migration writes the new vault before updating the active configuration, then removes the previous active file. When moving from SQLite to JSON or TXT, it clears the old database after the new configuration is saved and then removes the empty file when possible. Existing backup archives and files outside the migration are unaffected. ZIP restore keeps the previous data file for recovery. The legacy encryption options retain compatibility with V0.44 and store their separate encryption key with the profile. Use the master password for cryptographic protection at rest.

## Build

This project targets .NET 8 for local development on Windows. [Microsoft support for .NET 8](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) ended on November 10, 2026. Upgrade to a supported .NET version before using the application in production.

Build the solution on Windows with the .NET 8 SDK.

```powershell
dotnet build .\PasswordManager\PasswordManager\PasswordManager.sln
```

Publish a self-contained Windows x64 build with the following command.

```powershell
dotnet publish .\PasswordManager\PasswordManager\PasswordManager.csproj -c Release -r win-x64 --self-contained true
```

Framework-dependent builds require the **.NET 8 Desktop Runtime for Windows (x64)**.

## Tests

Run the tests from the repository root.

```powershell
dotnet test .\PasswordManager\PasswordManager\PasswordManager.sln
```

The xUnit tests use isolated data and exercise vault authentication, storage operations and plain and protected ZIP restores for JSON, TXT and SQLite.

## Possible next improvements


- Lock an open vault after inactivity and clear copied passwords from the clipboard after a short delay.
- Add integration tests for storage migrations and interrupted saves.
- Add a recovery screen for missing or damaged data files and a preview of archive metadata before import.

## Credits

The application icon was generated with AI.

## Copyright and usage

Copyright (c) 2024-2026 LoginMatthew. All rights reserved.

This repository is published for portfolio and viewing purposes. This notice grants no additional license to copy, modify, distribute, or otherwise reuse LoginMatthew's original work.

Rights under applicable law and [GitHub's Terms of Service](https://docs.github.com/en/site-policy/github-terms/github-terms-of-service#5-license-grant-to-other-users), including viewing and forking public repositories on GitHub, remain unaffected. Third-party components and assets remain subject to their respective licenses.
