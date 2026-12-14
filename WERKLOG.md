# Werklog

Wat lokale AI (Hermes) in deze repo gedaan heeft. Nieuwste bovenaan. Voeg per afgeronde wijziging één
blok toe in precies deze vorm, en pas oudere blokken nooit aan.

```
## JJJJ-MM-DD UU:MM — korte titel (versie)
- Wie: Hermes, met welk model (bijvoorbeeld qwen3.6-35b-a3b)
- Tak: model/...
- Opdracht: wat de gebruiker vroeg, in zijn eigen woorden
- Gedaan: wat er veranderd is en waarom
- Bestanden: welke bestanden aangepast, nieuw of verwijderd
- Gebouwd: ja / nee / BOUWT NIET (met de foutmelding)
- Getest: wat je zelf geprobeerd hebt, of "niet getest"
- Twijfels: waar je niet zeker van bent, wat je overgeslagen hebt, wat de gebruiker moet nakijken
```

---

## 2026-12-14 — VertaalModel, Goose eruit
- Wie: Claude
- Tak: claude/2026-12-14-vertaalmodel-zonder-goose
- Opdracht: "Verbeter / vertaal werkt niet goed. Maak deze ook instelbaar bij modellen. Verwijder alles van Goose"
- Gedaan: AiServerSettings kreeg VertaalModel en verloor GooseModel; GooseClient, GooseModels en het onderdeel
  Goose verwijderd.
- Bestanden: zie de commit
- Gebouwd: ja
- Getest: samen met de broker gebouwd.
- Twijfels: geen.

