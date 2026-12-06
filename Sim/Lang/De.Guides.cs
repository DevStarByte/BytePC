namespace BytePC.Sim;

static partial class De_
{
    public static readonly Dictionary<string, string> Guides = new()
    {
        // ---- Lesson guides: not ----
        ["One gate to start from"] = "Ein Gatter als Anfang",
        ["Everything in a computer is built from tiny switches called gates. Every wire carries one bit: 0 (off) or 1 (on)."] =
            "Alles in einem Computer besteht aus winzigen Schaltern, den Gattern. Jede Leitung trägt ein Bit: 0 (aus) oder 1 (an).",
        ["You start with a single gate, NAND. Its output is 0 only when both of its inputs are 1. In every other case it outputs 1."] =
            "Du beginnst mit einem einzigen Gatter, NAND. Sein Ausgang ist nur dann 0, wenn beide Eingänge 1 sind. In allen anderen Fällen gibt es 1 aus.",
        ["A NOT gate (an inverter) flips a bit: 0 becomes 1 and 1 becomes 0. Look at the NAND table: when both inputs are the same, the output is the opposite of them."] =
            "Ein NOT-Gatter (ein Inverter) dreht ein Bit um: Aus 0 wird 1 und aus 1 wird 0. Schau dir die NAND-Tabelle an: Wenn beide Eingänge gleich sind, ist der Ausgang das Gegenteil davon.",
        ["Drag from one pin to another to draw a wire. One output can feed as many inputs as you like."] =
            "Zieh von einem Pin zu einem anderen, um eine Leitung zu legen. Ein Ausgang kann beliebig viele Eingänge versorgen.",
        ["Click an input terminal on the left to flip it between 0 and 1, and watch the signals light up."] =
            "Klick links auf einen Eingangsanschluss, um ihn zwischen 0 und 1 umzuschalten, und sieh zu, wie die Signale aufleuchten.",
        ["Feed the same signal into both of the NAND's inputs."] =
            "Führ dasselbe Signal in beide Eingänge des NAND.",
        ["A NAND gets A = 1 and B = 1. What does it output?"] = "Ein NAND bekommt A = 1 und B = 1. Was gibt es aus?",
        ["NAND outputs 0 only when both inputs are 1, and that's this case."] =
            "NAND gibt nur dann 0 aus, wenn beide Eingänge 1 sind – und genau das ist hier der Fall.",
        ["You wire A into both inputs of a NAND. What comes out when A is 0?"] =
            "Du verbindest A mit beiden Eingängen eines NAND. Was kommt heraus, wenn A 0 ist?",
        ["NAND(0, 0) = 1. So 0 in gives 1 out, and 1 in gives 0 out: that's a NOT."] =
            "NAND(0, 0) = 1. Aus 0 wird also 1 und aus 1 wird 0: Das ist ein NOT.",

        // ---- and ----
        ["Undoing the NOT in NAND"] = "Das NOT in NAND rückgängig machen",
        ["AND outputs 1 only when A and B are both 1. It's how a circuit says \"this AND that must be true\"."] =
            "AND gibt nur dann 1 aus, wenn A und B beide 1 sind. So sagt eine Schaltung „dies UND das muss wahr sein“.",
        ["NAND literally means NOT-AND: it's an AND with its answer flipped. Flip the answer back and you have AND."] =
            "NAND heißt wörtlich NOT-AND: ein AND mit umgedrehter Antwort. Dreh die Antwort zurück, und du hast AND.",
        ["NOT is in your parts bar now: it's the circuit you just built, packed into one part."] =
            "NOT ist jetzt in deiner Bauteilleiste: Es ist die Schaltung, die du gerade gebaut hast, verpackt in ein Bauteil.",
        ["Two parts are enough."] = "Zwei Bauteile reichen.",
        ["Want a challenge? Use nothing but NAND gates in every lesson for the Madness achievement."] =
            "Lust auf eine Herausforderung? Nutze in jeder Lektion nur NAND-Gatter, um den Erfolg „Wahnsinn“ zu bekommen.",
        ["A NAND outputs 0. What are its inputs?"] = "Ein NAND gibt 0 aus. Wie sind seine Eingänge?",
        ["Both 0"] = "Beide 0",
        ["Exactly one of them is 1"] = "Genau einer ist 1",
        ["Both 1"] = "Beide 1",
        ["NAND only outputs 0 when both inputs are 1."] = "NAND gibt nur 0 aus, wenn beide Eingänge 1 sind.",
        ["What do you get when you put a NOT after a NAND?"] = "Was erhältst du, wenn du ein NOT hinter ein NAND setzt?",
        ["NAND again"] = "Wieder NAND",
        ["NAND is AND flipped. Flipping it again gives AND back."] =
            "NAND ist ein umgedrehtes AND. Dreht man es noch einmal um, erhält man wieder AND.",

        // ---- or ----
        ["At least one"] = "Mindestens einer",
        ["OR outputs 1 when A is 1, when B is 1, or when both are. It's 0 only when both inputs are 0."] =
            "OR gibt 1 aus, wenn A 1 ist, wenn B 1 ist oder wenn beide 1 sind. Es ist nur 0, wenn beide Eingänge 0 sind.",
        ["A handy trick called De Morgan's law: \"A or B\" is the same as \"not (not A and not B)\". In words: the output is 0 only when A is 0 and B is 0."] =
            "Ein praktischer Trick, das De-Morgan-Gesetz: „A oder B“ ist dasselbe wie „nicht (nicht A und nicht B)“. In Worten: Der Ausgang ist nur 0, wenn A 0 und B 0 ist.",
        ["A NAND already gives you \"not (... and ...)\". So you only need to flip the inputs before they go into a NAND."] =
            "Ein NAND liefert dir schon „nicht (… und …)“. Du musst also nur die Eingänge umdrehen, bevor sie in ein NAND gehen.",
        ["Put a NOT on each input, then feed both into one NAND."] =
            "Setz ein NOT an jeden Eingang und führ dann beide in ein NAND.",
        ["Check all four input combinations with the switches before you run the tests."] =
            "Prüf alle vier Eingangskombinationen mit den Schaltern, bevor du die Tests startest.",
        ["A = 0 and B = 1. What does OR output?"] = "A = 0 und B = 1. Was gibt OR aus?",
        ["OR needs only one of its inputs to be 1."] = "Bei OR muss nur einer der Eingänge 1 sein.",
        ["Which of these is the same as A OR B?"] = "Welcher dieser Ausdrücke ist dasselbe wie A OR B?",
        ["The NAND of the flipped inputs is 0 only when both flipped inputs are 1, which means A and B were both 0. That's exactly OR."] =
            "Das NAND der umgedrehten Eingänge ist nur 0, wenn beide umgedrehten Eingänge 1 sind – also wenn A und B beide 0 waren. Das ist genau OR.",

        // ---- nor ----
        ["Not OR"] = "Nicht OR",
        ["NOR is OR with its answer flipped: it outputs 1 only when both inputs are 0."] =
            "NOR ist OR mit umgedrehter Antwort: Es gibt nur 1 aus, wenn beide Eingänge 0 sind.",
        ["Like NAND, NOR is a universal gate: you could build a whole computer from NORs alone. The computer that guided the Apollo missions to the Moon was built almost entirely from NOR gates."] =
            "Wie NAND ist NOR ein universelles Gatter: Du könntest einen ganzen Computer nur aus NORs bauen. Der Computer, der die Apollo-Missionen zum Mond steuerte, bestand fast nur aus NOR-Gattern.",
        ["You have OR and NOT now. What's the quickest way to flip OR's answer?"] =
            "Du hast jetzt OR und NOT. Wie drehst du die Antwort von OR am schnellsten um?",
        ["From NANDs only it takes four gates: three for the OR and one more to flip it."] =
            "Nur aus NANDs braucht es vier Gatter: drei für das OR und eins, um es umzudrehen.",
        ["A = 1 and B = 0. What does NOR output?"] = "A = 1 und B = 0. Was gibt NOR aus?",
        ["Any 1 on the inputs makes OR give 1, so NOR gives 0."] =
            "Jede 1 an den Eingängen lässt OR 1 ausgeben, also gibt NOR 0 aus.",
        ["For how many of the four input combinations does NOR output 1?"] =
            "Bei wie vielen der vier Eingangskombinationen gibt NOR 1 aus?",
        ["One"] = "Eine",
        ["Two"] = "Zwei",
        ["Three"] = "Drei",
        ["Only for A = 0, B = 0."] = "Nur bei A = 0, B = 0.",

        // ---- xor ----
        ["Different or the same?"] = "Verschieden oder gleich?",
        ["XOR (exclusive OR) outputs 1 when A and B are different, and 0 when they're the same."] =
            "XOR (exklusives OR) gibt 1 aus, wenn A und B verschieden sind, und 0, wenn sie gleich sind.",
        ["It's OR without the \"both\" case: (A OR B) AND NOT (A AND B)."] =
            "Es ist OR ohne den Fall „beide“: (A OR B) AND NOT (A AND B).",
        ["XOR is at the heart of adding numbers. In binary 1 + 1 = 10, so the low bit of a sum is 0 when both bits are 1: exactly XOR."] =
            "XOR ist das Herzstück beim Addieren. Binär ist 1 + 1 = 10, also ist das niedrige Bit einer Summe 0, wenn beide Bits 1 sind: genau XOR.",
        ["One way: feed A and B into an OR and into a NAND, then AND the two results together."] =
            "Ein Weg: Führ A und B in ein OR und in ein NAND und verknüpf dann beide Ergebnisse mit AND.",
        ["From NANDs only it takes just four gates: share the first NAND's output with two of the others."] =
            "Nur aus NANDs braucht es bloß vier Gatter: Teil den Ausgang des ersten NAND mit zwei der anderen.",
        ["A = 1 and B = 1. What does XOR output?"] = "A = 1 und B = 1. Was gibt XOR aus?",
        ["The inputs are the same, so XOR gives 0."] = "Die Eingänge sind gleich, also gibt XOR 0 aus.",
        ["Which of these is A XOR B?"] = "Welcher dieser Ausdrücke ist A XOR B?",
        ["OR says at least one is 1, NAND says they're not both 1. Together: exactly one is 1."] =
            "OR sagt: Mindestens einer ist 1. NAND sagt: Nicht beide sind 1. Zusammen: Genau einer ist 1.",

        // ---- xnor ----
        ["An equality check"] = "Eine Gleichheitsprüfung",
        ["XNOR is XOR flipped: it outputs 1 when A and B are the same."] =
            "XNOR ist ein umgedrehtes XOR: Es gibt 1 aus, wenn A und B gleich sind.",
        ["That makes it a comparator for single bits: XNOR answers \"are these two bits equal?\". You'll need that for EQ3 soon."] =
            "Damit ist es ein Vergleicher für einzelne Bits: XNOR beantwortet „Sind diese beiden Bits gleich?“. Das brauchst du bald für EQ3.",
        ["You have XOR and NOT."] = "Du hast XOR und NOT.",
        ["From NANDs only: the four-NAND XOR, plus one more NAND used as a NOT."] =
            "Nur aus NANDs: das XOR aus vier NANDs plus ein weiteres NAND als NOT.",
        ["A = 0 and B = 0. What does XNOR output?"] = "A = 0 und B = 0. Was gibt XNOR aus?",
        ["Both are 0, so they're equal and XNOR gives 1."] = "Beide sind 0, also gleich, und XNOR gibt 1 aus.",
        ["XNOR(A, B) is 1. What do you know?"] = "XNOR(A, B) ist 1. Was weißt du?",
        ["A and B are both 1"] = "A und B sind beide 1",
        ["A and B are equal"] = "A und B sind gleich",
        ["A and B are different"] = "A und B sind verschieden",
        ["XNOR is 1 for 0, 0 and for 1, 1: whenever the bits match."] =
            "XNOR ist 1 bei 0, 0 und bei 1, 1: immer dann, wenn die Bits übereinstimmen.",

        // ---- half ----
        ["Adding two bits"] = "Zwei Bits addieren",
        ["Binary has only two digits, 0 and 1, but adding works just like on paper: 0 + 0 = 0, 0 + 1 = 1, and 1 + 1 = 10 (that's 2 in binary)."] =
            "Binär gibt es nur zwei Ziffern, 0 und 1, aber Addieren funktioniert genau wie auf Papier: 0 + 0 = 0, 0 + 1 = 1 und 1 + 1 = 10 (das ist 2 in binär).",
        ["So adding two bits gives a two-bit answer. The low bit is SUM. The high bit is CARRY: the 1 you carry into the next column."] =
            "Zwei Bits zu addieren ergibt also eine zweistellige Antwort. Das niedrige Bit ist SUM. Das hohe Bit ist CARRY: der Übertrag, die 1, die du in die nächste Spalte mitnimmst.",
        ["Look at the table: SUM is 1 when exactly one input is 1. CARRY is 1 only when both are."] =
            "Schau dir die Tabelle an: SUM ist 1, wenn genau ein Eingang 1 ist. CARRY ist nur 1, wenn beide es sind.",
        ["This chip has two outputs, and each one gets its own gate."] =
            "Dieser Chip hat zwei Ausgänge, und jeder bekommt sein eigenes Gatter.",
        ["SUM behaves like a gate you already know. So does CARRY."] =
            "SUM verhält sich wie ein Gatter, das du schon kennst. CARRY ebenfalls.",
        ["What is 1 + 1 in binary?"] = "Was ist 1 + 1 in binär?",
        ["Binary 10 means one 2 and no 1s. So SUM is 0 and CARRY is 1."] =
            "Binär 10 bedeutet eine 2 und keine 1. Also ist SUM 0 und CARRY 1.",
        ["Which gate gives a half adder's CARRY?"] = "Welches Gatter liefert das CARRY eines Halbaddierers?",
        ["CARRY is 1 only when both bits are 1: that's AND."] = "CARRY ist nur 1, wenn beide Bits 1 sind: Das ist AND.",

        // ---- full ----
        ["Carrying the one"] = "Die Eins im Übertrag",
        ["When you add numbers with more than one bit, every column has to add three bits: A, B and the carry coming in from the column on its right (CIN)."] =
            "Wenn du Zahlen mit mehr als einem Bit addierst, muss jede Spalte drei Bits addieren: A, B und den Übertrag aus der Spalte rechts daneben (CIN).",
        ["The result is still at most 3, so two output bits are enough: SUM, the low bit, and COUT, the carry out to the next column."] =
            "Das Ergebnis ist höchstens 3, also reichen zwei Ausgangsbits: SUM, das niedrige Bit, und COUT, der Übertrag in die nächste Spalte.",
        ["Chain full adders, each COUT into the next one's CIN, and you can add numbers of any width. That's called a ripple-carry adder."] =
            "Häng Volladdierer hintereinander, jedes COUT in das CIN des nächsten, und du kannst Zahlen beliebiger Breite addieren. Das nennt man Ripple-Carry-Addierer.",
        ["First add A and B with one half adder. Then add CIN to that sum with a second half adder."] =
            "Addier zuerst A und B mit einem Halbaddierer. Dann addier CIN mit einem zweiten Halbaddierer zu dieser Summe.",
        ["There's a carry out if either half adder carried. They can never both carry, so one OR joins them."] =
            "Es gibt einen Übertrag, wenn einer der Halbaddierer einen hatte. Beide können nie gleichzeitig einen haben, also verbindet ein OR sie.",
        ["A = 1, B = 1 and CIN = 1. What are SUM and COUT?"] = "A = 1, B = 1 und CIN = 1. Was sind SUM und COUT?",
        ["SUM 1, COUT 1"] = "SUM 1, COUT 1",
        ["SUM 0, COUT 1"] = "SUM 0, COUT 1",
        ["SUM 1, COUT 0"] = "SUM 1, COUT 0",
        ["1 + 1 + 1 = 3, which is 11 in binary."] = "1 + 1 + 1 = 3, und das ist 11 in binär.",
        ["In a chain of full adders, where does COUT go?"] = "Wohin geht COUT in einer Kette von Volladdierern?",
        ["Into the next column's CIN"] = "In das CIN der nächsten Spalte",
        ["Back into its own A"] = "Zurück in sein eigenes A",
        ["Into its own SUM"] = "In sein eigenes SUM",
        ["The carry moves one column to the left, just like on paper."] =
            "Der Übertrag wandert eine Spalte nach links, genau wie auf Papier.",

        // ---- mux ----
        ["A switch for signals"] = "Eine Weiche für Signale",
        ["A multiplexer (MUX) picks one of two inputs and passes it through. SEL is the selector: SEL = 0 lets A through, SEL = 1 lets B through."] =
            "Ein Multiplexer (MUX) wählt einen von zwei Eingängen und lässt ihn durch. SEL ist der Wähler: SEL = 0 lässt A durch, SEL = 1 lässt B durch.",
        ["Processors are full of them: a MUX chooses which value goes into a register, which result an instruction returns, which colour a pixel gets."] =
            "Prozessoren sind voll davon: Ein MUX entscheidet, welcher Wert in ein Register kommt, welches Ergebnis ein Befehl liefert, welche Farbe ein Pixel bekommt.",
        ["Think of it as two gates that each let their input through only when it's chosen, and an OR that merges what comes out."] =
            "Stell es dir als zwei Gatter vor, die ihren Eingang nur durchlassen, wenn er gewählt ist, und ein OR, das zusammenführt, was herauskommt.",
        ["A AND (NOT SEL) is A when SEL is 0, and 0 otherwise."] = "A AND (NOT SEL) ist A, wenn SEL 0 ist, und sonst 0.",
        ["B AND SEL is B when SEL is 1, and 0 otherwise."] = "B AND SEL ist B, wenn SEL 1 ist, und sonst 0.",
        ["OR the two together."] = "Verknüpf die beiden mit OR.",
        ["SEL = 1, A = 0 and B = 1. What does OUT show?"] = "SEL = 1, A = 0 und B = 1. Was zeigt OUT?",
        ["SEL = 1 picks B, and B is 1."] = "SEL = 1 wählt B, und B ist 1.",
        ["What does A AND (NOT SEL) give when SEL is 1?"] = "Was ergibt A AND (NOT SEL), wenn SEL 1 ist?",
        ["Always 0"] = "Immer 0",
        ["NOT SEL is 0, and anything AND 0 is 0. That blocks A whenever B is chosen."] =
            "NOT SEL ist 0, und alles AND 0 ist 0. Das sperrt A, sobald B gewählt ist.",

        // ---- add2 ----
        ["Adding real numbers"] = "Echte Zahlen addieren",
        ["Two bits hold a number from 0 to 3: 00 = 0, 01 = 1, 10 = 2, 11 = 3. A0 and B0 are the low bits (worth 1), A1 and B1 the high bits (worth 2)."] =
            "Zwei Bits fassen eine Zahl von 0 bis 3: 00 = 0, 01 = 1, 10 = 2, 11 = 3. A0 und B0 sind die niedrigen Bits (Wert 1), A1 und B1 die hohen Bits (Wert 2).",
        ["Add column by column, just like on paper: the low column first, then the high column plus any carry. The last carry becomes S2."] =
            "Addier Spalte für Spalte, genau wie auf Papier: zuerst die niedrige Spalte, dann die hohe Spalte plus einen etwaigen Übertrag. Der letzte Übertrag wird zu S2.",
        ["The biggest possible sum is 3 + 3 = 6, which is 110 in binary."] =
            "Die größtmögliche Summe ist 3 + 3 = 6, und das ist 110 in binär.",
        ["Nothing carries into the low column, so a half adder is enough there."] =
            "In die niedrige Spalte kommt kein Übertrag, dort reicht also ein Halbaddierer.",
        ["The high column adds A1, B1 and the low column's carry: a job for a full adder."] =
            "Die hohe Spalte addiert A1, B1 und den Übertrag der niedrigen Spalte: ein Job für einen Volladdierer.",
        ["The high column's COUT is S2."] = "Das COUT der hohen Spalte ist S2.",
        ["What is 2 + 3 as a three-bit binary number?"] = "Was ist 2 + 3 als dreistellige Binärzahl?",
        ["2 + 3 = 5 = 4 + 1, which is 101."] = "2 + 3 = 5 = 4 + 1, also 101.",
        ["The low column carries a 1. Where does it go?"] = "Die niedrige Spalte hat einen Übertrag von 1. Wohin geht er?",
        ["Into the high column's CIN"] = "In das CIN der hohen Spalte",
        ["Straight to S2"] = "Direkt zu S2",
        ["Nowhere, it's dropped"] = "Nirgendwohin, er verfällt",
        ["It's added into the next column, just like carrying on paper."] =
            "Er wird in die nächste Spalte addiert, genau wie der Übertrag auf Papier.",

        // ---- eq3 ----
        ["Comparing numbers"] = "Zahlen vergleichen",
        ["Two numbers are equal when every one of their bits matches: A0 with B0, A1 with B1 and A2 with B2."] =
            "Zwei Zahlen sind gleich, wenn jedes ihrer Bits übereinstimmt: A0 mit B0, A1 mit B1 und A2 mit B2.",
        ["You already have a one-bit equality check: XNOR. Check each pair of bits, then make sure all three checks say yes."] =
            "Du hast schon eine Gleichheitsprüfung für ein Bit: XNOR. Prüf jedes Bitpaar und sorg dann dafür, dass alle drei Prüfungen Ja sagen.",
        ["Three XNORs, one per pair of bits."] = "Drei XNORs, eins pro Bitpaar.",
        ["Two ANDs combine three results: (x AND y) AND z."] = "Zwei ANDs verknüpfen drei Ergebnisse: (x AND y) AND z.",
        ["Watch the wiring: A0 pairs with B0, not with A1."] = "Achte auf die Verdrahtung: A0 gehört zu B0, nicht zu A1.",
        ["A = 101 and B = 100. Which bit is different?"] = "A = 101 und B = 100. Welches Bit ist verschieden?",
        ["Bit 0 (the lowest)"] = "Bit 0 (das niedrigste)",
        ["Bit 1"] = "Bit 1",
        ["Bit 2"] = "Bit 2",
        ["The rightmost bits are 1 and 0. The other two pairs match."] =
            "Die Bits ganz rechts sind 1 und 0. Die anderen beiden Paare stimmen überein.",
        ["Which gate tells you whether two bits are equal?"] = "Welches Gatter sagt dir, ob zwei Bits gleich sind?",
        ["XNOR is 1 when the bits match."] = "XNOR ist 1, wenn die Bits übereinstimmen.",

        // ---- m-delay ----
        ["Circuits that remember"] = "Schaltungen, die sich erinnern",
        ["So far every output followed the inputs instantly. To count, store or animate anything, a circuit needs memory."] =
            "Bisher folgte jeder Ausgang sofort den Eingängen. Um zu zählen, etwas zu speichern oder zu animieren, braucht eine Schaltung Speicher.",
        ["Clocked boards run in ticks. On each tick the logic settles, the outputs are read, and then every memory part stores what's on its input."] =
            "Getaktete Platinen laufen in Takten. In jedem Takt stabilisiert sich die Logik, die Ausgänge werden gelesen, und dann speichert jedes Speicherbauteil, was an seinem Eingang anliegt.",
        ["A REG (register) holds one bit. Its Q output shows what its D input was on the previous tick. Use Step on the board to move the clock one tick at a time, and the timing diagram to see every tick of the test."] =
            "Ein REG (Register) hält ein Bit. Sein Ausgang Q zeigt, was im vorigen Takt an seinem Eingang D lag. Mit „Schritt“ auf der Platine rückst du den Takt einzeln vor, und im Zeitdiagramm siehst du jeden Takt des Tests.",
        ["One REG does the whole job: IN into D, Q out to OUT."] = "Ein REG erledigt alles: IN in D, Q hinaus zu OUT.",
        ["Memory starts at 0, so OUT is 0 on the very first tick."] = "Speicher startet bei 0, also ist OUT im allerersten Takt 0.",
        ["Feeling brave? Use CLK and NAND gates wired in loops instead of the REG. Double-click a REG to see how it's done."] =
            "Mutig? Nimm statt des REG den CLK und NAND-Gatter, die in Schleifen verdrahtet sind. Doppelklick auf ein REG zeigt dir, wie es geht.",
        ["IN was 1 on the last tick and is 0 now. What does a REG wired to IN show on Q right now?"] =
            "IN war im letzten Takt 1 und ist jetzt 0. Was zeigt ein mit IN verbundenes REG gerade an Q?",
        ["Q shows what D was one tick ago."] = "Q zeigt, was D vor einem Takt war.",
        ["When does a REG store a new value?"] = "Wann speichert ein REG einen neuen Wert?",
        ["Whenever its input changes"] = "Immer wenn sich sein Eingang ändert",
        ["On every clock tick"] = "Bei jedem Takt",
        ["Only when the tests start"] = "Nur wenn die Tests starten",
        ["Memory parts only store on a tick, so the logic has time to settle first."] =
            "Speicherbauteile speichern nur im Takt, damit sich die Logik vorher stabilisieren kann.",

        // ---- m-toggle ----
        ["Feedback"] = "Rückkopplung",
        ["A wire may loop from a REG's output back into the logic that feeds its own input. That's feedback: the next value can depend on the current one."] =
            "Eine Leitung darf vom Ausgang eines REG zurück in die Logik führen, die seinen eigenen Eingang speist. Das ist Rückkopplung: Der nächste Wert kann vom aktuellen abhängen.",
        ["TOGGLE flips its stored bit on every tick where T is 1, and keeps it when T is 0."] =
            "TOGGLE dreht sein gespeichertes Bit in jedem Takt um, in dem T 1 ist, und behält es, wenn T 0 ist.",
        ["Ask yourself: given the current value Q and the input T, what should the next value be?"] =
            "Frag dich: Was soll bei aktuellem Wert Q und Eingang T der nächste Wert sein?",
        ["The next Q is Q when T is 0, and NOT Q when T is 1."] = "Das nächste Q ist Q, wenn T 0 ist, und NOT Q, wenn T 1 ist.",
        ["That's a gate you know: Q XOR T."] = "Das ist ein Gatter, das du kennst: Q XOR T.",
        ["Wire the REG's own q output back into that gate."] = "Führ den eigenen q-Ausgang des REG zurück in dieses Gatter.",
        ["Q is 1 and T is 1. What is Q after the tick?"] = "Q ist 1 und T ist 1. Was ist Q nach dem Takt?",
        ["T = 1 flips it."] = "T = 1 dreht es um.",
        ["Which gate flips a bit only when its other input is 1?"] = "Welches Gatter dreht ein Bit nur um, wenn sein anderer Eingang 1 ist?",
        ["X XOR 0 = X, and X XOR 1 = NOT X."] = "X XOR 0 = X und X XOR 1 = NOT X.",

        // ---- m-hold ----
        ["Load or keep"] = "Laden oder behalten",
        ["Real registers don't take a new value on every tick. They have a LOAD (or enable) signal: only when it's 1 do they store something new."] =
            "Echte Register übernehmen nicht in jedem Takt einen neuen Wert. Sie haben ein LOAD-Signal (oder Enable): Nur wenn es 1 ist, speichern sie etwas Neues.",
        ["When LOAD is 0 the register has to keep its value, which means feeding its own output back into itself."] =
            "Wenn LOAD 0 ist, muss das Register seinen Wert behalten – also seinen eigenen Ausgang in sich zurückführen.",
        ["So on every tick there's a choice between two values: the new D or the old Q. Choosing between two values is something you've already built."] =
            "In jedem Takt gibt es also eine Wahl zwischen zwei Werten: dem neuen D oder dem alten Q. Etwas, das zwischen zwei Werten wählt, hast du schon gebaut.",
        ["A MUX with LOAD on its SEL input."] = "Ein MUX mit LOAD an seinem SEL-Eingang.",
        ["When LOAD is 0, pass the REG's own Q. When it's 1, pass D."] =
            "Wenn LOAD 0 ist, lass das eigene Q des REG durch. Wenn es 1 ist, lass D durch.",
        ["Mind the MUX's pin order: A is picked when SEL is 0."] = "Achte auf die Pin-Reihenfolge des MUX: A wird gewählt, wenn SEL 0 ist.",
        ["LOAD = 0, D = 1, and the stored value is 0. What's stored after the tick?"] =
            "LOAD = 0, D = 1, und der gespeicherte Wert ist 0. Was ist nach dem Takt gespeichert?",
        ["LOAD is 0, so it keeps the 0."] = "LOAD ist 0, also behält es die 0.",
        ["What goes into the MUX's A input (picked when SEL is 0)?"] = "Was kommt in den Eingang A des MUX (gewählt, wenn SEL 0 ist)?",
        ["The REG's own Q"] = "Das eigene Q des REG",
        ["When LOAD is 0 the register keeps its value, so its own output is fed back in."] =
            "Wenn LOAD 0 ist, behält das Register seinen Wert, also wird sein eigener Ausgang zurückgeführt.",

        // ---- m-count ----
        ["Counting ticks"] = "Takte zählen",
        ["A counter is a register that adds 1 to itself. With two bits it counts 0, 1, 2, 3 and then wraps back to 0."] =
            "Ein Zähler ist ein Register, das 1 zu sich selbst addiert. Mit zwei Bits zählt er 0, 1, 2, 3 und springt dann zurück auf 0.",
        ["On each tick the next value is the current value plus EN: 1 while counting, 0 while paused. Adding one bit to a number is what a half adder does."] =
            "In jedem Takt ist der nächste Wert der aktuelle Wert plus EN: 1 beim Zählen, 0 in der Pause. Ein Bit zu einer Zahl addieren – genau das macht ein Halbaddierer.",
        ["Q0 flips on every counted tick. Q1 flips only when Q0 rolls over from 1 back to 0."] =
            "Q0 wechselt bei jedem gezählten Takt. Q1 wechselt nur, wenn Q0 von 1 zurück auf 0 springt.",
        ["Two REGs: one for Q0 and one for Q1."] = "Zwei REGs: eins für Q0 und eins für Q1.",
        ["One half adder for bit 0: Q0 + EN. Its SUM is the next Q0, and its CARRY moves on to bit 1."] =
            "Ein Halbaddierer für Bit 0: Q0 + EN. Sein SUM ist das nächste Q0, und sein CARRY geht weiter an Bit 1.",
        ["A second half adder for bit 1: Q1 + that carry. Its own carry is dropped, and that's the wrap-around."] =
            "Ein zweiter Halbaddierer für Bit 1: Q1 + dieser Übertrag. Sein eigener Übertrag verfällt – das ist der Überlauf zurück auf 0.",
        ["The count is 3 (Q1 = 1, Q0 = 1) and EN = 1. What is it after the tick?"] =
            "Der Zählerstand ist 3 (Q1 = 1, Q0 = 1) und EN = 1. Was ist er nach dem Takt?",
        ["Two bits can't hold 4, so the count wraps around to 0."] = "Zwei Bits können keine 4 fassen, also springt der Zähler auf 0 zurück.",
        ["When does Q1 change?"] = "Wann ändert sich Q1?",
        ["On every tick"] = "In jedem Takt",
        ["When Q0 and EN are both 1"] = "Wenn Q0 und EN beide 1 sind",
        ["When EN is 0"] = "Wenn EN 0 ist",
        ["That's exactly when bit 0 carries."] = "Genau dann hat Bit 0 einen Übertrag.",

        // ---- Career ----
        ["Apprentice"] = "Lehrling",
        ["Technician"] = "Techniker",
        ["Engineer"] = "Ingenieur",
        ["Senior engineer"] = "Senior-Ingenieur",
        ["Chip architect"] = "Chiparchitekt",
        ["Finish the previous lesson first."] = "Schließ zuerst die vorige Lektion ab.",
        ["Finish the tutorial to open the contract board."] = "Schließ das Tutorial ab, um die Auftragstafel zu öffnen.",
        ["Requires the rank {0}."] = "Erfordert den Rang {0}.",
        ["Finish first: {0}."] = "Erst abschließen: {0}.",
        ["Not on offer right now."] = "Derzeit nicht im Angebot.",

        // ---- Blueprints ----
        ["Your own chip, as you built it in the workshop."] = "Dein eigener Chip, so wie du ihn in der Werkstatt gebaut hast.",
        ["NAND is where everything starts. Every other part is built from NAND gates, so there's nothing smaller inside."] =
            "Mit NAND fängt alles an. Jedes andere Bauteil besteht aus NAND-Gattern, also steckt nichts Kleineres darin.",
        ["CLK is the clock itself: it reads 0 while the logic settles, then pulses to 1 on every tick."] =
            "CLK ist der Takt selbst: Er steht auf 0, während sich die Logik stabilisiert, und springt dann in jedem Takt kurz auf 1.",
        ["You build {0} yourself in the {1} lesson. Finish it and you can look inside here."] =
            "Du baust {0} selbst in der Lektion „{1}“. Schließ sie ab, dann kannst du hier hineinschauen.",
        ["You build {0} yourself in the {1} contract. Finish it and you can look inside here."] =
            "Du baust {0} selbst im Auftrag „{1}“. Schließ ihn ab, dann kannst du hier hineinschauen.",
        ["Your build from the {0} lesson."] = "Dein Aufbau aus der Lektion „{0}“.",
        ["Your build from the {0} contract."] = "Dein Aufbau aus dem Auftrag „{0}“.",
        ["{0} came from the {1} lesson, but your board from it isn't saved any more. Rebuild it there to see it here."] =
            "{0} stammt aus der Lektion „{1}“, aber deine Platine daraus ist nicht mehr gespeichert. Bau sie dort neu, um sie hier zu sehen.",
        ["{0} came from the {1} contract, but your board from it isn't saved any more. Rebuild it there to see it here."] =
            "{0} stammt aus dem Auftrag „{1}“, aber deine Platine daraus ist nicht mehr gespeichert. Bau sie dort neu, um sie hier zu sehen.",
        ["{0} is a basic part with nothing to look inside."] = "{0} ist ein Grundbauteil, in das man nicht hineinschauen kann.",
        ["REG is a basic part, but this is how you could build one from 9 NANDs and the clock: two latches in a row, a master-slave flip-flop."] =
            "REG ist ein Grundbauteil, aber so könntest du eins aus 9 NANDs und dem Takt bauen: zwei Latches hintereinander, ein Master-Slave-Flipflop.",

        // ---- Lock reasons ----
        ["Finish the basics first."] = "Schließ zuerst die Grundlagen ab.",

        ["This is the last lesson of the basics. Finish it and the contract board opens: real clients who pay up front."] =
            "Das ist die letzte Lektion der Grundlagen. Schaffst du sie, öffnet sich die Auftragstafel: echte Kunden, die im Voraus zahlen.",

        // ---------- The processor chapters ----------
        ["Numbers on buses"] = "Zahlen auf Bussen",
        ["One wire carries one bit. A 4-bit number needs four wires, and a processor moves numbers around all the time, so wiring them one bit at a time gets tiring fast."] =
            "Eine Leitung trägt ein Bit. Eine 4-Bit-Zahl braucht vier Leitungen, und ein Prozessor schiebt ständig Zahlen herum, also wird es schnell mühsam, sie Bit für Bit zu verdrahten.",
        ["A bus is a bundle of wires drawn as one thick trace. It carries a whole number, and the board shows its value. Bus pins are drawn as tall pads and connect only to buses of the same width."] =
            "Ein Bus ist ein Bündel von Leitungen, gezeichnet als eine dicke Leiterbahn. Er trägt eine ganze Zahl, und die Platine zeigt ihren Wert. Bus-Pins sind hohe Pads und verbinden sich nur mit Bussen derselben Breite.",
        ["When you need the bits themselves, SPLIT4 unbundles a bus into its four wires, and JOIN4 bundles four wires back into a bus."] =
            "Wenn du die einzelnen Bits brauchst, teilt SPLIT4 einen Bus in seine vier Leitungen auf, und JOIN4 bündelt vier Leitungen wieder zu einem Bus.",
        ["Bit 0 of A becomes bit 1 of D, bit 1 becomes bit 2, and so on. Bit 3 falls off the top: that's C."] =
            "Bit 0 von A wird Bit 1 von D, Bit 1 wird Bit 2 und so weiter. Bit 3 fällt oben heraus: Das ist C.",
        ["Nothing goes into bit 0 of D. An unwired pin reads 0, which is exactly what doubling needs."] =
            "In Bit 0 von D kommt nichts. Ein unverbundener Pin liest 0, und genau das braucht das Verdoppeln.",
        ["Click the A terminal to count it up and watch D: 1, 2, 3 become 2, 4, 6."] =
            "Klick auf den Anschluss A, um hochzuzählen, und beobachte D: Aus 1, 2, 3 wird 2, 4, 6.",
        ["A = 6 (0110). What is D?"] = "A = 6 (0110). Was ist D?",
        ["Every bit moves up one place: 0110 becomes 1100 = 12."] = "Jedes Bit rückt eine Stelle nach oben: Aus 0110 wird 1100 = 12.",
        ["Which part turns a 4-bit bus into four separate wires?"] = "Welches Bauteil macht aus einem 4-Bit-Bus vier einzelne Leitungen?",
        ["SPLIT4 splits a bus apart; JOIN4 does the opposite."] = "SPLIT4 teilt einen Bus auf; JOIN4 macht das Gegenteil.",
        ["Adding bigger numbers"] = "Größere Zahlen addieren",
        ["One wire holds one bit, so a bigger number travels on several wires side by side. Four wires make a 4-bit number: A0 is worth 1, A1 is worth 2, A2 is worth 4 and A3 is worth 8. That gives 0 to 15."] = "Eine Leitung trägt ein Bit, also läuft eine größere Zahl auf mehreren Leitungen nebeneinander. Vier Leitungen ergeben eine 4-Bit-Zahl: A0 zählt 1, A1 zählt 2, A2 zählt 4 und A3 zählt 8. Das ergibt 0 bis 15.",
        ["You add 4-bit numbers the way you add on paper: column by column from the right, carrying into the next column. Each column is a full adder, which adds its two bits plus the carry coming in."] = "4-Bit-Zahlen addierst du wie auf Papier: Spalte für Spalte von rechts, mit Übertrag in die nächste Spalte. Jede Spalte ist ein Volladdierer, der seine zwei Bits plus den eingehenden Übertrag addiert.",
        ["Chain four full adders and the carry ripples from bit 0 up to bit 3. That's a ripple-carry adder, the simplest way computers add."] = "Verkette vier Volladdierer, und der Übertrag wandert von Bit 0 bis Bit 3. Das ist ein Ripple-Carry-Addierer, die einfachste Art, wie Computer addieren.",
        ["Wire each full adder's COUT into the CIN of the adder for the next bit up."] = "Verbinde COUT jedes Volladdierers mit CIN des Addierers für das nächsthöhere Bit.",
        ["The first adder's carry in is the level's CIN, and the last adder's carry out is COUT."] = "Der Übertrag-Eingang des ersten Addierers ist das CIN des Levels, der Übertrag-Ausgang des letzten ist COUT.",
        ["Flip a few inputs by hand: set A to 15 and B to 1, and watch the carry ripple all the way up."] = "Schalte ein paar Eingänge von Hand: Setz A auf 15 und B auf 1 und sieh zu, wie der Übertrag ganz nach oben wandert.",
        ["A3 A2 A1 A0 = 0 1 1 0. What number is A?"] = "A3 A2 A1 A0 = 0 1 1 0. Welche Zahl ist A?",
        ["A2 is worth 4 and A1 is worth 2, so A = 4 + 2 = 6."] = "A2 zählt 4 und A1 zählt 2, also A = 4 + 2 = 6.",
        ["What do you get for 9 + 9 with CIN = 0?"] = "Was ergibt 9 + 9 mit CIN = 0?",
        ["9 + 9 = 18 = 16 + 2. Four bits only hold the 2; the 16 goes out as COUT."] = "9 + 9 = 18 = 16 + 2. Vier Bits fassen nur die 2; die 16 geht als COUT hinaus.",
        ["Counting up"] = "Hochzählen",
        ["Adding 1 is so common that processors have a circuit just for it. The program counter uses one to step from one instruction to the next."] = "Plus 1 kommt so oft vor, dass Prozessoren eine eigene Schaltung dafür haben. Der Befehlszähler geht damit von einem Befehl zum nächsten.",
        ["You don't need full adders for it. The first column adds A0 + 1, and every column after that only adds its bit and the carry from below: two bits, so a half adder will do."] = "Volladdierer brauchst du dafür nicht. Die erste Spalte rechnet A0 + 1, und jede Spalte danach addiert nur ihr Bit und den Übertrag von unten: zwei Bits, also reicht ein Halbaddierer.",
        ["Adding 1 to bit 0 just flips it, and it carries when A0 was 1."] = "1 zu Bit 0 zu addieren dreht es einfach um, und es gibt einen Übertrag, wenn A0 1 war.",
        ["There's no constant 1 to wire in, and you don't need one: the new bit 0 is NOT A0, and A0 itself is the carry into bit 1."] = "Eine feste 1 zum Anschließen gibt es nicht, und du brauchst auch keine: Das neue Bit 0 ist NOT A0, und A0 selbst ist der Übertrag in Bit 1.",
        ["C is the carry out of the top bit: 15 + 1 wraps to 0 with C = 1."] = "C ist der Übertrag aus dem obersten Bit: 15 + 1 springt auf 0 mit C = 1.",
        ["A = 7 (0111). What is A + 1?"] = "A = 7 (0111). Was ist A + 1?",
        ["0111 + 1: every 1 turns into 0 and carries, until the 0 in bit 3 takes it. 8 = 1000."] = "0111 + 1: Jede 1 wird zu 0 und gibt einen Übertrag weiter, bis die 0 in Bit 3 ihn aufnimmt. 8 = 1000.",
        ["When does bit 2 of the result change?"] = "Wann ändert sich Bit 2 des Ergebnisses?",
        ["Always"] = "Immer",
        ["When A1 and A0 are both 1"] = "Wenn A1 und A0 beide 1 sind",
        ["When A2 is 1"] = "Wenn A2 1 ist",
        ["The carry reaches bit 2 only when both bits below it are 1."] = "Der Übertrag erreicht Bit 2 nur, wenn beide Bits darunter 1 sind.",
        ["Subtracting by adding"] = "Subtrahieren durch Addieren",
        ["Computers don't need a separate subtracting circuit. With 4 bits, numbers wrap around: 15 + 1 is 0. So subtracting 1 is the same as adding 15, and subtracting B is the same as adding 16 − B."] = "Computer brauchen keine eigene Schaltung zum Subtrahieren. Mit 4 Bits laufen Zahlen im Kreis: 15 + 1 ist 0. Also ist 1 abziehen dasselbe wie 15 addieren, und B abziehen dasselbe wie 16 − B addieren.",
        ["16 − B is easy to make: flip every bit of B (that gives 15 − B) and add 1. This trick is called two's complement, and it's how practically every processor subtracts."] = "16 − B ist leicht zu bekommen: Dreh jedes Bit von B um (das ergibt 15 − B) und addiere 1. Dieser Trick heißt Zweierkomplement, und so subtrahiert praktisch jeder Prozessor.",
        ["So A − B = A + NOT B + 1. Your ADD4 already has a carry input for the + 1."] = "Also ist A − B = A + NOT B + 1. Dein ADD4 hat schon einen Übertrag-Eingang für das + 1.",
        ["XOR with SUB flips each bit of B only when SUB is 1, and passes it through unchanged when SUB is 0."] = "XOR mit SUB dreht jedes Bit von B nur um, wenn SUB 1 ist, und lässt es unverändert durch, wenn SUB 0 ist.",
        ["Feed SUB into the adder's CIN too: that's the + 1 when subtracting, and + 0 when adding."] = "Führ SUB auch in CIN des Addierers: Das ist das + 1 beim Subtrahieren und + 0 beim Addieren.",
        ["How do you get 16 − 5 from 5 (0101)?"] = "Wie bekommst du 16 − 5 aus 5 (0101)?",
        ["Flip its bits and add 1"] = "Bits umdrehen und 1 addieren",
        ["Shift it left"] = "Nach links schieben",
        ["Add 5 again"] = "Noch einmal 5 addieren",
        ["Flipped, 0101 is 1010 = 10. Add 1 and you have 11 = 16 − 5."] = "Umgedreht ist 0101 gleich 1010 = 10. Plus 1 ergibt 11 = 16 − 5.",
        ["SUB = 1, A = 3, B = 5. What is S?"] = "SUB = 1, A = 3, B = 5. Was ist S?",
        ["3 − 5 = −2, which wraps around to 16 − 2 = 14."] = "3 − 5 = −2, und das läuft herum zu 16 − 2 = 14.",
        ["Is it zero?"] = "Ist es null?",
        ["After a calculation, a program often needs to know whether the result was 0. Did the countdown run out? Were the two numbers equal (is A − B zero)?"] = "Nach einer Rechnung muss ein Programm oft wissen, ob das Ergebnis 0 war. Ist der Countdown abgelaufen? Waren die zwei Zahlen gleich (ist A − B null)?",
        ["Processors keep the answer in a one-bit zero flag. Your processor will use it to decide whether to jump."] = "Prozessoren merken sich die Antwort in einem Ein-Bit-Nullflag. Dein Prozessor entscheidet damit, ob er springt.",
        ["A is 0 when no bit is 1. OR tells you if any bit is 1."] = "A ist 0, wenn kein Bit 1 ist. OR sagt dir, ob irgendein Bit 1 ist.",
        ["Three gates and a NOT do it, or fewer if you pick your gates well."] = "Drei Gatter und ein NOT reichen, oder weniger, wenn du die Gatter geschickt wählst.",
        ["Which A gives Z = 1?"] = "Welches A ergibt Z = 1?",
        ["Only 0000 is zero."] = "Nur 0000 ist null.",
        ["A − B gives Z = 1. What do you know?"] = "A − B ergibt Z = 1. Was weißt du?",
        ["A is bigger"] = "A ist größer",
        ["B is zero"] = "B ist null",
        ["The difference is zero only when the two numbers are the same."] = "Die Differenz ist nur null, wenn beide Zahlen gleich sind.",
        ["Choosing a whole number"] = "Eine ganze Zahl auswählen",
        ["A processor is full of choices: keep the adder's result or the AND result? Count up or jump? Each choice is a selector, a MUX, and for 4-bit numbers you need four of them working together."] = "Ein Prozessor steckt voller Entscheidungen: das Ergebnis des Addierers behalten oder das des AND? Hochzählen oder springen? Jede Entscheidung ist ein Wähler, ein MUX, und für 4-Bit-Zahlen brauchst du vier davon, die zusammenarbeiten.",
        ["All four share the same SEL, so the whole number switches at once."] = "Alle vier teilen sich dasselbe SEL, damit die ganze Zahl auf einmal umschaltet.",
        ["MUX picks A when SEL is 0 and B when SEL is 1. Use one per bit."] = "MUX nimmt A, wenn SEL 0 ist, und B, wenn SEL 1 ist. Nimm einen pro Bit.",
        ["Wire SEL to all four MUXes. Ctrl + drop keeps the wire for more pins."] = "Verbinde SEL mit allen vier MUX. Mit Strg beim Loslassen behältst du die Leitung für weitere Pins.",
        ["SEL = 1, A = 3, B = 12. What is O?"] = "SEL = 1, A = 3, B = 12. Was ist O?",
        ["SEL = 1 picks B."] = "SEL = 1 wählt B.",
        ["How many MUX parts does an 8-bit selector need?"] = "Wie viele MUX braucht ein 8-Bit-Wähler?",
        ["One for each bit."] = "Einen für jedes Bit.",
        ["The arithmetic logic unit"] = "Das Rechenwerk",
        ["Every processor has an ALU: one unit that can do several different sums and logic operations, picked by a few control bits. Ours knows four, chosen by F1 F0."] = "Jeder Prozessor hat eine ALU: eine Einheit, die verschiedene Rechen- und Logikoperationen kann, ausgewählt durch ein paar Steuerbits. Unsere kennt vier, gewählt durch F1 F0.",
        ["There's no cleverness in picking one: the ALU works out every answer at the same time and then selects the one F asks for. Hardware is cheap, and it's faster than deciding first."] = "Beim Auswählen steckt keine Schlauheit dahinter: Die ALU rechnet alle Antworten gleichzeitig aus und wählt dann die, nach der F fragt. Hardware ist billig, und das ist schneller, als vorher zu entscheiden.",
        ["AND and OR work bit by bit: R0 = A0 AND B0, R1 = A1 AND B1, and so on."] = "AND und OR arbeiten Bit für Bit: R0 = A0 AND B0, R1 = A1 AND B1 und so weiter.",
        ["ADDSUB4 covers both 00 and 01: F0 is exactly its SUB input."] = "ADDSUB4 deckt 00 und 01 ab: F0 ist genau sein SUB-Eingang.",
        ["F1 chooses between arithmetic (0) and logic (1). F0 chooses between AND and OR within the logic."] = "F1 wählt zwischen Rechnen (0) und Logik (1). F0 wählt innerhalb der Logik zwischen AND und OR.",
        ["C is 0 for the logic operations. Z comes from the final result, so it goes after the selectors."] = "C ist bei den Logikoperationen 0. Z kommt vom Endergebnis, also gehört es hinter die Wähler.",
        ["F1 F0 = 10, A = 6 (0110), B = 3 (0011). What is R?"] = "F1 F0 = 10, A = 6 (0110), B = 3 (0011). Was ist R?",
        ["AND bit by bit: 0110 AND 0011 = 0010 = 2."] = "AND Bit für Bit: 0110 AND 0011 = 0010 = 2.",
        ["Which F gives Z = 1 for A = 5, B = 5?"] = "Welches F ergibt Z = 1 für A = 5, B = 5?",
        ["00 (add)"] = "00 (addieren)",
        ["01 (subtract)"] = "01 (subtrahieren)",
        ["A whole number that stays"] = "Eine ganze Zahl, die bleibt",
        ["The values in a processor have to live somewhere between instructions. A register is a row of memory cells that hold one number together."] = "Die Werte in einem Prozessor müssen zwischen den Befehlen irgendwo wohnen. Ein Register ist eine Reihe von Speicherzellen, die zusammen eine Zahl halten.",
        ["Like HOLD, a register only takes a new value when told to. Otherwise it keeps what it has, tick after tick."] = "Wie HOLD übernimmt ein Register nur dann einen neuen Wert, wenn es dazu aufgefordert wird. Sonst behält es seinen Wert, Takt für Takt.",
        ["Four HOLDs side by side, all listening to the same LOAD."] = "Vier HOLDs nebeneinander, die alle auf dasselbe LOAD hören.",
        ["Run the clock with Step and watch Q change only on ticks where LOAD is 1."] = "Lass den Takt mit Schritt laufen und sieh zu, wie sich Q nur in Takten ändert, in denen LOAD 1 ist.",
        ["Q is 9. On the next tick LOAD = 0 and D = 4. What is Q after the tick?"] = "Q ist 9. Im nächsten Takt sind LOAD = 0 und D = 4. Was ist Q nach dem Takt?",
        ["With LOAD at 0, the register keeps its value."] = "Mit LOAD auf 0 behält das Register seinen Wert.",
        ["How many bits of memory does REG4 hold?"] = "Wie viele Bits Speicher hat REG4?",
        ["One bit per memory cell, four cells."] = "Ein Bit pro Speicherzelle, vier Zellen.",
        ["Where am I in the program?"] = "Wo im Programm bin ich?",
        ["A program is a list of instructions stored at addresses 0, 1, 2 and so on. The program counter, PC, holds the address of the instruction running now."] = "Ein Programm ist eine Liste von Befehlen an den Adressen 0, 1, 2 und so weiter. Der Befehlszähler PC hält die Adresse des Befehls, der gerade läuft.",
        ["Normally PC just counts up, so instructions run one after another. A jump instruction loads a new address into it, so the program can loop or skip ahead."] = "Normalerweise zählt PC einfach hoch, also laufen die Befehle nacheinander. Ein Sprungbefehl lädt eine neue Adresse hinein, damit das Programm Schleifen drehen oder etwas überspringen kann.",
        ["The register's output goes through INC4 and back into its input: that's the counting."] = "Der Ausgang des Registers geht durch INC4 und zurück in seinen Eingang: Das ist das Zählen.",
        ["MUX4 decides what goes back in: the incremented value, or A when JUMP is 1."] = "MUX4 entscheidet, was zurückgeht: der erhöhte Wert, oder A, wenn JUMP 1 ist.",
        ["Plain REGs store every tick, so you don't need a LOAD here."] = "Einfache REGs speichern in jedem Takt, also brauchst du hier kein LOAD.",
        ["PC = 6 and JUMP = 0. What is PC on the next tick?"] = "PC = 6 und JUMP = 0. Was ist PC im nächsten Takt?",
        ["Without a jump it counts up by one."] = "Ohne Sprung zählt er um eins hoch.",
        ["PC = 15 and JUMP = 0. What is PC on the next tick?"] = "PC = 15 und JUMP = 0. Was ist PC im nächsten Takt?",
        ["Four bits can't hold 16, so it wraps around to 0."] = "Vier Bits fassen keine 16, also springt er auf 0.",
        ["A running total"] = "Eine laufende Summe",
        ["Simple processors keep their working value in one special register, the accumulator. Every calculation takes the accumulator and one more number, and puts the result back into the accumulator."] = "Einfache Prozessoren halten ihren Arbeitswert in einem besonderen Register, dem Akkumulator. Jede Rechnung nimmt den Akkumulator und eine weitere Zahl und legt das Ergebnis zurück in den Akkumulator.",
        ["That's a loop: the register feeds the ALU, and the ALU feeds the register. It's allowed because the register only changes on the clock tick."] = "Das ist eine Schleife: Das Register speist die ALU, und die ALU speist das Register. Das ist erlaubt, weil sich das Register nur im Takt ändert.",
        ["REG4 holds ACC. Its output goes to the ALU's A and to the outputs."] = "REG4 hält ACC. Sein Ausgang geht an A der ALU und an die Ausgänge.",
        ["N goes to the ALU's B, and WRITE to the register's LOAD."] = "N geht an B der ALU, und WRITE an LOAD des Registers.",
        ["ACC = 5. F1 F0 = 00, N = 4, WRITE = 1. What is ACC after the tick?"] = "ACC = 5. F1 F0 = 00, N = 4, WRITE = 1. Was ist ACC nach dem Takt?",
        ["ACC = 5. F1 F0 = 01, N = 4, WRITE = 0. What is ACC after the tick?"] = "ACC = 5. F1 F0 = 01, N = 4, WRITE = 0. Was ist ACC nach dem Takt?",
        ["WRITE is 0, so nothing is stored."] = "WRITE ist 0, also wird nichts gespeichert.",
        ["Reading an instruction"] = "Einen Befehl lesen",
        ["A processor reads its program as numbers. Each instruction here is 7 bits: a 3-bit opcode that says what to do, and a 4-bit number N to do it with. LDI 5, \"load 5\", is opcode 1 with N = 5."] = "Ein Prozessor liest sein Programm als Zahlen. Jeder Befehl hier hat 7 Bits: einen 3-Bit-Opcode, der sagt, was zu tun ist, und eine 4-Bit-Zahl N, mit der es getan wird. LDI 5, „lade 5“, ist Opcode 1 mit N = 5.",
        ["The decoder turns the opcode into control lines, the wires that switch the rest of the processor: should the accumulator change? Should the ALU add or subtract? Should we jump?"] = "Der Decoder macht aus dem Opcode Steuerleitungen, die Leitungen, die den Rest des Prozessors schalten: Soll sich der Akkumulator ändern? Soll die ALU addieren oder subtrahieren? Sollen wir springen?",
        ["Good instruction sets are numbered to make decoding cheap. Here the ALU's F bits are just bits of the opcode."] = "Gute Befehlssätze sind so nummeriert, dass das Dekodieren billig ist. Hier sind die F-Bits der ALU einfach Bits des Opcodes.",
        ["WRITE is 1 for opcodes 1 to 5. PASS only for LDI (1)."] = "WRITE ist 1 für die Opcodes 1 bis 5. PASS nur für LDI (1).",
        ["F0 is OP0 and F1 is OP2, for every opcode."] = "F0 ist OP0 und F1 ist OP2, für jeden Opcode.",
        ["JUMP is 1 for JMP (6), and for JZ (7) only when Z is 1."] = "JUMP ist 1 für JMP (6), und für JZ (7) nur, wenn Z 1 ist.",
        ["Which opcode is SUB?"] = "Welcher Opcode ist SUB?",
        ["OP = 7 (JZ) and Z = 0. What is JUMP?"] = "OP = 7 (JZ) und Z = 0. Was ist JUMP?",
        ["JZ only jumps when the accumulator is zero."] = "JZ springt nur, wenn der Akkumulator null ist.",
        ["A processor that runs a program"] = "Ein Prozessor, der ein Programm ausführt",
        ["This is it: a whole processor. Each tick it fetches the instruction at address PC, decodes it, executes it, and moves PC on. Fetch, decode, execute: every CPU ever made works this way, just faster and wider."] = "Das ist es: ein ganzer Prozessor. In jedem Takt holt er den Befehl an Adresse PC, dekodiert ihn, führt ihn aus und setzt PC weiter. Holen, dekodieren, ausführen: So arbeitet jede CPU, die je gebaut wurde, nur schneller und breiter.",
        ["The test plays a real program into your processor from program memory. It uses every instruction, including a loop with a conditional jump."] = "Der Test spielt ein echtes Programm aus dem Programmspeicher in deinen Prozessor. Es benutzt jeden Befehl, einschließlich einer Schleife mit bedingtem Sprung.",
        ["If your processor goes wrong, the program goes off the rails: PC or ACC won't match on the next tick."] = "Wenn dein Prozessor sich verrechnet, gerät das Programm aus der Spur: PC oder ACC stimmen im nächsten Takt nicht.",
        ["Start with the accumulator lesson's wiring, then add DECODE to drive the ALU and WRITE."] = "Fang mit der Verdrahtung aus der Akkumulator-Lektion an und nimm dann DECODE dazu, um die ALU und WRITE zu steuern.",
        ["LDI loads N directly: put a MUX4 in front of the register, picking N when PASS is 1."] = "LDI lädt N direkt: Setz ein MUX4 vor das Register, das N wählt, wenn PASS 1 ist.",
        ["N is also the jump address: wire it to the program counter's A. Z comes from ZERO4 on ACC."] = "N ist auch die Sprungadresse: Verbinde es mit A des Befehlszählers. Z kommt von ZERO4 an ACC.",
        ["The program runs LDI 5, then ADD 3. What is ACC after both?"] = "Das Programm führt LDI 5 und dann ADD 3 aus. Was ist ACC danach?",
        ["Load 5, then add 3."] = "Lade 5, dann addiere 3.",
        ["PC = 8, the instruction is JZ 11, and ACC = 0. What is PC next?"] = "PC = 8, der Befehl ist JZ 11 und ACC = 0. Was ist PC als Nächstes?",
        ["ACC is zero, so JZ jumps to 11."] = "ACC ist null, also springt JZ zu 11.",

        // ---------- Input and output, Bitsy 2 ----------
        ["Talking to the world"] = "Mit der Welt reden",
        ["So far your processor can only change its own accumulator. Real processors read buttons, sensors and keyboards, and drive motors, lights and screens. They do it through ports: a few wires in, a few wires out."] = "Bisher kann dein Prozessor nur seinen eigenen Akkumulator ändern. Echte Prozessoren lesen Tasten, Sensoren und Tastaturen und steuern Motoren, Lichter und Bildschirme. Das geht über Ports: ein paar Leitungen hinein, ein paar hinaus.",
        ["Two instructions do the job here. IN copies what the sensors read into ACC, where the program can work with it. OUT copies ACC to the output port, which holds it for the motors until the next OUT."] = "Zwei Befehle erledigen das hier. IN kopiert, was die Sensoren lesen, in ACC, wo das Programm damit arbeiten kann. OUT kopiert ACC auf den Ausgangsport, der es für die Motoren bis zum nächsten OUT hält.",
        ["Eight opcodes need three bits; ten need four. The new bit OP3 tells the old instructions (OP3 = 0) apart from the new ones."] = "Acht Opcodes brauchen drei Bits; zehn brauchen vier. Das neue Bit OP3 unterscheidet die alten Befehle (OP3 = 0) von den neuen.",
        ["When OP3 is 0, every output is DECODE's. When it's 1, WRITE, PASS, F0, F1 and JUMP must all be 0: AND each with NOT OP3."] = "Wenn OP3 0 ist, kommt jeder Ausgang von DECODE. Wenn es 1 ist, müssen WRITE, PASS, F0, F1 und JUMP alle 0 sein: Verknüpf jeden mit NOT OP3 per AND.",
        ["IN is opcode 8 = 1000, OUT is 9 = 1001. Both have OP3 = 1 and OP2 = OP1 = 0; OP0 tells them apart."] = "IN ist Opcode 8 = 1000, OUT ist 9 = 1001. Beide haben OP3 = 1 und OP2 = OP1 = 0; OP0 unterscheidet sie.",
        ["Which opcode is OUT?"] = "Welcher Opcode ist OUT?",
        ["IN is 8 and OUT is 9."] = "IN ist 8 und OUT ist 9.",
        ["OP = 12. What does the decoder do?"] = "OP = 12. Was macht der Decoder?",
        ["The same as 4 (AND)"] = "Dasselbe wie bei 4 (AND)",
        ["Nothing: all outputs are 0"] = "Nichts: Alle Ausgänge sind 0",
        ["Opcodes 10 to 15 do nothing on this processor."] = "Die Opcodes 10 bis 15 tun auf diesem Prozessor nichts.",
        ["A processor with senses"] = "Ein Prozessor mit Sinnen",
        ["Two small changes turn your core into one that can sense and act. On an IN instruction, ACC must take the value of the IN port: one more MUX4 in front of the accumulator picks it. And ACC has to load on IN as well as on WRITE."] = "Zwei kleine Änderungen machen aus deinem Kern einen, der wahrnehmen und handeln kann. Bei einem IN-Befehl muss ACC den Wert des IN-Ports übernehmen: Ein weiterer MUX4 vor dem Akkumulator wählt ihn aus. Und ACC muss bei IN ebenso laden wie bei WRITE.",
        ["The output port is a REG4 of its own. Its D is ACC; it loads only on OUT. Whatever it holds stays on the OUT pins, so a motor keeps running while the program gets on with other things."] = "Der Ausgangsport ist ein eigenes REG4. Sein D ist ACC; es lädt nur bei OUT. Was es hält, bleibt an den OUT-Pins, sodass ein Motor weiterläuft, während das Programm anderes erledigt.",
        ["Start from your CPU core: double-click it in a contract to look inside, or rebuild it here."] = "Fang mit deinem CPU-Kern an: Doppelklick ihn in einem Auftrag, um hineinzusehen, oder bau ihn hier neu.",
        ["The test plays a program with IN and OUT while the sensors change every few ticks."] = "Der Test spielt ein Programm mit IN und OUT ab, während sich die Sensoren alle paar Takte ändern.",
        ["ACC = 5 and the instruction is OUT. What happens to ACC?"] = "ACC = 5 und der Befehl ist OUT. Was passiert mit ACC?",
        ["It becomes 0"] = "Es wird 0",
        ["It stays 5"] = "Es bleibt 5",
        ["It takes IN"] = "Es übernimmt IN",
        ["OUT only copies ACC to the port. ACC doesn't change."] = "OUT kopiert ACC nur auf den Port. ACC ändert sich nicht.",
        ["The program did OUT with ACC = 3, then LDI 7. What does the OUT port show?"] = "Das Programm hat OUT mit ACC = 3 ausgeführt, dann LDI 7. Was zeigt der OUT-Port?",
        ["The port keeps what it got on the last OUT until the next one."] = "Der Port behält, was er beim letzten OUT bekommen hat, bis zum nächsten.",

        // ---------- BytePC: the bus, load and store, memory-mapped I/O, boot ----------
        ["One line per address"] =
            "Eine Leitung pro Adresse",
        ["Memory gives every word a number, its address. To write a word, the address has to wake up exactly one of them."] =
            "Speicher gibt jedem Wort eine Nummer, seine Adresse. Um ein Wort zu schreiben, muss die Adresse genau eines davon aufwecken.",
        ["A decoder does that: two address bits give four combinations, and each combination switches on its own output line. Address 2 (A1 = 1, A0 = 0) lights Y2 and nothing else."] =
            "Das macht ein Decoder: Zwei Adressbits ergeben vier Kombinationen, und jede Kombination schaltet ihre eigene Ausgangsleitung ein. Adresse 2 (A1 = 1, A0 = 0) lässt Y2 leuchten und sonst nichts.",
        ["EN (enable) switches the whole decoder off. That's how memory writes only when it's told to."] =
            "EN (Freigabe) schaltet den ganzen Decoder ab. So schreibt Speicher nur, wenn er dazu aufgefordert wird.",
        ["Each output is an AND of three things: EN and the two address bits, some of them flipped."] =
            "Jeder Ausgang ist ein AND aus drei Dingen: EN und den zwei Adressbits, einige davon umgedreht.",
        ["Y0 needs NOT A0 and NOT A1. Y3 needs A0 and A1."] =
            "Y0 braucht NOT A0 und NOT A1. Y3 braucht A0 und A1.",
        ["Two NOTs are enough for the whole decoder: share them."] =
            "Zwei NOTs reichen für den ganzen Decoder: Teile sie.",
        ["A1 = 0, A0 = 1, EN = 1. Which output is 1?"] =
            "A1 = 0, A0 = 1, EN = 1. Welcher Ausgang ist 1?",
        ["A1 A0 = 01 is address 1."] =
            "A1 A0 = 01 ist Adresse 1.",
        ["How many outputs does a decoder with 3 address bits need?"] =
            "Wie viele Ausgänge braucht ein Decoder mit 3 Adressbits?",
        ["3 bits give 2 × 2 × 2 = 8 addresses."] =
            "3 Bits ergeben 2 × 2 × 2 = 8 Adressen.",
        ["Speak only when asked"] =
            "Nur reden, wenn man gefragt wird",
        ["A bus is a set of wires that many devices share: the processor, the memory, the keyboard. Only one of them may put a number on it at a time."] =
            "Ein Bus ist ein Satz Leitungen, den sich viele Geräte teilen: der Prozessor, der Speicher, die Tastatur. Nur eines davon darf gleichzeitig eine Zahl darauflegen.",
        ["So every device that can talk on the bus sits behind a driver with an output enable, OE. While OE is 0 the device stays silent, and when it's picked, OE goes to 1 and its number gets through."] =
            "Deshalb sitzt jedes Gerät, das auf dem Bus sprechen kann, hinter einem Treiber mit Ausgangsfreigabe, OE. Solange OE 0 ist, schweigt das Gerät; wird es ausgewählt, geht OE auf 1 und seine Zahl kommt durch.",
        ["Real drivers let go of the wires completely when they're silent. Here a silent driver shows 0, which comes to the same thing once the bus is built."] =
            "Echte Treiber lassen die Leitungen ganz los, wenn sie schweigen. Hier zeigt ein schweigender Treiber 0, was aufs Gleiche hinausläuft, sobald der Bus gebaut ist.",
        ["A AND 1 is A, and A AND 0 is 0: an AND gate is a switch."] =
            "A UND 1 ist A, und A UND 0 ist 0: Ein UND-Gatter ist ein Schalter.",
        ["Split D, give each bit its own AND with OE, and join the results."] =
            "Teil D auf, gib jedem Bit sein eigenes UND mit OE und füge die Ergebnisse wieder zusammen.",
        ["D = 9 and OE = 0. What is Q?"] =
            "D = 9 und OE = 0. Was ist Q?",
        ["The driver is silent, so it shows 0."] =
            "Der Treiber schweigt, also zeigt er 0.",
        ["Why can't two devices drive the bus at once?"] =
            "Warum dürfen nicht zwei Geräte gleichzeitig auf den Bus?",
        ["The wires can only carry one number, so the reader would get a mix of both."] =
            "Die Leitungen können nur eine Zahl tragen, der Leser bekäme eine Mischung aus beiden.",
        ["Their numbers would mix into garbage"] =
            "Ihre Zahlen würden sich zu Unsinn vermischen",
        ["The bus would get too slow"] =
            "Der Bus würde zu langsam",
        ["It's fine, they take turns"] =
            "Das geht, sie wechseln sich ab",
        ["Many voices, one line"] =
            "Viele Stimmen, eine Leitung",
        ["Behind their drivers, all devices but one show 0. Join their outputs with OR and you get exactly the one that's talking: anything OR 0 is itself."] =
            "Hinter ihren Treibern zeigen alle Geräte bis auf eines 0. Verbinde ihre Ausgänge mit ODER, und du bekommst genau das, das gerade spricht: Alles ODER 0 ist es selbst.",
        ["That OR is the bus. With more devices you chain more of them: the bus is A OR B OR C OR whatever else is plugged in."] =
            "Dieses ODER ist der Bus. Mit mehr Geräten hängst du mehr davon hintereinander: Der Bus ist A ODER B ODER C ODER was sonst noch eingesteckt ist.",
        ["Bit by bit: Q0 is A0 OR B0, and so on."] =
            "Bit für Bit: Q0 ist A0 ODER B0, und so weiter.",
        ["Two SPLIT4s, four ORs and a JOIN4."] =
            "Zwei SPLIT4, vier ODER und ein JOIN4.",
        ["Device A shows 6, device B is silent. What does the bus carry?"] =
            "Gerät A zeigt 6, Gerät B schweigt. Was trägt der Bus?",
        ["6 OR 0 is 6."] =
            "6 ODER 0 ist 6.",
        ["Both devices talk at once, A = 5 and B = 2. What does the bus carry?"] =
            "Beide Geräte sprechen gleichzeitig, A = 5 und B = 2. Was trägt der Bus?",
        ["0101 OR 0010 is 0111: neither number, which is why only one may talk."] =
            "0101 ODER 0010 ist 0111: keine der beiden Zahlen, deshalb darf nur eines sprechen.",
        ["Random-access memory"] =
            "Arbeitsspeicher",
        ["Put the last few lessons together and you have RAM: words in registers, a decoder to pick which one is written, and selectors to pick which one is read."] =
            "Setz die letzten Lektionen zusammen, und du hast RAM: Wörter in Registern, einen Decoder, der wählt, welches geschrieben wird, und Wähler, die wählen, welches gelesen wird.",
        ["Random access means you can reach any word in one step, just by its address, rather than waiting for it to come round."] =
            "Wahlfreier Zugriff heißt, dass du jedes Wort in einem Schritt erreichst, einfach über seine Adresse, statt zu warten, bis es vorbeikommt.",
        ["Reading happens straight away: change the address and Q shows the new word in the same tick. Writing happens on the tick, like every register."] =
            "Lesen passiert sofort: Ändere die Adresse, und Q zeigt das neue Wort im selben Takt. Schreiben passiert mit dem Takt, wie bei jedem Register.",
        ["Four REG4s, each one's D wired to D."] =
            "Vier REG4, das D von jedem mit D verbunden.",
        ["DEC2 with A0, A1 and WE as its enable: each Y goes to one register's LOAD."] =
            "DEC2 mit A0, A1 und WE als Freigabe: Jedes Y geht an das LOAD eines Registers.",
        ["Three MUX4s read: two pick within a pair using A0, the third picks the pair using A1."] =
            "Drei MUX4 lesen: Zwei wählen mit A0 innerhalb eines Paars, der dritte wählt mit A1 das Paar.",
        ["A1 A0 = 10 and WE = 1. Which word is written?"] =
            "A1 A0 = 10 und WE = 1. Welches Wort wird geschrieben?",
        ["10 in binary is 2."] =
            "10 im Binärsystem ist 2.",
        ["Word 1"] =
            "Wort 1",
        ["Word 2"] =
            "Wort 2",
        ["All of them"] =
            "Alle",
        ["You write 7 to word 3 on one tick. When does Q show 7 at address 3?"] =
            "Du schreibst in einem Takt 7 in Wort 3. Wann zeigt Q an Adresse 3 die 7?",
        ["Like every register, the word is stored on the tick."] =
            "Wie bei jedem Register wird das Wort mit dem Takt gespeichert.",
        ["The same tick"] =
            "Im selben Takt",
        ["From the next tick"] =
            "Ab dem nächsten Takt",
        ["Who lives where"] =
            "Wer wohnt wo",
        ["A processor doesn't know about RAM, screens or keyboards. It only knows addresses: it reads from one, or writes to one. The memory map decides which device answers each address."] =
            "Ein Prozessor weiß nichts von RAM, Bildschirmen oder Tastaturen. Er kennt nur Adressen: Er liest von einer oder schreibt auf eine. Die Speicherkarte entscheidet, welches Gerät auf welche Adresse antwortet.",
        ["With 4-bit addresses there would only be 16, not even enough for the RAM. So addresses get a second half, the page P: 16 pages of 16 addresses, 256 in all."] =
            "Mit 4-Bit-Adressen gäbe es nur 16, nicht einmal genug für den RAM. Deshalb bekommen Adressen eine zweite Hälfte, die Seite P: 16 Seiten zu 16 Adressen, 256 insgesamt.",
        ["The map turns P and A into chip selects, one per device. Exactly one is on, or none at all for addresses nobody owns."] =
            "Die Karte macht aus P und A Chip-Selects, einen pro Gerät. Genau einer ist an, oder keiner, wenn die Adresse niemandem gehört.",
        ["RAM is simply \"P is 0\": that's ZERO4."] =
            "RAM ist einfach „P ist 0“: Das ist ZERO4.",
        ["For pages 1 and 2, P2 and P3 must be 0. Use that as the enable of a DEC2 on P0 P1."] =
            "Für die Seiten 1 und 2 müssen P2 und P3 0 sein. Nimm das als Freigabe für einen DEC2 an P0 P1.",
        ["In page 2, a second DEC2 on A0 A1 splits the keys (0 and 1) from the display (2). A2 and A3 must be 0 there too."] =
            "In Seite 2 trennt ein zweiter DEC2 an A0 A1 die Tasten (0 und 1) von der Anzeige (2). Auch dort müssen A2 und A3 0 sein.",
        ["P = 1, A = 9. Which device answers?"] =
            "P = 1, A = 9. Welches Gerät antwortet?",
        ["Page 1 is the screen, all 16 addresses of it."] =
            "Seite 1 ist der Bildschirm, alle 16 Adressen davon.",
        ["The screen"] =
            "Der Bildschirm",
        ["Nobody"] =
            "Niemand",
        ["P = 2, A = 7. Which device answers?"] =
            "P = 2, A = 7. Welches Gerät antwortet?",
        ["Page 2 only uses addresses 0, 1 and 2."] =
            "Seite 2 nutzt nur die Adressen 0, 1 und 2.",
        ["The keyboard"] =
            "Die Tastatur",
        ["The display"] =
            "Die Anzeige",
        ["Instructions that reach memory"] =
            "Befehle, die den Speicher erreichen",
        ["CPU core 1 could only compute with the numbers written into its program. Now it gets instructions that fetch numbers from memory and put them back: load (LDA) and store (STA)."] =
            "CPU-Kern 1 konnte nur mit den Zahlen rechnen, die in seinem Programm stehen. Jetzt bekommt er Befehle, die Zahlen aus dem Speicher holen und zurücklegen: Laden (LDA) und Speichern (STA).",
        ["PAGE picks the page every load and store goes to. ADM adds a word from memory to ACC. TAX and TXA copy between ACC and X, an index that gets added to every address, so one instruction can reach a different word each time round a loop."] =
            "PAGE wählt die Seite, auf die jedes Laden und Speichern geht. ADM addiert ein Wort aus dem Speicher zu ACC. TAX und TXA kopieren zwischen ACC und X, einem Index, der zu jeder Adresse addiert wird, damit ein Befehl bei jedem Schleifendurchlauf ein anderes Wort erreichen kann.",
        ["The trick that keeps the decoder small: LDA, ADM and TXA work just like LDI, ADD and LDI, only the operand comes from somewhere else. MEM and XA say where."] =
            "Der Trick, der den Decoder klein hält: LDA, ADM und TXA funktionieren wie LDI, ADD und LDI, nur der Operand kommt von woanders. MEM und XA sagen, woher.",
        ["AND each of DECODE's outputs with NOT OP3: opcodes 8 to 15 must leave them at 0."] =
            "Verknüpfe jeden Ausgang von DECODE per UND mit NICHT OP3: Die Opcodes 8 bis 15 müssen sie auf 0 lassen.",
        ["With OP3 = 1, a DEC2 on OP1 OP2 sorts 10 to 15 into three pairs. OP0 picks within each pair."] =
            "Bei OP3 = 1 sortiert ein DEC2 an OP1 OP2 die 10 bis 15 in drei Paare. OP0 wählt innerhalb jedes Paars.",
        ["WRITE and PASS each collect several instructions: OR them together."] =
            "WRITE und PASS sammeln jeweils mehrere Befehle: Verknüpfe sie mit ODER.",
        ["Which instruction puts ACC into memory?"] =
            "Welcher Befehl legt ACC im Speicher ab?",
        ["STA, store ACC."] =
            "STA, ACC speichern.",
        ["X = 3 and the program says LDA 4. Which address in the page is read?"] =
            "X = 3 und das Programm sagt LDA 4. Welche Adresse in der Seite wird gelesen?",
        ["Every address is N + X: 4 + 3."] =
            "Jede Adresse ist N + X: 4 + 3.",
        ["Working out the address"] =
            "Die Adresse ausrechnen",
        ["Next to the processor sits a small unit that only does addresses. It keeps the page P and the index X, and adds X to the N of every instruction."] =
            "Neben dem Prozessor sitzt eine kleine Einheit, die nur Adressen macht. Sie hält die Seite P und den Index X und addiert X zum N jedes Befehls.",
        ["The registers change on the tick, like ACC. The address A is worked out straight away, so memory can answer within the same tick."] =
            "Die Register ändern sich mit dem Takt, wie ACC. Die Adresse A wird sofort ausgerechnet, damit der Speicher noch im selben Takt antworten kann.",
        ["P is a REG4 that loads N when PAGE is 1."] =
            "P ist ein REG4, das N lädt, wenn PAGE 1 ist.",
        ["X is a REG4 that loads ACC when TAX is 1."] =
            "X ist ein REG4, das ACC lädt, wenn TAX 1 ist.",
        ["A = N + X: an ADD4 with its carry left unwired."] =
            "A = N + X: ein ADD4, dessen Übertrag unverdrahtet bleibt.",
        ["X = 14 and N = 5. What is A?"] =
            "X = 14 und N = 5. Was ist A?",
        ["19 doesn't fit in 4 bits: it wraps round to 3."] =
            "19 passt nicht in 4 Bit: Es läuft über auf 3.",
        ["On the tick PAGE is 1 with N = 2, when does P show 2?"] =
            "Im Takt, in dem PAGE 1 ist mit N = 2: Ab wann zeigt P 2?",
        ["P is a register: it stores on the tick."] =
            "P ist ein Register: Es speichert mit dem Takt.",
        ["A processor with a bus"] =
            "Ein Prozessor mit Bus",
        ["This is CPU core 1 with a door to the outside. The address unit says where, WE says \"write\", and DIN brings back what's there."] =
            "Das ist CPU-Kern 1 mit einer Tür nach draußen. Die Adresseinheit sagt, wohin, WE sagt „schreiben“, und DIN bringt zurück, was dort steht.",
        ["Everything ACC can take now goes through two switches: first pick the operand (N, or DIN for MEM), then X instead for XA. The ALU works on that operand, and PASS lets it through unchanged."] =
            "Alles, was ACC übernehmen kann, geht jetzt durch zwei Weichen: Zuerst wird der Operand gewählt (N, oder DIN bei MEM), dann stattdessen X bei XA. Die ALU rechnet mit diesem Operanden, und PASS lässt ihn unverändert durch.",
        ["A store doesn't change anything inside the CPU: it just raises WE while ACC sits on the data wires. The memory does the rest on the tick."] =
            "Ein Speichern ändert nichts in der CPU: Sie hebt nur WE, während ACC auf den Datenleitungen liegt. Den Rest erledigt der Speicher mit dem Takt.",
        ["Start from your CPU core: PC4, REG4, ALU4, ZERO4, with DECODE3 in place of DECODE."] =
            "Fang mit deinem CPU-Kern an: PC4, REG4, ALU4, ZERO4, mit DECODE3 statt DECODE.",
        ["A SPLIT4 turns OP into the decoder's four opcode bits."] =
            "Ein SPLIT4 macht aus OP die vier Opcode-Bits des Decoders.",
        ["The jump target is still N, not N + X."] =
            "Das Sprungziel ist weiterhin N, nicht N + X.",
        ["The instruction is STA 6. Which outputs show it?"] =
            "Der Befehl ist STA 6. Welche Ausgänge zeigen das?",
        ["STA writes ACC to N + X."] =
            "STA schreibt ACC nach N + X.",
        ["PC jumps to 6"] =
            "PC springt nach 6",
        ["Which instructions read DIN?"] =
            "Welche Befehle lesen DIN?",
        ["Those two take their operand from memory."] =
            "Diese beiden holen ihren Operanden aus dem Speicher.",
        ["LDA and ADM"] =
            "LDA und ADM",
        ["STA and LDA"] =
            "STA und LDA",
        ["The first computer"] =
            "Der erste Computer",
        ["A processor plus memory is a computer. The CPU's address goes to the RAM, ACC goes to its data input, and what the RAM reads comes back on DIN."] =
            "Ein Prozessor plus Speicher ist ein Computer. Die Adresse der CPU geht an den RAM, ACC an seinen Dateneingang, und was der RAM liest, kommt über DIN zurück.",
        ["The RAM only owns page 0, so the memory map's RAM select guards both directions: no write unless it's picked, and nothing on the bus unless it's picked."] =
            "Der RAM besitzt nur Seite 0, also bewacht der RAM-Select der Speicherkarte beide Richtungen: kein Schreiben, wenn er nicht gewählt ist, und nichts auf dem Bus, wenn er nicht gewählt ist.",
        ["RAM16x4's WE is the CPU's WE AND the RAM select."] =
            "WE des RAM16x4 ist WE der CPU UND der RAM-Select.",
        ["A BUF4 with the RAM select as OE sits between the RAM's Q and the CPU's DIN."] =
            "Ein BUF4 mit dem RAM-Select als OE sitzt zwischen Q des RAM und DIN der CPU.",
        ["The CPU runs STA 3 while P is 1. What happens to RAM word 3?"] =
            "Die CPU führt STA 3 aus, während P 1 ist. Was passiert mit RAM-Wort 3?",
        ["Page 1 isn't the RAM's, so its WE stays 0."] =
            "Seite 1 gehört nicht dem RAM, also bleibt sein WE 0.",
        ["It gets ACC"] =
            "Es bekommt ACC",
        ["Nothing"] =
            "Nichts",
        ["It's cleared"] =
            "Es wird gelöscht",
        ["Why does the RAM need a driver in front of DIN?"] =
            "Warum braucht der RAM einen Treiber vor DIN?",
        ["Later other devices share DIN."] =
            "Später teilen sich andere Geräte DIN.",
        ["So it only talks when picked"] =
            "Damit er nur spricht, wenn er gewählt ist",
        ["To make it faster"] =
            "Damit er schneller ist",
        ["To store the word"] =
            "Um das Wort zu speichern",
        ["Pixels in memory"] =
            "Pixel im Speicher",
        ["A screen is just memory that something keeps drawing. Each pixel is one bit: 1 lit, 0 dark. Our 8×8 screen packs 4 pixels into a word, so a row takes two words."] =
            "Ein Bildschirm ist nur Speicher, den etwas ständig zeichnet. Jedes Pixel ist ein Bit: 1 hell, 0 dunkel. Unser 8×8-Bildschirm packt 4 Pixel in ein Wort, also braucht eine Zeile zwei Wörter.",
        ["To change one pixel, a program needs its word and a mask with just that pixel's bit. Then it can read the word, OR in the mask, and write it back."] =
            "Um ein Pixel zu ändern, braucht ein Programm sein Wort und eine Maske mit nur dem Bit dieses Pixels. Dann kann es das Wort lesen, die Maske per ODER dazunehmen und es zurückschreiben.",
        ["A = 2 × Y + X ÷ 4. Multiplying by 2 and dividing by 4 are just moving bits."] =
            "A = 2 × Y + X ÷ 4. Mal 2 und durch 4 sind nur verschobene Bits.",
        ["SPLIT4 also takes a 3-bit bus: its top bit stays 0."] =
            "SPLIT4 nimmt auch einen 3-Bit-Bus: Sein oberstes Bit bleibt 0.",
        ["A DEC2 with EN on HIGH turns X1 X0 into the four mask bits."] =
            "Ein DEC2 mit EN an HIGH macht aus X1 X0 die vier Maskenbits.",
        ["Which word holds the pixel X = 5, Y = 2?"] =
            "Welches Wort hält das Pixel X = 5, Y = 2?",
        ["Row 2 starts at word 4, and X = 5 is in the right half: word 5."] =
            "Zeile 2 beginnt bei Wort 4, und X = 5 liegt in der rechten Hälfte: Wort 5.",
        ["What's the MASK for X = 6?"] =
            "Wie lautet MASK für X = 6?",
        ["X = 6 is the third pixel of the right half: bit 2, worth 4."] =
            "X = 6 ist das dritte Pixel der rechten Hälfte: Bit 2, Wert 4.",
        ["4 (bit 2)"] =
            "4 (Bit 2)",
        ["1 (bit 0)"] =
            "1 (Bit 0)",
        ["Memory you can see"] =
            "Speicher, den man sieht",
        ["Video memory behaves exactly like RAM. The difference is outside: a screen reads it all the time and turns its bits into light."] =
            "Videospeicher verhält sich genau wie RAM. Der Unterschied liegt draußen: Ein Bildschirm liest ihn ständig und macht aus seinen Bits Licht.",
        ["So drawing is just storing. A program that writes 15 to word 0 lights the four pixels at the top left."] =
            "Zeichnen ist also nur Speichern. Ein Programm, das 15 in Wort 0 schreibt, lässt die vier Pixel oben links leuchten.",
        ["One RAM16x4 with its pins wired straight through."] =
            "Ein RAM16x4, die Pins direkt durchverdrahtet.",
        ["Once you have VRAM, watch it on the board: it shows its 64 pixels."] =
            "Sobald du VRAM hast, schau es dir auf der Platine an: Es zeigt seine 64 Pixel.",
        ["The program writes 9 (1001) to word 1. Which pixels light up?"] =
            "Das Programm schreibt 9 (1001) in Wort 1. Welche Pixel leuchten?",
        ["Word 1 is the right half of row 0, and bits 0 and 3 are its first and last pixel."] =
            "Wort 1 ist die rechte Hälfte von Zeile 0, und die Bits 0 und 3 sind ihr erstes und letztes Pixel.",
        ["x = 4 and x = 7 in row 0"] =
            "x = 4 und x = 7 in Zeile 0",
        ["x = 0 and x = 3 in row 0"] =
            "x = 0 und x = 3 in Zeile 0",
        ["Row 1"] =
            "Zeile 1",
        ["Polling or interrupts"] =
            "Polling oder Interrupts",
        ["A processor can find out about a key press in two ways. Polling: check the keyboard over and over, every few instructions. Easy, but most checks find nothing and waste time."] =
            "Ein Prozessor kann auf zwei Arten von einem Tastendruck erfahren. Polling: die Tastatur immer wieder abfragen, alle paar Befehle. Einfach, aber die meisten Abfragen finden nichts und verschwenden Zeit.",
        ["Interrupts: the device raises a request line, and the processor drops what it's doing to serve it. No time is wasted on empty checks."] =
            "Interrupts: Das Gerät setzt eine Anfrageleitung auf 1, und der Prozessor lässt alles stehen und liegen, um es zu bedienen. Keine Zeit geht für leere Abfragen verloren.",
        ["A request can be a short pulse, gone before the processor looks. So an interrupt flag catches the rising edge of REQ and holds it until the processor says ACK: \"seen it\"."] =
            "Eine Anfrage kann ein kurzer Impuls sein, der schon vorbei ist, bevor der Prozessor hinschaut. Darum fängt ein Interrupt-Flag die steigende Flanke von REQ und hält sie, bis der Prozessor ACK sagt: „Gesehen.“",
        ["A REG remembering REQ spots the rising edge: REQ is 1 now and was 0 a tick ago."] =
            "Ein REG, das sich REQ merkt, erkennt die steigende Flanke: REQ ist jetzt 1 und war einen Takt vorher 0.",
        ["The flag is a REG: next = edge OR (flag AND NOT ACK)."] =
            "Das Flag ist ein REG: nächster Wert = Flanke ODER (Flag UND NICHT ACK).",
        ["Putting the edge first in the OR makes a new request beat ACK."] =
            "Weil die Flanke im ODER steckt, gewinnt eine neue Anfrage gegen ACK.",
        ["A processor checks a button 1000 times a second, and it's pressed once a minute. Which approach wastes more time?"] =
            "Ein Prozessor prüft einen Taster 1000-mal pro Sekunde, und der Taster wird einmal pro Minute gedrückt. Welcher Ansatz verschwendet mehr Zeit?",
        ["Almost every one of those checks finds nothing."] =
            "Fast jede dieser Abfragen findet nichts.",
        ["REQ pulses for one tick while the processor is busy. Is the request lost?"] =
            "REQ gibt einen Impuls von einem Takt, während der Prozessor beschäftigt ist. Geht die Anfrage verloren?",
        ["That's the whole point of the flag."] =
            "Genau dafür ist das Flag da.",
        ["Yes"] =
            "Ja",
        ["No, the flag holds it"] =
            "Nein, das Flag hält sie fest",
        ["A key that waits"] =
            "Eine Taste, die wartet",
        ["Your computer will poll the keyboard: it asks the controller \"anything new?\" and reads the key when there is. The controller holds the key and a ready flag until then."] =
            "Dein Computer wird die Tastatur abfragen: Er fragt den Controller „Gibt's was Neues?“ und liest die Taste, wenn es etwas gibt. Bis dahin hält der Controller die Taste und ein Bereit-Flag.",
        ["It takes two addresses on the bus: one for the key and one for the flag. Reading the key clears the flag, so each press is read once."] =
            "Er belegt zwei Adressen auf dem Bus: eine für die Taste und eine für das Flag. Das Lesen der Taste löscht das Flag, damit jeder Druck genau einmal gelesen wird.",
        ["IRQ with DOWN as REQ is the ready flag. Its ACK is RD AND NOT A0."] =
            "IRQ mit DOWN als REQ ist das Bereit-Flag. Sein ACK ist RD UND NICHT A0.",
        ["The key REG4 loads on DOWN AND NOT (DOWN a tick ago)."] =
            "Das Tasten-REG4 lädt bei DOWN UND NICHT (DOWN einen Takt vorher).",
        ["A MUX4 picks between the key and the flag (joined into a 4-bit bus) with A0."] =
            "Ein MUX4 wählt mit A0 zwischen der Taste und dem Flag (zu einem 4-Bit-Bus zusammengefügt).",
        ["A key is pressed and the processor reads address 1 twice. What does it see?"] =
            "Eine Taste wird gedrückt, und der Prozessor liest zweimal Adresse 1. Was sieht er?",
        ["Only reading the key (address 0) clears the flag."] =
            "Nur das Lesen der Taste (Adresse 0) löscht das Flag.",
        ["1, then 1"] =
            "1, dann 1",
        ["1, then 0"] =
            "1, dann 0",
        ["The key"] =
            "Die Taste",
        ["Why store the key instead of passing KEY straight through?"] =
            "Warum die Taste speichern, statt KEY direkt durchzureichen?",
        ["The processor only looks now and then."] =
            "Der Prozessor schaut nur ab und zu hin.",
        ["The key may be released before it's read"] =
            "Die Taste ist vielleicht schon losgelassen, bevor sie gelesen wird",
        ["KEY is too wide"] =
            "KEY ist zu breit",
        ["Everything on one bus"] =
            "Alles an einem Bus",
        ["This is the motherboard: the board every part of a computer plugs into. The CPU drives the address and data wires, and the memory map hands each address to one device."] =
            "Das ist das Mainboard: die Platine, in die jedes Teil eines Computers gesteckt wird. Die CPU treibt die Adress- und Datenleitungen, und die Speicherkarte gibt jede Adresse an ein Gerät.",
        ["Each device gets the same treatment: its select guards its writes, and a driver guards what it puts on DIN. That's why adding a device is easy: one more select, one more driver, one more OR."] =
            "Jedes Gerät wird gleich behandelt: Sein Select bewacht seine Schreibzugriffe, und ein Treiber bewacht, was es auf DIN legt. Deshalb ist ein weiteres Gerät leicht hinzuzufügen: ein Select mehr, ein Treiber mehr, ein ODER mehr.",
        ["The display can only be written, so it needs no driver: a REG4 that loads when the CPU writes to it."] =
            "Die Anzeige kann nur beschrieben werden, also braucht sie keinen Treiber: ein REG4, das lädt, wenn die CPU darauf schreibt.",
        ["Wire the CPU's A to every device's address, and ACC to every device's data input."] =
            "Verdrahte A der CPU mit der Adresse jedes Geräts und ACC mit dem Dateneingang jedes Geräts.",
        ["The keyboard's A0 is bit 0 of A: a SPLIT4."] =
            "A0 der Tastatur ist Bit 0 von A: ein SPLIT4.",
        ["Three drivers, two OR4s: that's DIN."] =
            "Drei Treiber, zwei OR4: Das ist DIN.",
        ["The CPU runs STA 2 in page 2. Which device takes ACC?"] =
            "Die CPU führt STA 2 in Seite 2 aus. Welches Gerät übernimmt ACC?",
        ["Page 2, address 2 is the display."] =
            "Seite 2, Adresse 2 ist die Anzeige.",
        ["RAM"] =
            "Der RAM",
        ["Why isn't the display behind a BUF4?"] =
            "Warum sitzt die Anzeige nicht hinter einem BUF4?",
        ["Only devices that put data on DIN need a driver."] =
            "Nur Geräte, die Daten auf DIN legen, brauchen einen Treiber.",
        ["It can't be read"] =
            "Sie kann nicht gelesen werden",
        ["It's too slow"] =
            "Sie ist zu langsam",
        ["It has no select"] =
            "Sie hat keinen Select",
        ["Memory you can't write"] =
            "Speicher, den man nicht beschreiben kann",
        ["Some words never change: the code a computer runs when it switches on, the shapes of letters, tables of numbers. They go into ROM, read-only memory, set when the chip is made."] =
            "Manche Wörter ändern sich nie: der Code, den ein Computer beim Einschalten ausführt, die Formen von Buchstaben, Zahlentabellen. Sie kommen in ein ROM, einen Festwertspeicher, der festgelegt wird, wenn der Chip entsteht.",
        ["A ROM is really just a truth table: for each address it gives a word. You could build it from gates, but a ROM part lets you type the table in."] =
            "Ein ROM ist eigentlich nur eine Wahrheitstabelle: Für jede Adresse liefert es ein Wort. Du könntest es aus Gattern bauen, aber mit einem ROM-Bauteil tippst du die Tabelle einfach ein.",
        ["Place a ROM16x4 and double-click it to type its contents: one hex digit per address, address 0 first. Hex digits go from 0 to 9 and then A (10) to F (15)."] =
            "Setz ein ROM16x4 und doppelklicke es, um seinen Inhalt einzutippen: eine Hex-Ziffer pro Adresse, Adresse 0 zuerst. Hex-Ziffern gehen von 0 bis 9 und dann von A (10) bis F (15).",
        ["The digits of π are 3141592653589793. All of them are below 10, so each is one hex digit."] =
            "Die Ziffern von π sind 3141592653589793. Alle sind kleiner als 10, also ist jede eine Hex-Ziffer.",
        ["The ROM shows its contents on the part, with the word at the current address lit."] =
            "Das ROM zeigt seinen Inhalt auf dem Bauteil, und das Wort an der aktuellen Adresse leuchtet.",
        ["What does a ROM do with the word on its input?"] =
            "Was macht ein ROM mit dem Wort an seinem Eingang?",
        ["A ROM only has an address input. Its words are fixed."] =
            "Ein ROM hat nur einen Adresseingang. Seine Wörter stehen fest.",
        ["Stores it"] =
            "Speichert es",
        ["Nothing: its input is an address"] =
            "Nichts: Sein Eingang ist eine Adresse",
        ["Adds it"] =
            "Addiert es",
        ["Which hex digit stands for 12?"] =
            "Welche Hex-Ziffer steht für 12?",
        ["A is 10, B is 11, C is 12."] =
            "A ist 10, B ist 11, C ist 12.",
        ["A program you can hold"] =
            "Ein Programm zum Anfassen",
        ["A program is just numbers: each instruction is an opcode and an N. Written down in hex, PAGE 2 is C2 and JMP 1 is 61."] =
            "Ein Programm sind nur Zahlen: Jeder Befehl ist ein Opcode und ein N. In Hex aufgeschrieben ist PAGE 2 C2 und JMP 1 61.",
        ["An instruction has 8 bits, and a ROM16x4 holds 4-bit words. So program memory is two of them side by side: one holds the opcodes, the other the numbers, and both get the same address."] =
            "Ein Befehl hat 8 Bit, und ein ROM16x4 hält 4-Bit-Wörter. Also besteht Programmspeicher aus zweien nebeneinander: Eines hält die Opcodes, das andere die Zahlen, und beide bekommen dieselbe Adresse.",
        ["Opcodes: PAGE 12 (C), LDA 10 (A), JZ 7, LDA A, STA 11 (B), JMP 6."] =
            "Opcodes: PAGE 12 (C), LDA 10 (A), JZ 7, LDA A, STA 11 (B), JMP 6.",
        ["You only need to type the first six digits of each ROM: the rest reads 0."] =
            "Du musst nur die ersten sechs Ziffern jedes ROMs eintippen: Der Rest liest 0.",
        ["How is STA 2 written in hex, opcode first?"] =
            "Wie schreibt man STA 2 in Hex, Opcode zuerst?",
        ["STA is 11, B in hex."] =
            "STA ist 11, in Hex B.",
        ["Why two ROMs rather than one?"] =
            "Warum zwei ROMs statt einem?",
        ["Each ROM holds one half of every instruction."] =
            "Jedes ROM hält eine Hälfte jedes Befehls.",
        ["An instruction has 8 bits, a ROM word 4"] =
            "Ein Befehl hat 8 Bit, ein ROM-Wort 4",
        ["For speed"] =
            "Wegen der Geschwindigkeit",
        ["One for each half of the program"] =
            "Eins für jede Hälfte des Programms",
        ["Pulling itself up by its bootstraps"] =
            "Sich am eigenen Schopf herausziehen",
        ["Booting comes from \"pulling yourself up by your bootstraps\": a computer has to load its program before it can run anything, so a tiny piece of fixed hardware does the first step."] =
            "Booten kommt von „sich an den eigenen Stiefelschlaufen hochziehen“: Ein Computer muss sein Programm laden, bevor er irgendetwas ausführen kann, also macht ein winziges Stück feste Hardware den ersten Schritt.",
        ["Ours walks through the 16 addresses, one per tick, with WE on, so each word of the disk lands in the same address of program memory. BUSY tells the rest of the computer to wait."] =
            "Unserer geht die 16 Adressen durch, eine pro Takt, mit WE an, damit jedes Wort der Disk an derselben Adresse im Programmspeicher landet. BUSY sagt dem Rest des Computers, dass er warten soll.",
        ["The counter is a REG4 fed by INC4. INC4's C is 1 exactly when the counter shows 15."] =
            "Der Zähler ist ein REG4, gespeist von INC4. C von INC4 ist genau dann 1, wenn der Zähler 15 zeigt.",
        ["A HOLD for \"done\": load it on RST or on C, with D = NOT RST. WE and BUSY are NOT done."] =
            "Ein HOLD für „fertig“: Lade es bei RST oder bei C, mit D = NICHT RST. WE und BUSY sind NICHT fertig.",
        ["A MUX4 with RST on SEL feeds 0 into the counter on a reset."] =
            "Ein MUX4 mit RST an SEL gibt dem Zähler beim Reset eine 0.",
        ["How many ticks does copying 16 instructions take?"] =
            "Wie viele Takte dauert das Kopieren von 16 Befehlen?",
        ["One instruction per tick."] =
            "Ein Befehl pro Takt.",
        ["What does A show once BUSY is 0?"] =
            "Was zeigt A, sobald BUSY 0 ist?",
        ["It rests at 0."] =
            "Es bleibt bei 0 stehen.",
        ["It keeps counting"] =
            "Es zählt weiter",
        ["Switch it on"] =
            "Einschalten",
        ["Your motherboard still got its instructions from the test bench. Now the computer feeds itself: at power-on the boot sequencer copies the disk into program memory, and then the CPU runs it."] =
            "Dein Mainboard bekam seine Befehle noch vom Prüfstand. Jetzt versorgt sich der Computer selbst: Beim Einschalten kopiert der Boot-Sequencer die Disk in den Programmspeicher, und dann führt die CPU sie aus.",
        ["Program memory has two masters: the boot sequencer while it's busy, and the CPU's PC after that. A MUX4 on its address, switched by BUSY, settles it."] =
            "Der Programmspeicher hat zwei Herren: den Boot-Sequencer, solange er beschäftigt ist, und danach den PC der CPU. Ein MUX4 an seiner Adresse, umgeschaltet von BUSY, regelt das.",
        ["Meanwhile the CPU must stand still. JMP 0 does exactly that: it jumps to where it already is and changes nothing else."] =
            "Währenddessen muss die CPU stillstehen. JMP 0 macht genau das: Es springt dorthin, wo sie schon ist, und ändert sonst nichts.",
        ["6 as a bus: a JOIN4 with HIGH on B1 and B2."] =
            "6 als Bus: ein JOIN4 mit HIGH an B1 und B2.",
        ["For N, a BUF4 with NOT BUSY as OE gives 0 while booting."] =
            "Für N liefert ein BUF4 mit NICHT BUSY als OE während des Bootens 0.",
        ["What does the CPU run while the disk is being copied?"] =
            "Was führt die CPU aus, während die Disk kopiert wird?",
        ["It waits at address 0 without changing anything."] =
            "Sie wartet bei Adresse 0, ohne etwas zu ändern.",
        ["The program"] =
            "Das Programm",
        ["Nothing at all"] =
            "Gar nichts",
        ["Where does program memory get its address from after booting?"] =
            "Woher bekommt der Programmspeicher nach dem Booten seine Adresse?",
        ["From then on the CPU fetches its own instructions."] =
            "Ab dann holt die CPU ihre Befehle selbst.",
        ["The CPU's PC"] =
            "Vom PC der CPU",
        ["The boot sequencer"] =
            "Vom Boot-Sequencer",
        ["The disk"] =
            "Von der Disk",
        ["Add: 5 + 4 = 9."] = "Addieren: 5 + 4 = 9.",
        ["ACC's LOAD is WRITE OR IN."] = "LOAD von ACC ist WRITE ODER IN.",
        ["A computer that makes noise"] = "Ein Computer, der Krach macht",
        ["The first home computers had a tiny speaker that could only click. Click it fast enough at the right rate and you get a note."] =
            "Die ersten Heimcomputer hatten einen winzigen Lautsprecher, der nur klicken konnte. Lässt man ihn schnell genug im richtigen Takt klicken, entsteht ein Ton.",
        ["Ours is friendlier: the program writes a note number, and the beeper plays it once. Writing the same note again plays it again."] =
            "Unserer ist freundlicher: Das Programm schreibt eine Notennummer, und der Piepser spielt sie einmal. Schreibt es dieselbe Note noch einmal, spielt er sie noch einmal.",
        ["That's why PLAY is a pulse rather than a level: it says \"a new note was written\", for exactly one tick."] =
            "Deshalb ist PLAY ein Puls und kein Pegel: Es sagt „eine neue Note wurde geschrieben“, für genau einen Takt.",
        ["The note is a REG4 that loads D when WE is 1."] = "Die Note ist ein REG4, das D lädt, wenn WE 1 ist.",
        ["PLAY is a REG with WE on its D: it shows a tick later whether WE was 1."] = "PLAY ist ein REG mit WE an seinem D: Es zeigt einen Takt später, ob WE 1 war.",
        ["The program writes 8 on tick 4. On which tick is PLAY 1?"] = "Das Programm schreibt in Takt 4 eine 8. In welchem Takt ist PLAY 1?",
        ["Every tick from 5 on"] = "Jeden Takt ab 5",
        ["PLAY shows whether WE was 1 on the tick before, and only for that one tick."] = "PLAY zeigt, ob WE im Takt davor 1 war, und nur für diesen einen Takt.",
        ["Which note is one octave above note 1?"] = "Welche Note liegt eine Oktave über Note 1?",
        ["A major scale has seven notes, so the eighth is the octave."] = "Eine Dur-Tonleiter hat sieben Töne, also ist der achte die Oktave.",
        ["Let the GPU draw"] =
            "Lass die GPU zeichnen",
        ["A GPU, a graphics processing unit, takes drawing off the processor. Ours is the smallest useful one: tell it where, and it lights or darkens one pixel."] =
            "Eine GPU, ein Grafikprozessor, nimmt dem Prozessor das Zeichnen ab. Unsere ist die kleinste nützliche: Sag ihr, wo, und sie lässt ein Pixel leuchten oder macht es dunkel.",
        ["It can't change one bit of a word on its own: it reads the whole word, changes the pixel's bit and writes the word back, all in one tick. Read, modify, write."] =
            "Sie kann kein einzelnes Bit eines Worts ändern: Sie liest das ganze Wort, ändert das Bit des Pixels und schreibt das Wort zurück, alles in einem Takt. Lesen, ändern, schreiben.",
        ["Lighting is an OR with the mask, darkening an AND with the mask flipped."] =
            "Leuchten ist ein ODER mit der Maske, Dunkelmachen ein UND mit der umgedrehten Maske.",
        ["X loads on a write to address 0: WE AND NOT A0 AND NOT A1."] =
            "X lädt bei einem Schreibzugriff auf Adresse 0: WE UND NICHT A0 UND NICHT A1.",
        ["VA is X2 with D's three low bits above it, the same wiring as the pixel address."] =
            "VA ist X2 mit den drei unteren Bits von D darüber, dieselbe Verdrahtung wie bei der Pixeladresse.",
        ["VWE is WE AND (A0 XOR A1): addresses 1 and 2 write, 0 and 3 don't."] =
            "VWE ist WE UND (A0 XOR A1): Die Adressen 1 und 2 schreiben, 0 und 3 nicht.",
        ["The word reads 0101 and the mask is 0010. What does lighting the pixel write?"] =
            "Das Wort liest 0101 und die Maske ist 0010. Was schreibt das Leuchtenlassen des Pixels?",
        ["0101 OR 0010 is 0111."] =
            "0101 ODER 0010 ist 0111.",
        ["Why must the GPU read the word before it writes?"] =
            "Warum muss die GPU das Wort lesen, bevor sie schreibt?",
        ["A word holds four pixels; only one of them should change."] =
            "Ein Wort hält vier Pixel; nur eines davon soll sich ändern.",
        ["To keep the other three pixels"] =
            "Um die anderen drei Pixel zu behalten",
        ["To be faster"] =
            "Um schneller zu sein",
        ["It doesn't need to"] =
            "Muss sie nicht",
        ["Two masters for one memory"] =
            "Zwei Herren für einen Speicher",
        ["The VRAM now has two users: the CPU, which reads and writes words, and the GPU, which changes single pixels. Only one can drive the VRAM's pins at a time."] =
            "Das VRAM hat jetzt zwei Nutzer: die CPU, die Wörter liest und schreibt, und die GPU, die einzelne Pixel ändert. Nur einer kann gleichzeitig die Pins des VRAM treiben.",
        ["That's easy here, because the GPU only works on a tick where the CPU writes to page 3, and then the CPU isn't using the VRAM. VWE says whose turn it is."] =
            "Das ist hier leicht, denn die GPU arbeitet nur in einem Takt, in dem die CPU auf Seite 3 schreibt, und dann nutzt die CPU das VRAM nicht. VWE sagt, wer dran ist.",
        ["Your board starts as your personal computer, so you only add the GPU."] =
            "Deine Platine startet als dein Personal Computer, du fügst also nur die GPU hinzu.",
        ["Two MUX4s with VWE on SEL pick the VRAM's address and data."] =
            "Zwei MUX4 mit VWE an SEL wählen Adresse und Daten des VRAM.",
        ["The VRAM's WE becomes the old WE OR VWE."] =
            "WE des VRAM wird das alte WE ODER VWE.",
        ["The GPU's A0 and A1 are bits 0 and 1 of the CPU's A."] =
            "A0 und A1 der GPU sind die Bits 0 und 1 von A der CPU.",
        ["The program runs PAGE 3, LDI 4, STA 0. What happens?"] =
            "Das Programm führt PAGE 3, LDI 4, STA 0 aus. Was passiert?",
        ["Address 0 of the GPU sets X."] =
            "Adresse 0 der GPU setzt X.",
        ["The GPU's X becomes 4"] =
            "X der GPU wird 4",
        ["Pixel (0, 4) lights"] =
            "Pixel (0, 4) leuchtet",
        ["Word 0 of the VRAM becomes 4"] =
            "Wort 0 des VRAM wird 4",
        ["Then STA 1 with ACC = 2. Which pixel lights?"] =
            "Dann STA 1 mit ACC = 2. Welches Pixel leuchtet?",
        ["X is 4 from before, and Y is the value written."] =
            "X ist 4 von vorher, und Y ist der geschriebene Wert.",
        ["Tapped on the shoulder"] =
            "Ein Schulterklopfer",
        ["Polling means asking \"key yet?\" in a loop, and the program can't do anything else meanwhile. An interrupt lets the program get on with its work: when a key comes, the CPU drops what it's doing, runs a handler and comes back."] =
            "Polling heißt, in einer Schleife „Schon eine Taste?“ zu fragen, und solange kann das Programm nichts anderes tun. Ein Interrupt lässt das Programm seine Arbeit machen: Kommt eine Taste, lässt die CPU alles liegen, führt einen Handler aus und kehrt zurück.",
        ["Coming back is the hard part: the program was in the middle of something. So the CPU saves everything the handler could change, PC, ACC, P and X, and RTI puts it all back."] =
            "Das Zurückkehren ist der schwierige Teil: Das Programm war mitten in etwas. Also speichert die CPU alles, was der Handler ändern könnte, PC, ACC, P und X, und RTI legt alles zurück.",
        ["While a handler runs, further interrupts wait. That's why the handler must read the key: otherwise the flag stays up and the CPU interrupts again right after RTI."] =
            "Solange ein Handler läuft, warten weitere Interrupts. Deshalb muss der Handler die Taste lesen: Sonst bleibt das Flag oben, und die CPU wird direkt nach RTI wieder unterbrochen.",
        ["Taking an interrupt: INT AND NOT the handler flag. While it's 1, a BUF4 with NOT take as OE turns OP into 0, a NOP."] =
            "Einen Interrupt annehmen: INT UND NICHT das Handler-Flag. Solange das 1 ist, macht ein BUF4 mit NICHT annehmen als OE aus OP eine 0, ein NOP.",
        ["RTI is OP = 8 while the handler flag is 1. It loads ACC, P and X from the saved copies and jumps to the saved PC."] =
            "RTI ist OP = 8, solange das Handler-Flag 1 ist. Es lädt ACC, P und X aus den gespeicherten Kopien und springt zum gespeicherten PC.",
        ["PC4's jump target: N normally, the saved PC on RTI, 15 when an interrupt is taken. Two MUX4s."] =
            "Das Sprungziel von PC4: normalerweise N, bei RTI der gespeicherte PC, 15 beim Annehmen eines Interrupts. Zwei MUX4.",
        ["The main program has ACC = 5 when a key comes. The handler loads the key, 9. What is ACC after RTI?"] =
            "Das Hauptprogramm hat ACC = 5, als eine Taste kommt. Der Handler lädt die Taste, 9. Was ist ACC nach RTI?",
        ["RTI brings back the ACC saved when the interrupt was taken."] =
            "RTI holt das ACC zurück, das beim Annehmen des Interrupts gespeichert wurde.",
        ["Where does the CPU go when it takes an interrupt?"] =
            "Wohin geht die CPU, wenn sie einen Interrupt annimmt?",
        ["Line 15 is the vector: put a JMP to your handler there."] =
            "Zeile 15 ist der Vektor: Setz dort einen JMP zu deinem Handler.",
        ["Line 15"] =
            "Zeile 15",
        ["Line 0"] =
            "Zeile 0",
        ["The handler's first line"] =
            "Die erste Zeile des Handlers",
        ["Keys that interrupt"] =
            "Tasten, die unterbrechen",
        ["The keyboard already has the flag an interrupt needs: its ready flag, on the INT pin. Wire it to the CPU and keys interrupt the program."] =
            "Die Tastatur hat schon das Flag, das ein Interrupt braucht: ihr Bereit-Flag, am Pin INT. Verdrahte es mit der CPU, und Tasten unterbrechen das Programm.",
        ["One catch: a key pressed while the computer boots would interrupt a program that isn't there yet. So the boot sequencer's BUSY holds INT down until the program is loaded."] =
            "Ein Haken: Eine Taste, die beim Booten gedrückt wird, würde ein Programm unterbrechen, das noch gar nicht da ist. Deshalb hält BUSY des Boot-Sequencers INT unten, bis das Programm geladen ist.",
        ["Your board starts as your graphics card computer: swap the CPU for CPU4 and add the INT wiring."] =
            "Deine Platine startet als dein Computer mit Grafikkarte: Tausch die CPU gegen CPU4 und ergänz die INT-Verdrahtung.",
        ["CPU4 has the same pins as CPU plus INT, so every wire can stay."] =
            "CPU4 hat dieselben Pins wie CPU plus INT, also kann jede Leitung bleiben.",
        ["INT = KBD's INT AND NOT BUSY."] =
            "INT = INT von KBD UND NICHT BUSY.",
        ["A key is pressed on tick 3, while the computer boots. When does the handler run?"] =
            "In Takt 3 wird eine Taste gedrückt, während der Computer bootet. Wann läuft der Handler?",
        ["The flag stays up; INT reaches the CPU once BUSY is 0."] =
            "Das Flag bleibt oben; INT erreicht die CPU, sobald BUSY 0 ist.",
        ["Right after booting"] =
            "Direkt nach dem Booten",
        ["On tick 3"] =
            "In Takt 3",
        ["Never"] =
            "Nie",
        ["What must the handler do with the key?"] =
            "Was muss der Handler mit der Taste tun?",
        ["Reading the key clears the flag, or the next interrupt comes straight away."] =
            "Das Lesen der Taste löscht das Flag, sonst kommt sofort der nächste Interrupt.",
        ["Read it"] =
            "Sie lesen",
        ["Nothing"] =
            "Nichts",
        ["Press it again"] =
            "Sie noch einmal drücken",
        ["A UART frame"] =
            "Ein UART-Rahmen",
        ["A UART (universal asynchronous receiver-transmitter) is the oldest trick in serial: printers, modems, GPS modules and debug ports all speak it."] =
            "Ein UART (Universal Asynchronous Receiver-Transmitter) ist der älteste Trick der seriellen Übertragung: Drucker, Modems, GPS-Module und Debug-Anschlüsse sprechen ihn alle.",
        ["The line rests at 1. To send, the transmitter pulls it to 0 for one tick, the start bit, so the receiver knows data is coming. Then it sends the data bits, lowest first, and finally returns to 1, the stop bit."] =
            "Die Leitung ruht auf 1. Zum Senden zieht der Sender sie einen Takt lang auf 0, das Startbit, damit der Empfänger weiß, dass Daten kommen. Dann sendet er die Datenbits, das niedrigste zuerst, und kehrt schließlich auf 1 zurück, das Stoppbit.",
        ["Keep the data in four REGs that pass it down one place on each tick, with a 0 coming in at the top. The line must rest at 1, so store the data flipped and flip the line back: the zeros that come in then go out as ones."] =
            "Halte die Daten in vier REGs, die sie bei jedem Takt eine Stelle weiterreichen, während oben eine 0 nachkommt. Die Leitung muss bei 1 ruhen, also speichere die Daten umgedreht und dreh die Leitung zurück: Die nachkommenden Nullen gehen dann als Einsen hinaus.",
        ["A REG remembers SEND, so on the next tick you know to send the start bit."] =
            "Ein REG merkt sich SEND, damit du im nächsten Takt weißt, dass das Startbit dran ist.",
        ["The line is 0 for the start bit OR for an inverted data bit that is 1: that's a NOR."] =
            "Die Leitung ist 0 beim Startbit OR bei einem invertierten Datenbit, das 1 ist: Das ist ein NOR.",
        ["A MUX in front of each REG picks the flipped data bit on SEND, and the REG above otherwise. One more REG after the bottom one puts each bit on the line a tick later."] =
            "Ein MUX vor jedem REG wählt bei SEND das umgedrehte Datenbit und sonst das REG darüber. Ein weiteres REG nach dem untersten legt jedes Bit einen Takt später auf die Leitung.",
        ["What does the line look like while nothing is being sent?"] =
            "Wie sieht die Leitung aus, solange nichts gesendet wird?",
        ["It rests at 1, so a start bit (0) stands out."] =
            "Sie ruht auf 1, also fällt ein Startbit (0) auf.",
        ["You send the number 6 (0110). What goes down the line, start to stop?"] =
            "Du sendest die Zahl 6 (0110). Was geht vom Start bis zum Stopp über die Leitung?",
        ["Start 0, then D0 = 0, D1 = 1, D2 = 1, D3 = 0, then the stop bit 1."] =
            "Start 0, dann D0 = 0, D1 = 1, D2 = 1, D3 = 0, dann das Stoppbit 1.",
        ["Listening on the line"] =
            "Auf der Leitung lauschen",
        ["The receiver watches the resting line. When it drops to 0, that's a start bit, and the next four ticks bring the data bits."] =
            "Der Empfänger beobachtet die ruhende Leitung. Fällt sie auf 0, ist das ein Startbit, und die nächsten vier Takte bringen die Datenbits.",
        ["While a frame is coming in, the receiver is busy and must not mistake a 0 data bit for a new start bit. A busy flag and a counter keep track."] =
            "Während ein Rahmen hereinkommt, ist der Empfänger belegt und darf ein Datenbit 0 nicht für ein neues Startbit halten. Ein Belegt-Flag und ein Zähler behalten den Überblick.",
        ["When the last data bit arrives, copy all four into HOLDs and raise READY so the processor knows a new number is waiting."] =
            "Wenn das letzte Datenbit ankommt, kopiere alle vier in HOLDs und setze READY, damit der Prozessor weiß, dass eine neue Zahl wartet.",
        ["busy goes to 1 on a 0 while idle, and back to 0 on the last data bit."] =
            "busy wird bei einer 0 im Ruhezustand 1 und beim letzten Datenbit wieder 0.",
        ["COUNT2 with EN = busy counts the data bits: the last one comes when the count is 3."] =
            "COUNT2 mit EN = busy zählt die Datenbits: Das letzte kommt beim Zählerstand 3.",
        ["On that tick, three REGs in a row (each taking the one before) hold the first three bits, and RX itself is the fourth."] =
            "In diesem Takt halten drei REGs hintereinander (jedes übernimmt das davor) die ersten drei Bits, und RX selbst ist das vierte.",
        ["READY is just the \"last bit\" signal stored in a REG for one tick."] =
            "READY ist einfach das „letztes Bit“-Signal, einen Takt lang in einem REG gespeichert.",
        ["The line is idle and reads 0. What is that?"] =
            "Die Leitung ruht und liest 0. Was ist das?",
        ["An idle line rests at 1, so a 0 can only start a frame."] =
            "Eine ruhende Leitung liegt auf 1, also kann eine 0 nur einen Rahmen starten.",
        ["A data bit"] =
            "Ein Datenbit",
        ["A start bit"] =
            "Ein Startbit",
        ["The stop bit"] =
            "Das Stoppbit",
        ["During a frame, a data bit is 0. Should that start a new frame?"] =
            "Mitten in einem Rahmen ist ein Datenbit 0. Soll das einen neuen Rahmen starten?",
        ["That's why the receiver needs to know it's busy."] =
            "Deshalb muss der Empfänger wissen, dass er belegt ist.",
        ["Yes"] =
            "Ja",
        ["No"] =
            "Nein",
        ["A port for the wire"] =
            "Ein Anschluss für die Leitung",
        ["The serial port is the keyboard controller's twin. Instead of a key, a word arrives over a wire; instead of the ready flag, it raises a mail flag; and reading the word clears it."] =
            "Die serielle Schnittstelle ist der Zwilling des Tastatur-Controllers. Statt einer Taste kommt ein Wort über eine Leitung; statt des Bereit-Flags setzt sie ein Post-Flag; und das Lesen des Worts löscht es.",
        ["Sending is a write: the word goes into the transmitter, which needs six ticks to get it down the wire. A program that sends again too soon cuts the word off."] =
            "Senden ist ein Schreibzugriff: Das Wort geht in den Sender, der sechs Takte braucht, um es über die Leitung zu bringen. Ein Programm, das zu früh wieder sendet, schneidet das Wort ab.",
        ["SEND is WE AND NOT A0; the IRQ's ACK is RD AND NOT A0."] =
            "SEND ist WE UND NICHT A0; ACK des IRQ ist RD UND NICHT A0.",
        ["The receiver's READY is one tick long: exactly the rising edge the IRQ waits for."] =
            "READY des Empfängers ist einen Takt lang: genau die steigende Flanke, auf die der IRQ wartet.",
        ["A word arrived and the program reads address 1 twice. What does it see?"] =
            "Ein Wort ist angekommen, und das Programm liest zweimal Adresse 1. Was sieht es?",
        ["Only reading the word (address 0) clears the flag."] =
            "Nur das Lesen des Worts (Adresse 0) löscht das Flag.",
        ["1, then 1"] =
            "1, dann 1",
        ["1, then 0"] =
            "1, dann 0",
        ["The word"] =
            "Das Wort",
        ["Two computers, one wire"] =
            "Zwei Computer, eine Leitung",
        ["Your computer gets a wire in and a wire out. At the other end of them sits another computer, in the test the bench plays it, and every word goes down the wire bit by bit."] =
            "Dein Computer bekommt eine Leitung hinein und eine hinaus. An ihrem anderen Ende sitzt ein weiterer Computer, im Test spielt ihn der Prüfstand, und jedes Wort geht Bit für Bit über die Leitung.",
        ["The serial port goes on the bus like every device before it: a select from the memory map, ANDed with WE and RD, and a driver onto DIN."] =
            "Die serielle Schnittstelle kommt an den Bus wie jedes Gerät davor: ein Select von der Speicherkarte, per UND mit WE und RD verknüpft, und ein Treiber auf DIN.",
        ["The memory map's COM output is page 4."] =
            "Der Ausgang COM der Speicherkarte ist Seite 4.",
        ["A third BUF4 and one more OR4 bring its Q onto DIN."] =
            "Ein dritter BUF4 und ein weiteres OR4 bringen sein Q auf DIN.",
        ["How many ticks does it take to send one word?"] =
            "Wie viele Takte dauert es, ein Wort zu senden?",
        ["A start bit, four data bits, and the tick that loads the transmitter."] =
            "Ein Startbit, vier Datenbits und der Takt, der den Sender lädt.",
    };
}
