namespace BytePC.Sim;

static partial class De_
{
    public static readonly Dictionary<string, string> Content = new()
    {
        // Achievements (titles and descriptions; rank titles come from the Career table)
        ["Reach the rank Technician."] = "Erreiche den Rang Techniker.",
        ["Reach the rank Engineer."] = "Erreiche den Rang Ingenieur.",
        ["Reach the rank Senior engineer."] = "Erreiche den Rang Senior-Ingenieur.",
        ["Reach the rank Chip architect."] = "Erreiche den Rang Chiparchitekt.",
        ["First light"] = "Erstes Licht",
        ["Build your first gate: finish the Inverter lesson."] = "Bau dein erstes Gatter: Schließe die Lektion „Inverter“ ab.",
        ["Graduate"] = "Absolvent",
        ["Finish the basics tutorial."] = "Schließe das Grundlagen-Tutorial ab.",
        ["Elephant"] = "Elefantengedächtnis",
        ["Finish the Memory chapter."] = "Schließe das Kapitel „Speicher“ ab.",
        ["On the payroll"] = "Auf der Gehaltsliste",
        ["Deliver your first contract."] = "Liefere deinen ersten Auftrag ab.",
        ["Contractor"] = "Auftragnehmer",
        ["Deliver 10 contracts."] = "Liefere 10 Aufträge ab.",
        ["Completionist"] = "Komplettierer",
        ["Deliver every contract."] = "Liefere jeden Auftrag ab.",
        ["Thrifty"] = "Sparfuchs",
        ["Back for more"] = "Nachschlag",
        ["Rebuild a delivered contract more cheaply and earn the difference."] = "Bau einen abgelieferten Auftrag günstiger nach und kassiere die Differenz.",
        ["NAND purist"] = "NAND-Purist",
        ["Deliver a contract built from nothing but NAND gates."] = "Liefere einen Auftrag ab, der nur aus NAND-Gattern besteht.",
        ["Madness"] = "Wahnsinn",
        ["Finish every tutorial lesson using nothing but NAND gates (plus the clock: a REG or a CLK)."] = "Schließe jede Tutorial-Lektion nur mit NAND-Gattern ab (plus Takt: ein REG oder ein CLK).",
        ["Measure twice"] = "Zweimal messen",
        ["Deliver a contract on your first test run."] = "Liefere einen Auftrag gleich beim ersten Testlauf ab.",
        ["Refactor"] = "Refactoring",
        ["Beat your own best part count on a level you've already solved."] = "Unterbiete deine beste Bauteilzahl in einem Level, das du schon gelöst hast.",
        ["Night shift"] = "Nachtschicht",
        ["Deliver a contract between midnight and 5 a.m."] = "Liefere einen Auftrag zwischen Mitternacht und 5 Uhr morgens ab.",
        ["Inventor"] = "Erfinder",
        ["Save your first custom chip."] = "Speichere deinen ersten eigenen Chip.",
        ["Chip collector"] = "Chipsammler",
        ["Save 5 custom chips."] = "Speichere 5 eigene Chips.",
        ["Chip off the old block"] = "Ganz der Papa",
        ["Save a custom chip that contains another custom chip."] = "Speichere einen eigenen Chip, der einen anderen eigenen Chip enthält.",
        ["Total recall"] = "Totale Erinnerung",
        ["Save a custom chip with memory inside."] = "Speichere einen eigenen Chip mit Speicher darin.",
        ["Pass it on"] = "Weitersagen",
        ["Copy a board as a share code."] = "Kopiere eine Platine als Teilen-Code.",
        ["Borrowed brilliance"] = "Geliehenes Genie",
        ["Import a board from a share code."] = "Importiere eine Platine aus einem Teilen-Code.",
        ["Margin notes"] = "Randnotizen",
        ["Write a note on a board."] = "Schreib eine Notiz auf eine Platine.",
        ["Clockwork"] = "Uhrwerk",
        ["Run the clock for 100 ticks."] = "Lass den Takt 100 Taktschritte laufen.",
        ["Overclocked"] = "Übertaktet",
        ["Run the clock for 1,000 ticks."] = "Lass den Takt 1.000 Taktschritte laufen.",
        ["Second thoughts"] = "Bedenken",
        ["Undo 25 times."] = "Mach 25-mal etwas rückgängig.",

        // Workshop
        ["Build the inside of your chip. The terminals on the left and right become its pins. When it does what you want, save it: it turns into a part you can use in contracts and the sandbox, priced at what its parts cost."]
            = "Bau das Innere deines Chips. Die Anschlüsse links und rechts werden zu seinen Pins. Wenn er tut, was du willst, speichere ihn: Er wird zu einem Bauteil, das du in Aufträgen und in der Sandbox nutzen kannst, zum Preis seiner Bauteile.",
        ["Your own chip, built in the workshop."] = "Dein eigener Chip, gebaut in der Werkstatt.",
        ["This chip holds {0} bits of memory. A chip can hold at most {1} (for example 6 REGs or 3 COUNT2s)."] = "Dieser Chip enthält {0} Bit Speicher. Ein Chip darf höchstens {1} enthalten (zum Beispiel 6 REGs oder 3 COUNT2s).",
        ["Too many inputs for this much memory: inputs plus memory bits can be at most {0}."] = "Zu viele Eingänge für so viel Speicher: Eingänge plus Speicherbits dürfen höchstens {0} sein.",
        ["A trace loops back into its own chain without passing through memory. Remove it before saving."] = "Eine Leitung führt in ihre eigene Kette zurück, ohne durch Speicher zu gehen. Entferne sie vor dem Speichern.",
        ["Give the chip a name."] = "Gib dem Chip einen Namen.",
        ["Keep the name to {0} characters."] = "Der Name darf höchstens {0} Zeichen haben.",
        ["Use letters, digits, spaces, - or _ in the name."] = "Verwende im Namen Buchstaben, Ziffern, Leerzeichen, - oder _.",
        ["There's already a part called {0}."] = "Es gibt schon ein Bauteil namens {0}.",
        ["A chip needs 1 to {0} inputs."] = "Ein Chip braucht 1 bis {0} Eingänge.",
        ["A chip needs 1 to {0} outputs."] = "Ein Chip braucht 1 bis {0} Ausgänge.",
        ["Pin names need 1 to {0} characters."] = "Pin-Namen brauchen 1 bis {0} Zeichen.",
        ["Use letters, digits or _ in pin names."] = "Verwende in Pin-Namen Buchstaben, Ziffern oder _.",
        ["Every pin needs its own name."] = "Jeder Pin braucht einen eigenen Namen.",

        // Share codes
        ["That doesn't look like a BytePC code. Codes start with BPC1:"] = "Das sieht nicht nach einem BytePC-Code aus. Codes beginnen mit BPC1:",
        ["That code is damaged or incomplete. Try copying it again."] = "Der Code ist beschädigt oder unvollständig. Versuch, ihn noch einmal zu kopieren.",

        // Updater
        ["Installed with pacman: updates come with sudo pacman -Syu."] = "Mit pacman installiert: Updates kommen mit sudo pacman -Syu.",
        ["Updates work in copies installed with the BytePC installer."] = "Updates funktionieren nur mit dem BytePC-Installer.",
        ["Checking for updates…"] = "Suche nach Updates …",
        ["You have the latest version."] = "Du hast die neueste Version.",
        ["Downloading version {0}…"] = "Lade Version {0} herunter …",
        ["Version {0} is ready. Restart to update."] = "Version {0} ist bereit. Starte neu, um zu aktualisieren.",
        ["Couldn't check for updates ({0}). Try again later."] = "Konnte nicht nach Updates suchen ({0}). Versuch es später noch einmal.",

        // Coach
        ["Click NAND in the parts bar above the board."] = "Klick in der Bauteilleiste über der Platine auf NAND.",
        ["Click on the board to drop the NAND."] = "Klick auf die Platine, um das NAND abzulegen.",
        ["Drag from the pin on A to the NAND's a input. Then drag from A again to its b input."] = "Zieh vom Pin an A zum Eingang a des NAND. Zieh dann noch einmal von A zu seinem Eingang b.",
        ["Drag from the NAND's output pin on its right edge to OUT."] = "Zieh vom Ausgangspin des NAND an seiner rechten Kante zu OUT.",
        ["Click A to flip it between 0 and 1. OUT should always show the opposite."] = "Klick auf A, um zwischen 0 und 1 zu wechseln. OUT sollte immer das Gegenteil zeigen.",
        ["Press Run tests in the panel on the right to check every case."] = "Drück rechts im Panel auf „Tests starten“, um jeden Fall zu prüfen.",
        ["New part: NOT. A NAND followed by a NOT gives you AND. Place one of each."] = "Neues Bauteil: NOT. Ein NAND mit einem NOT dahinter ergibt AND. Platziere je eins.",
        ["Wire A and B into the NAND, the NAND into the NOT, and the NOT into OUT."] = "Verbinde A und B mit dem NAND, das NAND mit dem NOT und das NOT mit OUT.",
        ["Run tests when you're ready."] = "Starte die Tests, wenn du bereit bist.",
        ["New part: REG, a 1-bit memory. Place one from the parts bar."] = "Neues Bauteil: REG, ein 1-Bit-Speicher. Platziere eins aus der Bauteilleiste.",
        ["Wire IN to the REG's d input, and its q output to OUT."] = "Verbinde IN mit dem Eingang d des REG und seinen Ausgang q mit OUT.",
        ["Use the clock controls on the board: flip IN, then press Step. OUT catches up one tick later."] = "Nutze die Taktsteuerung auf der Platine: Schalte IN um und drück dann „Schritt“. OUT zieht einen Takt später nach.",
        ["Run tests. The timing diagram on the right shows every tick."] = "Starte die Tests. Das Zeitdiagramm rechts zeigt jeden Takt.",
        ["Your first contract. The client's brief is on the right. Build what it asks for."] = "Dein erster Auftrag. Das Briefing des Kunden steht rechts. Bau, was verlangt wird.",
        ["An input can be wired straight to an output when the logic is that simple."] = "Ein Eingang darf direkt mit einem Ausgang verbunden werden, wenn die Logik so einfach ist.",
        ["Run tests to deliver. The client pays when every case passes."] = "Starte die Tests, um abzuliefern. Der Kunde zahlt, wenn jeder Fall besteht.",

        // Truth table
        ["Inputs"] = "Eingänge",
        ["Outputs"] = "Ausgänge",
        ["Wanted"] = "Soll",
        ["Yours"] = "Ist",

        // Board
        ["Click more pins to connect this wire to them. Let go of Ctrl to finish."] = "Klick weitere Pins an, um diese Leitung mit ihnen zu verbinden. Lass Strg los, um fertig zu werden.",
        ["Release to drop {0}."] = "Loslassen, um {0} abzulegen.",
        ["Click to place {0}. Hold Shift to place several. Right-click or Esc cancels."] = "Klick, um {0} zu platzieren. Halte Umschalt, um mehrere zu platzieren. Rechtsklick oder Esc bricht ab.",
        ["Drag pin to pin to wire (hold Ctrl to keep wiring). Drag empty space to select. Right-click removes, right-drag pans. C over a wire or part colors it. Ctrl+Z undo, Ctrl+C / Ctrl+V copy and paste. Double-click a part to look inside, or a note to edit it."]
            = "Zieh von Pin zu Pin für eine Leitung (Strg halten, um weiterzuverbinden). Zieh auf freier Fläche, um auszuwählen. Rechtsklick entfernt, Rechtsziehen verschiebt. C über einer Leitung oder einem Bauteil färbt es. Strg+Z Rückgängig, Strg+C / Strg+V Kopieren und Einfügen. Doppelklick auf ein Bauteil zeigt sein Inneres, auf eine Notiz bearbeitet sie.",
        ["A loop keeps flipping and never settles. Check how the gates in it are wired."] = "Eine Schleife kippt ständig hin und her und kommt nie zur Ruhe. Prüf, wie die Gatter darin verbunden sind.",
        ["A trace loops back into its own chain. Remove it to get a stable signal."] = "Eine Leitung führt in ihre eigene Kette zurück. Entferne sie für ein stabiles Signal.",
        ["want {0}"] = "soll {0}",

        // Shader screens
        ["Target"] = "Ziel",
        ["Target  frame {0}"] = "Ziel  Frame {0}",
        ["Yours"] = "Deins",

        // Lesson guide card
        ["Back"] = "Zurück",
        ["Back to lessons"] = "Zurück zu den Lektionen",
        ["Skip to the board"] = "Direkt zur Platine",
        ["How it works"] = "So funktioniert's",
        ["{0}: what you'll build"] = "{0}: das baust du",
        ["Tips"] = "Tipps",
        ["Before you start"] = "Bevor du loslegst",
        ["Quiz"] = "Quiz",
        ["Question {0} of {1}"] = "Frage {0} von {1}",
        ["Check yourself"] = "Teste dich",
        ["Correct!"] = "Richtig!",
        ["Not quite. Have another look and try again."] = "Nicht ganz. Schau noch mal genau hin und versuch es erneut.",
        ["Start building"] = "Losbauen",
        ["Next question"] = "Nächste Frage",
        ["Production run"] = "Serienstart",
        ["Finish every job for Bitsy Robotics."] = "Erledige jeden Auftrag für Bitsy Robotics.",
        ["Deliver a contract with parts costing at most a tenth of its fee."] = "Liefere einen Auftrag, dessen Bauteile höchstens ein Zehntel des Honorars kosten.",

        // ---------- The processor chapters ----------
        ["Number cruncher"] = "Zahlenknacker",
        ["Finish the Arithmetic chapter."] = "Schließe das Kapitel „Arithmetik“ ab.",
        ["Logic unit"] = "Rechenwerk",
        ["Build the ALU."] = "Baue die ALU.",
        ["Register file"] = "Registersatz",
        ["Finish the Registers chapter."] = "Schließe das Kapitel „Register“ ab.",
        ["It's alive!"] = "Es lebt!",
        ["Run a program on the processor you built."] = "Lass ein Programm auf dem Prozessor laufen, den du gebaut hast.",

        // ---------- Programming jobs ----------
        ["Hello, world"] = "Hallo, Welt",
        ["Tight loop"] = "Enge Schleife",
        ["Deliver your first program."] = "Liefere dein erstes Programm ab.",
        ["Deliver the odometer in 2 instructions."] = "Liefere den Kilometerzähler mit 2 Befehlen ab.",

        // ---------- Input and output, Bitsy 2 ----------
        ["Self-driving"] = "Selbstfahrend",
        ["Deliver the line follower program for Bitsy 2."] = "Liefere das Linienfolger-Programm für Bitsy 2 ab.",
        ["Senses"] = "Sinne",
        ["Finish the Input and output chapter."] = "Schließe das Kapitel „Ein- und Ausgabe“ ab.",

        // ---------- BytePC: the computer ----------
        ["Shared lines"] =
            "Geteilte Leitungen",
        ["Finish The bus chapter."] =
            "Schließe das Kapitel „Der Bus“ ab.",
        ["Build CPU core 3, the processor that reaches memory."] =
            "Bau CPU-Kern 3, den Prozessor, der den Speicher erreicht.",
        ["Put the CPU, RAM, screen and keyboard on one bus."] =
            "Bring CPU, RAM, Bildschirm und Tastatur an einen Bus.",
        ["First boot"] =
            "Erster Start",
        ["Build a computer that loads its own program from a disk."] =
            "Bau einen Computer, der sein eigenes Programm von einer Disk lädt.",
        ["On sale"] =
            "Im Handel",
        ["Finish every job for Kestrel Computers."] =
            "Erledige jeden Auftrag für Kestrel Computers.",

        // ---------- Coach: the computer chapters ----------
        ["A chapter about sharing wires. First a decoder: place a NOT for A0 and one for A1."] = "Ein Kapitel über geteilte Leitungen. Zuerst ein Decoder: Setz ein NOT für A0 und eins für A1.",
        ["Each Y is an AND of EN and the two address bits, some flipped. Wire Y0 from NOT A0 and NOT A1, then do Y1 to Y3."] = "Jedes Y ist ein UND aus EN und den beiden Adressbits, manche umgedreht. Verdrahte Y0 aus NICHT A0 und NICHT A1, dann Y1 bis Y3.",
        ["Place four REG4s, one per word, and wire D into each of them."] = "Setz vier REG4, eins pro Wort, und verdrahte D mit jedem davon.",
        ["A DEC2 picks which REG4 gets LOAD: A0 and A1 on its address, WE on its EN."] = "Ein DEC2 wählt, welches REG4 LOAD bekommt: A0 und A1 an seine Adresse, WE an sein EN.",
        ["MUX4s pick the word that comes out on Q: two with A0, then one with A1."] = "MUX4 wählen das Wort, das auf Q herauskommt: zwei mit A0, dann eins mit A1.",
        ["Press Step on the board with WE on to write a word, then run tests."] = "Drück auf der Platine Schritt mit WE an, um ein Wort zu schreiben, dann starte die Tests.",
        ["New part: CPU, the core you just built. Place it with a RAM16x4."] = "Neues Bauteil: CPU, der Kern, den du gerade gebaut hast. Setz sie zusammen mit einem RAM16x4.",
        ["Wire the CPU's a to the RAM's a, and its acc to the RAM's d."] = "Verdrahte a der CPU mit a des RAM und acc mit d des RAM.",
        ["Add a MAP. The RAM's we is the CPU's we AND MAP's ram."] = "Nimm eine MAP dazu. we des RAM ist we der CPU UND ram der MAP.",
        ["A BUF4 with MAP's ram as oe takes the RAM's q to the CPU's din."] = "Ein BUF4 mit ram der MAP als oe bringt q des RAM zu din der CPU.",
        ["Wire OP and N into the CPU and its pc and acc to the outputs, then run tests."] = "Verdrahte OP und N mit der CPU und ihr pc und acc mit den Ausgängen, dann starte die Tests.",
        ["Place a RAM16x4 and wire its pins straight through."] = "Setz ein RAM16x4 und verdrahte seine Pins direkt durch.",
        ["Run tests. Then VRAM is yours: it draws its 16 words as pixels on the board."] = "Starte die Tests. Dann gehört VRAM dir: Es zeichnet seine 16 Wörter als Pixel auf die Platine.",
        ["Start like CPU meets RAM: place the CPU and a MAP."] = "Fang an wie bei „CPU trifft RAM“: Setz die CPU und eine MAP.",
        ["Add the devices: RAM16x4, VRAM, KBD, and a REG4 for the display."] = "Nimm die Geräte dazu: RAM16x4, VRAM, KBD und ein REG4 für die Anzeige.",
        ["Each device you can read gets a BUF4 with its select as oe. OR4s merge them into the CPU's din."] = "Jedes lesbare Gerät bekommt ein BUF4 mit seinem Select als oe. OR4 führen sie zu din der CPU zusammen.",
        ["Writes: AND the CPU's we with each select. The keyboard's rd is the CPU's rd AND MAP's keys."] = "Schreiben: Verknüpfe we der CPU per UND mit jedem Select. rd der Tastatur ist rd der CPU UND keys der MAP.",
        ["Run tests. Watch the VRAM: the test program draws on it."] = "Starte die Tests. Schau aufs VRAM: Das Testprogramm zeichnet darauf.",
        ["Place a ROM16x4 from the parts bar."] = "Setz ein ROM16x4 aus der Bauteilleiste.",
        ["Double-click it, type 3141592653589793 and press Enter."] = "Doppelklick darauf, tipp 3141592653589793 und drück Enter.",
        ["Wire A to its a and its q to Q, then run tests."] = "Verdrahte A mit seinem a und sein q mit Q, dann starte die Tests.",
        ["Place two ROM16x4s: one for the opcodes, one for the numbers."] = "Setz zwei ROM16x4: eins für die Opcodes, eins für die Zahlen.",
        ["Double-click each and type its digits from the brief."] = "Doppelklick auf jedes und tipp seine Ziffern aus dem Auftrag ein.",
        ["Wire A to both, and each q to its output. Then run tests."] = "Verdrahte A mit beiden und jedes q mit seinem Ausgang. Dann starte die Tests.",
        ["Build your motherboard again: CPU, MAP, RAM16x4, VRAM, KBD and the display."] = "Bau dein Mainboard noch einmal: CPU, MAP, RAM16x4, VRAM, KBD und die Anzeige.",
        ["Add a DISK, a BOOT and two more RAM16x4s for program memory. Leave the DISK blank."] = "Nimm eine DISK, einen BOOT und zwei weitere RAM16x4 für den Programmspeicher dazu. Lass die DISK leer.",
        ["While BOOT is busy, program memory takes BOOT's a and the CPU gets JMP 0. After that, the PC drives it."] = "Solange BOOT beschäftigt ist, nimmt der Programmspeicher a von BOOT, und die CPU bekommt JMP 0. Danach steuert der PC.",
        ["Run tests. The first 16 ticks only copy the disk."] = "Starte die Tests. Die ersten 16 Takte kopieren nur die Disk.",
        ["Game on"] =
            "Spiel läuft",
        ["Finish every job for Pier 9 Arcade."] =
            "Erledige jeden Auftrag für Pier 9 Arcade.",
    };
}
