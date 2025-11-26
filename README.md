# deepl-translator

A WPF desktop application for Windows that leverages the DeepL API for high-quality text and document translation, integrated with Microsoft Single Sign-On (SSO) for user authentication.

<img width="784" height="540" alt="image" src="https://github.com/user-attachments/assets/341e1de3-f553-46ef-81b5-b84c2bd0456c" />


## Features

*   **Dual Translation Modes**:
    *   **Text Translation**: A side-by-side interface for translating snippets of text in real-time.
    *   **File Translation**: Supports batch translation of various document formats, including `.docx`, `.pptx`, `.xlsx`, `.pdf`, `.html`, `.txt`, and more.
*   **Secure Authentication**: Utilizes Microsoft Identity (SSO) to secure access to the application's features. The app supports silent login for a seamless user experience on subsequent launches.
*   **DeepL API Integration**: Connects to the DeepL API to provide accurate and nuanced translations. A personal API key is required.
*   **Language Support**: Includes comprehensive dropdowns for selecting source and target languages. The source language can also be automatically detected.
*   **User-Friendly Interface**: A clean, tabbed layout separates text and file translation workflows. A status bar provides feedback on login status and translation progress.
*   **Configuration**: A simple settings window allows you to securely save your DeepL API key.

## Prerequisites

*   Windows Operating System
*   [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
*   A DeepL API Key (Free or Pro subscription). You can get one from the [DeepL website](https://www.deepl.com/pro-api).
*   A Microsoft Account for authentication.

## Getting Started

### 1. Configure the API Key

Before you can translate, you need to set up your DeepL API key.

1.  Launch the application. The translation features will be disabled initially.
2.  From the top menu, click **Ustawienia** (Settings).
3.  In the settings window, paste your DeepL API key into the text box.
4.  Click **Zapisz** (Save).

### 2. Log In

1.  From the top menu, click **Zaloguj** (Login).
2.  A Microsoft login window will appear. Sign in with your account credentials.
3.  Upon successful authentication, the main application window will become active, and the status bar will display your username. The application will attempt to log you in automatically on future runs.

### 3. How to Use

#### Text Translation

1.  Navigate to the **Tłumaczenie tekstu** (Text Translation) tab.
2.  Select your desired source and target languages from the dropdown menus. You can leave the source language as "Wykryj język" (Detect language).
3.  Type or paste the text you want to translate into the left-hand text box.
4.  Click the **Tłumacz** (Translate) button.
5.  The translated text will appear in the right-hand text box.

#### File Translation

1.  Navigate to the **Tłumaczenie plików** (File Translation) tab.
2.  Select your desired source and target languages.
3.  Click **Wybierz pliki** (Select Files) to open a file dialog and select one or more supported documents. The names of the chosen files will appear in the text box.
4.  Click the **Tłumacz** (Translate) button to start the process. The progress and results for each file will be displayed in the results area.
5.  Once the translation is complete, a "Tłumaczenie zakończone" (Translation finished) message will appear.
6.  Click **Zapisz pliki** (Save Files). A "Save As" dialog will appear for each translated file, allowing you to save them to your preferred location.

## Core Dependencies

This project is built using .NET 8 and relies on the following key packages:

*   [DeepL.net](https://www.nuget.org/packages/DeepL.net/): The official .NET client for the DeepL API.
*   [Microsoft.Identity.Client](https://www.nuget.org/packages/Microsoft.Identity.Client/): The Microsoft Authentication Library (MSAL) for .NET, used to handle SSO.
