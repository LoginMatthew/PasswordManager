# Password Manager

A single-user password manager for Windows, built with WPF and .NET 8.

## Why I built it

I wanted a simple password manager for my own use, with control over where my data is stored and whether it is encrypted. I also built it as a way to learn and practise C#, WPF, and the MVVM pattern.

This project started in 2024, before I used AI tools for development. I returned to it in 2026 to fix issues, improve the settings save and update flow, and continue developing it. The current application version is **V0.44**.

## Features

- Store a site's name or URL, username, email address, description, and password.
- Save password records locally as JSON or text files.
- Choose whether to encrypt the password data. The application offers symmetric AES and symmetric Rijndael options, or plain-text storage.
- Use a generated encryption key or provide a custom 16-letter key.
- Search saved entries by site.
- Generate passwords and copy saved fields to the clipboard.
- Change the application theme.
- Export and import the settings and password data as an archive.
- Use keyboard shortcuts: `Ctrl+F` to search, `Ctrl+N` to add a site, `Ctrl+R` to reload the password list, and `Esc` to cancel.

## Data and current limitations

The application is designed for one user's data and does not currently include login or registration. Password data is stored in local files. Encryption is optional, so records may also be stored as plain text.

Importing an archive replaces the current password data and settings. Keep a separate backup before importing. Input validation is basic; the add and edit forms do not accept spaces or semicolons in password fields.

## Requirements

- Windows
- .NET 8 SDK
- Visual Studio 2022 with WPF/.NET desktop development support (if building in Visual Studio)

## Build

From the repository root, build the solution with:

```powershell
dotnet build .\PasswordManager\PasswordManager\PasswordManager.sln
```

Alternatively, open `PasswordManager\PasswordManager\PasswordManager.sln` in Visual Studio 2022 and build the solution.

## Planned features

These are ideas for future development and are not available in the current version:

- Add login and registration.
- Support additional storage options, such as MSSQL, MySQL, or XML.
- Add backups to a user-selected location, with an option to schedule them.
- Explore storing data on a server.
- Add automated tests.

## Architecture

The application is organized around the MVVM pattern, with separate presentation, domain, and data projects. It also uses dependency injection, hosting, generics, and reflection to keep parts of the application replaceable and easier to extend.

## Copyright and usage

Copyright (c) 2024 LoginMatthew. All rights reserved.

This repository is published for portfolio and viewing purposes. No license is granted to copy, modify, distribute, or otherwise reuse the project. Public GitHub repositories may still be viewed and forked through GitHub as allowed by GitHub's Terms of Service. Third-party components remain subject to their respective licenses.
