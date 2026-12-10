# Jabasoft.Base — regels voor lokale AI (Goose, Hermes)

Dit project hoort bij Jabasoft. De volledige regels staan in `D:\Repos\Jabasoft.Brug\AGENTS.md`; lees die
eerst. Ze gelden hier ook, met deze verschillen:

- Hoofdtak is `feature/een-applicatie`: maak je eigen tak daarvandaan
  (`git switch feature/een-applicatie`, dan `git switch -c model/JJJJ-MM-DD-korte-omschrijving`).
  Nooit rechtstreeks op `feature/een-applicatie`, `main` of `master` werken.
- Bouwen/controleren: `dotnet build Jabasoft.Base.slnx -c Debug`, en daarna ook `dotnet build D:\Repos\Jabasoft.Broker\Jabasoft.Broker.slnx -c Debug`, want de broker gebruikt dit project.
- Versie: geen eigen nummer; verhoog die van de broker als de wijziging voor de broker is.
- Werklog: `WERKLOG.md` in deze map, in dezelfde vorm als in de Brug.


De tag `terugzetpunt-2026-12-10` is het vaste terugzetpunt. Raak hem nooit aan.
