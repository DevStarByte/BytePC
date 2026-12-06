using BytePC.Sim;

namespace BytePC.UI;

/// <summary>What the coach can see of the player's progress on the board.</summary>
public sealed record CoachState(CircuitData Circuit, string? Placing, int Toggles, bool TestsStarted, int Ticks = 0)
{
    public bool Has(string type) => Circuit.Nodes.Any(n => n.Type == type);

    public int Count(string type) => Circuit.Nodes.Count(n => n.Type == type);

    public bool InputWired(Node n, int pin) => Circuit.Wires.Any(w => w.ToNode == n.Id && w.ToPin == pin);

    public bool OutWired => Circuit.Nodes.Where(n => n.Type == "OUT").All(o => InputWired(o, 0));
}

/// <summary>One instruction; it is ticked off as soon as <see cref="Done"/> sees it happen on the board.</summary>
public sealed record CoachStep(string Text, Func<CoachState, bool> Done);

/// <summary>Step-by-step guidance for the first lessons, the first contract and the first lessons of the computer chapters.</summary>
public static class Coaching
{
    public static CoachStep[]? For(string levelId) => levelId switch
    {
        "not" =>
        [
            new(Loc.T("Click NAND in the parts bar above the board."), s => s.Placing == "NAND" || s.Has("NAND")),
            new(Loc.T("Click on the board to drop the NAND."), s => s.Has("NAND")),
            new(Loc.T("Drag from the pin on A to the NAND's a input. Then drag from A again to its b input."),
                s => s.Circuit.Nodes.Any(n => n.Type == "NAND" && s.InputWired(n, 0) && s.InputWired(n, 1))),
            new(Loc.T("Drag from the NAND's output pin on its right edge to OUT."), s => s.OutWired),
            new(Loc.T("Click A to flip it between 0 and 1. OUT should always show the opposite."), s => s.Toggles >= 2),
            new(Loc.T("Press Run tests in the panel on the right to check every case."), s => s.TestsStarted),
        ],
        "and" =>
        [
            new(Loc.T("New part: NOT. A NAND followed by a NOT gives you AND. Place one of each."), s => s.Has("NAND") && s.Has("NOT")),
            new(Loc.T("Wire A and B into the NAND, the NAND into the NOT, and the NOT into OUT."), s => s.OutWired),
            new(Loc.T("Run tests when you're ready."), s => s.TestsStarted),
        ],
        "m-delay" =>
        [
            new(Loc.T("New part: REG, a 1-bit memory. Place one from the parts bar."), s => s.Has("REG") || s.Has("CLK")),
            new(Loc.T("Wire IN to the REG's d input, and its q output to OUT."),
                s => s.OutWired && (s.Has("CLK") || s.Circuit.Nodes.Any(n => n.Type == "REG" && s.InputWired(n, 0)))),
            new(Loc.T("Use the clock controls on the board: flip IN, then press Step. OUT catches up one tick later."), s => s.Ticks >= 2),
            new(Loc.T("Run tests. The timing diagram on the right shows every tick."), s => s.TestsStarted),
        ],
        "fridge-door" =>
        [
            new(Loc.T("Your first contract. The client's brief is on the right. Build what it asks for."), s => s.Circuit.Wires.Count > 0),
            new(Loc.T("An input can be wired straight to an output when the logic is that simple."), s => s.OutWired),
            new(Loc.T("Run tests to deliver. The client pays when every case passes."), s => s.TestsStarted),
        ],
        "bus-dec" =>
        [
            new(Loc.T("A chapter about sharing wires. First a decoder: place a NOT for A0 and one for A1."), s => s.Count("NOT") >= 2),
            new(Loc.T("Each Y is an AND of EN and the two address bits, some flipped. Wire Y0 from NOT A0 and NOT A1, then do Y1 to Y3."), s => s.OutWired),
            new(Loc.T("Run tests when you're ready."), s => s.TestsStarted),
        ],
        "bus-ram" =>
        [
            new(Loc.T("Place four REG4s, one per word, and wire D into each of them."), s => s.Count("REG4") >= 4),
            new(Loc.T("A DEC2 picks which REG4 gets LOAD: A0 and A1 on its address, WE on its EN."), s => s.Circuit.Nodes.Any(n => n.Type == "DEC2" && s.InputWired(n, 2))),
            new(Loc.T("MUX4s pick the word that comes out on Q: two with A0, then one with A1."), s => s.OutWired),
            new(Loc.T("Press Step on the board with WE on to write a word, then run tests."), s => s.TestsStarted),
        ],
        "ls-ram" =>
        [
            new(Loc.T("New part: CPU, the core you just built. Place it with a RAM16x4."), s => s.Has("CPU") && s.Has("RAM16x4")),
            new(Loc.T("Wire the CPU's a to the RAM's a, and its acc to the RAM's d."), s => s.Circuit.Nodes.Any(n => n.Type == "RAM16x4" && s.InputWired(n, 0) && s.InputWired(n, 1))),
            new(Loc.T("Add a MAP. The RAM's we is the CPU's we AND MAP's ram."), s => s.Circuit.Nodes.Any(n => n.Type == "RAM16x4" && s.InputWired(n, 2))),
            new(Loc.T("A BUF4 with MAP's ram as oe takes the RAM's q to the CPU's din."), s => s.Circuit.Nodes.Any(n => n.Type == "CPU" && s.InputWired(n, 2))),
            new(Loc.T("Wire OP and N into the CPU and its pc and acc to the outputs, then run tests."), s => s.TestsStarted),
        ],
        "mm-vram" =>
        [
            new(Loc.T("Place a RAM16x4 and wire its pins straight through."), s => s.OutWired),
            new(Loc.T("Run tests. Then VRAM is yours: it draws its 16 words as pixels on the board."), s => s.TestsStarted),
        ],
        "mm-board" =>
        [
            new(Loc.T("Start like CPU meets RAM: place the CPU and a MAP."), s => s.Has("CPU") && s.Has("MAP")),
            new(Loc.T("Add the devices: RAM16x4, VRAM, KBD, and a REG4 for the display."), s => s.Has("RAM16x4") && s.Has("VRAM") && s.Has("KBD") && s.Has("REG4")),
            new(Loc.T("Each device you can read gets a BUF4 with its select as oe. OR4s merge them into the CPU's din."), s => s.Circuit.Nodes.Any(n => n.Type == "CPU" && s.InputWired(n, 2))),
            new(Loc.T("Writes: AND the CPU's we with each select. The keyboard's rd is the CPU's rd AND MAP's keys."), s => s.OutWired),
            new(Loc.T("Run tests. Watch the VRAM: the test program draws on it."), s => s.TestsStarted),
        ],
        "bt-rom" =>
        [
            new(Loc.T("Place a ROM16x4 from the parts bar."), s => s.Has(Library.Rom)),
            new(Loc.T("Double-click it, type 3141592653589793 and press Enter."), s => s.Circuit.Nodes.Any(n => n.Type == Library.Rom && n.Data is not null)),
            new(Loc.T("Wire A to its a and its q to Q, then run tests."), s => s.TestsStarted),
        ],
        "bt-disk" =>
        [
            new(Loc.T("Place two ROM16x4s: one for the opcodes, one for the numbers."), s => s.Count(Library.Rom) >= 2),
            new(Loc.T("Double-click each and type its digits from the brief."), s => s.Circuit.Nodes.Count(n => n.Type == Library.Rom && n.Data is not null) >= 2),
            new(Loc.T("Wire A to both, and each q to its output. Then run tests."), s => s.TestsStarted),
        ],
        "bt-pc" =>
        [
            new(Loc.T("Build your motherboard again: CPU, MAP, RAM16x4, VRAM, KBD and the display."), s => s.Has("CPU") && s.Has("MAP") && s.Has("VRAM") && s.Has("KBD")),
            new(Loc.T("Add a DISK, a BOOT and two more RAM16x4s for program memory. Leave the DISK blank."), s => s.Has(Library.Disk) && s.Has("BOOT") && s.Count("RAM16x4") >= 3),
            new(Loc.T("While BOOT is busy, program memory takes BOOT's a and the CPU gets JMP 0. After that, the PC drives it."), s => s.Circuit.Nodes.Any(n => n.Type == "CPU" && s.InputWired(n, 0) && s.InputWired(n, 1))),
            new(Loc.T("Run tests. The first 16 ticks only copy the disk."), s => s.TestsStarted),
        ],
        _ => null,
    };
}
