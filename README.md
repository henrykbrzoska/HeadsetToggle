# HeadsetToggle

A Windows 11 tray icon that switches Bluetooth headphones with one click between **headphones** (stereo, no microphone)
and **headset** (with microphone).

**[Download the latest release](https://github.com/henrykbrzoska/HeadsetToggle/releases/latest)**: take the `-setup.exe`
to install it, or `HeadsetToggle.exe` to run it without installing. No administrator rights needed. The files are not
code-signed, so SmartScreen may warn about them.

| Icon | Mode |
|---|---|
| blue | headphones: their microphone is off, so no program can lower the sound quality |
| orange | headset: their microphone is on and is the default one |
| grey | the headphones are not connected |

- **Left click** switches the mode.
- **Right click** opens a menu: choose a mode, start with Windows, exit.

The interface is in Polish on a Polish Windows and in English everywhere else.

## How it works

Windows 11 goes from A2DP (stereo) to Hands-Free by itself as soon as a program opens the headphones' microphone.
HeadsetToggle turns that microphone on and off and makes it the default one. When you go back to headphones, the previous
default microphone returns. In headset mode the sound stays stereo until something uses the microphone.

*Exit* turns the microphone back on.

## Command line

```
HeadsetToggle.exe                 tray icon
HeadsetToggle.exe --headphones    switch to headphones and exit
HeadsetToggle.exe --headset       switch to headset and exit
HeadsetToggle.exe --quit          close the running tray icon
```

Exit codes: `0` done, `1` error (for switching, see `%TEMP%\HeadsetToggle-error.txt`), `2` no connected headphones,
`3` unknown option.

## Building

The program needs nothing but Windows:

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

The installer is made from `installer.iss` with [Inno Setup 6](https://jrsoftware.org/isinfo.php). A pushed `v*` tag
builds both on GitHub Actions and publishes a release.

## Limits

- Headphones are recognised by a microphone whose device name ends with `Hands-Free`.
- Switching uses `IPolicyConfig`, an undocumented Windows interface.
- Tested with one model so far: Soundcore Life Q30.
- The previous microphone is remembered in `HKCU\Software\HeadsetToggle`.
