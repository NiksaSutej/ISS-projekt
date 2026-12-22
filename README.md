# ISS-projekt

Seminarski rad iz kolegija **Interaktivni simulacijski sustavi**, tema 12:
pojednostavljena split-screen interaktivna simulacija — Bradley i protuoklopni
vođeni raketni sustav.

- **Podtema 1:** simulacija oklopnog vozila Bradley
- **Podtema 2:** simulacija protuoklopnog vođenog raketnog sustava

## Unity

- Verzija: **6000.0.85f2** (svi koristimo točno ovu verziju; ako Unity ponudi
  nadogradnju projekta, odustani)
- Render pipeline: URP (Universal 3D)
- 1 Unity jedinica = 1 metar

Otvaranje: Unity Hub → **Add → Add project from disk** → odaberi mapu ovog
repozitorija → provjeri da je odabrana verzija 6000.0.85f2.

## Grane i mape

| Grana      | Tko                 | Mapa u projektu   |
|------------|---------------------|-------------------|
| `main`     | zajednički projekt  | —                 |
| `Podtema1` | tim Podteme 1       | `Assets/Podtema1` |
| `Podtema2` | tim Podteme 2       | `Assets/Podtema2` |

- Svaki tim radi na svojoj grani i samo u svojoj mapi u `Assets/`.
- Zajedničke postavke (`ProjectSettings/`, `Packages/`) mijenjamo samo uz
  dogovor oba tima.
- Novosti s `main` dovlačiš u svoju granu s `git merge main`.

## Pravila za Git

- Uvijek commitaj i `.meta` datoteke (Unity ih stvara uz svaku datoteku i mapu).
- `Library/`, `Temp/`, `Logs/` i `UserSettings/` se ne commitaju (već su u `.gitignore`).
- Prije commita pogledaj `git status`.
- Bez force pusha.

## Pokretanje testne scene (Podtema 2)

Na grani `Podtema2` otvori `Assets/Podtema2/Scenes/MissileTestScene` i pritisni
Play. Miš nišani, lijevi klik ispaljuje raketu, Esc oslobađa miš.
