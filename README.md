# HeadsetToggle

Ikona w zasobniku Windows 11, która jednym kliknięciem przełącza słuchawki Bluetooth między trybem
**słuchawek** (stereo, bez mikrofonu) a **zestawu słuchawkowego** (z mikrofonem).

| Ikona | Tryb |
|---|---|
| niebieska | słuchawki: mikrofon słuchawek jest wyłączony, więc żaden program nie obniży jakości dźwięku |
| pomarańczowa | zestaw: mikrofon słuchawek jest włączony i ustawiony jako domyślny |
| szara | słuchawki nie są połączone |

- **Lewy przycisk** przełącza tryb.
- **Prawy przycisk** otwiera menu: wybór trybu, uruchamianie z Windows, zakończenie programu.

## Jak to działa

Windows 11 sam przechodzi z A2DP (stereo) na Hands-Free, gdy jakiś program otworzy mikrofon słuchawek.
HeadsetToggle włącza i wyłącza ten mikrofon oraz ustawia go jako domyślny. Po powrocie do trybu słuchawek
przywraca poprzedni domyślny mikrofon. W trybie zestawu dźwięk pozostaje stereo, dopóki nic nie używa mikrofonu.

„Zakończ” z powrotem włącza mikrofon słuchawek.

## Budowanie

Wystarczy Windows, bez dodatkowych narzędzi:

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

## Wiersz poleceń

```
HeadsetToggle.exe                 ikona w zasobniku
HeadsetToggle.exe --headphones    przełącz na słuchawki i zakończ
HeadsetToggle.exe --headset       przełącz na zestaw i zakończ
```

Kody wyjścia: `0` przełączono, `1` błąd (szczegóły w `%TEMP%\HeadsetToggle-error.txt`), `2` brak połączonych słuchawek,
`3` nieznana opcja.

## Ograniczenia

- Słuchawki są rozpoznawane po nazwie mikrofonu kończącej się na `Hands-Free`.
- Przełączanie korzysta z `IPolicyConfig`, nieudokumentowanego interfejsu Windows.
- Sprawdzone z jednym modelem: Soundcore Life Q30 na Windows 11.
- Stan jest zapisywany w `HKCU\Software\HeadsetToggle`.
