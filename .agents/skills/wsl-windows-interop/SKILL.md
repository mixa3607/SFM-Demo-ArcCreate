---
name: wsl-windows-interop
description: >-
  Use whenever invoking Windows executables, PowerShell, Unity Editor, Windows
  processes, or touching files under /mnt/<drive> from WSL. Prevents hangs,
  CP866 mojibake, CRLF parsing bugs, UNC cwd failures, and 9P/drvfs slowdowns.
---

# WSL ↔ Windows Interop

Use the repository wrappers instead of calling `powershell.exe`, `cmd.exe`, or
raw `.exe` binaries directly from bash.

## 1. Choose the right wrapper

### PowerShell queries & Windows system tasks → `./tools/win-ps.sh`

Handles `-NoProfile -NonInteractive -InputFormat None`, UTF-8 output encoding,
UTF-16LE `-EncodedCommand` (no quoting bugs), CRLF stripping, and a default 30s
timeout.

```bash
# Single command
./tools/win-ps.sh 'Get-Process Unity -ErrorAction SilentlyContinue | Select-Object Id, ProcessName; exit 0'

# Multi-line script (heredoc avoids bash/PowerShell escaping completely)
./tools/win-ps.sh -t 60 <<'EOF'
Get-ChildItem 'D:\Program Files\Unity\Hub\Editor' | Select-Object -ExpandProperty Name
EOF
```

Notes:
- `Get-Process <name> -ErrorAction SilentlyContinue` still sets `$? = $false`
  (exit code `1`) when no process matches; append `; exit 0` if "not found" is
  not an error.
- Use `-t 0` to disable timeout for long-running commands, or `-t <seconds>` to
  set a custom one (timeout returns exit code `124`).
- Use `-C <dir>` (WSL or Windows path) to set working directory.

### Direct Windows binaries (`Unity.exe`, `git.exe`, game exe) → `./tools/win-exe.sh`

Avoids PowerShell startup overhead and argument-quoting mangling. Automatically
closes stdin (`< /dev/null`), switches to `/mnt/c` when `$PWD` is on WSL ext4
(preventing UNC `\\wsl.localhost\...` cwd failures), strips `\r`, and enforces
a timeout.

```bash
# Unity batchmode build (long timeout)
./tools/win-exe.sh -t 600 -C 'D:\Temp' \
  'D:\Program Files\Unity\Hub\Editor\2022.3.62f3\Editor\Unity.exe' \
  -batchmode -nographics -quit \
  -projectPath 'D:\MyProject' \
  -logFile 'D:\Temp\unity.log'

# Windows git on an NTFS repo
./tools/win-exe.sh git.exe -C 'D:\SomeRepo' status --short
```

Pass `--raw` if the Windows binary emits binary data or you need untouched `\r`.

## 2. Rules

- **Never use `cmd.exe` or `tasklist.exe`.** `cmd.exe` fails on UNC working
  directories and emits localized OEM CP866; `tasklist.exe` emits localized
  CP866 and can hang unpredictably over WSL interop/WMI. Use `./tools/win-ps.sh`
  (`Get-Process`, `Stop-Process`, etc.) instead.
- **Watch out for 9P/drvfs overhead on large `/mnt/<drive>` trees.** Prefer
  Linux tools by default (including Python scripts and small/targeted reads or
  greps). Only switch to Windows tools via `./tools/win-exe.sh` /
  `./tools/win-ps.sh` for heavy tree-wide operations on NTFS (e.g., `git status`
  across thousands of files, bulk unpacking, or builds), where 9P/drvfs can be
  much slower (e.g., Linux `git status` ~30s vs Windows `git.exe` ~0.3s).
- **Convert paths with `wslpath`.** Use `wslpath -w <wsl-path>` when passing
  WSL paths to Windows tools, and `wslpath -u <win-path>` in the reverse
  direction. Always quote paths containing spaces (`Program Files`).
- **Write Windows tool logs to NTFS, then read from WSL.** For long Unity or
  game runs, pass `-logFile 'D:\Temp\...'` and inspect the file from WSL.
