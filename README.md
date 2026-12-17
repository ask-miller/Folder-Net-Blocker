<p align="center">
  <img src="app.ico" width="72" height="72" alt="Folder Net Blocker Logo" />
</p>

<h1 align="center">Folder Net Blocker · 文件夹网络访问控制器</h1>

<p align="center">
  A lightweight, single-file Windows Firewall utility to batch block folder network access.<br />
  专为 Windows 10 / 11 打造的轻量级单文件防火墙工具，一键隔离文件夹联网。
</p>

<p align="center">
  <a href="https://ask-miller.github.io/Folder-Net-Blocker/">
    <img src="https://img.shields.io/badge/Website-GitHub%20Pages-2563eb?style=for-the-badge" alt="Official Website" />
  </a>
  <a href="https://github.com/ask-miller/Folder-Net-Blocker/releases/latest">
    <img src="https://img.shields.io/badge/Download-v1.3.2.0-16a34a?style=for-the-badge" alt="Download Latest" />
  </a>
  <a href="LICENSE">
    <img src="https://img.shields.io/badge/License-MIT-64748b?style=for-the-badge" alt="MIT License" />
  </a>
  <img src="https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011-0078d4?style=for-the-badge" alt="Windows 10/11" />
</p>

---

## English

### Overview
**Folder Net Blocker** is a portable, open-source single-file utility for Windows 10 / 11. Drag and drop any folder to recursively scan all nested `.exe` files and apply bi-directional (inbound & outbound) Windows Firewall block rules in one click.

<p align="center">
  <img src="preview-en.png" width="600" alt="Folder Net Blocker English Interface" />
</p>

### Key Features
- **Batch & Recursive Blocking**: Automatically scans all subfolders for `.exe` executables and blocks both inbound and outbound network traffic.
- **Collision-Free Naming**: Uses path-based MD5 hashing for firewall rule names so duplicate executable filenames never conflict.
- **Zero Background Footprint**: Writes rules directly into the native Windows Firewall database. Once closed, it consumes **0 bytes of RAM** with no background services or startup entries.
- **8 Built-in Languages**: Simplified Chinese, Traditional Chinese (HK / TW), English, Japanese, Korean, German, and Spanish.
- **Open & Auditable**: Cleanly written in a single C# source file (`NetBlocker.cs`) with zero ads, zero telemetry, and no third-party dependencies.

### Download & Usage
- **Official Website**: [https://ask-miller.github.io/Folder-Net-Blocker/](https://ask-miller.github.io/Folder-Net-Blocker/)
- **Direct Download**: Go to [Releases](https://github.com/ask-miller/Folder-Net-Blocker/releases/latest) and download `Folder-Net-Blocker-v1.3.2.0.zip`.

> **Note on Windows SmartScreen**: Because this is a free, independent open-source tool without a commercial code-signing certificate, Windows may show a SmartScreen prompt on first launch. Click **More info → Run anyway**, or compile it yourself from source.

### Build from Source
1. Keep `NetBlocker.cs`, `app.ico`, and `Build-EXE.bat` in the same folder.
2. Double-click `Build-EXE.bat` to compile using the built-in .NET Framework 4.x C# compiler (`csc.exe`).
3. `FolderNetBlocker.exe` will be generated in the same directory.

---

## 简体中文

### 项目简介
**文件夹网络访问控制器（Folder Net Blocker）** 是一款专为 Windows 10 / 11 打造的纯绿色、开源单文件防火墙工具。只需将目标文件夹拖入窗口，即可自动递归扫描其下所有 `.exe` 程序，一键批量添加双向（入站与出站）断网规则，守护本地隐私安全。

<p align="center">
  <img src="preview-zh.png" width="600" alt="Folder Net Blocker 中文界面" />
</p>

### 核心特性
- **递归扫描，批量隔离**：直接拖入文件夹，自动为所有深层子目录中的 `.exe` 添加双向阻止规则。
- **唯一命名，互不冲突**：采用路径 MD5 唯一命名规则，不同目录下的同名程序不会互相覆盖。
- **用完即走，零后台驻留**：直接写入 Windows 原生防火墙数据库。关闭窗口后进程彻底退出，占用 **0 字节内存**，无常驻服务或开机自启项。
- **内置 8 种界面语言**：简体中文、繁體中文、臺灣正體、English、日本語、한국어、Deutsch、Español。
- **单文件开源可审计**：无广告、无联网代码、无第三方依赖，全部逻辑均包含在 `NetBlocker.cs` 单个源码文件中。

### 下载与使用
- **官方下载页**：[https://ask-miller.github.io/Folder-Net-Blocker/](https://ask-miller.github.io/Folder-Net-Blocker/)
- **Releases 下载**：前往 [Releases](https://github.com/ask-miller/Folder-Net-Blocker/releases/latest) 下载 `Folder-Net-Blocker-v1.3.2.0.zip`。

> **关于 Windows SmartScreen 提示**：由于本项目为个人免费开源软件，未购买商业数字签名证书，首次运行时 Windows 可能会弹出“已保护你的电脑”提醒。点击 **更多信息 → 仍要运行** 即可，也可直接审查源码自行编译。

### 从源码自行编译
1. 确保 `NetBlocker.cs`、`app.ico`、`Build-EXE.bat` 位于同一目录下。
2. 双击运行 `Build-EXE.bat`（自动调用系统自带的 .NET Framework 4.x `csc.exe` 编译器）。
3. 编译完成后，同目录下会生成 `FolderNetBlocker.exe`。

---

## Feedback & Contact · 建议与反馈

If you encounter any issues or have suggestions, feel free to open an [Issue](https://github.com/ask-miller/Folder-Net-Blocker/issues) or email **ask.miller@outlook.com**.

## License · 开源协议

Released under the [MIT License](LICENSE). Copyright © 2026 ASK.MILLER.
