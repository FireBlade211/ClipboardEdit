# ![ClipboardEdit Logo](src/ClipboardEdit/Bitmaps/logo.png) ClipboardEdit
![Download count](https://img.shields.io/github/downloads/FireBlade211/ClipboardEdit/latest/total?sort=date&style=flat&label=Downloads%20(latest)) ![Download count](https://img.shields.io/github/downloads/FireBlade211/ClipboardEdit/total?sort=date&style=flat&color=red&label=Downloads%20(total)) ![Version](https://img.shields.io/github/v/release/FireBlade211/ClipboardEdit?label=Version)

A utility that allows you to view and edit the Windows clipboard.

## Building
1. Clone the repository.
```pwsh
git clone https://github.com/FireBlade211/ClipboardEdit.git
```

2. Open the directory where the repository was cloned.
```cmd
start ClipboardEdit
```

3. Open the <code>src/ClipboardEdit.slnx</code> file in <B>Visual Studio 2026</B>.
4. Click <B>Build</B> -> <B>Build Solution</B>.

## Dependencies and Requirements
- **Windows 7** or later
- **.NET Framework** 4.7.2 ([Download](https://dotnet.microsoft.com/download/dotnet-framework/net472))

## Installation
Go to the [Releases](https://github.com/FireBlade211/ClipboardEdit/releases) page, download the latest ZIP file, extract it, and run `ClipboardEdit.exe`.

### Install through WinGet
![WinGet](https://img.shields.io/winget/v/FireBlade.ClipboardEdit?label=WinGet)

> [!NOTE]
> v1.1 is not coming to WinGet because [i have no idea how to fix this](https://github.com/microsoft/winget-pkgs/pull/497882)

You can now install **ClipboardEdit** through **WinGet**! To install through **WinGet**:

```pwsh
winget install FireBlade.ClipboardEdit
```

## Help
For more info, see the help file by clicking **Help** -> **Help Contents** in ClipboardEdit.

## Snapshot Format
**ClipboardEdit** uses a custom file format, **.CSNAP**, to store clipboard snapshots. These clipboard snapshots store information about the formats in the clipboard in binary format. You can view more info in the [help file](#help), but for your convenience, if you want to inspect these files in a hex editor, an **ImHex** pattern is provided [here](misc/csnap.hexpat).

However note that this pattern won't help you for **.CSNAPZ** files. **.CSNAPZ** files are identical to their regular **.CSNAP** counterparts, but their full content is **GZIP**-compressed.
