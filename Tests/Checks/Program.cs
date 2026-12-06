// BytePC checks: every lesson and job can be solved with what the player has at that point.
//
//   dotnet run --project Tests/Checks
//
// For each level it wires a reference solution (from the parts the player has unlocked by then, or the
// built-in part itself) and runs it through the game's own simulator and tests. Programming jobs run a
// reference program on a reference CPU core board, and some deliberately wrong programs must fail.
// Exit code 0 when everything passes.
using BytePC.Sim;

int fails = 0;
Level L(string id) => Library.Levels.First(l => l.Id == id);

// Board helper: named nodes, wires by (node, pin name).
CircuitData board = null; Level level = null; Dictionary<string, Node> parts = null;
void New(string id) { level = L(id); board = Library.NewCircuit(level); foreach (var o in board.Nodes.Where(n => n.Type == "OUT")) o.X = 1180; parts = new(); }
int In(string name) => board.Nodes.First(n => n.Type == "IN" && level.Inputs[n.Index] == name).Id;
int Out(string name) => board.Nodes.First(n => n.Type == "OUT" && level.Outputs[n.Index] == name).Id;
void Part(string key, string type) { int k = parts.Count; parts[key] = board.Add(type, 264 + (k % 4) * 216, 24 + (k / 4) * 216); }
var boards = new Dictionary<string, CircuitData>();
int OutPin(string type, string pin) => Array.IndexOf(Library.Chips[type].Outputs, pin);
int InPin(string type, string pin) => Array.IndexOf(Library.Chips[type].Inputs, pin);
// from: "IN:A0" or "key.PIN"; to: "OUT:S0" or "key.PIN"
void W(string from, string to)
{
    int fn, fp, tn, tp;
    if (from.StartsWith("IN:")) { fn = In(from[3..]); fp = 0; }
    else { var (k, p) = Split(from); fn = parts[k].Id; fp = OutPin(parts[k].Type, p); }
    if (to.StartsWith("OUT:")) { tn = Out(to[4..]); tp = 0; }
    else { var (k, p) = Split(to); tn = parts[k].Id; tp = InPin(parts[k].Type, p); }
    if (fp < 0 || tp < 0) throw new Exception($"bad pin {from} -> {to}");
    board.Wires.Add(new Wire { FromNode = fn, FromPin = fp, ToNode = tn, ToPin = tp });
}
(string, string) Split(string s) { int i = s.LastIndexOf('.'); return (s[..i], s[(i + 1)..]); }

void Check(string what)
{
    bool ok;
    // A lesson's reference board may only use parts the lessons before it unlock.
    if (level.Kind == LevelKind.Lesson && Library.Levels.Contains(level) && !what.Contains(" with the "))
    {
        var before = Library.Levels.TakeWhile(l => l != level).Where(l => l.Kind == LevelKind.Lesson).Select(l => l.Id).ToHashSet();
        var have = Library.Available(level, before);
        foreach (var t in board.Nodes.Where(n => !n.IsIO).Select(n => n.Type).Distinct().Where(t => !have.Contains(t)))
        {
            Console.WriteLine($"  {level.Id} uses {t} before it's unlocked: FAIL");
            fails++;
        }
    }
    if (level.Sequence is { } seq)
    {
        var state = new MemoryState();
        ok = true;
        for (int t = 0; t < seq.Ticks; t++)
        {
            var ev = new Evaluator(board, level, state);
            var got = ev.Run(seq.Inputs[t], evaluateAll: true);
            if (ev.HasCycle || !seq.Expected[t].AsSpan().SequenceEqual(got))
            {
                ok = false;
                Console.WriteLine($"  tick {t}: want {string.Concat(seq.Expected[t].Select(b => b ? 1 : 0))} got {string.Concat(got.Select(b => b ? 1 : 0))}");
                break;
            }
            state = ev.NextState();
        }
    }
    else
    {
        var ev = new Evaluator(board, level);
        var rows = level.TestRows();
        ok = rows.All(r => level.Spec(r).AsSpan().SequenceEqual(ev.Run(r))) && !ev.HasCycle;
        Console.Write($"  ({rows.Length} cases)");
    }
    Console.WriteLine($"  {what}: {(ok ? "PASS" : "FAIL")}");
    if (!ok) fails++;
    // The coach's steps for this lesson are all ticked off by a board that solves it.
    if (BytePC.UI.Coaching.For(level.Id) is { } steps && !what.Contains(" with the "))
    {
        var done = new BytePC.UI.CoachState(board, null, 99, true, 99);
        foreach (var step in steps.Where(st => !st.Done(done)))
        {
            Console.WriteLine($"  coach step never ticks off on {level.Id}: {step.Text}: FAIL");
            fails++;
        }
    }
}

// The built-in parts against each lesson's spec (a board holding just that part).
foreach (var id in new[] { "a-add4", "a-inc", "a-sub", "a-zero", "u-mux4", "u-alu", "p-decode", "r-reg4", "r-pc", "io-decode",
    "bus-dec", "bus-buf", "bus-or", "bus-map", "ls-decode", "ls-au", "ls-cpu", "mm-vram", "mm-irq", "mm-kbd", "mm-beep", "bt-boot", "gx-plot", "it-cpu", "sl-tx", "sl-rx", "sl-com" })
{
    New(id);
    var type = level.Unlocks;
    Part("x", type);
    var spec = Library.Chips[type];
    for (int k = 0; k < level.Inputs.Length; k++) W("IN:" + level.Inputs[k], "x." + spec.Inputs[k]);
    for (int k = 0; k < level.Outputs.Length; k++) W("x." + spec.Outputs[k], "OUT:" + level.Outputs[k]);
    Check($"{id} with the {type} part");
}

// Buses: double A with SPLIT4/JOIN4 and wires only.
New("a-bus"); Part("s", "SPLIT4"); Part("j", "JOIN4");
W("IN:A", "s.IN"); W("s.B0", "j.B1"); W("s.B1", "j.B2"); W("s.B2", "j.B3"); W("s.B3", "OUT:C"); W("j.OUT", "OUT:D");
Check("Buses: doubling with SPLIT4/JOIN4");

// ADD4 from full adders.
New("a-add4"); Part("sa", "SPLIT4"); Part("sb", "SPLIT4"); Part("j", "JOIN4");
W("IN:A", "sa.IN"); W("IN:B", "sb.IN"); W("j.OUT", "OUT:S");
for (int b = 0; b < 4; b++) { Part("f" + b, "FULL ADD"); W("sa.B" + b, $"f{b}.A"); W("sb.B" + b, $"f{b}.B"); W($"f{b}.SUM", "j.B" + b); }
W("IN:CIN", "f0.CIN"); for (int b = 1; b < 4; b++) W($"f{b - 1}.COUT", $"f{b}.CIN"); W("f3.COUT", "OUT:COUT");
Check("ADD4 from full adders"); boards["a-add4"] = board;

// INC4 from half adders (bit 0 = NOT A0, carry = A0).
New("a-inc"); Part("sa", "SPLIT4"); Part("j", "JOIN4"); Part("n", "NOT");
W("IN:A", "sa.IN"); W("j.OUT", "OUT:S"); W("sa.B0", "n.A"); W("n.Y", "j.B0");
Part("h1", "HALF ADD"); Part("h2", "HALF ADD"); Part("h3", "HALF ADD");
W("sa.B1", "h1.A"); W("sa.B0", "h1.B"); W("h1.SUM", "j.B1");
W("sa.B2", "h2.A"); W("h1.CARRY", "h2.B"); W("h2.SUM", "j.B2");
W("sa.B3", "h3.A"); W("h2.CARRY", "h3.B"); W("h3.SUM", "j.B3"); W("h3.CARRY", "OUT:C");
Check("INC4 from half adders");

// ADDSUB4: XOR on B, ADD4 with CIN = SUB.
New("a-sub"); Part("add", "ADD4"); Part("sb", "SPLIT4"); Part("j", "JOIN4");
W("IN:B", "sb.IN"); W("j.OUT", "add.B"); W("IN:A", "add.A"); W("add.S", "OUT:S");
for (int b = 0; b < 4; b++) { Part("x" + b, "XOR"); W("sb.B" + b, $"x{b}.A"); W("IN:SUB", $"x{b}.B"); W($"x{b}.Y", "j.B" + b); }
W("IN:SUB", "add.CIN"); W("add.COUT", "OUT:C");
Check("ADDSUB4 from XOR + ADD4");

// MUX4 from MUXes.
New("u-mux4"); Part("sa", "SPLIT4"); Part("sb", "SPLIT4"); Part("j", "JOIN4");
W("IN:A", "sa.IN"); W("IN:B", "sb.IN"); W("j.OUT", "OUT:O");
for (int b = 0; b < 4; b++) { Part("m" + b, "MUX"); W("IN:SEL", $"m{b}.SEL"); W("sa.B" + b, $"m{b}.A"); W("sb.B" + b, $"m{b}.B"); W($"m{b}.OUT", "j.B" + b); }
Check("MUX4 from MUXes");

// ALU4: ADDSUB4, AND/OR per bit, MUX per bit picks the logic op, MUX4 picks arithmetic vs logic, ZERO4.
New("u-alu"); Part("as", "ADDSUB4"); Part("m", "MUX4"); Part("z", "ZERO4"); Part("c", "AND"); Part("nf1", "NOT");
Part("sa", "SPLIT4"); Part("sb", "SPLIT4"); Part("lj", "JOIN4");
W("IN:A", "as.A"); W("IN:B", "as.B"); W("IN:A", "sa.IN"); W("IN:B", "sb.IN");
for (int b = 0; b < 4; b++)
{
    Part("and" + b, "AND"); Part("or" + b, "OR"); Part("lm" + b, "MUX");
    W("sa.B" + b, $"and{b}.A"); W("sb.B" + b, $"and{b}.B"); W("sa.B" + b, $"or{b}.A"); W("sb.B" + b, $"or{b}.B");
    W("IN:F0", $"lm{b}.SEL"); W($"and{b}.Y", $"lm{b}.A"); W($"or{b}.Y", $"lm{b}.B"); W($"lm{b}.OUT", "lj.B" + b);
}
W("as.S", "m.A"); W("lj.OUT", "m.B"); W("m.O", "OUT:R"); W("m.O", "z.A");
W("IN:F0", "as.SUB"); W("IN:F1", "m.SEL"); W("IN:F1", "nf1.A"); W("nf1.Y", "c.A"); W("as.C", "c.B"); W("c.Y", "OUT:C"); W("z.Z", "OUT:Z");
Check("ALU4 from ADDSUB4, gates, MUX4, ZERO4");

// REG4 from HOLDs.
New("r-reg4"); Part("sd", "SPLIT4"); Part("j", "JOIN4");
W("IN:D", "sd.IN"); W("j.OUT", "OUT:Q");
for (int b = 0; b < 4; b++) { Part("h" + b, "HOLD"); W("sd.B" + b, $"h{b}.D"); W("IN:LOAD", $"h{b}.LOAD"); W($"h{b}.Q", "j.B" + b); }
Check("REG4 from HOLDs");

// Program counter: REGs + INC4 + MUX4.
New("r-pc"); Part("inc", "INC4"); Part("m", "MUX4"); Part("j", "JOIN4"); Part("s", "SPLIT4");
for (int b = 0; b < 4; b++) { Part("r" + b, "REG"); W($"r{b}.Q", "j.B" + b); W("s.B" + b, $"r{b}.D"); }
W("j.OUT", "inc.A"); W("j.OUT", "OUT:PC"); W("inc.S", "m.A"); W("IN:A", "m.B"); W("m.O", "s.IN"); W("IN:JUMP", "m.SEL");
Check("PC from REGs, INC4, MUX4");

// Accumulator: REG4 + ALU4.
New("r-acc"); Part("acc", "REG4"); Part("alu", "ALU4");
W("acc.Q", "alu.A"); W("IN:N", "alu.B"); W("alu.R", "acc.D"); W("acc.Q", "OUT:ACC");
W("IN:F0", "alu.F0"); W("IN:F1", "alu.F1"); W("IN:WRITE", "acc.LOAD");
Check("Accumulator from REG4 + ALU4");

// CPU core.
New("p-cpu"); Part("pc", "PC4"); Part("acc", "REG4"); Part("dec", "DECODE"); Part("alu", "ALU4"); Part("z", "ZERO4"); Part("m", "MUX4");
W("IN:OP0", "dec.OP0"); W("IN:OP1", "dec.OP1"); W("IN:OP2", "dec.OP2"); W("z.Z", "dec.Z");
W("dec.F0", "alu.F0"); W("dec.F1", "alu.F1"); W("dec.PASS", "m.SEL"); W("dec.WRITE", "acc.LOAD"); W("dec.JUMP", "pc.JUMP");
W("acc.Q", "alu.A"); W("IN:N", "alu.B"); W("alu.R", "m.A"); W("IN:N", "m.B"); W("m.O", "acc.D");
W("acc.Q", "z.A"); W("IN:N", "pc.A"); W("pc.PC", "OUT:PC"); W("acc.Q", "OUT:ACC");
Check("CPU core"); boards["p-cpu"] = board;

// Board jobs for the processor era.
New("checksum"); Part("sa", "SPLIT4"); Part("sb", "SPLIT4"); Part("j", "JOIN4");
W("IN:A", "sa.IN"); W("IN:B", "sb.IN"); W("j.OUT", "OUT:C");
for (int b = 0; b < 4; b++) { Part("x" + b, "XOR"); W("sa.B" + b, $"x{b}.A"); W("sb.B" + b, $"x{b}.B"); W($"x{b}.Y", "j.B" + b); }
Check("Packet checksum");

New("popcount"); Part("sa", "SPLIT4"); Part("j", "JOIN4"); Part("f", "FULL ADD"); Part("h", "HALF ADD"); Part("x", "XOR"); Part("a", "AND");
W("IN:A", "sa.IN"); W("sa.B0", "f.A"); W("sa.B1", "f.B"); W("sa.B2", "f.CIN"); W("f.SUM", "h.A"); W("sa.B3", "h.B");
W("h.SUM", "j.B0"); W("f.COUT", "x.A"); W("h.CARRY", "x.B"); W("x.Y", "j.B1"); W("f.COUT", "a.A"); W("h.CARRY", "a.B"); W("a.Y", "j.B2");
W("j.OUT", "OUT:N");
Check("Bit counter");

New("shifter"); Part("j", "JOIN4");
for (int b = 0; b < 4; b++) { Part("r" + b, "REG"); W($"r{b}.Q", "j.B" + b); if (b > 0) W($"r{b - 1}.Q", $"r{b}.D"); }
W("IN:IN", "r0.D"); W("j.OUT", "OUT:Q");
Check("Scrolling ticker");

New("highscore"); Part("one", "HIGH"); Part("as", "ADDSUB4"); Part("m", "MUX4");
W("one.Y", "as.SUB"); W("IN:A", "as.A"); W("IN:B", "as.B"); W("as.C", "m.SEL"); W("IN:B", "m.A"); W("IN:A", "m.B"); W("m.O", "OUT:MAX");
Check("High-score keeper");

New("distance"); Part("one", "HIGH"); Part("ab", "ADDSUB4"); Part("ba", "ADDSUB4"); Part("m", "MUX4");
W("one.Y", "ab.SUB"); W("one.Y", "ba.SUB"); W("IN:A", "ab.A"); W("IN:B", "ab.B"); W("IN:B", "ba.A"); W("IN:A", "ba.B");
W("ab.C", "m.SEL"); W("ba.S", "m.A"); W("ab.S", "m.B"); W("m.O", "OUT:D");
Check("Distance meter");

New("totaliser"); Part("one", "HIGH"); Part("acc", "REG4"); Part("add", "ADD4"); Part("m", "MUX4");
W("one.Y", "acc.LOAD"); W("acc.Q", "add.A"); W("IN:COIN", "add.B"); W("add.S", "m.A"); W("IN:CLEAR", "m.SEL"); W("m.O", "acc.D"); W("acc.Q", "OUT:TOTAL");
Check("Coin totaliser");

// Every contract on the random board can be reached: what it requires exists, and it isn't a story job.
foreach (var c in Career.Pool)
    foreach (var r in c.Requires)
        if (Library.Levels.All(l => l.Id != r)) { Console.WriteLine($"  {c.Id} requires missing level {r}: FAIL"); fails++; }

// A wire between different widths must not slip through: SPLIT4's B0 into a 4-bit pin reads only bit 0.
Console.WriteLine($"  width of IN:A on a-add4 = {Evaluator.PinWidth(Library.NewCircuit(L("a-add4")).Nodes.First(), 0, true, L("a-add4"))}");

// Unlock order sanity.
var completed = new HashSet<string>(Library.Levels.Where(l => l.Kind == LevelKind.Lesson && l.Chapter == "Basics").Select(l => l.Id));
var save = new SaveGame { Completed = completed };
foreach (var l in Career.Lessons.GroupBy(l => l.Chapter).Select(g => g.First()))
    Console.WriteLine($"  first of {l.Chapter,-10} open after basics: {Career.IsUnlocked(l, save)}");

// Old one-bit lessons and chips still behave: the basics and memory lessons with the built-in parts.
foreach (var id in new[] { "half", "full", "add2", "eq3", "m-toggle", "m-hold", "m-count" })
{
    New(id); var type = level.Unlocks; Part("x", type); var spec = Library.Chips[type];
    for (int k = 0; k < level.Inputs.Length; k++) W("IN:" + level.Inputs[k], "x." + spec.Inputs[k]);
    for (int k = 0; k < level.Outputs.Length; k++) W("x." + spec.Outputs[k], "OUT:" + level.Outputs[k]);
    Check($"{id} (single-bit) with the {type} part");
}

// Workshop: a chip with bus pins compiles, registers and works on a board.
var ws = Workshop.LevelFor("TWICE", ["A:4"], ["D:4"]);
var wb = Library.NewCircuit(ws);
{
    level = ws; board = wb; parts = new();
    Part("s", "SPLIT4"); Part("j", "JOIN4");
    W("IN:A", "s.IN"); W("s.B0", "j.B1"); W("s.B1", "j.B2"); W("s.B2", "j.B3"); W("j.OUT", "OUT:D");
}
var gs = new SaveGame();
Console.WriteLine($"  workshop save: {Workshop.Save(gs, ws, wb) ?? "ok"}, widths {string.Join(",", gs.CustomChips[0].InputWidths ?? [])}");
var twice = Library.Chips["TWICE"];
Console.WriteLine($"  TWICE(5) = {Bits.Get(twice.Eval(Evaluator.Row(5, 4)), 0, 4)} (want 10)");
var json = System.Text.Json.JsonSerializer.Serialize(gs.CustomChips[0]);
Console.WriteLine($"  saved chip JSON has InputWidths: {json.Contains("InputWidths")}");
var old = System.Text.Json.JsonSerializer.Serialize(new CustomChip { Name = "OLD", Inputs = ["A"], Outputs = ["Y"], Table = [1, 0] });
Console.WriteLine($"  a one-bit chip's JSON leaves widths out: {!old.Contains("Widths")}");
var bp = Blueprints.For(new SaveGame(), "REG");
level = bp.Level; board = bp.Board; Check("REG as a NAND flip-flop (loops + CLK)");
// Programming jobs: reference solutions on the CPU core board built above.
var cpu = boards["p-cpu"];
void Prog(string id, string text, bool expect)
{
    var lv = L(id);
    var job = lv.Program;
    var core = L(job.Core);
    var (rom, err) = Programs.Assemble(text, job.Core);
    if (err is not null) { Console.WriteLine($"  {id}: assemble error {err.Error}"); fails++; return; }
    var run = Programs.RunOn(boards[job.Core], core, job, rom);
    var reference = Programs.Reference(job, rom);
    bool same = run.Trace.Acc.SequenceEqual(reference.Acc) && run.Trace.Pc.SequenceEqual(reference.Pc) && run.Trace.Out.SequenceEqual(reference.Out)
        && run.Trace.Screen.SequenceEqual(reference.Screen);
    bool pass = Programs.Passes(job, run.Trace);
    bool ok = pass == expect && same && !run.Cycle;
    var shown = job.Reactive ? "wrong stretches " + string.Join(",", Programs.WrongStretches(job, run.Trace)) : "acc " + string.Join(" ", Programs.Collapse(run.Trace.Acc).Take(18));
    if (pass) shown += $"  ({Programs.TicksUsed(job, run.Trace)} ticks)";
    Console.WriteLine($"  {id} [{Programs.Length(text, job.Core)} lines] {(expect ? "solves" : "rejects")}: {(ok ? "PASS" : "FAIL")}  {shown}{(same ? "" : "  (board differs from reference!)")}");
    if (!ok) fails++;
}
// CPU core 2: core 1 plus DECODE2, a MUX4 for IN, and a REG4 for the OUT port.
New("io-cpu"); Part("pc", "PC4"); Part("acc", "REG4"); Part("dec", "DECODE2"); Part("alu", "ALU4"); Part("z", "ZERO4"); Part("m", "MUX4"); Part("mi", "MUX4"); Part("ld", "OR"); Part("out", "REG4");
W("IN:OP0", "dec.OP0"); W("IN:OP1", "dec.OP1"); W("IN:OP2", "dec.OP2"); W("IN:OP3", "dec.OP3"); W("z.Z", "dec.Z");
W("dec.F0", "alu.F0"); W("dec.F1", "alu.F1"); W("dec.PASS", "m.SEL"); W("dec.JUMP", "pc.JUMP");
W("dec.WRITE", "ld.A"); W("dec.IN", "ld.B"); W("ld.Y", "acc.LOAD");
W("acc.Q", "alu.A"); W("IN:N", "alu.B"); W("alu.R", "m.A"); W("IN:N", "m.B");
W("m.O", "mi.A"); W("IN:IN", "mi.B"); W("dec.IN", "mi.SEL"); W("mi.O", "acc.D");
W("acc.Q", "z.A"); W("IN:N", "pc.A"); W("pc.PC", "OUT:PC"); W("acc.Q", "OUT:ACC");
W("acc.Q", "out.D"); W("dec.OUT", "out.LOAD"); W("out.Q", "OUT:OUT");
Check("CPU core 2"); boards["io-cpu"] = board;
Prog("bp-hello", "LDI 5\nLDI 9\nJMP 2", true);
Prog("bp-hello", "LDI 5\nLDI 9", false);
Prog("bp-countdown", "LDI 9\nSUB 1\nJZ 4\nJMP 1\nJMP 4", true);
Prog("bp-countdown", "LDI 9\nSUB 1\nJMP 1", false);
Prog("bp-blink", "LDI 15\nLDI 0\nJMP 0", true);
Prog("bp-blink", "OR 15\nAND 0", true);
Prog("bp-odometer", "ADD 2\nJMP 0", true);
Prog("bp-odometer", "ADD 2", false);
Prog("bp-patrol", "LDI 1\nADD 1\nADD 2\nADD 4\nSUB 4\nSUB 2\nSUB 1\nJMP 1", true);
Prog("bp-patrol", "LDI 1\nADD 1\nADD 2\nADD 4\nSUB 4\nSUB 2\nJMP 0", true);
Prog("b2-echo", "IN\nOUT\nJMP 0", true);
Prog("b2-echo", "IN\nJMP 0", false);
Prog("b2-bumper", "IN\nJZ 4\nLDI 0\nJMP 5\nLDI 3\nOUT\nJMP 0", true);
Prog("b2-battery", "IN\nAND 12\nJZ 5\nLDI 3\nJMP 6\nLDI 8\nOUT\nJMP 0", true);
Prog("b2-battery", "IN\nSUB 4\nJZ 5\nLDI 3\nJMP 6\nLDI 8\nOUT\nJMP 0", false);
Prog("b2-line", "IN\nSUB 2\nJZ 10\nIN\nSUB 1\nJZ 12\nIN\nJZ 14\nLDI 1\nJMP 14\nLDI 3\nJMP 14\nLDI 2\nJMP 14\nOUT\nJMP 0", true);
// ---------- The bus ----------
New("bus-dec"); Part("n0", "NOT"); Part("n1", "NOT"); W("IN:A0", "n0.A"); W("IN:A1", "n1.A");
for (int y = 0; y < 4; y++)
{
    Part("a" + y, "AND"); Part("e" + y, "AND");
    W((y & 1) == 1 ? "IN:A0" : "n0.Y", $"a{y}.A"); W((y & 2) == 2 ? "IN:A1" : "n1.Y", $"a{y}.B");
    W($"a{y}.Y", $"e{y}.A"); W("IN:EN", $"e{y}.B"); W($"e{y}.Y", "OUT:Y" + y);
}
Check("Address decoder from gates");

New("bus-buf"); Part("s", "SPLIT4"); Part("j", "JOIN4"); W("IN:D", "s.IN"); W("j.OUT", "OUT:Q");
for (int b = 0; b < 4; b++) { Part("a" + b, "AND"); W("s.B" + b, $"a{b}.A"); W("IN:OE", $"a{b}.B"); W($"a{b}.Y", "j.B" + b); }
Check("Bus driver from ANDs");

New("bus-or"); Part("sa", "SPLIT4"); Part("sb", "SPLIT4"); Part("j", "JOIN4"); W("IN:A", "sa.IN"); W("IN:B", "sb.IN"); W("j.OUT", "OUT:Q");
for (int b = 0; b < 4; b++) { Part("o" + b, "OR"); W("sa.B" + b, $"o{b}.A"); W("sb.B" + b, $"o{b}.B"); W($"o{b}.Y", "j.B" + b); }
Check("Bus merge from ORs");

New("bus-ram"); Part("d", "DEC2"); Part("m01", "MUX4"); Part("m23", "MUX4"); Part("m", "MUX4");
W("IN:A0", "d.A0"); W("IN:A1", "d.A1"); W("IN:WE", "d.EN");
for (int w = 0; w < 4; w++) { Part("r" + w, "REG4"); W("IN:D", $"r{w}.D"); W("d.Y" + w, $"r{w}.LOAD"); }
W("IN:A0", "m01.SEL"); W("r0.Q", "m01.A"); W("r1.Q", "m01.B"); W("IN:A0", "m23.SEL"); W("r2.Q", "m23.A"); W("r3.Q", "m23.B");
W("IN:A1", "m.SEL"); W("m01.O", "m.A"); W("m23.O", "m.B"); W("m.O", "OUT:Q");
Check("RAM from REG4s, DEC2, MUX4s");

New("bus-map"); Part("z", "ZERO4"); Part("sp", "SPLIT4"); Part("sa", "SPLIT4"); Part("hi", "OR"); Part("nh", "NOT"); Part("dp", "DEC2");
Part("ah", "OR"); Part("na", "NOT"); Part("en", "AND"); Part("da", "DEC2"); Part("keys", "OR");
W("IN:P", "z.A"); W("z.Z", "OUT:RAM"); W("IN:P", "sp.IN"); W("sp.B2", "hi.A"); W("sp.B3", "hi.B"); W("hi.Y", "nh.A");
W("sp.B0", "dp.A0"); W("sp.B1", "dp.A1"); W("nh.Y", "dp.EN"); W("dp.Y1", "OUT:VRAM");
W("IN:A", "sa.IN"); W("sa.B2", "ah.A"); W("sa.B3", "ah.B"); W("ah.Y", "na.A"); W("na.Y", "en.A"); W("dp.Y2", "en.B");
W("sa.B0", "da.A0"); W("sa.B1", "da.A1"); W("en.Y", "da.EN"); W("da.Y0", "keys.A"); W("da.Y1", "keys.B"); W("keys.Y", "OUT:KEYS"); W("da.Y2", "OUT:DISP"); W("da.Y3", "OUT:BEEP"); W("dp.Y3", "OUT:GPU");
Part("p2", "NOT"); Part("hi3", "NOT"); Part("pg4", "AND"); Part("pg4b", "AND"); Part("pg4c", "AND"); Part("lo0", "NOT"); Part("lo1", "NOT");
W("sp.B3", "hi3.A"); W("sp.B0", "lo0.A"); W("sp.B1", "lo1.A"); W("lo0.Y", "pg4.A"); W("lo1.Y", "pg4.B"); W("pg4.Y", "pg4b.A"); W("sp.B2", "pg4b.B");
W("pg4b.Y", "pg4c.A"); W("hi3.Y", "pg4c.B"); W("pg4c.Y", "OUT:COM");
Check("Memory map from ZERO4, DEC2s, gates");

// ---------- Load and store ----------
New("ls-decode"); Part("d", "DECODE"); Part("n3", "NOT"); Part("hi", "DEC2"); Part("n0", "NOT");
W("IN:OP0", "d.OP0"); W("IN:OP1", "d.OP1"); W("IN:OP2", "d.OP2"); W("IN:Z", "d.Z"); W("IN:OP3", "n3.A");
W("IN:OP1", "hi.A0"); W("IN:OP2", "hi.A1"); W("IN:OP3", "hi.EN"); W("IN:OP0", "n0.A");
foreach (var o in new[] { "WRITE", "PASS", "F0", "F1", "JUMP" }) { Part("g" + o, "AND"); W("d." + o, $"g{o}.A"); W("n3.Y", $"g{o}.B"); }
void Op(string name, string y, bool odd) { Part(name, "AND"); W("hi." + y, name + ".A"); W(odd ? "IN:OP0" : "n0.Y", name + ".B"); }
Op("lda", "Y1", false); Op("sta", "Y1", true); Op("page", "Y2", false); Op("adm", "Y2", true); Op("tax", "Y3", false); Op("txa", "Y3", true);
Part("mem", "OR"); W("lda.Y", "mem.A"); W("adm.Y", "mem.B");
Part("w1", "OR"); Part("w2", "OR"); W("gWRITE.Y", "w1.A"); W("mem.Y", "w1.B"); W("w1.Y", "w2.A"); W("txa.Y", "w2.B");
Part("p1", "OR"); Part("p2", "OR"); W("gPASS.Y", "p1.A"); W("lda.Y", "p1.B"); W("p1.Y", "p2.A"); W("txa.Y", "p2.B");
W("w2.Y", "OUT:WRITE"); W("p2.Y", "OUT:PASS"); W("gF0.Y", "OUT:F0"); W("gF1.Y", "OUT:F1"); W("gJUMP.Y", "OUT:JUMP");
W("mem.Y", "OUT:MEM"); W("txa.Y", "OUT:XA"); W("sta.Y", "OUT:STORE"); W("page.Y", "OUT:PAGE"); W("tax.Y", "OUT:TAX");
Check("Decoder 3 from DECODE, DEC2, gates");

New("ls-au"); Part("p", "REG4"); Part("x", "REG4"); Part("add", "ADD4");
W("IN:N", "p.D"); W("IN:PAGE", "p.LOAD"); W("IN:ACC", "x.D"); W("IN:TAX", "x.LOAD");
W("IN:N", "add.A"); W("x.Q", "add.B"); W("add.S", "OUT:A"); W("p.Q", "OUT:P"); W("x.Q", "OUT:X");
Check("Address unit from REG4s, ADD4");

New("ls-cpu"); Part("pc", "PC4"); Part("acc", "REG4"); Part("au", "AU"); Part("dec", "DECODE3"); Part("alu", "ALU4"); Part("z", "ZERO4");
Part("m1", "MUX4"); Part("m2", "MUX4"); Part("m3", "MUX4"); Part("op", "SPLIT4");
W("IN:OP", "op.IN"); W("op.B0", "dec.OP0"); W("op.B1", "dec.OP1"); W("op.B2", "dec.OP2"); W("op.B3", "dec.OP3"); W("z.Z", "dec.Z");
W("IN:N", "m1.A"); W("IN:DIN", "m1.B"); W("dec.MEM", "m1.SEL"); W("m1.O", "m2.A"); W("au.X", "m2.B"); W("dec.XA", "m2.SEL");
W("acc.Q", "alu.A"); W("m2.O", "alu.B"); W("dec.F0", "alu.F0"); W("dec.F1", "alu.F1");
W("alu.R", "m3.A"); W("m2.O", "m3.B"); W("dec.PASS", "m3.SEL"); W("m3.O", "acc.D"); W("dec.WRITE", "acc.LOAD"); W("acc.Q", "z.A");
W("dec.JUMP", "pc.JUMP"); W("IN:N", "pc.A");
W("IN:N", "au.N"); W("acc.Q", "au.ACC"); W("dec.PAGE", "au.PAGE"); W("dec.TAX", "au.TAX");
W("pc.PC", "OUT:PC"); W("acc.Q", "OUT:ACC"); W("au.A", "OUT:A"); W("au.P", "OUT:P"); W("dec.STORE", "OUT:WE"); W("dec.MEM", "OUT:RD");
Check("CPU core 3 from PC4, REG4, AU, DECODE3, ALU4, MUX4s");

New("ls-ram"); Part("c", "CPU"); Part("r", "RAM16x4"); Part("m", "MAP"); Part("we", "AND"); Part("b", "BUF4");
W("IN:OP", "c.OP"); W("IN:N", "c.N"); W("c.A", "r.A"); W("c.ACC", "r.D"); W("c.P", "m.P"); W("c.A", "m.A");
W("c.WE", "we.A"); W("m.RAM", "we.B"); W("we.Y", "r.WE"); W("r.Q", "b.D"); W("m.RAM", "b.OE"); W("b.Q", "c.DIN");
W("c.PC", "OUT:PC"); W("c.ACC", "OUT:ACC");
Check("CPU meets RAM"); boards["ls-ram"] = board;

// ---------- Memory-mapped I/O ----------
New("mm-pixel"); Part("sx", "SPLIT4"); Part("sy", "SPLIT4"); Part("ja", "JOIN4"); Part("d", "DEC2"); Part("one", "HIGH"); Part("jm", "JOIN4");
W("IN:X", "sx.IN"); W("IN:Y", "sy.IN"); W("sx.B2", "ja.B0"); W("sy.B0", "ja.B1"); W("sy.B1", "ja.B2"); W("sy.B2", "ja.B3"); W("ja.OUT", "OUT:A");
W("sx.B0", "d.A0"); W("sx.B1", "d.A1"); W("one.Y", "d.EN");
for (int b = 0; b < 4; b++) W("d.Y" + b, "jm.B" + b);
W("jm.OUT", "OUT:MASK");
Check("Pixel address from wiring and a DEC2");

New("mm-vram"); Part("r", "RAM16x4"); W("IN:A", "r.A"); W("IN:D", "r.D"); W("IN:WE", "r.WE"); W("r.Q", "OUT:Q");
Check("Video memory from RAM16x4");

New("mm-irq"); Part("prev", "REG"); Part("np", "NOT"); Part("rise", "AND"); Part("flag", "REG"); Part("na", "NOT"); Part("keep", "AND"); Part("set", "OR");
W("IN:REQ", "prev.D"); W("prev.Q", "np.A"); W("IN:REQ", "rise.A"); W("np.Y", "rise.B");
W("IN:ACK", "na.A"); W("flag.Q", "keep.A"); W("na.Y", "keep.B"); W("rise.Y", "set.A"); W("keep.Y", "set.B"); W("set.Y", "flag.D"); W("flag.Q", "OUT:INT");
Check("Interrupt flag from REGs and gates");

New("mm-kbd"); Part("irq", "IRQ"); Part("prev", "REG"); Part("np", "NOT"); Part("rise", "AND"); Part("key", "REG4"); Part("na", "NOT"); Part("ack", "AND");
Part("j", "JOIN4"); Part("m", "MUX4");
W("IN:DOWN", "irq.REQ"); W("IN:DOWN", "prev.D"); W("prev.Q", "np.A"); W("IN:DOWN", "rise.A"); W("np.Y", "rise.B");
W("IN:KEY", "key.D"); W("rise.Y", "key.LOAD"); W("IN:A0", "na.A"); W("IN:RD", "ack.A"); W("na.Y", "ack.B"); W("ack.Y", "irq.ACK");
W("irq.INT", "j.B0"); W("key.Q", "m.A"); W("j.OUT", "m.B"); W("IN:A0", "m.SEL"); W("m.O", "OUT:Q"); W("irq.INT", "OUT:INT");
Check("Keyboard controller from IRQ, REG4, MUX4");

New("mm-beep"); Part("note", "REG4"); Part("play", "REG");
W("IN:D", "note.D"); W("IN:WE", "note.LOAD"); W("IN:WE", "play.D"); W("note.Q", "OUT:NOTE"); W("play.Q", "OUT:PLAY");
Check("Beeper from REG4 and REG");

// The motherboard: every device on the bus. Returns the CPU's key so the PC can feed it.
void Motherboard(string cpu = "CPU", bool gpu = false, bool com = false)
{
    Part("c", cpu); Part("m", "MAP"); Part("r", "RAM16x4"); Part("v", "VRAM"); Part("k", "KBD"); Part("disp", "REG4");
    Part("br", "BUF4"); Part("bv", "BUF4"); Part("bk", "BUF4"); Part("o1", "OR4"); Part("o2", "OR4");
    Part("wr", "AND"); Part("wv", "AND"); Part("wd", "AND"); Part("rk", "AND"); Part("sa", "SPLIT4");
    W("c.P", "m.P"); W("c.A", "m.A"); W("c.A", "r.A"); W("c.ACC", "r.D"); W("c.ACC", "disp.D");
    W("c.WE", "wr.A"); W("m.RAM", "wr.B"); W("wr.Y", "r.WE"); W("c.WE", "wv.A"); W("m.VRAM", "wv.B");
    W("c.WE", "wd.A"); W("m.DISP", "wd.B"); W("wd.Y", "disp.LOAD"); W("c.RD", "rk.A"); W("m.KEYS", "rk.B"); W("rk.Y", "k.RD");
    W("IN:KEY", "k.KEY"); W("IN:DOWN", "k.DOWN"); W("c.A", "sa.IN"); W("sa.B0", "k.A0");
    W("r.Q", "br.D"); W("m.RAM", "br.OE"); W("v.Q", "bv.D"); W("m.VRAM", "bv.OE"); W("k.Q", "bk.D"); W("m.KEYS", "bk.OE");
    W("br.Q", "o1.A"); W("bv.Q", "o1.B"); W("o1.Q", "o2.A"); W("bk.Q", "o2.B");
    if (com)
    {
        // The serial port in page 4, read through its own driver like the other devices.
        Part("com", "COM"); Part("wc", "AND"); Part("rc", "AND"); Part("bc", "BUF4"); Part("o3", "OR4");
        W("c.WE", "wc.A"); W("m.COM", "wc.B"); W("wc.Y", "com.WE"); W("c.RD", "rc.A"); W("m.COM", "rc.B"); W("rc.Y", "com.RD");
        W("sa.B0", "com.A0"); W("c.ACC", "com.D"); W("IN:RX", "com.RX"); W("com.TX", "OUT:TX");
        W("com.Q", "bc.D"); W("m.COM", "bc.OE"); W("o2.Q", "o3.A"); W("bc.Q", "o3.B"); W("o3.Q", "c.DIN");
    }
    else W("o2.Q", "c.DIN");
    W("c.PC", "OUT:PC"); W("c.ACC", "OUT:ACC"); W("disp.Q", "OUT:OUT");
    if (!gpu)
    {
        W("c.A", "v.A"); W("c.ACC", "v.D"); W("wv.Y", "v.WE");
        return;
    }
    // The GPU in page 3 shares the VRAM: while VWE is 1, its address, data and write come from the GPU.
    Part("g", "PLOT"); Part("wg", "AND"); Part("va", "MUX4"); Part("vd", "MUX4"); Part("vw", "OR");
    W("c.ACC", "g.D"); W("sa.B0", "g.A0"); W("sa.B1", "g.A1"); W("c.WE", "wg.A"); W("m.GPU", "wg.B"); W("wg.Y", "g.WE"); W("v.Q", "g.Q");
    W("g.VWE", "va.SEL"); W("c.A", "va.A"); W("g.VA", "va.B"); W("va.O", "v.A");
    W("g.VWE", "vd.SEL"); W("c.ACC", "vd.A"); W("g.VD", "vd.B"); W("vd.O", "v.D");
    W("wv.Y", "vw.A"); W("g.VWE", "vw.B"); W("vw.Y", "v.WE");
}
// The personal computer around a motherboard: the disk, the boot sequencer and program memory.
void Booting()
{
    Part("d", "DISK"); Part("b", "BOOT"); Part("po", "RAM16x4"); Part("pn", "RAM16x4"); Part("am", "MUX4");
    Part("opm", "MUX4"); Part("six", "JOIN4"); Part("one", "HIGH"); Part("nb", "NOT"); Part("nbuf", "BUF4");
    W("b.BUSY", "am.SEL"); W("c.PC", "am.A"); W("b.A", "am.B"); W("am.O", "po.A"); W("am.O", "pn.A"); W("b.A", "d.A");
    W("d.OP", "po.D"); W("d.N", "pn.D"); W("b.WE", "po.WE"); W("b.WE", "pn.WE");
    W("one.Y", "six.B1"); W("one.Y", "six.B2"); W("b.BUSY", "opm.SEL"); W("po.Q", "opm.A"); W("six.OUT", "opm.B"); W("opm.O", "c.OP");
    W("b.BUSY", "nb.A"); W("pn.Q", "nbuf.D"); W("nb.Y", "nbuf.OE"); W("nbuf.Q", "c.N");
}
New("mm-board"); Motherboard(); W("IN:OP", "c.OP"); W("IN:N", "c.N");
Check("Motherboard"); boards["mm-board"] = board;

// ---------- Boot ----------
New("bt-rom"); Part("rom", "ROM16x4"); parts["rom"].Data = "3141592653589793"; W("IN:A", "rom.A"); W("rom.Q", "OUT:Q");
Check("ROM with the digits of pi");
{
    var shared = ShareCode.Decode(ShareCode.Encode(level, board, new SaveGame()), out _);
    bool kept = shared?.Nodes.Any(n => n.Data == "3141592653589793") == true;
    Console.WriteLine($"  share code keeps a ROM's contents: {(kept ? "PASS" : "FAIL")}");
    if (!kept) fails++;
}

New("bt-disk"); Part("ops", "ROM16x4"); Part("ns", "ROM16x4"); parts["ops"].Data = "CA7AB6"; parts["ns"].Data = "211021";
W("IN:A", "ops.A"); W("IN:A", "ns.A"); W("ops.Q", "OUT:OP"); W("ns.Q", "OUT:N");
Check("Program ROM from two ROM16x4s");

New("bt-boot"); Part("c", "REG4"); Part("inc", "INC4"); Part("m", "MUX4"); Part("done", "HOLD"); Part("nd", "NOT"); Part("nr", "NOT");
Part("ld", "OR"); Part("set", "OR");
W("c.Q", "inc.A"); W("inc.S", "m.A"); W("IN:RST", "m.SEL"); W("m.O", "c.D"); W("done.Q", "nd.A"); W("nd.Y", "ld.A"); W("IN:RST", "ld.B"); W("ld.Y", "c.LOAD");
W("IN:RST", "nr.A"); W("nr.Y", "done.D"); W("IN:RST", "set.A"); W("inc.C", "set.B"); W("set.Y", "done.LOAD");
W("c.Q", "OUT:A"); W("nd.Y", "OUT:WE"); W("nd.Y", "OUT:BUSY");
Check("Boot sequencer from REG4, INC4, HOLD");

New("bt-pc"); Motherboard(); Booting();
Check("Personal computer (blank disk: the lesson's program)"); boards["bt-pc"] = board;

// ---------- Graphics ----------
New("gx-plot"); Part("x", "REG4"); Part("na0", "NOT"); Part("na1", "NOT"); Part("lx1", "AND"); Part("lx", "AND");
Part("sx", "SPLIT4"); Part("sd", "SPLIT4"); Part("va", "JOIN4"); Part("dec", "DEC2"); Part("one", "HIGH"); Part("mask", "JOIN4");
Part("lit", "OR4"); Part("sq", "SPLIT4"); Part("dark", "JOIN4"); Part("m1", "MUX4"); Part("m2", "MUX4"); Part("diff", "XOR"); Part("vwe", "AND");
W("IN:A0", "na0.A"); W("IN:A1", "na1.A"); W("na0.Y", "lx1.A"); W("na1.Y", "lx1.B"); W("lx1.Y", "lx.A"); W("IN:WE", "lx.B");
W("IN:D", "x.D"); W("lx.Y", "x.LOAD");
W("x.Q", "sx.IN"); W("IN:D", "sd.IN"); W("sx.B2", "va.B0"); W("sd.B0", "va.B1"); W("sd.B1", "va.B2"); W("sd.B2", "va.B3"); W("va.OUT", "OUT:VA");
W("sx.B0", "dec.A0"); W("sx.B1", "dec.A1"); W("one.Y", "dec.EN");
for (int b = 0; b < 4; b++)
{
    W("dec.Y" + b, "mask.B" + b);
    Part("nm" + b, "NOT"); Part("d" + b, "AND"); W("dec.Y" + b, $"nm{b}.A"); W("sq.B" + b, $"d{b}.A"); W($"nm{b}.Y", $"d{b}.B"); W($"d{b}.Y", "dark.B" + b);
}
W("IN:Q", "lit.A"); W("mask.OUT", "lit.B"); W("IN:Q", "sq.IN");
// A0 picks the lit word (address 1), A1 the dark one (address 2); otherwise Q passes.
W("IN:A1", "m1.SEL"); W("IN:Q", "m1.A"); W("dark.OUT", "m1.B"); W("IN:A0", "m2.SEL"); W("m1.O", "m2.A"); W("lit.Q", "m2.B"); W("m2.O", "OUT:VD");
W("IN:A0", "diff.A"); W("IN:A1", "diff.B"); W("diff.Y", "vwe.A"); W("IN:WE", "vwe.B"); W("vwe.Y", "OUT:VWE");
Check("Plot unit from REG4, DEC2, OR4, gates and MUX4s");

New("gx-pc"); Motherboard(gpu: true); Booting();
Check("Graphics card (blank disk: the lesson's program)"); boards["gx-pc"] = board;

// ---------- Interrupts ----------
New("it-cpu"); Part("pc", "PC4"); Part("acc", "REG4"); Part("dec", "DECODE3"); Part("alu", "ALU4"); Part("z", "ZERO4");
Part("m1", "MUX4"); Part("m2", "MUX4"); Part("m3", "MUX4"); Part("op", "SPLIT4");
Part("p", "REG4"); Part("x", "REG4"); Part("addr", "ADD4");
Part("h", "HOLD"); Part("nh", "NOT"); Part("take", "AND"); Part("nt", "NOT"); Part("nop", "BUF4");
Part("o3", "NOT"); Part("o2", "NOT"); Part("o1", "NOT"); Part("r1", "AND"); Part("r2", "AND"); Part("r3", "AND"); Part("rti", "AND");
Part("epc", "REG4"); Part("eacc", "REG4"); Part("ep", "REG4"); Part("ex", "REG4"); Part("hl", "OR");
Part("j1", "OR"); Part("j2", "OR"); Part("a1", "MUX4"); Part("a2", "MUX4"); Part("fifteen", "JOIN4"); Part("one", "HIGH");
Part("accin", "MUX4"); Part("accld", "OR"); Part("pin", "MUX4"); Part("pld", "OR"); Part("xin", "MUX4"); Part("xld", "OR");
// Taking an interrupt: INT outside a handler. The instruction becomes a NOP.
W("h.Q", "nh.A"); W("IN:INT", "take.A"); W("nh.Y", "take.B"); W("take.Y", "nt.A");
W("IN:OP", "nop.D"); W("nt.Y", "nop.OE"); W("nop.Q", "op.IN");
W("op.B0", "dec.OP0"); W("op.B1", "dec.OP1"); W("op.B2", "dec.OP2"); W("op.B3", "dec.OP3"); W("z.Z", "dec.Z");
// RTI: opcode 8 while a handler runs.
W("op.B0", "o1.A"); W("op.B1", "o2.A"); W("op.B2", "o3.A");
W("op.B3", "r1.A"); W("o1.Y", "r1.B"); W("r1.Y", "r2.A"); W("o2.Y", "r2.B"); W("r2.Y", "r3.A"); W("o3.Y", "r3.B"); W("r3.Y", "rti.A"); W("h.Q", "rti.B");
// The handler flag and the saved registers.
W("take.Y", "h.D"); W("take.Y", "hl.A"); W("rti.Y", "hl.B"); W("hl.Y", "h.LOAD");
W("pc.PC", "epc.D"); W("acc.Q", "eacc.D"); W("p.Q", "ep.D"); W("x.Q", "ex.D");
foreach (var r in new[] { "epc", "eacc", "ep", "ex" }) W("take.Y", r + ".LOAD");
// The operand and ACC, as in CPU core 3, with RTI restoring ACC.
W("IN:N", "m1.A"); W("IN:DIN", "m1.B"); W("dec.MEM", "m1.SEL"); W("m1.O", "m2.A"); W("x.Q", "m2.B"); W("dec.XA", "m2.SEL");
W("acc.Q", "alu.A"); W("m2.O", "alu.B"); W("dec.F0", "alu.F0"); W("dec.F1", "alu.F1");
W("alu.R", "m3.A"); W("m2.O", "m3.B"); W("dec.PASS", "m3.SEL");
W("m3.O", "accin.A"); W("eacc.Q", "accin.B"); W("rti.Y", "accin.SEL"); W("accin.O", "acc.D");
W("dec.WRITE", "accld.A"); W("rti.Y", "accld.B"); W("accld.Y", "acc.LOAD"); W("acc.Q", "z.A");
// P and X in REG4s of their own, so RTI can restore them.
W("IN:N", "pin.A"); W("ep.Q", "pin.B"); W("rti.Y", "pin.SEL"); W("pin.O", "p.D"); W("dec.PAGE", "pld.A"); W("rti.Y", "pld.B"); W("pld.Y", "p.LOAD");
W("acc.Q", "xin.A"); W("ex.Q", "xin.B"); W("rti.Y", "xin.SEL"); W("xin.O", "x.D"); W("dec.TAX", "xld.A"); W("rti.Y", "xld.B"); W("xld.Y", "x.LOAD");
W("IN:N", "addr.A"); W("x.Q", "addr.B");
// PC: the jump target is N, or the saved PC on RTI, or 15 when an interrupt is taken.
for (int b = 0; b < 4; b++) W("one.Y", "fifteen.B" + b);
W("IN:N", "a1.A"); W("epc.Q", "a1.B"); W("rti.Y", "a1.SEL"); W("a1.O", "a2.A"); W("fifteen.OUT", "a2.B"); W("take.Y", "a2.SEL"); W("a2.O", "pc.A");
W("dec.JUMP", "j1.A"); W("rti.Y", "j1.B"); W("j1.Y", "j2.A"); W("take.Y", "j2.B"); W("j2.Y", "pc.JUMP");
W("pc.PC", "OUT:PC"); W("acc.Q", "OUT:ACC"); W("addr.S", "OUT:A"); W("p.Q", "OUT:P"); W("dec.STORE", "OUT:WE"); W("dec.MEM", "OUT:RD");
Check("CPU core 4 from CPU core 3's parts, saved registers and a handler flag");

New("it-pc"); Motherboard("CPU4", gpu: true); Booting(); Part("nbusy", "NOT"); Part("gate", "AND");
W("b.BUSY", "nbusy.A"); W("k.INT", "gate.A"); W("nbusy.Y", "gate.B"); W("gate.Y", "c.INT");
Check("Interrupt PC (blank disk: the lesson's program)"); boards["it-pc"] = board;

// The interrupt test is only worth something if the handler runs: the display must show all three keys,
// and a board whose CPU ignores INT must fail.
{
    var seq = L("it-pc").Sequence!;
    var shown = seq.Expected.Select(e => (int)Bits.Get(e, 8, 4)).Distinct().ToList();
    bool ok = new[] { 7, 3, 12 }.All(shown.Contains);
    New("it-pc"); Motherboard("CPU4", gpu: true); Booting();
    var deaf = board;
    Console.WriteLine($"  interrupt test shows keys {string.Join(",", shown)}: {(ok ? "PASS" : "FAIL")}");
    if (!ok) fails++;
    var state = new MemoryState(); bool deafPasses = true;
    for (int t = 0; t < seq.Ticks && deafPasses; t++)
    {
        var ev = new Evaluator(deaf, level, state);
        deafPasses = seq.Expected[t].AsSpan().SequenceEqual(ev.Run(seq.Inputs[t], evaluateAll: true));
        state = ev.NextState();
    }
    Console.WriteLine($"  a CPU that ignores INT fails the interrupt test: {(!deafPasses ? "PASS" : "FAIL")}");
    if (deafPasses) fails++;
}

// ---------- Serial link ----------
New("sl-tx"); Part("sent", "REG"); Part("b5", "REG"); Part("tx", "NOR");
for (int k = 1; k <= 4; k++) { Part("d" + k, "REG"); Part("m" + k, "MUX"); Part("n" + k, "NOT"); }
for (int k = 1; k <= 4; k++)
{
    W("IN:D" + (k - 1), $"n{k}.A"); W("IN:SEND", $"m{k}.SEL"); W($"n{k}.Y", $"m{k}.B"); W($"m{k}.OUT", $"d{k}.D");
    if (k < 4) W($"d{k + 1}.Q", $"m{k}.A");
}
W("IN:SEND", "sent.D"); W("d1.Q", "b5.D"); W("sent.Q", "tx.A"); W("b5.Q", "tx.B"); W("tx.Y", "OUT:TX");
Check("UART transmitter from REGs, MUXes and a NOR");

New("sl-rx"); Part("s0", "REG"); Part("s1", "REG"); Part("s2", "REG"); Part("busy", "REG"); Part("cnt", "COUNT2"); Part("c3", "AND"); Part("done", "AND");
Part("nrx", "NOT"); Part("nd", "NOT"); Part("bm", "MUX"); Part("ready", "REG");
for (int k = 0; k < 4; k++) Part("h" + k, "HOLD");
W("IN:RX", "s0.D"); W("s0.Q", "s1.D"); W("s1.Q", "s2.D");
W("busy.Q", "cnt.EN"); W("cnt.Q0", "c3.A"); W("cnt.Q1", "c3.B"); W("busy.Q", "done.A"); W("c3.Y", "done.B");
W("IN:RX", "nrx.A"); W("done.Y", "nd.A"); W("busy.Q", "bm.SEL"); W("nrx.Y", "bm.A"); W("nd.Y", "bm.B"); W("bm.OUT", "busy.D");
W("s2.Q", "h0.D"); W("s1.Q", "h1.D"); W("s0.Q", "h2.D"); W("IN:RX", "h3.D");
for (int k = 0; k < 4; k++) { W("done.Y", $"h{k}.LOAD"); W($"h{k}.Q", "OUT:D" + k); }
W("done.Y", "ready.D"); W("ready.Q", "OUT:READY");
Check("UART receiver from REGs, a COUNT2 and HOLDs");

New("sl-com"); Part("t", "TX4"); Part("r", "RX4"); Part("q", "IRQ"); Part("sd", "SPLIT4"); Part("na", "NOT"); Part("send", "AND"); Part("ack", "AND");
Part("jw", "JOIN4"); Part("jf", "JOIN4"); Part("m", "MUX4");
W("IN:A0", "na.A"); W("IN:WE", "send.A"); W("na.Y", "send.B"); W("send.Y", "t.SEND"); W("IN:D", "sd.IN");
for (int b = 0; b < 4; b++) { W("sd.B" + b, "t.D" + b); W("r.D" + b, "jw.B" + b); }
W("IN:RX", "r.RX"); W("r.READY", "q.REQ"); W("IN:RD", "ack.A"); W("na.Y", "ack.B"); W("ack.Y", "q.ACK");
W("q.INT", "jf.B0"); W("jw.OUT", "m.A"); W("jf.OUT", "m.B"); W("IN:A0", "m.SEL"); W("m.O", "OUT:Q"); W("t.TX", "OUT:TX"); W("q.INT", "OUT:INT");
Check("Serial port from TX4, RX4, IRQ and a MUX4");

New("sl-pc"); Motherboard("CPU4", gpu: true, com: true); Booting(); Part("nbusy", "NOT"); Part("gate", "AND");
W("b.BUSY", "nbusy.A"); W("k.INT", "gate.A"); W("nbusy.Y", "gate.B"); W("gate.Y", "c.INT");
Check("Online PC (blank disk: the lesson's program)"); boards["sl-pc"] = board;

// ---------- Board jobs of the computer era ----------
New("k-clash"); Part("bx", "BUF4"); Part("by", "BUF4"); Part("o", "OR4"); Part("a", "AND");
W("IN:X", "bx.D"); W("IN:OX", "bx.OE"); W("IN:Y", "by.D"); W("IN:OY", "by.OE"); W("bx.Q", "o.A"); W("by.Q", "o.B"); W("o.Q", "OUT:BUS");
W("IN:OX", "a.A"); W("IN:OY", "a.B"); W("a.Y", "OUT:CLASH");
Check("Bus clash detector");

New("k-card"); Part("r", "RAM16x4"); Part("sp", "SPLIT4"); Part("lo", "AND"); Part("hi", "OR"); Part("nh", "NOT"); Part("sel", "AND"); Part("we", "AND"); Part("b", "BUF4");
W("IN:P", "sp.IN"); W("sp.B0", "lo.A"); W("sp.B1", "lo.B"); W("sp.B2", "hi.A"); W("sp.B3", "hi.B"); W("hi.Y", "nh.A"); W("lo.Y", "sel.A"); W("nh.Y", "sel.B");
W("IN:A", "r.A"); W("IN:D", "r.D"); W("IN:WE", "we.A"); W("sel.Y", "we.B"); W("we.Y", "r.WE"); W("r.Q", "b.D"); W("sel.Y", "b.OE"); W("b.Q", "OUT:Q");
Check("Memory card");

New("mirror"); Part("s", "SPLIT4"); Part("j", "JOIN4"); W("IN:D", "s.IN"); W("j.OUT", "OUT:Q");
for (int b = 0; b < 4; b++) W("s.B" + b, "j.B" + (3 - b));
Check("Sprite mirror");

New("port-select"); Part("sp", "SPLIT4"); Part("sa", "SPLIT4"); Part("ph", "OR"); Part("np", "NOT"); Part("dp", "DEC2"); Part("da", "DEC2"); Part("n3", "NOT");
Part("a2", "AND"); Part("x", "AND"); Part("y", "AND");
W("IN:P", "sp.IN"); W("sp.B2", "ph.A"); W("sp.B3", "ph.B"); W("ph.Y", "np.A"); W("sp.B0", "dp.A0"); W("sp.B1", "dp.A1"); W("np.Y", "dp.EN");
W("IN:A", "sa.IN"); W("sa.B3", "n3.A"); W("sa.B2", "a2.A"); W("n3.Y", "a2.B"); W("sa.B0", "da.A0"); W("sa.B1", "da.A1"); W("a2.Y", "da.EN");
W("dp.Y2", "x.A"); W("da.Y1", "x.B"); W("x.Y", "y.A"); W("IN:WE", "y.B"); W("y.Y", "OUT:STROBE");
Check("Printer port");

New("bus-fault"); Part("sp", "SPLIT4"); Part("lo", "AND"); Part("hi", "OR"); Part("big", "OR"); Part("acc", "OR"); Part("f", "AND");
W("IN:P", "sp.IN"); W("sp.B0", "lo.A"); W("sp.B1", "lo.B"); W("sp.B2", "hi.A"); W("sp.B3", "hi.B"); W("lo.Y", "big.A"); W("hi.Y", "big.B");
W("IN:RD", "acc.A"); W("IN:WE", "acc.B"); W("big.Y", "f.A"); W("acc.Y", "f.B"); W("f.Y", "OUT:FAULT");
Check("Bus fault");

New("arbiter"); Part("last", "HOLD"); Part("n0", "NOT"); Part("n1", "NOT"); Part("nl", "NOT"); Part("o0", "OR"); Part("o1", "OR"); Part("g0", "AND"); Part("g1", "AND"); Part("any", "OR");
W("IN:REQ0", "n0.A"); W("IN:REQ1", "n1.A"); W("last.Q", "nl.A");
W("n1.Y", "o0.A"); W("last.Q", "o0.B"); W("IN:REQ0", "g0.A"); W("o0.Y", "g0.B");
W("n0.Y", "o1.A"); W("nl.Y", "o1.B"); W("IN:REQ1", "g1.A"); W("o1.Y", "g1.B");
W("g1.Y", "last.D"); W("g0.Y", "any.A"); W("g1.Y", "any.B"); W("any.Y", "last.LOAD"); W("g0.Y", "OUT:GNT0"); W("g1.Y", "OUT:GNT1");
Check("Bus arbiter");

// ---------- Programs on the computers ----------
Prog("k-fib", "LDI 1\nSTA 1\nADM 0\nSTA 0\nADM 1\nSTA 1\nJMP 2", true);
Prog("k-fib", "LDI 1\nADD 1\nJMP 1", false);
Prog("k-echo", "PAGE 2\nLDA 1\nJZ 1\nLDA 0\nSTA 2\nJMP 1", true);
Prog("k-echo", "PAGE 2\nLDA 1\nJZ 1\nLDA 0\nSTA 3\nJMP 1", false);
Prog("k-total", "PAGE 2\nLDA 1\nJZ 1\nLDA 0\nPAGE 0\nADM 0\nSTA 0\nPAGE 2\nSTA 2\nJMP 1", true);
Prog("k-total", "PAGE 2\nLDA 0\nPAGE 0\nADM 0\nSTA 0\nPAGE 2\nSTA 2\nJMP 0", false);
Prog("k-paint", "PAGE 2\nLDI 0\nTAX\nLDA 1\nJZ 3\nLDA 0\nTAX\nPAGE 1\nLDI 15\nSTA 0\nJMP 0", true);
Prog("k-paint", "PAGE 2\nLDA 1\nJZ 1\nLDA 0\nPAGE 1\nLDI 15\nSTA 0\nJMP 0", false);
Prog("k-splash", "PAGE 1\nLDI 3\nSTA 0\nSTA 1\nSTA 2\nSTA 3\nLDI 12\nSTA 4\nSTA 5\nSTA 6\nSTA 7\nTXA\nADD 8\nTAX\nJZ 14\nJMP 1", true);
Prog("k-splash", "PAGE 1\nLDI 3\nSTA 0\nSTA 1\nSTA 2\nSTA 3\nLDI 12\nSTA 4\nSTA 5\nSTA 6\nSTA 7\nJMP 11", false);
Prog("k-launch", "PAGE 2\nLDA 1\nJZ 1\nLDA 0\nPAGE 1\nSTA 2\nPAGE 0\nADM 0\nSTA 0\nPAGE 1\nSTA 0\nPAGE 2\nSTA 2\nJMP 1", true);
Prog("k-launch", "PAGE 2\nLDA 1\nJZ 1\nLDA 0\nPAGE 0\nADM 0\nSTA 0\nPAGE 2\nSTA 2\nJMP 1", false);
// Free play: no tests, and it opens with the personal computer.
{
    var play = L("pc-play");
    bool before = Career.IsUnlocked(play, new SaveGame()), after = Career.IsUnlocked(play, new SaveGame { Completed = [Programs.PcLevel] });
    bool ok = !play.HasTests && !before && after && Career.IsUnlocked(L("sandbox"), new SaveGame());
    Console.WriteLine($"  free-play computer opens with the PC and has no tests: {(ok ? "PASS" : "FAIL")}");
    if (!ok) fails++;
}
// Ticks: a program that wastes time on every key scores more ticks than one that doesn't.
{
    var job = L("k-echo").Program!;
    int Ticks(string text) => Programs.TicksUsed(job, Programs.Reference(job, Programs.Assemble(text, job.Core).Rom));
    int fast = Ticks("PAGE 2\nLDA 1\nJZ 1\nLDA 0\nSTA 2\nJMP 1"), slow = Ticks("PAGE 2\nLDA 1\nJZ 1\nLDA 0\nNOP\nNOP\nSTA 2\nJMP 1");
    bool ok = fast > 0 && slow > fast;
    Console.WriteLine($"  ticks: key echo {fast}, with two NOPs {slow}: {(ok ? "PASS" : "FAIL")}");
    if (!ok) fails++;
}
// Share codes: a program comes back as written, and a board keeps its ROM and DISK contents.
{
    const string text = "wait: LDA 1 ; ready?\nJZ wait";
    var program = ShareCode.Decode(ShareCode.EncodeProgram(L("pc-play"), text), out _);
    bool ok = program?.Program == text && program.Nodes.Count == 0;
    Console.WriteLine($"  share code carries a program: {(ok ? "PASS" : "FAIL")}");
    if (!ok) fails++;
}
Prog("ar-paint", "PAGE 2\nwait: LDA 1\nJZ wait\nLDA 0\nPAGE 3\nSTA 0\nAND 8\nJZ plot\nLDI 1\nplot: STA 1\nJMP 0", true);
Prog("ar-paint", "PAGE 2\nwait: LDA 1\nJZ wait\nLDA 0\nPAGE 3\nSTA 0\nLDI 0\nSTA 1\nJMP 0", false);
Prog("ar-runner", "PAGE 2\nLDA 1\nJZ 1\nPAGE 3\nLDI 3\nSTA 2\nPAGE 2\nLDA 0\nSUB 5\nPAGE 0\nADM 0\nSTA 0\nPAGE 3\nSTA 0\nLDI 3\nSTA 1", true);
Prog("ar-runner", "PAGE 2\nLDA 1\nJZ 1\nPAGE 2\nLDA 0\nSUB 5\nPAGE 0\nADM 0\nSTA 0\nPAGE 3\nSTA 0\nLDI 3\nSTA 1\nJMP 0", false);
Prog("ar-busy", "PAGE 1\nfill: LDI 15\nSTA 0\nTXA\nADD 1\nTAX\nJZ done\nJMP fill\ndone: JMP done\nkey: PAGE 2\nLDI 0\nTAX\nLDA 0\nSTA 2\nRTI\nJMP key", true);
Prog("ar-busy", "PAGE 1\nfill: LDI 15\nSTA 0\nTXA\nADD 1\nTAX\nJZ done\nJMP fill\ndone: JMP done\nkey: PAGE 2\nLDA 0\nSTA 2\nRTI\n\n\nJMP key", false);
Prog("k-net-echo", "PAGE 4\nwait: LDA 1\nJZ wait\nLDA 0\nSTA 0\nJMP wait", true);
Prog("k-net-echo", "PAGE 4\nwait: LDA 0\nSTA 0\nJMP wait", false);
Prog("k-net-ping", "PAGE 4\nwait: LDA 1\nJZ wait\nLDA 0\nPAGE 2\nSTA 2\nADD 1\nPAGE 4\nSTA 0\nJMP wait", true);
Prog("k-net-ping", "PAGE 4\nwait: LDA 1\nJZ wait\nLDA 0\nADD 1\nSTA 0\nJMP wait", false);
Console.WriteLine($"  core 3 rejects IN: {Programs.Assemble("IN", Programs.RamLevel).Error?.Error}");
Console.WriteLine($"  core 4 knows RTI, not IN: {(Programs.Assemble("RTI", Programs.IntLevel).Error is null && Programs.Assemble("IN", Programs.IntLevel).Error is not null ? "PASS" : "FAIL")}");
// The computer's lesson boards are reachable through the lessons: no gaps in the chapter graph.
foreach (var chapter in Career.ChapterNeeds.Keys)
    if (!Career.Lessons.Any(l => l.Chapter == chapter)) { Console.WriteLine($"  chapter {chapter} has no lessons: FAIL"); fails++; }
foreach (var l in Library.Levels.Where(l => l.Kind == LevelKind.Contract))
    foreach (var r in l.Requires)
        if (Library.Levels.All(x => x.Id != r)) { Console.WriteLine($"  {l.Id} requires missing level {r}: FAIL"); fails++; }
Console.WriteLine($"  core 1 rejects IN: {Programs.Assemble("IN").Error?.Error}");
// Labels: the same program with names instead of line numbers, and the mistakes it can catch.
{
    var plain = Programs.Assemble("PAGE 2\nLDA 1\nJZ 1\nLDA 0\nSTA 2\nJMP 1", Programs.BoardLevel);
    var named = Programs.Assemble("PAGE 2 ; keys\nwait: LDA 1\nJZ wait\nLDA 0\nSTA 2\nJMP Wait", Programs.BoardLevel);
    bool same = plain.Error is null && named.Error is null && plain.Rom.SequenceEqual(named.Rom);
    var forward = Programs.Assemble("JMP end\nLDI 1\nend:", Programs.RamLevel);
    bool fwd = forward.Error is null && forward.Rom[0] == Programs.Encode(Programs.JMP, 2);
    Console.WriteLine($"  labels assemble like line numbers, also forward: {(same && fwd ? "PASS" : "FAIL")}");
    if (!same || !fwd) fails++;
    foreach (var bad in new[] { "JMP nowhere", "a: NOP\na: NOP", "JMP: NOP", "1x: NOP" })
    {
        var e = Programs.Assemble(bad).Error;
        Console.WriteLine($"  labels reject {bad.Replace("\n", " / ")}: {(e is null ? "FAIL" : "PASS")}  {e?.Error}");
        if (e is null) fails++;
    }
}
Console.WriteLine($"  assembler: {Programs.Assemble("LDX 3").Error?.Error}");
Console.WriteLine($"  assembler: {Programs.Assemble("LDI 20").Error?.Error}");
Console.WriteLine($"  assembler: {Programs.Assemble("; comment\n\nLDI 3 ; load").Error?.Error ?? "comments and blank lines ok"}");
// Every lesson, job, part, guide and achievement has its German text (Loc falls back to English silently).
{
    Loc.Language = "de";
    var texts = new List<string>();
    foreach (var l in Library.Levels)
    {
        texts.AddRange([l.Title, l.Description, l.Chapter]);
        if (l.Contact is { } contact) texts.Add(contact);
    }
    texts.AddRange(Library.Chips.Values.Select(c => c.Summary));
    foreach (var l in Library.Levels)
        if (LessonGuides.For(l.Id) is { } g)
        {
            texts.Add(g.Heading); texts.AddRange(g.Explain); texts.AddRange(g.Tips);
            foreach (var q in g.Quiz) texts.AddRange([q.Question, q.Why]);
        }
    foreach (var a in Achievements.All) texts.AddRange([a.Title, a.Description]);
    Loc.Language = "en";
    foreach (var l in Library.Levels) texts.AddRange(BytePC.UI.Coaching.For(l.Id)?.Select(st => st.Text) ?? []);
    Loc.Language = "de";
    // Words that read the same in German.
    var same = new HashSet<string> { "", "NOT", "AND", "OR", "NOR", "XOR", "XNOR", "HALF ADD", "FULL ADD", "MUX", "ADD2", "EQ3", "ADD4", "INC4", "ADDSUB4", "ZERO4", "MUX4", "ALU4",
        "REG4", "TOGGLE", "HOLD", "COUNT2", "RAM", "ROM", "Decoder", "Decoder 3", "Fibonacci", "Sandbox", "Personal Computer", "Kestrel 1", "Interrupts", "Ping",
        "ALU", "Countdown", "5 − 5 = 0.", "0 NOP, 1 LDI, 2 ADD, 3 SUB.", "Opcodes: PAGE 12 (C), LDA 10 (A), JZ 7, LDA A, STA 11 (B), JMP 6." };
    var missing = texts.Distinct().Where(t => !same.Contains(t) && Loc.T(t) == t).ToList();
    foreach (var t in missing) Console.WriteLine($"  no German: {t[..Math.Min(70, t.Length)].Replace("\n", " ")}");
    Console.WriteLine($"  German text for every level, part, guide and achievement: {(missing.Count == 0 ? "PASS" : "FAIL")}");
    if (missing.Count > 0) fails++;
    Loc.Language = "en";
}
Console.WriteLine(fails == 0 ? "ALL OK" : $"{fails} FAILED");
return fails == 0 ? 0 : 1;
