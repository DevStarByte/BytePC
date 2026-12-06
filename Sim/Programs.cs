namespace BytePC.Sim;

/// <summary>
/// What a programming job asks for. Without sensors: the values the accumulator must go through. Repeats
/// of the same value in a row count once, so only the order matters, not how many ticks each value lasts.
/// A job with a <see cref="Cycle"/> wants the <see cref="Intro"/> once and then the cycle over and over;
/// without one, ACC must end on the intro's last value and stay there.
/// <para>
/// With <see cref="Sensors"/>: the reading on the IN port (or the key pressed on the keyboard, for the
/// computers of the later chapters) changes every <see cref="Segment"/> ticks, and by the end of each
/// stretch the OUT port must show <see cref="Response"/> and the screen <see cref="Screen"/> of that stretch.
/// </para>
/// </summary>
public sealed record ProgramJob(int[] Intro, int[] Cycle, int Ticks = 64)
{
    public bool Repeats => Cycle.Length > 0;
    /// <summary>The processor the job runs on: the lesson whose board is used.</summary>
    public string Core { get; init; } = Programs.CoreLevel;
    public int[]? Sensors { get; init; }
    /// <summary>What OUT must show at the end of stretch k (null: OUT doesn't matter).</summary>
    public Func<int, int>? Response { get; init; }
    /// <summary>The picture the screen must show at the end of stretch k, pixel (x, y) at bit 8y + x (null: no screen).</summary>
    public Func<int, ulong>? Screen { get; init; }
    public int Segment { get; init; } = 24;
    public bool Reactive => Sensors is not null;
    /// <summary>Free play: the computer to play with, with nothing to pass.</summary>
    public bool FreePlay { get; init; }
    public int RunTicks => Sensors is { } s ? s.Length * Segment : Ticks;

    /// <summary>A job for CPU core 2: react to the sensors.</summary>
    public static ProgramJob React(int[] sensors, Func<int, int> response) =>
        new([], []) { Core = Programs.Core2Level, Sensors = sensors, Response = k => response(sensors[k]) };

    /// <summary>A job for a computer with a keyboard: a key is pressed at the start of every stretch.</summary>
    public static ProgramJob Keys(string core, int[] keys, Func<int, int>? response = null, Func<int, ulong>? screen = null, int segment = 24) =>
        new([], []) { Core = core, Sensors = keys, Response = response, Screen = screen, Segment = segment };
}

/// <summary>One instruction as the player wrote it, or a reason it can't be read.</summary>
public sealed record AssembledLine(int Address, int Op, int N, string? Error);

/// <summary>
/// The tutorial processor's instruction set, the assembler for the program editor, and running a
/// program on the processor the player built.
/// </summary>
public static class Programs
{
    /// <summary>
    /// Opcodes as the decoders number them. CPU core 1 knows 0 to 7; CPU core 2 adds IN and OUT (8 and 9).
    /// CPU core 3 talks to memory instead: it knows 0 to 7 and 10 to 15, and treats 8 and 9 as NOP.
    /// </summary>
    public static readonly string[] Mnemonics = ["NOP", "LDI", "ADD", "SUB", "AND", "OR", "JMP", "JZ", "IN", "OUT", "LDA", "STA", "PAGE", "ADM", "TAX", "TXA"];
    public const int NOP = 0, LDI = 1, ADD = 2, SUB = 3, AND = 4, OR = 5, JMP = 6, JZ = 7, IN = 8, OUT = 9,
        LDA = 10, STA = 11, PAGE = 12, ADM = 13, TAX = 14, TXA = 15;
    /// <summary>Program memory: 16 addresses, one instruction each.</summary>
    public const int Size = 16;
    /// <summary>
    /// The lessons whose boards run the player's programs: CPU core 1 and 2, then the computers built
    /// around CPU core 3 (with RAM, with every device on the bus, and the one that boots from a disk).
    /// </summary>
    public const string CoreLevel = "p-cpu", Core2Level = "io-cpu", RamLevel = "ls-ram", BoardLevel = "mm-board", PcLevel = "bt-pc";

    /// <summary>The computers built around CPU core 3.</summary>
    public static bool IsCore3(string core) => core is RamLevel or BoardLevel or PcLevel;

    /// <summary>Ticks the computer that boots from a disk spends copying the program before it starts.</summary>
    public const int BootTicks = 16;

    /// <summary>An instruction in program memory: the opcode in the low 4 bits, N above it.</summary>
    public static int Encode(int op, int n) => op | n << 4;
    public static int OpOf(int instruction) => instruction & 15;
    public static int NOf(int instruction) => (instruction >> 4) & 15;

    /// <summary>The instructions a core knows: core 1 has no IN or OUT, core 3 has memory instead of them.</summary>
    public static int[] OpcodesFor(string core) =>
        core == Core2Level ? [.. Enumerable.Range(0, 10)] : IsCore3(core) ? [.. Enumerable.Range(0, 8), .. Enumerable.Range(10, 6)] : [.. Enumerable.Range(0, 8)];

    /// <summary>
    /// Reads the editor's text. Line k is address k; a blank line (or one with only a comment after ;) is a
    /// NOP. A line may start with a label, <c>loop: ADD 1</c>, and any number can be a label instead, as in
    /// <c>JMP loop</c>. Returns the 16 instructions, or the first problem with its line.
    /// </summary>
    public static (int[] Rom, AssembledLine? Error) Assemble(string text, string core = CoreLevel)
    {
        var opcodes = OpcodesFor(core);
        var rom = new int[Size];
        var lines = text.Replace("\r", "").Split('\n');
        // Trailing blank lines don't use up program memory.
        int count = lines.Length;
        while (count > 0 && StripComment(lines[count - 1]).Trim().Length == 0) count--;
        if (count > Size)
            return (rom, new AssembledLine(Size, 0, 0, Loc.F("The program memory holds {0} instructions, one per line.", Size)));
        // Labels first, so a jump can go forward to one.
        var labels = new Dictionary<string, int>();
        for (int a = 0; a < count; a++)
        {
            var (label, _) = SplitLabel(lines[a]);
            if (label is null) continue;
            if (label.Length == 0 || !char.IsAsciiLetter(label[0]) || !label.All(c => char.IsAsciiLetterOrDigit(c) || c == '_'))
                return (rom, new AssembledLine(a, 0, 0, Loc.F("Line {0}: a label is a name that starts with a letter, like loop:", a)));
            if (Array.IndexOf(Mnemonics, label.ToUpperInvariant()) >= 0)
                return (rom, new AssembledLine(a, 0, 0, Loc.F("Line {0}: {1} is an instruction, so it can't be a label.", a, label)));
            if (!labels.TryAdd(label.ToUpperInvariant(), a))
                return (rom, new AssembledLine(a, 0, 0, Loc.F("Line {0}: the label {1} is already on line {2}.", a, label, labels[label.ToUpperInvariant()])));
        }
        for (int a = 0; a < count; a++)
        {
            var line = ParseLine(a, SplitLabel(lines[a]).Code, opcodes, labels);
            if (line.Error is not null) return (rom, line);
            rom[a] = Encode(line.Op, line.N);
        }
        return (rom, null);
    }

    static string StripComment(string line) => line.Split(';')[0];

    /// <summary>"loop: ADD 1" → label "loop" and the rest; a line without a colon has no label.</summary>
    static (string? Label, string Code) SplitLabel(string raw)
    {
        var code = StripComment(raw);
        int colon = code.IndexOf(':');
        return colon < 0 ? (null, code) : (code[..colon].Trim(), code[(colon + 1)..]);
    }

    static AssembledLine ParseLine(int address, string raw, int[] opcodes, Dictionary<string, int> labels)
    {
        var parts = StripComment(raw).Split([' ', '\t', ','], StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return new(address, NOP, 0, null);
        int op = Array.IndexOf(Mnemonics, parts[0].ToUpperInvariant());
        if (!opcodes.Contains(op))
            return new(address, 0, 0, Loc.F("Line {0}: there's no instruction called {1}. The processor knows {2}.", address, parts[0], string.Join(", ", opcodes.Select(o => Mnemonics[o]))));
        if (op is NOP or IN or OUT or TAX or TXA)
            return parts.Length == 1 ? new(address, op, 0, null) : new(address, 0, 0, Loc.F("Line {0}: {1} takes no number.", address, Mnemonics[op]));
        if (parts.Length == 2 && !int.TryParse(parts[1], out _) && char.IsAsciiLetter(parts[1][0]))
            return labels.TryGetValue(parts[1].ToUpperInvariant(), out int at)
                ? new(address, op, at, null)
                : new(address, 0, 0, Loc.F("Line {0}: there's no label called {1}.", address, parts[1]));
        if (parts.Length != 2 || !int.TryParse(parts[1], out int n))
            return new(address, 0, 0, Loc.F("Line {0}: {1} needs one number after it, like {1} 3.", address, Mnemonics[op]));
        if (n is < 0 or > 15)
            return new(address, 0, 0, Loc.F("Line {0}: numbers are 4 bits here, 0 to 15.", address));
        return new(address, op, n, null);
    }

    /// <summary>How many instructions the program uses: up to its last line that isn't a NOP.</summary>
    public static int Length(string text, string core = Core2Level)
    {
        var (rom, error) = Assemble(text, core);
        if (error is not null) return 0;
        int last = Array.FindLastIndex(rom, i => i != 0);
        return last + 1;
    }

    /// <summary>What the processor shows before each tick: PC, ACC, the OUT port and the screen (0 without one).</summary>
    public sealed record Trace(int[] Pc, int[] Acc, int[] Out, ulong[] Screen);

    /// <summary>The sensors on the IN port (or the key pressed) at a tick of a job (0 for jobs without sensors).</summary>
    public static int SensorAt(ProgramJob job, int tick) =>
        job.Sensors is { } s ? s[Math.Min(s.Length - 1, tick / job.Segment)] : 0;

    /// <summary>A key job presses the key on the first tick of each stretch.</summary>
    public static bool KeyDownAt(ProgramJob job, int tick) => job.Sensors is not null && tick % job.Segment == 0;

    /// <summary>The reference processor: what a correct CPU core shows on every tick of a job.</summary>
    public static Trace Reference(ProgramJob job, int[] rom)
    {
        int ticks = job.RunTicks;
        var pcs = new int[ticks];
        var accs = new int[ticks];
        var outs = new int[ticks];
        var screens = new ulong[ticks];
        if (IsCore3(job.Core))
        {
            var m = new Machine(io: job.Core != RamLevel);
            for (int t = 0; t < ticks; t++)
            {
                (pcs[t], accs[t], outs[t], screens[t]) = (m.Cpu.Pc, m.Cpu.Acc, m.Out, m.Picture);
                bool booting = job.Core == PcLevel && t < BootTicks;
                m.Tick(booting ? Encode(JMP, 0) : rom[m.Cpu.Pc], SensorAt(job, t), KeyDownAt(job, t));
            }
            return new Trace(pcs, accs, outs, screens);
        }
        int pc = 0, acc = 0, port = 0;
        for (int t = 0; t < ticks; t++)
        {
            pcs[t] = pc;
            accs[t] = acc;
            outs[t] = port;
            int op = OpOf(rom[pc]), n = NOf(rom[pc]);
            bool zero = acc == 0; // Z is whether ACC is 0 before the instruction runs
            switch (op)
            {
                case LDI: acc = n; break;
                case ADD: acc = (acc + n) & 15; break;
                case SUB: acc = (acc - n) & 15; break;
                case AND: acc &= n; break;
                case OR: acc |= n; break;
                case IN: acc = SensorAt(job, t); break;
                case OUT: port = acc; break;
            }
            pc = op == JMP || op == JZ && zero ? n : (pc + 1) & 15;
        }
        return new Trace(pcs, accs, outs, screens);
    }

    /// <summary>A run of a program on a processor board, tick by tick.</summary>
    public sealed record Run(bool[][] Inputs, bool[][] Outputs, Trace Trace, bool Cycle);

    /// <summary>The processor's input bits for an instruction (and the sensors or keyboard).</summary>
    static bool[] InputsFor(Level core, int instruction, int sensors, bool down)
    {
        var bits = new bool[core.InputBits];
        for (int i = 0; i < core.Inputs.Length; i++)
        {
            string name = core.Inputs[i];
            ulong v = name switch
            {
                "N" => (ulong)NOf(instruction),
                "OP" => (ulong)OpOf(instruction),
                "IN" or "KEY" => (ulong)sensors,
                "DOWN" => down ? 1UL : 0,
                _ when name.StartsWith("OP") => (ulong)((OpOf(instruction) >> (name[2] - '0')) & 1),
                _ => 0,
            };
            Bits.Set(bits, core.InOffset(i), core.InWidth(i), v);
        }
        return bits;
    }

    static int Output(Level core, bool[] outs, string name)
    {
        int i = Array.IndexOf(core.Outputs, name);
        return i < 0 ? 0 : (int)Bits.Get(outs, core.OutOffset(i), core.OutWidth(i));
    }

    /// <summary>A program as a DISK holds it: two hex digits per address, the opcode and then N.</summary>
    public static string DiskImage(int[] rom) => string.Concat(rom.Select(i => $"{OpOf(i):X}{NOf(i):X}"));

    /// <summary>
    /// Runs a program on the player's processor (a CPU core lesson's board). Boards with instruction inputs
    /// get them from the test bench: on each tick it reads the address the board's PC shows and hands over
    /// that instruction. A computer that boots from a disk gets the program on its DISK instead (this
    /// changes the board's DISK parts). The sensors or keys of the job's current stretch go to IN or KEY.
    /// </summary>
    public static Run RunOn(CircuitData board, Level core, ProgramJob job, int[] rom)
    {
        foreach (var disk in board.Nodes.Where(n => n.Type == Library.Disk)) disk.Data = DiskImage(rom);
        int screenId = board.Nodes.FirstOrDefault(n => n.Type == "VRAM")?.Id ?? -1;
        int ticks = job.RunTicks;
        var ins = new bool[ticks][];
        var outs = new bool[ticks][];
        var pcs = new int[ticks];
        var accs = new int[ticks];
        var ports = new int[ticks];
        var screens = new ulong[ticks];
        var state = new MemoryState();
        bool cycle = false;
        for (int t = 0; t < ticks; t++)
        {
            // Where is the processor? Read PC first, then fetch the instruction at that address.
            var ev = new Evaluator(board, core, state);
            int pc = Output(core, ev.Run(new bool[core.InputBits]), "PC");
            ins[t] = InputsFor(core, rom[pc & 15], SensorAt(job, t), KeyDownAt(job, t));
            outs[t] = ev.Run(ins[t], evaluateAll: true);
            pcs[t] = Output(core, outs[t], "PC");
            accs[t] = Output(core, outs[t], "ACC");
            ports[t] = Output(core, outs[t], "OUT");
            screens[t] = state.TryGetValue(screenId, out var pixels) ? (ulong)pixels : 0;
            cycle |= ev.HasCycle;
            state = ev.NextState();
        }
        return new Run(ins, outs, new Trace(pcs, accs, ports, screens), cycle);
    }

    /// <summary>
    /// Jobs with stretches: the stretches where OUT or the screen is wrong at the end (they must show the
    /// job's answer for that stretch by then). Empty when the job is done.
    /// </summary>
    public static List<int> WrongStretches(ProgramJob job, Trace trace)
    {
        var wrong = new List<int>();
        for (int k = 0; k < job.Sensors!.Length; k++)
        {
            int last = (k + 1) * job.Segment - 1;
            if (job.Response is { } r && trace.Out[last] != r(k) || job.Screen is { } s && trace.Screen[last] != s(k)) wrong.Add(k);
        }
        return wrong;
    }

    /// <summary>
    /// The second score of a program that passes: how many ticks it needs. Jobs with stretches add up, for
    /// every stretch, the ticks until OUT and the screen show the answer for good; ACC jobs count the ticks
    /// until ACC has gone through every wanted value.
    /// </summary>
    public static int TicksUsed(ProgramJob job, Trace trace)
    {
        if (job.Sensors is { } readings)
        {
            int sum = 0;
            for (int k = 0; k < readings.Length; k++)
            {
                int start = k * job.Segment, t = (k + 1) * job.Segment;
                bool Right(int at) => (job.Response is not { } r || trace.Out[at] == r(k)) && (job.Screen is not { } s || trace.Screen[at] == s(k));
                while (t > start && Right(t - 1)) t--;
                sum += t - start;
            }
            return sum;
        }
        int needed = job.Intro.Length + (job.Repeats ? 2 * job.Cycle.Length : 0);
        for (int t = 1; t <= trace.Acc.Length; t++)
            if (Collapse(trace.Acc.Take(t)).Count >= needed) return t;
        return trace.Acc.Length;
    }

    /// <summary>Whether a run does the job.</summary>
    public static bool Passes(ProgramJob job, Trace trace) =>
        job.Reactive ? WrongStretches(job, trace).Count == 0 : Passes(job, trace.Acc);

    /// <summary>The values ACC went through, with repeats in a row counted once.</summary>
    public static List<int> Collapse(IEnumerable<int> values)
    {
        var list = new List<int>();
        foreach (int v in values)
            if (list.Count == 0 || list[^1] != v) list.Add(v);
        return list;
    }

    /// <summary>The values a job wants, as long as <paramref name="length"/> (a cycle repeats to fill it).</summary>
    public static List<int> Wanted(ProgramJob job, int length)
    {
        var list = new List<int>(job.Intro);
        while (job.Repeats && list.Count < length) list.Add(job.Cycle[(list.Count - job.Intro.Length) % job.Cycle.Length]);
        return list;
    }

    /// <summary>
    /// Whether a run does the job: ACC goes through exactly the wanted values. A repeating job must show
    /// its cycle at least twice within the ticks.
    /// </summary>
    public static bool Passes(ProgramJob job, IReadOnlyList<int> acc)
    {
        var got = Collapse(acc);
        if (!job.Repeats) return got.SequenceEqual(job.Intro);
        if (got.Count < job.Intro.Length + 2 * job.Cycle.Length) return false;
        return got.SequenceEqual(Wanted(job, got.Count));
    }

    /// <summary>Where a run first goes wrong: the index into the collapsed values, or -1.</summary>
    public static int FirstMismatch(ProgramJob job, IReadOnlyList<int> acc)
    {
        var got = Collapse(acc);
        var want = Wanted(job, Math.Max(got.Count, job.Intro.Length + (job.Repeats ? 2 * job.Cycle.Length : 0)));
        for (int i = 0; i < Math.Max(got.Count, want.Count); i++)
            if (i >= got.Count || i >= want.Count || got[i] != want[i]) return i;
        return -1;
    }

    /// <summary>
    /// CPU core 3's registers: the program counter, the accumulator, the page P and the index X. Every
    /// memory access goes to address N + X in page P.
    /// </summary>
    public readonly record struct Cpu3(int Pc, int Acc, int P, int X)
    {
        public long Pack() => Pc | Acc << 4 | P << 8 | X << 12;
        public static Cpu3 Unpack(long s) => new((int)s & 15, (int)(s >> 4) & 15, (int)(s >> 8) & 15, (int)(s >> 12) & 15);

        /// <summary>The address an instruction with number N reaches within the page.</summary>
        public int Address(int n) => (n + X) & 15;
        /// <summary>Instructions that write to the bus (WE) and that read from it (RD).</summary>
        public static bool Writes(int op) => op == STA;
        public static bool Reads(int op) => op is LDA or ADM;

        /// <summary>One instruction; <paramref name="din"/> is what the bus reads at its address.</summary>
        public Cpu3 Step(int op, int n, int din)
        {
            int acc = op switch
            {
                LDI => n,
                ADD => (Acc + n) & 15,
                SUB => (Acc - n) & 15,
                AND => Acc & n,
                OR => Acc | n,
                LDA => din,
                ADM => (Acc + din) & 15,
                TXA => X,
                _ => Acc,
            };
            int pc = op == JMP || op == JZ && Acc == 0 ? n : (Pc + 1) & 15;
            return new(pc, acc, op == PAGE ? n : P, op == TAX ? Acc : X);
        }
    }

    /// <summary>
    /// The computer the later chapters build, as the reference for their tests: CPU core 3 with RAM in
    /// page 0 and, with <c>io</c>, the screen in page 1 and in page 2 the keyboard (0: the key, which also
    /// clears the ready flag when read; 1: ready) and the display (2, write only). Everything else reads 0.
    /// </summary>
    public sealed class Machine(bool io)
    {
        public Cpu3 Cpu;
        public readonly int[] Ram = new int[16], Video = new int[16];
        /// <summary>The keyboard: the last key pressed, and the IRQ flag's state (bit 0 ready, bit 1 DOWN last tick).</summary>
        public int Key, Ready;
        /// <summary>The display port.</summary>
        public int Out;

        /// <summary>The screen as 64 bits: pixel (x, y) is bit 8y + x, so the 16 words of video memory in a row.</summary>
        public ulong Picture => Video.Select((w, a) => (ulong)w << 4 * a).Aggregate(0UL, (x, y) => x | y);

        public int Read(int page, int a) => (page, a) switch
        {
            (0, _) => Ram[a],
            (1, _) when io => Video[a],
            (2, 0) when io => Key,
            (2, 1) when io => Ready & 1,
            _ => 0,
        };

        /// <summary>One tick: run an instruction while the keyboard reads the keys.</summary>
        public void Tick(int instruction, int key, bool down)
        {
            int op = OpOf(instruction), n = NOf(instruction), a = Cpu.Address(n), page = Cpu.P;
            int din = Read(page, a);
            if (Cpu3.Writes(op))
            {
                if (page == 0) Ram[a] = Cpu.Acc;
                else if (io && page == 1) Video[a] = Cpu.Acc;
                else if (io && page == 2 && a == 2) Out = Cpu.Acc;
            }
            if (io)
            {
                if (down && (Ready & 2) == 0) Key = key;
                Ready = Library.IrqNext(down, Cpu3.Reads(op) && page == 2 && a == 0, Ready);
            }
            Cpu = Cpu.Step(op, n, din);
        }
    }
}
