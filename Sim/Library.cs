namespace BytePC.Sim;

/// <summary>All chip types and the campaign levels.</summary>
public static class Library
{
    static bool Bit(int v, int b) => ((v >> b) & 1) == 1;

    public static readonly Dictionary<string, ChipSpec> Chips = new ChipSpec[]
    {
        new() { Name = "NAND", Summary = "Y is 0 only when A and B are both 1, otherwise 1. \"Not AND\": every other gate can be built from NANDs.", Cost = 2, Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [!(i[0] && i[1])], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "NOT", Summary = "Flips the signal: Y is 1 when A is 0, and 0 when A is 1.", Cost = 2,  Inputs = ["A"], Outputs = ["Y"], Eval = i => [!i[0]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "AND", Summary = "Y is 1 only when A and B are both 1.", Cost = 3,  Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] && i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "OR", Summary = "Y is 1 when A or B (or both) is 1.", Cost = 3,   Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] || i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "NOR", Summary = "Y is 1 only when A and B are both 0. \"Not OR\": like NAND, every other gate can be built from NORs.", Cost = 4, Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [!(i[0] || i[1])], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "XOR", Summary = "Y is 1 when A and B differ, 0 when they are the same.", Cost = 4,  Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] ^ i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "XNOR", Summary = "Y is 1 when A and B are the same, 0 when they differ. An equality check for one bit.", Cost = 5, Inputs = ["A", "B"], Outputs = ["Y"], Eval = i => [i[0] == i[1]], Category = ChipCategory.Gate, IsGate = true },
        new() { Name = "HALF ADD", Summary = "Adds two bits. SUM is the low bit of A + B, CARRY is 1 when both are 1 (1 + 1 = 10 in binary).", Cost = 6, Inputs = ["A", "B"], Outputs = ["SUM", "CARRY"], Eval = i => [i[0] ^ i[1], i[0] && i[1]], Category = ChipCategory.Arithmetic },
        new() { Name = "FULL ADD", Summary = "Adds three bits: A + B + CIN. SUM is the low bit, COUT the carry into the next column.", Cost = 9, Inputs = ["A", "B", "CIN"], Outputs = ["SUM", "COUT"],
                Eval = i => { int s = (i[0] ? 1 : 0) + (i[1] ? 1 : 0) + (i[2] ? 1 : 0); return [Bit(s, 0), Bit(s, 1)]; }, Category = ChipCategory.Arithmetic },
        new() { Name = "MUX", Summary = "A switch: OUT follows A when SEL is 0, and B when SEL is 1.", Cost = 6, Inputs = ["SEL", "A", "B"], Outputs = ["OUT"], Eval = i => [i[0] ? i[2] : i[1]], Category = ChipCategory.Routing },
        new() { Name = "ADD2", Summary = "Adds two 2-bit numbers (0 to 3 each). A0 and B0 are the low bits; S2 S1 S0 is the sum (0 to 6).", Cost = 14, Inputs = ["A0", "A1", "B0", "B1"], Outputs = ["S0", "S1", "S2"],
                Eval = i => { int s = (i[0] ? 1 : 0) + (i[1] ? 2 : 0) + (i[2] ? 1 : 0) + (i[3] ? 2 : 0); return [Bit(s, 0), Bit(s, 1), Bit(s, 2)]; }, Category = ChipCategory.Arithmetic },
        new() { Name = "EQ3", Summary = "EQ is 1 when the 3-bit numbers A and B are equal.", Cost = 12, Inputs = ["A0", "A1", "A2", "B0", "B1", "B2"], Outputs = ["EQ"],
                Eval = i => [i[0] == i[3] && i[1] == i[4] && i[2] == i[5]], Category = ChipCategory.Routing },

        // Buses: splitting a 4-bit bus into its wires and joining wires into a bus. They're only wiring, so they're free.
        // A steady 1, for an input that should always be on (an unwired input already reads 0). Free, like a wire.
        new() { Name = "HIGH", Summary = "Always 1. Wire it to an input that should stay on, like a LOAD that stores on every tick. An input with nothing wired to it reads 0.", Cost = 0,
                Inputs = [], Outputs = ["Y"], Eval = _ => [true], Category = ChipCategory.Routing },
        new() { Name = "SPLIT4", Summary = "Splits a 4-bit bus into its four wires: B0 is the low bit (worth 1), B3 the high bit (worth 8).", Cost = 0,
                Inputs = ["IN"], InWidths = [4], Outputs = Pins("B", 4), Eval = i => i, Category = ChipCategory.Routing },
        new() { Name = "JOIN4", Summary = "Joins four wires into a 4-bit bus: B0 is the low bit (worth 1), B3 the high bit (worth 8).", Cost = 0,
                Inputs = Pins("B", 4), Outputs = ["OUT"], OutWidths = [4], Eval = i => i, Category = ChipCategory.Routing },

        // The processor's parts: 4-bit arithmetic, the ALU and instruction decoding.
        new() { Name = "ADD4", Summary = "Adds two 4-bit numbers plus a carry in: S is the low four bits of A + B + CIN, COUT the carry out.", Cost = 36,
                Inputs = ["A", "B", "CIN"], InWidths = [4, 4, 1], Outputs = ["S", "COUT"], OutWidths = [4, 1],
                Eval = i => B4(N(i, 0, 4) + N(i, 4, 4) + (i[8] ? 1 : 0), 5), Category = ChipCategory.Arithmetic },
        new() { Name = "INC4", Summary = "Adds 1 to a 4-bit number. C is 1 when it wraps from 15 back to 0.", Cost = 24,
                Inputs = ["A"], InWidths = [4], Outputs = ["S", "C"], OutWidths = [4, 1], Eval = i => B4(N(i, 0, 4) + 1, 5), Category = ChipCategory.Arithmetic },
        new() { Name = "ADDSUB4", Summary = "Adds B to A when SUB is 0 and subtracts it when SUB is 1 (results wrap around). C is the adder's carry: when subtracting, 1 means A was at least B.", Cost = 52,
                Inputs = ["A", "B", "SUB"], InWidths = [4, 4, 1], Outputs = ["S", "C"], OutWidths = [4, 1],
                Eval = i => { int r = Alu(i[8] ? 1 : 0, N(i, 0, 4), N(i, 4, 4), out bool c); return [.. B4(r, 4), c]; }, Category = ChipCategory.Arithmetic },
        new() { Name = "ZERO4", Summary = "Z is 1 when all four bits of A are 0.", Cost = 10,
                Inputs = ["A"], InWidths = [4], Outputs = ["Z"], Eval = i => [N(i, 0, 4) == 0], Category = ChipCategory.Routing },
        new() { Name = "MUX4", Summary = "A 4-bit switch: O follows A when SEL is 0, and B when SEL is 1.", Cost = 24,
                Inputs = ["SEL", "A", "B"], InWidths = [1, 4, 4], Outputs = ["O"], OutWidths = [4],
                Eval = i => B4(i[0] ? N(i, 5, 4) : N(i, 1, 4), 4), Category = ChipCategory.Routing },
        new() { Name = "ALU4", Summary = "The arithmetic logic unit. F1 F0 picks the operation: 00 A + B, 01 A − B, 10 A AND B, 11 A OR B. C is the carry, Z is 1 when the result is 0.", Cost = 120,
                Inputs = ["F0", "F1", "A", "B"], InWidths = [1, 1, 4, 4], Outputs = ["R", "C", "Z"], OutWidths = [4, 1, 1],
                Eval = i => { int r = Alu(N(i, 0, 2), N(i, 2, 4), N(i, 6, 4), out bool c); return [.. B4(r, 4), c, r == 0]; }, Category = ChipCategory.Arithmetic },
        new() { Name = "DECODE", Summary = "The instruction decoder: turns the 3-bit opcode (and the zero flag Z) into the control lines that steer the processor.", Cost = 30,
                Inputs = ["OP0", "OP1", "OP2", "Z"], Outputs = ["WRITE", "PASS", "F0", "F1", "JUMP"],
                Eval = i => Decode(N(i, 0, 3), i[3]), Category = ChipCategory.Routing },
        new() { Name = "DECODE2", Summary = "The decoder for CPU core 2: a 4-bit opcode with IN (8) and OUT (9) on top of the first eight. IN loads ACC from the sensors, OUT copies ACC to the output port.", Cost = 40,
                Inputs = ["OP0", "OP1", "OP2", "OP3", "Z"], Outputs = ["WRITE", "PASS", "F0", "F1", "JUMP", "IN", "OUT"],
                Eval = i => Decode2(N(i, 0, 4), i[4]), Category = ChipCategory.Routing },
        // ---------- The bus: shared with ByteIO and ByteMemory where the name matches (same pins, cost and behaviour) ----------
        new() { Name = "DEC2", Summary = "Address decoder: the output Y numbered by A1 A0 is 1, the other three are 0. With EN at 0, all four are 0.", Cost = 20,
                Inputs = ["A0", "A1", "EN"], Outputs = ["Y0", "Y1", "Y2", "Y3"], Category = ChipCategory.Routing,
                Eval = i => { int a = N(i, 0, 2); return [i[2] && a == 0, i[2] && a == 1, i[2] && a == 2, i[2] && a == 3]; } },
        new() { Name = "BUF4", Summary = "Bus driver: Q is D while OE (output enable) is 1, and 0 otherwise, so a device only speaks on the bus when it's picked.", Cost = 12,
                Inputs = ["D", "OE"], InWidths = [4, 1], Outputs = ["Q"], OutWidths = [4],
                Eval = i => B4(i[4] ? N(i, 0, 4) : 0, 4), Category = ChipCategory.Routing },
        new() { Name = "OR4", Summary = "Joins two buses into one: each bit of Q is A OR B. When only one side drives anything, Q is that side.", Cost = 12,
                Inputs = ["A", "B"], InWidths = [4, 4], Outputs = ["Q"], OutWidths = [4],
                Eval = i => B4(N(i, 0, 4) | N(i, 4, 4), 4), Category = ChipCategory.Routing },
        new() { Name = "MAP", Summary = "The memory map: picks the device for page P and address A. Page 0 is RAM, page 1 the screen, and page 2 the keys (addresses 0 and 1), the display (address 2) and the beeper (address 3). Page 3 is the GPU, page 4 the serial port.", Cost = 40,
                Inputs = ["P", "A"], InWidths = [4, 4], Outputs = ["RAM", "VRAM", "KEYS", "DISP", "BEEP", "GPU", "COM"],
                Eval = i => MemoryMap(N(i, 0, 4), N(i, 4, 4)), Category = ChipCategory.Routing },
        new() { Name = "DECODE3", Summary = "The decoder for CPU core 3: the first eight opcodes as before, then LDA, STA, PAGE, ADM, TAX and TXA, which use memory and the X register.", Cost = 50,
                Inputs = ["OP0", "OP1", "OP2", "OP3", "Z"], Outputs = ["WRITE", "PASS", "F0", "F1", "JUMP", "MEM", "XA", "STORE", "PAGE", "TAX"],
                Eval = i => Decode3(N(i, 0, 4), i[4]), Category = ChipCategory.Routing },
        // Memory parts: their outputs are what they stored on the previous clock tick.
        new() { Name = "REG", Summary = "Memory: on each clock tick, stores D. Q shows what D was one tick ago.", Cost = 5, Inputs = ["D"], Outputs = ["Q"], Category = ChipCategory.Memory,
                StateBits = 1, Next = (i, s) => i[0] ? 1 : 0, Eval = _ => [false] },
        new() { Name = "TOGGLE", Summary = "Memory: on each clock tick where T is 1, Q flips. When T is 0, Q stays.", Cost = 8, Inputs = ["T"], Outputs = ["Q"], Category = ChipCategory.Memory,
                StateBits = 1, Next = (i, s) => s ^ (i[0] ? 1 : 0), Eval = _ => [false] },
        new() { Name = "HOLD", Summary = "Memory: on a tick where LOAD is 1, stores D. Otherwise Q keeps its value.", Cost = 10, Inputs = ["D", "LOAD"], Outputs = ["Q"], Category = ChipCategory.Memory,
                StateBits = 1, Next = (i, s) => i[1] ? (i[0] ? 1 : 0) : s, Eval = _ => [false] },
        new() { Name = "COUNT2", Summary = "Memory: a 2-bit counter. On each tick where EN is 1, Q1 Q0 counts up by one (0, 1, 2, 3, then back to 0).", Cost = 16, Inputs = ["EN"], Outputs = ["Q0", "Q1"], Category = ChipCategory.Memory,
                StateBits = 2, Next = (i, s) => i[0] ? s + 1 : s, Eval = _ => [false, false] },
        new() { Name = "REG4", Summary = "Memory: a 4-bit register. On a tick where LOAD is 1, stores D. Q shows what's stored.", Cost = 40,
                Inputs = ["D", "LOAD"], InWidths = [4, 1], Outputs = ["Q"], OutWidths = [4], Category = ChipCategory.Memory,
                StateBits = 4, Next = (i, s) => i[4] ? N(i, 0, 4) : s, Eval = _ => new bool[4] },
        new() { Name = "PC4", Summary = "Memory: the program counter. Each tick it counts up by one, or jumps to A when JUMP is 1. PC is the address of the current instruction.", Cost = 60,
                Inputs = ["JUMP", "A"], InWidths = [1, 4], Outputs = ["PC"], OutWidths = [4], Category = ChipCategory.Memory,
                StateBits = 4, Next = (i, s) => i[0] ? N(i, 1, 4) : (s + 1) & 15, Eval = _ => new bool[4] },
        // ---------- The computer's memories and devices ----------
        new() { Name = "RAM16x4", Summary = "Memory: 16 addresses of 4 bits each. Q always shows what's stored at address A. On a tick where WE is 1, D is written to address A.", Cost = 320,
                Inputs = ["A", "D", "WE"], InWidths = [4, 4, 1], Outputs = ["Q"], OutWidths = [4], Category = ChipCategory.Memory,
                StateBits = 64, DirectInputs = [0, 1, 2, 3],
                Next = (i, s) => i[8] ? s & ~(0xFL << 4 * N(i, 0, 4)) | (long)N(i, 4, 4) << 4 * N(i, 0, 4) : s,
                StateEval = (i, s) => B4((int)(s >> 4 * N(i, 0, 4)) & 15, 4), Eval = _ => new bool[4] },
        new() { Name = "VRAM", Summary = "Video memory: RAM whose 16 words are the 8×8 screen, 4 pixels each. Word A is row A ÷ 2, the left half for even A and the right half for odd A; bit 0 is the leftmost pixel.", Cost = 340,
                Inputs = ["A", "D", "WE"], InWidths = [4, 4, 1], Outputs = ["Q"], OutWidths = [4], Category = ChipCategory.Memory,
                StateBits = 64, DirectInputs = [0, 1, 2, 3],
                Next = (i, s) => i[8] ? s & ~(0xFL << 4 * N(i, 0, 4)) | (long)N(i, 4, 4) << 4 * N(i, 0, 4) : s,
                StateEval = (i, s) => B4((int)(s >> 4 * N(i, 0, 4)) & 15, 4), Eval = _ => new bool[4] },
        // Its contents are set on the board (Node.Data), so the evaluator reads them itself.
        new() { Name = Rom, Summary = "Read-only memory: 16 addresses of 4 bits each, set on the board. Q shows what's stored at address A. Double-click it to edit its contents.", Cost = 120,
                Inputs = ["A"], InWidths = [4], Outputs = ["Q"], OutWidths = [4], Category = ChipCategory.Memory, Eval = _ => new bool[4] },
        new() { Name = Disk, Summary = "Program disk: 16 instructions, set on the board. OP and N show the instruction at address A. Double-click it to type the program in hex: the opcode and then N for each address.", Cost = 200,
                Inputs = ["A"], InWidths = [4], Outputs = ["OP", "N"], OutWidths = [4, 4], Category = ChipCategory.Memory, Eval = _ => new bool[8] },
        new() { Name = "IRQ", Summary = "Interrupt flag: a rising edge on REQ sets INT, and it stays set until a tick with ACK. A new request beats ACK.", Cost = 20,
                Inputs = ["REQ", "ACK"], Outputs = ["INT"], Category = ChipCategory.Memory, StateBits = 2, Next = (i, s) => IrqNext(i[0], i[1], (int)s), Eval = _ => [false] },
        new() { Name = "KBD", Summary = "Keyboard controller: when DOWN goes to 1 it stores KEY and raises the ready flag. Q shows the key at A0 = 0 and the flag at A0 = 1; reading the key (RD at A0 = 0) clears the flag. INT shows the flag too, for interrupts.", Cost = 70,
                Inputs = ["KEY", "DOWN", "A0", "RD"], InWidths = [4, 1, 1, 1], Outputs = ["Q", "INT"], OutWidths = [4, 1], Category = ChipCategory.Memory,
                StateBits = 6, DirectInputs = [5],
                Next = (i, s) => (i[4] && !Bit((int)s, 5) ? N(i, 0, 4) : (int)s & 15) | IrqNext(i[4], i[6] && !i[5], (int)s >> 4) << 4,
                StateEval = (i, s) => [.. B4(i[5] ? (int)(s >> 4) & 1 : (int)s & 15, 4), (s >> 4 & 1) == 1], Eval = _ => new bool[5] },
        new() { Name = "BEEP", Summary = "Beeper: on a tick where WE is 1 it stores D as NOTE, and PLAY is 1 for the next tick, when the speaker sounds it. Notes 1 to 15 climb a major scale over two octaves; 0 is silence.", Cost = 30,
                Inputs = ["D", "WE"], InWidths = [4, 1], Outputs = ["NOTE", "PLAY"], OutWidths = [4, 1], Category = ChipCategory.Memory,
                StateBits = 5, Next = (i, s) => i[4] ? N(i, 0, 4) | 16 : s & 15, Eval = _ => new bool[5] },
        new() { Name = "PLOT", Summary = "Plot unit, the GPU: writes to address 0 set X; address 1 lights pixel (X, Y) and address 2 darkens it, with Y the value written. It changes video memory itself: VA, VD and VWE go to the VRAM, Q comes back from it.", Cost = 90,
                Inputs = ["D", "A0", "A1", "WE", "Q"], InWidths = [4, 1, 1, 1, 4], Outputs = ["VA", "VD", "VWE"], OutWidths = [4, 4, 1], Category = ChipCategory.Memory,
                StateBits = 3, DirectInputs = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10],
                Next = (i, s) => i[6] && !i[4] && !i[5] ? N(i, 0, 3) : s,
                StateEval = (i, s) => PlotOutputs((int)s, N(i, 0, 4), i[4], i[5], i[6], N(i, 7, 4)), Eval = _ => new bool[9] },
        new() { Name = "CPU4", Summary = "CPU core 4: CPU core 3 with interrupts. When INT is 1 outside a handler it saves PC, ACC, P and X and jumps to line 15 instead of running the instruction; RTI (opcode 8) brings them back.", Cost = 520,
                Inputs = ["OP", "N", "DIN", "INT"], InWidths = [4, 4, 4, 1], Outputs = ["PC", "ACC", "A", "P", "WE", "RD"], OutWidths = [4, 4, 4, 4, 1, 1], Category = ChipCategory.Memory,
                StateBits = 33, DirectInputs = [0, 1, 2, 3, 4, 5, 6, 7, 12],
                Next = (i, s) => Programs.Step4(s, N(i, 0, 4), N(i, 4, 4), N(i, 8, 4), i[12]),
                StateEval = (i, s) => Cpu4Outputs(s, N(i, 0, 4), N(i, 4, 4), i[12]), Eval = _ => new bool[18] },
        new() { Name = "TX4", Summary = "UART transmitter: the line TX rests at 1. After a tick with SEND it sends a 0 start bit, then D0 to D3, then goes back to 1.", Cost = 60,
                Inputs = ["SEND", .. Pins("D", 4)], Outputs = ["TX"], Category = ChipCategory.Memory,
                StateBits = 6, Next = (i, s) => TxNext(i, (int)s), StateEval = (_, s) => [TxLine((int)s)], Eval = _ => [true] },
        new() { Name = "RX4", Summary = "UART receiver: a 0 on an idle line RX starts a frame of 4 data bits, low bit first. Then READY is 1 for a tick and D0 to D3 hold the data until the next frame.", Cost = 90,
                Inputs = ["RX"], Outputs = [.. Pins("D", 4), "READY"], Category = ChipCategory.Memory, StateBits = 11, Next = (i, s) => RxNext(i[0], (int)s), Eval = _ => new bool[5] },
        new() { Name = "COM", Summary = "Serial port: on a write (WE) to address 0 it sends D down TX; a word arriving on RX raises the mail flag. Q shows the last word received at A0 = 0 and the flag at A0 = 1; reading the word (RD at A0 = 0) clears the flag. INT shows the flag too.", Cost = 200,
                Inputs = ["D", "A0", "WE", "RD", "RX"], InWidths = [4, 1, 1, 1, 1], Outputs = ["Q", "TX", "INT"], OutWidths = [4, 1, 1], Category = ChipCategory.Memory,
                StateBits = 19, DirectInputs = [4],
                Next = (i, s) => ComNext((int)s, N(i, 0, 4), i[4], i[5], i[6], i[7]),
                StateEval = (i, s) => [.. B4(ComRead((int)s, i[4]), 4), ComLine((int)s), (s >> 17 & 1) == 1], Eval = _ => new bool[6] },
        new() { Name = "AU", Summary = "Address unit: the page register P (set to N by PAGE) and the index register X (set to ACC by TAX). The address A is N + X.", Cost = 120,
                Inputs = ["N", "ACC", "PAGE", "TAX"], InWidths = [4, 4, 1, 1], Outputs = ["A", "P", "X"], OutWidths = [4, 4, 4], Category = ChipCategory.Memory,
                StateBits = 8, DirectInputs = [0, 1, 2, 3],
                Next = (i, s) => (i[8] ? N(i, 0, 4) : (int)s & 15) | (i[9] ? N(i, 4, 4) : (int)(s >> 4) & 15) << 4,
                StateEval = (i, s) => [.. B4((N(i, 0, 4) + (int)(s >> 4)) & 15, 4), .. B4((int)s & 15, 4), .. B4((int)(s >> 4) & 15, 4)], Eval = _ => new bool[12] },
        new() { Name = "CPU", Summary = "CPU core 3: runs the instruction OP N, reading the data bus DIN. A and P are the address it reaches, WE is 1 to write ACC there (STA) and RD is 1 when it reads (LDA, ADM).", Cost = 400,
                Inputs = ["OP", "N", "DIN"], InWidths = [4, 4, 4], Outputs = ["PC", "ACC", "A", "P", "WE", "RD"], OutWidths = [4, 4, 4, 4, 1, 1], Category = ChipCategory.Memory,
                StateBits = 16, DirectInputs = [0, 1, 2, 3, 4, 5, 6, 7],
                Next = (i, s) => Programs.Cpu3.Unpack(s).Step(N(i, 0, 4), N(i, 4, 4), N(i, 8, 4)).Pack(),
                StateEval = (i, s) => CpuOutputs(Programs.Cpu3.Unpack(s), N(i, 0, 4), N(i, 4, 4)), Eval = _ => new bool[18] },
        new() { Name = "BOOT", Summary = "Boot sequencer: after a reset it counts A from 0 to 15 with WE and BUSY at 1, one address per tick, then BUSY goes to 0 and it rests. RST starts it again.", Cost = 60,
                Inputs = ["RST"], Outputs = ["A", "WE", "BUSY"], OutWidths = [4, 1, 1], Category = ChipCategory.Memory,
                StateBits = 5, Next = (i, s) => i[0] ? 0 : Math.Min(s + 1, 16),
                StateEval = (_, s) => s < 16 ? [.. B4((int)s, 4), true, true] : new bool[6], Eval = _ => new bool[6] },
        // The clock itself, for building memory from NAND gates. The evaluator drives its output.
        new() { Name = "CLK", Summary = "The clock signal: 0 while the logic settles, then a short pulse of 1 on every tick. With it, NAND gates wired in loops can remember, just like a REG.", Cost = 1,
                Inputs = [], Outputs = ["CLK"], Category = ChipCategory.Memory, Eval = _ => [false] },
    }.ToDictionary(c => c.Name);

    /// <summary>
    /// Test cases for a level with too many inputs to try them all: the <paramref name="must"/> rows (edge
    /// cases worth checking every time), then random rows up to <paramref name="count"/>. The seed keeps the
    /// list the same on every run and every machine.
    /// </summary>
    static long[] Cases(int inputs, int count, int seed, params long[] must)
    {
        var rows = new List<long>(must.Distinct());
        ulong x = (ulong)seed;
        long space = 1L << inputs;
        while (rows.Count < Math.Min(count, space))
        {
            // SplitMix64: fixed here so the cases never change with the .NET version.
            ulong z = x += 0x9E3779B97F4A7C15;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EB;
            long r = (long)((z ^ (z >> 31)) % (ulong)space);
            if (!rows.Contains(r)) rows.Add(r);
        }
        return rows.ToArray();
    }

    /// <summary>
    /// Builds a clocked test from one 0/1 pattern per input and a reference model of the device:
    /// given this tick's inputs and the current state, the model returns the outputs and the next state.
    /// </summary>
    static SequenceTest Seq(string[] patterns, Func<bool[], int, (bool[] Out, int Next)> model)
    {
        int ticks = patterns[0].Length;
        var ins = new bool[ticks][];
        var exp = new bool[ticks][];
        int state = 0;
        for (int t = 0; t < ticks; t++)
        {
            ins[t] = patterns.Select(p => p[t] == '1').ToArray();
            (exp[t], state) = model(ins[t], state);
        }
        return new SequenceTest(ins, exp);
    }

    static int N(bool[] i, int from, int count)
    {
        int v = 0;
        for (int b = 0; b < count; b++) if (i[from + b]) v |= 1 << b;
        return v;
    }

    /// <summary>Programming jobs run on the CPU core, so they show its terminals.</summary>
    static readonly string[] CoreInputs = ["OP0", "OP1", "OP2", "N"], CoreOutputs = ["PC", "ACC"];
    static readonly string[] Core2Inputs = ["OP0", "OP1", "OP2", "OP3", "N", "IN"], Core2Outputs = ["PC", "ACC", "OUT"];

    /// <summary>Pin names for a number: Pins("A", 4) is A0, A1, A2, A3 (A0 is the low bit).</summary>
    static string[] Pins(string name, int count) => Enumerable.Range(0, count).Select(b => name + b).ToArray();

    /// <summary>The low <paramref name="count"/> bits of a number, low bit first.</summary>
    static bool[] B4(int v, int count) => Enumerable.Range(0, count).Select(b => Bit(v, b)).ToArray();

    /// <summary>
    /// What ALU4 does: F = 0 add, 1 subtract, 2 AND, 3 OR, on 4-bit numbers. The carry is the adder's
    /// carry out; subtracting adds the inverted B plus 1, so C is 1 when A is at least B.
    /// </summary>
    static int Alu(int f, int a, int b, out bool carry)
    {
        carry = false;
        switch (f)
        {
            case 0: carry = a + b > 15; return (a + b) & 15;
            case 1: carry = a + (~b & 15) + 1 > 15; return (a - b) & 15;
            case 2: return a & b;
            default: return a | b;
        }
    }

    /// <summary>Test patterns for a number that changes over time: one 0/1 string per bit, low bit first (as in ByteIO).</summary>
    static string[] Nums(int bits, params int[] values) =>
        Enumerable.Range(0, bits).Select(b => string.Concat(values.Select(v => Bit(v, b) ? '1' : '0'))).ToArray();

    static bool[] Bools(int v, int count) => Enumerable.Range(0, count).Select(b => Bit(v, b)).ToArray();

    // ByteIO's UART, unchanged so TX4 and RX4 match on a shared board.
    /// <summary>
    /// UART transmitter, held the way the lesson's circuit holds it: bit 0 is SEND from the last tick, bits 1-4
    /// the inverted data still to go (next bit lowest), bit 5 the inverted data bit on the line.
    /// </summary>
    static bool TxLine(int s) => (s & 1) == 0 && (s & 32) == 0;
    static int TxNext(bool[] i, int s) =>
        (i[0] ? 1 : 0) | (i[0] ? (~N(i, 1, 4) & 15) << 1 : (s >> 2 & 7) << 1) | (s >> 1 & 1) << 5;

    /// <summary>
    /// UART receiver: bits 0-3 the last received data, bit 4 READY, bit 5 busy (inside a frame), bits 6-7 the
    /// data bits counted so far, bits 8-10 the last three line samples (bit 8 the newest).
    /// </summary>
    static int RxNext(bool rx, int s)
    {
        bool busy = Bit(s, 5);
        int count = s >> 6 & 3, shift = s >> 8 & 7;
        bool done = busy && count == 3;
        int data = done ? (shift >> 2 & 1) | (shift >> 1 & 1) << 1 | (shift & 1) << 2 | (rx ? 8 : 0) : s & 15;
        bool busyNext = busy ? !done : !rx;
        int countNext = busy ? (count + 1) & 3 : count;
        return data | (done ? 16 : 0) | (busyNext ? 32 : 0) | countNext << 6 | ((shift << 1 | (rx ? 1 : 0)) & 7) << 8;
    }

    /// <summary>
    /// The serial port COM: a TX4 (bits 0-5), an RX4 (bits 6-16) and a mail flag, an IRQ set by the RX4's READY
    /// (bits 17-18). A write to address 0 sends D; reading address 0 gives the last word received and clears
    /// the flag, address 1 gives the flag.
    /// </summary>
    public static int ComNext(int s, int d, bool a0, bool we, bool rd, bool rx) =>
        TxNext([we && !a0, .. B4(d, 4)], s & 63)
        | RxNext(rx, s >> 6 & 2047) << 6
        | IrqNext((s >> 10 & 1) == 1, rd && !a0, s >> 17 & 3) << 17;
    public static int ComRead(int s, bool a0) => a0 ? s >> 17 & 1 : s >> 6 & 15;
    public static bool ComLine(int s) => TxLine(s & 63);

    public const string Rom = "ROM16x4", Disk = "DISK";

    /// <summary>The word at <paramref name="address"/> of a ROM's contents (<see cref="Node.Data"/>): one hex digit per address.</summary>
    public static int RomWord(string? data, int address) =>
        data is not null && address < data.Length && Uri.IsHexDigit(data[address]) ? Convert.ToInt32(data[address].ToString(), 16) : 0;

    /// <summary>The instruction at <paramref name="address"/> of a DISK's contents: the opcode digit, then N.</summary>
    public static (int Op, int N) DiskWord(string? data, int address) => (RomWord(data, 2 * address), RomWord(data, 2 * address + 1));

    /// <summary>The IRQ flag: bit 0 is INT, bit 1 what REQ was on the last tick (to spot the rising edge).</summary>
    public static int IrqNext(bool req, bool ack, int s) => ((req && !Bit(s, 1)) || (Bit(s, 0) && !ack) ? 1 : 0) | (req ? 2 : 0);

    /// <summary>MAP's chip selects: RAM, VRAM, KEYS, DISP, BEEP, GPU, COM.</summary>
    static bool[] MemoryMap(int page, int a) => [page == 0, page == 1, page == 2 && a < 2, page == 2 && a == 2, page == 2 && a == 3, page == 3, page == 4];

    /// <summary>PLOT's outputs: the video word for pixel (X, Y = D), the word with the pixel lit or dark, and whether to write it.</summary>
    static bool[] PlotOutputs(int x, int d, bool a0, bool a1, bool we, int q)
    {
        int mask = 1 << (x & 3), word = a0 && !a1 ? q | mask : !a0 && a1 ? q & ~mask : q;
        return [.. B4((d & 7) * 2 + (x >> 2), 4), .. B4(word & 15, 4), we && a0 != a1];
    }

    /// <summary>CPU4's outputs: as CPU's, but nothing is read or written on the tick it takes an interrupt.</summary>
    static bool[] Cpu4Outputs(long s, int op, int n, bool irq)
    {
        var o = CpuOutputs(Programs.Cpu3.Unpack(s), op, n);
        if (Programs.TakesInterrupt(s, irq)) o[16] = o[17] = false;
        return o;
    }

    /// <summary>The CPU part's outputs for an instruction: PC, ACC, A, P, WE, RD.</summary>
    static bool[] CpuOutputs(Programs.Cpu3 c, int op, int n) =>
        [.. B4(c.Pc, 4), .. B4(c.Acc, 4), .. B4(c.Address(n), 4), .. B4(c.P, 4), Programs.Cpu3.Writes(op), Programs.Cpu3.Reads(op)];

    // ---------- The instruction set of the tutorial's 4-bit processor ----------
    // An instruction is 7 bits: a 3-bit opcode OP and a 4-bit number N. There is one register, the
    // accumulator ACC. The opcodes are numbered so the ALU's F1 F0 are just OP2 and OP0.
    const int NOP = 0, LDI = 1, ADD = 2, SUB = 3, AND = 4, OR = 5, JMP = 6, JZ = 7;

    /// <summary>DECODE's control lines for an opcode: WRITE, PASS, F0, F1, JUMP.</summary>
    static bool[] Decode(int op, bool zero) =>
        [op is >= LDI and <= OR, op == LDI, Bit(op, 0), Bit(op, 2), op == JMP || op == JZ && zero];

    /// <summary>DECODE2's control lines: the first eight opcodes as before, then IN (8) and OUT (9); 10 to 15 do nothing.</summary>
    static bool[] Decode2(int op, bool zero) =>
        op < 8 ? [.. Decode(op, zero), false, false] : [false, false, false, false, false, op == 8, op == 9];

    /// <summary>
    /// DECODE3's control lines: the first eight opcodes as DECODE, then for CPU core 3 MEM (the operand
    /// comes from the data bus: LDA, ADM), XA (it comes from X: TXA), STORE (STA), PAGE and TAX.
    /// IN and OUT (8 and 9) do nothing here.
    /// </summary>
    static bool[] Decode3(int op, bool zero)
    {
        var c = new bool[10];
        if (op < 8) Decode(op, zero).CopyTo(c, 0);
        switch (op)
        {
            case Programs.LDA: c[0] = c[1] = c[5] = true; break;
            case Programs.STA: c[7] = true; break;
            case Programs.PAGE: c[8] = true; break;
            case Programs.ADM: c[0] = c[5] = true; break;
            case Programs.TAX: c[9] = true; break;
            case Programs.TXA: c[0] = c[1] = c[6] = true; break;
        }
        return c;
    }

    /// <summary>
    /// CPU core 2's test: a program from ROM with the sensors changing as it runs. Inputs are OP3..OP0, N and
    /// IN; the outputs PC, ACC and OUT as a correct processor shows them before each tick.
    /// </summary>
    static SequenceTest Core2Test(int[] program, int[] sensors, int segment)
    {
        var rom = new int[Programs.Size];
        program.CopyTo(rom, 0);
        var job = new ProgramJob([], []) { Core = Programs.Core2Level, Sensors = sensors, Segment = segment, Response = _ => 0 };
        var trace = Programs.Reference(job, rom);
        int ticks = job.RunTicks;
        var ins = new bool[ticks][];
        var exp = new bool[ticks][];
        for (int t = 0; t < ticks; t++)
        {
            int instruction = rom[trace.Pc[t]];
            ins[t] = Evaluator.Row(Programs.OpOf(instruction) | Programs.NOf(instruction) << 4 | Programs.SensorAt(job, t) << 8, 12);
            exp[t] = Evaluator.Row(trace.Pc[t] | trace.Acc[t] << 4 | trace.Out[t] << 8, 12);
        }
        return new SequenceTest(ins, exp);
    }

    /// <summary>
    /// A clocked test from one column of values per terminal (each as wide as its terminal) and a model of
    /// the device with up to 64 bits of state, as in ByteMemory.
    /// </summary>
    static SequenceTest Run(int[] inWidths, int[] outWidths, int[][] cols, Func<int[], long, (int[] Out, long Next)> model)
    {
        int ticks = cols[0].Length;
        var ins = new bool[ticks][];
        var exp = new bool[ticks][];
        long state = 0;
        for (int t = 0; t < ticks; t++)
        {
            var v = cols.Select(c => c[t]).ToArray();
            ins[t] = Flat(v, inWidths);
            (var outs, state) = model(v, state);
            exp[t] = Flat(outs, outWidths);
        }
        return new SequenceTest(ins, exp);
    }

    static bool[] Flat(int[] values, int[] widths) => values.SelectMany((v, k) => B4(v, widths[k])).ToArray();

    /// <summary>A 0/1 pattern, one character per tick.</summary>
    static int[] P(string bits) => bits.Select(c => c - '0').ToArray();

    /// <summary>Word <paramref name="k"/> of a memory held as 4-bit words in a row, and the memory with it changed.</summary>
    static int W4(long s, int k) => (int)(s >> 4 * k) & 15;
    static long Put(long s, int k, int v) => s & ~(15L << 4 * k) | (long)(v & 15) << 4 * k;

    static int[] Prog(params (int Op, int N)[] lines)
    {
        var rom = new int[Programs.Size];
        for (int a = 0; a < lines.Length; a++) rom[a] = Programs.Encode(lines[a].Op, lines[a].N);
        return rom;
    }

    /// <summary>
    /// CPU core 3's test: a program from ROM, with the test bench playing a memory of 256 words (16 pages)
    /// that starts out filled. Inputs are OP, N and DIN; the outputs PC, ACC, A, P, WE and RD.
    /// </summary>
    static SequenceTest Core3Test(int[] rom, int ticks)
    {
        var memory = Enumerable.Range(0, 256).Select(a => (a * 7 + 3) & 15).ToArray();
        var c = new Programs.Cpu3();
        var ins = new bool[ticks][];
        var exp = new bool[ticks][];
        for (int t = 0; t < ticks; t++)
        {
            int op = Programs.OpOf(rom[c.Pc]), n = Programs.NOf(rom[c.Pc]), at = c.P * 16 + c.Address(n);
            ins[t] = Evaluator.Row(op | n << 4 | memory[at] << 8, 12);
            exp[t] = CpuOutputs(c, op, n);
            int din = memory[at];
            if (Programs.Cpu3.Writes(op)) memory[at] = c.Acc;
            c = c.Step(op, n, din);
        }
        return new SequenceTest(ins, exp);
    }

    /// <summary>
    /// The test for a computer built around CPU core 3, from the reference machine: the program (fed by the
    /// test bench, or from the disk on the computer that boots), and a key pressed on the given ticks.
    /// Outputs are PC and ACC, and OUT (the display) on computers with devices.
    /// </summary>
    static SequenceTest MachineTest(string core, int[] rom, int ticks, params (int Tick, int Key)[] presses) => MachineTest(core, rom, ticks, presses, []);

    /// <summary>The same, for the online computer: the remote computer also sends the given words over RX.</summary>
    static SequenceTest MachineTest(string core, int[] rom, int ticks, (int Tick, int Key)[] presses, (int Tick, int Word)[] remote)
    {
        bool io = core != Programs.RamLevel;
        var m = Programs.Machine.For(core);
        var ins = new bool[ticks][];
        var exp = new bool[ticks][];
        int key = 0;
        for (int t = 0; t < ticks; t++)
        {
            bool down = presses.Any(p => p.Tick == t);
            // The remote's line: a 0 start bit, then the word's four bits, low bit first; at rest it's 1.
            bool rx = remote.All(f => t - f.Tick is < 0 or > 4) || remote.Any(f => t - f.Tick is >= 1 and <= 4 && (f.Word >> (t - f.Tick - 1) & 1) == 1);
            if (down) key = presses.First(p => p.Tick == t).Key;
            bool booting = Programs.Boots(core) && t < Programs.BootTicks;
            int instruction = booting ? Programs.Encode(Programs.JMP, 0) : rom[m.Cpu.Pc];
            int op = Programs.OpOf(instruction), n = Programs.NOf(instruction), d = down ? 1 : 0;
            ins[t] = core switch
            {
                Programs.RamLevel => Evaluator.Row(op | n << 4, 8),
                Programs.BoardLevel => Evaluator.Row(op | n << 4 | key << 8 | d << 12, 13),
                Programs.NetLevel => Evaluator.Row(key | d << 4 | (rx ? 1 : 0) << 5, 6),
                _ => Evaluator.Row(key | d << 4, 5),
            };
            exp[t] = core == Programs.NetLevel ? Evaluator.Row(m.Cpu.Pc | m.Cpu.Acc << 4 | m.Out << 8 | (m.Tx ? 1 : 0) << 12, 13)
                : io ? Evaluator.Row(m.Cpu.Pc | m.Cpu.Acc << 4 | m.Out << 8, 12) : Evaluator.Row(m.Cpu.Pc | m.Cpu.Acc << 4, 8);
            m.Tick(instruction, key, down, booting, rx);
        }
        return new SequenceTest(ins, exp);
    }

    /// <summary>
    /// CPU core 4's test: as core 3's, with the test bench raising INT on the ticks of the pattern. Inputs
    /// are OP, N, DIN and INT; the outputs PC, ACC, A, P, WE and RD.
    /// </summary>
    static SequenceTest Core4Test(int[] rom, string interrupts)
    {
        var memory = Enumerable.Range(0, 256).Select(a => (a * 7 + 3) & 15).ToArray();
        long s = 0;
        int ticks = interrupts.Length;
        var ins = new bool[ticks][];
        var exp = new bool[ticks][];
        for (int t = 0; t < ticks; t++)
        {
            var c = Programs.Cpu3.Unpack(s);
            bool irq = interrupts[t] == '1';
            int op = Programs.OpOf(rom[c.Pc]), n = Programs.NOf(rom[c.Pc]), at = c.P * 16 + c.Address(n), din = memory[at];
            ins[t] = Evaluator.Row(op | n << 4 | din << 8 | (irq ? 1 : 0) << 12, 13);
            exp[t] = Cpu4Outputs(s, op, n, irq);
            if (!Programs.TakesInterrupt(s, irq) && Programs.Cpu3.Writes(op)) memory[at] = c.Acc;
            s = Programs.Step4(s, op, n, din, irq);
        }
        return new SequenceTest(ins, exp);
    }

    const int LDA = Programs.LDA, STA = Programs.STA, PAGE = Programs.PAGE, ADM = Programs.ADM, TAX = Programs.TAX, TXA = Programs.TXA;

    /// <summary>The test programs of the computer lessons. The disk lesson's program reads a key and shows it.</summary>
    static readonly int[] RamTest = Prog((LDI, 7), (STA, 2), (ADM, 2), (STA, 5), (TAX, 0), (LDA, 4), (TXA, 0), (SUB, 13),
        (TAX, 0), (STA, 4), (LDA, 4), (PAGE, 1), (STA, 0), (LDA, 0), (PAGE, 0), (JMP, 0));
    static readonly int[] BoardTest = Prog((PAGE, 2), (LDA, 1), (JZ, 1), (LDA, 0), (STA, 2), (TAX, 0), (PAGE, 1), (STA, 0),
        (ADM, 0), (PAGE, 0), (STA, 1), (LDA, 1), (ADD, 1), (LDI, 0), (TAX, 0), (JMP, 0));
    static readonly int[] GfxTest = Prog((PAGE, 3), (LDI, 5), (STA, 0), (LDI, 2), (STA, 1), (LDI, 6), (STA, 0), (STA, 1),
        (PAGE, 1), (LDA, 5), (ADM, 13), (PAGE, 3), (STA, 2), (PAGE, 1), (ADM, 13), (JMP, 15));
    /// <summary>The interrupt tests: the main loop counts in ACC, the handler (line 15 jumps to it) shows the key.</summary>
    static readonly int[] IntTest = Prog((LDI, 0), (ADD, 1), (JMP, 1), (NOP, 0), (NOP, 0), (NOP, 0), (NOP, 0), (NOP, 0),
        (NOP, 0), (NOP, 0), (NOP, 0), (PAGE, 2), (LDA, 0), (STA, 2), (Programs.RTI, 0), (JMP, 11));
    static readonly int[] Core4Program = Prog((PAGE, 5), (LDI, 3), (TAX, 0), (ADD, 1), (STA, 0), (JMP, 3), (Programs.RTI, 0), (NOP, 0),
        (NOP, 0), (NOP, 0), (NOP, 0), (PAGE, 2), (LDI, 9), (TAX, 0), (Programs.RTI, 0), (JMP, 11));
    /// <summary>The online test: wait for a word, show it, send back one more.</summary>
    static readonly int[] NetTest = Prog((PAGE, 4), (LDA, 1), (JZ, 1), (LDA, 0), (PAGE, 2), (STA, 2), (ADD, 1), (PAGE, 4), (STA, 0), (JMP, 1));
    static readonly int[] EchoWords = [5, 0, 12, 9, 3, 15], PingWords = [2, 7, 15, 4, 10, 1];
    static readonly int[] EchoProgram = Prog((PAGE, 2), (LDA, 1), (JZ, 1), (LDA, 0), (STA, 2), (JMP, 1));
    const string PiDigits = "3141592653589793";

    /// <summary>A program's opcodes or numbers as the 16 hex digits of a ROM.</summary>
    static string Digits(int[] rom, bool numbers) => string.Concat(rom.Select(i => (numbers ? Programs.NOf(i) : Programs.OpOf(i)).ToString("X")));

    /// <summary>The keys and answers of the keyboard jobs.</summary>
    static readonly int[] EchoKeys = [3, 9, 0, 14, 6, 11], TotalKeys = [3, 5, 1, 8, 6, 2], PaintKeys = [5, 0, 12, 7, 15], LaunchKeys = [2, 7, 4, 9, 1];
    static readonly int[] PixelKeys = [3, 12, 0, 9, 7, 15], RunnerKeys = [6, 6, 6, 4, 6, 6], BusyKeys = [0, 5, 9, 2, 14, 7, 11, 3, 8];
    /// <summary>The dot runner's X after key k: 6 moves right, 4 moves left.</summary>
    static int RunnerX(int k) => RunnerKeys.Take(k + 1).Sum(key => key == 6 ? 1 : -1) & 7;
    static int RunningTotal(int[] keys, int k) => keys.Take(k + 1).Sum() & 15;
    /// <summary>A 2×2 checkerboard on the 8×8 screen, as on Lumen Games' splash screen.</summary>
    static readonly ulong Checker = Enumerable.Range(0, 64).Where(i => ((i % 8 >> 1) & 1) == ((i / 8 >> 1) & 1))
        .Aggregate(0UL, (a, i) => a | 1UL << i);
    /// <summary>Fibonacci numbers mod 16, repeats in a row counted once: they come round every 22 values.</summary>
    static readonly int[] FibCycle = [1, 2, 3, 5, 8, 13, 5, 2, 7, 9, 0, 9, 2, 11, 13, 8, 5, 13, 2, 15, 1, 0];

    /// <summary>One instruction as an input row: OP2..OP0 then N3..N0.</summary>
    static long I(int op, int n) => op | n << 3;

    /// <summary>A clocked test whose inputs on each tick are given as row numbers (input 0 is the low bit).</summary>
    static SequenceTest Ticks(int inputs, long[] rows, Func<bool[], int, (bool[] Out, int Next)> model)
    {
        var ins = new bool[rows.Length][];
        var exp = new bool[rows.Length][];
        int state = 0;
        for (int t = 0; t < rows.Length; t++)
        {
            ins[t] = Evaluator.Row(rows[t], inputs);
            (exp[t], state) = model(ins[t], state);
        }
        return new SequenceTest(ins, exp);
    }

    /// <summary>
    /// The test bench plays a program from ROM: on each tick it feeds the instruction at the address the
    /// correct processor would be at, and expects PC and ACC as they are before that instruction runs.
    /// A processor that goes wrong shows a different PC or ACC on the next tick.
    /// </summary>
    static SequenceTest Program(long[] rom, int ticks)
    {
        var ins = new bool[ticks][];
        var exp = new bool[ticks][];
        int pc = 0, acc = 0;
        for (int t = 0; t < ticks; t++)
        {
            long instruction = pc < rom.Length ? rom[pc] : I(NOP, 0);
            ins[t] = Evaluator.Row(instruction, 7);
            exp[t] = [.. B4(pc, 4), .. B4(acc, 4)];
            int op = (int)(instruction & 7), n = (int)(instruction >> 3);
            var c = Decode(op, acc == 0);
            if (c[0]) acc = c[1] ? n : Alu(N(c, 2, 2), acc, n, out _);
            pc = c[4] ? n : (pc + 1) & 15;
        }
        return new SequenceTest(ins, exp);
    }

    public static readonly Level[] Levels =
    [
        // ---------- Tutorial: build the basic chips, one lesson at a time ----------
        new() { Id = "not", Kind = LevelKind.Lesson, Title = "NOT", Unlocks = "NOT",
            Inputs = ["A"], Outputs = ["OUT"], Spec = Chips["NOT"].Eval,
            Description = "Every chip starts with a single gate. A NAND outputs 0 only when both of its inputs are 1.\n\nBuild a NOT: OUT must always be the opposite of A. The coach on the board will walk you through it." },
        new() { Id = "and", Kind = LevelKind.Lesson, Title = "AND", Unlocks = "AND",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["AND"].Eval,
            Description = "OUT is 1 only when A and B are both 1.\n\nYou now have NOT. NAND means \"not AND\"..." },
        new() { Id = "or", Kind = LevelKind.Lesson, Title = "OR", Unlocks = "OR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["OR"].Eval,
            Description = "OUT is 1 when A or B (or both) is 1.\n\nHint: A OR B is the same as NOT(NOT A AND NOT B)." },
        new() { Id = "nor", Kind = LevelKind.Lesson, Title = "NOR", Unlocks = "NOR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["NOR"].Eval,
            Description = "OUT is 1 only when A and B are both 0.\n\nNOR means \"not OR\", just as NAND means \"not AND\"." },
        new() { Id = "xor", Kind = LevelKind.Lesson, Title = "XOR", Unlocks = "XOR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["XOR"].Eval,
            Description = "OUT is 1 when A and B differ.\n\nXOR is the heart of binary addition." },
        new() { Id = "xnor", Kind = LevelKind.Lesson, Title = "XNOR", Unlocks = "XNOR",
            Inputs = ["A", "B"], Outputs = ["OUT"], Spec = Chips["XNOR"].Eval,
            Description = "OUT is 1 when A and B are the same.\n\nXNOR is the opposite of XOR: a one-bit equality check." },
        new() { Id = "half", Kind = LevelKind.Lesson, Title = "HALF ADD", Unlocks = "HALF ADD",
            Inputs = ["A", "B"], Outputs = ["SUM", "CARRY"], Spec = Chips["HALF ADD"].Eval,
            Description = "Add two 1-bit numbers. 1 + 1 = 10 in binary: SUM is the low bit, CARRY the high bit." },
        new() { Id = "full", Kind = LevelKind.Lesson, Title = "FULL ADD", Unlocks = "FULL ADD",
            Inputs = ["A", "B", "CIN"], Outputs = ["SUM", "COUT"], Spec = Chips["FULL ADD"].Eval,
            Description = "Add three bits: A + B + CIN. Chain these and you can add numbers of any width.\n\nHint: two half adders and one more gate." },
        new() { Id = "mux", Kind = LevelKind.Lesson, Title = "MUX", Unlocks = "MUX",
            Inputs = ["SEL", "A", "B"], Outputs = ["OUT"], Spec = Chips["MUX"].Eval,
            Description = "A multiplexer routes data. When SEL is 0, OUT = A. When SEL is 1, OUT = B." },
        new() { Id = "add2", Kind = LevelKind.Lesson, Title = "ADD2", Unlocks = "ADD2",
            Inputs = ["A0", "A1", "B0", "B1"], Outputs = ["S0", "S1", "S2"], Spec = Chips["ADD2"].Eval,
            Description = "Add two 2-bit numbers (0 to 3). A0 and B0 are the low bits. The result S2 S1 S0 goes up to 6." },
        new() { Id = "eq3", Kind = LevelKind.Lesson, Title = "EQ3", Unlocks = "EQ3",
            Inputs = ["A0", "A1", "A2", "B0", "B1", "B2"], Outputs = ["EQ"], Spec = Chips["EQ3"].Eval,
            Description = "EQ is 1 when the 3-bit numbers A and B are equal.\n\nTwo bits are equal when they are NOT different. Finish this and the contract board opens." },

        // ---------- Arithmetic chapter: numbers four bits wide ----------
        new() { Id = "a-bus", Kind = LevelKind.Lesson, Chapter = "Arithmetic", Title = "Buses",
            Inputs = ["A"], InputWidths = [4], Outputs = ["D", "C"], OutputWidths = [4, 1],
            Spec = i => [.. B4(N(i, 0, 4) << 1, 4), i[3]],
            Description = "From here on, numbers travel on buses: one thick wire carrying all 4 bits at once. Click a bus input to count it up, Ctrl + click to count down.\n\nSPLIT4 splits a bus into its four wires, B0 (worth 1) to B3 (worth 8). JOIN4 joins four wires into a bus. Both are free.\n\nDouble A: D = A × 2, wrapping past 15, and C is 1 when the doubled number needs a fifth bit.\n\nHint: doubling moves every bit one place up. You need no gates, only wires. A pin with nothing wired to it reads 0." },
        new() { Id = "a-add4", Kind = LevelKind.Lesson, Chapter = "Arithmetic", Title = "ADD4", Unlocks = "ADD4",
            Inputs = ["A", "B", "CIN"], InputWidths = [4, 4, 1], Outputs = ["S", "COUT"], OutputWidths = [4, 1], Spec = Chips["ADD4"].Eval,
            Cases = Cases(9, 24, 401, 0, 511, 31, 241, 271, 53),
            Description = "A processor works on numbers several bits wide. Ours uses 4 bits: 0 to 15.\n\nAdd A and B plus the carry CIN. S is the 4-bit sum and COUT the carry out of the top bit.\n\nHint: split A and B into their bits, add them with one full adder per bit, each passing its carry to the next (a ripple-carry adder), and join the sums into S." },
        new() { Id = "a-inc", Kind = LevelKind.Lesson, Chapter = "Arithmetic", Title = "INC4", Unlocks = "INC4",
            Inputs = ["A"], InputWidths = [4], Outputs = ["S", "C"], OutputWidths = [4, 1], Spec = Chips["INC4"].Eval,
            Description = "Add 1 to A. C is 1 when the count wraps from 15 back to 0.\n\nA processor does this all the time: it's how it moves on to the next instruction.\n\nHint: adding 1 is a chain of half adders, the first one adding the 1." },
        new() { Id = "a-sub", Kind = LevelKind.Lesson, Chapter = "Arithmetic", Title = "ADDSUB4", Unlocks = "ADDSUB4",
            Inputs = ["A", "B", "SUB"], InputWidths = [4, 4, 1], Outputs = ["S", "C"], OutputWidths = [4, 1], Spec = Chips["ADDSUB4"].Eval,
            Cases = Cases(9, 24, 402, 0, 256, 272, 341, 313, 403, 255, 511),
            Description = "When SUB is 0, add: S = A + B. When SUB is 1, subtract: S = A − B. Results wrap around, so 0 − 1 gives 15.\n\nC is the adder's carry out. When subtracting it's 1 if A was at least B.\n\nHint: A − B is the same as A + (NOT B) + 1. XOR flips a bit only when its other input is 1." },
        new() { Id = "a-zero", Kind = LevelKind.Lesson, Chapter = "Arithmetic", Title = "ZERO4", Unlocks = "ZERO4",
            Inputs = ["A"], InputWidths = [4], Outputs = ["Z"], Spec = Chips["ZERO4"].Eval,
            Description = "Z is 1 when the number A is 0, that is when all four bits are 0.\n\nProcessors keep this as the zero flag, so a program can ask \"did that come out as 0?\" and act on the answer." },

        // ---------- ALU chapter: one unit that does all the maths ----------
        new() { Id = "u-mux4", Kind = LevelKind.Lesson, Chapter = "ALU", Title = "MUX4", Unlocks = "MUX4",
            Inputs = ["SEL", "A", "B"], InputWidths = [1, 4, 4], Outputs = ["O"], OutputWidths = [4], Spec = Chips["MUX4"].Eval,
            Cases = Cases(9, 20, 403, 0, 1, 30, 31, 480, 481, 330, 331),
            Description = "A selector for whole numbers: when SEL is 0, O is A. When SEL is 1, it's B.\n\nInside a processor, selectors pick which value goes where: which result to keep, which address to jump to.\n\nHint: split A and B, use one MUX per bit, all sharing the same SEL, and join the results into O." },
        new() { Id = "u-alu", Kind = LevelKind.Lesson, Chapter = "ALU", Title = "ALU4", Unlocks = "ALU4",
            Inputs = ["F0", "F1", "A", "B"], InputWidths = [1, 1, 4, 4], Outputs = ["R", "C", "Z"], OutputWidths = [4, 1, 1], Spec = Chips["ALU4"].Eval,
            Cases = Cases(10, 36, 404, 0, 1, 2, 3, 688, 689, 690, 691, 340, 341, 342, 343, 124, 125, 126, 127),
            Description = "The heart of every processor: the arithmetic logic unit. F1 F0 picks what it does with A and B:\n\n00  R = A + B\n01  R = A − B\n10  R = A AND B (bit by bit)\n11  R = A OR B (bit by bit)\n\nC is the adder's carry for 00 and 01, and 0 for the logic operations. Z is 1 when R is 0.\n\nHint: work out every answer at once, then let selectors pick the one F asks for." },

        // ---------- Memory chapter: clocked circuits ----------
        new() { Id = "m-delay", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "Delay line",
            Inputs = ["IN"], Outputs = ["OUT"],
            Sequence = Seq(["0110100111010010"], (i, s) => ([s == 1], i[0] ? 1 : 0)),
            Description = "Until now every circuit answered instantly. Real chips also remember.\n\nThis board runs on a clock. On every tick the logic settles, then each REG stores what's on its D input and shows it on Q until the next tick.\n\nMake OUT show what IN was one tick ago.\n\nFeeling brave? Skip the REG: the CLK part hands you the clock signal, and NAND gates wired in loops can hold a bit. Two latches in a row, one open while CLK is 0 and one while it is 1, make a flip-flop." },
        new() { Id = "m-toggle", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "TOGGLE", Unlocks = "TOGGLE",
            Inputs = ["T"], Outputs = ["Q"],
            Sequence = Seq(["1101001110110100"], (i, s) => ([s == 1], s ^ (i[0] ? 1 : 0))),
            Description = "Q starts at 0. On every tick where T is 1, Q flips for the next tick. When T is 0 it keeps its value.\n\nHint: feed the REG's own output back into it, through a gate that flips it only when T is 1." },
        new() { Id = "m-hold", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "HOLD", Unlocks = "HOLD",
            Inputs = ["D", "LOAD"], Outputs = ["Q"],
            Sequence = Seq(["1011001101011100", "1000100010010001"], (i, s) => ([s == 1], i[1] ? (i[0] ? 1 : 0) : s)),
            Description = "A register that only listens when told to.\n\nOn a tick where LOAD is 1, store D. Otherwise keep the old value. Q shows what's stored.\n\nHint: a selector can choose between the old value and the new one." },
        new() { Id = "m-count", Kind = LevelKind.Lesson, Chapter = "Memory", Title = "COUNT2", Unlocks = "COUNT2",
            Inputs = ["EN"], Outputs = ["Q0", "Q1"],
            Sequence = Seq(["1111011101111011"], (i, s) => ([(s & 1) == 1, (s & 2) == 2], i[0] ? (s + 1) & 3 : s)),
            Description = "Count clock ticks. Q1 Q0 is a 2-bit number that goes up by one on every tick where EN is 1, wrapping from 3 back to 0.\n\nHint: two REGs hold the count. Adding 1 is a job for a half adder." },

        // ---------- Registers chapter: numbers that stay ----------
        new() { Id = "r-reg4", Kind = LevelKind.Lesson, Chapter = "Registers", Title = "REG4", Unlocks = "REG4",
            Inputs = ["D", "LOAD"], InputWidths = [4, 1], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Ticks(5, [21, 9, 3, 19, 12, 31, 0, 16, 10, 26, 6, 22, 17, 14, 24, 2],
                (i, s) => (B4(s, 4), i[4] ? N(i, 0, 4) : s)),
            Description = "A register holds a whole number. On a tick where LOAD is 1, store D. Otherwise keep what's there. Q shows the stored number.\n\nHint: it's four of the HOLD you built in the Memory chapter, side by side." },
        new() { Id = "r-pc", Kind = LevelKind.Lesson, Chapter = "Registers", Title = "Program counter", Unlocks = "PC4",
            Inputs = ["JUMP", "A"], InputWidths = [1, 4], Outputs = ["PC"], OutputWidths = [4],
            Sequence = Ticks(5, [14, 0, 6, 19, 4, 0, 29, 10, 0, 2, 5, 30, 0, 1, 12, 0],
                (i, s) => (B4(s, 4), i[0] ? N(i, 1, 4) : (s + 1) & 15)),
            Description = "A program is a list of instructions in memory, numbered 0, 1, 2 and so on. The program counter remembers the number of the one running now.\n\nPC starts at 0. On every tick it moves on by one (from 15 back to 0). On a tick where JUMP is 1 it jumps to A instead.\n\nHint: a register for PC, INC4 for the next number, and MUX4 to pick between counting and jumping." },
        new() { Id = "r-acc", Kind = LevelKind.Lesson, Chapter = "Registers", Title = "Accumulator",
            Inputs = ["F0", "F1", "WRITE", "N"], InputWidths = [1, 1, 1, 4], Outputs = ["ACC"], OutputWidths = [4],
            Sequence = Ticks(7, [44, 28, 21, 102, 31, 72, 61, 124, 12, 87, 101, 2, 62, 53, 7, 76],
                (i, s) => (B4(s, 4), i[2] ? Alu(N(i, 0, 2), s, N(i, 3, 4), out _) : s)),
            Description = "Join the ALU to a register and you get an accumulator: a register that keeps a running result.\n\nACC starts at 0. On a tick where WRITE is 1, ACC becomes ACC (op) N, with F1 F0 choosing the operation as in the ALU. When WRITE is 0, ACC stays.\n\nHint: the register's own output goes back into the ALU as A." },

        // ---------- Processor chapter: instructions, and a program that runs ----------
        new() { Id = "p-decode", Kind = LevelKind.Lesson, Chapter = "Processor", Title = "Decoder", Unlocks = "DECODE",
            Inputs = ["OP0", "OP1", "OP2", "Z"], Outputs = ["WRITE", "PASS", "F0", "F1", "JUMP"], Spec = Chips["DECODE"].Eval,
            Description = "Our processor understands 8 instructions. Each has a 3-bit opcode OP and a 4-bit number N:\n\n0 NOP  do nothing\n1 LDI  ACC = N\n2 ADD  ACC = ACC + N\n3 SUB  ACC = ACC − N\n4 AND  ACC = ACC AND N\n5 OR   ACC = ACC OR N\n6 JMP  jump to N\n7 JZ   jump to N if ACC is 0 (Z = 1)\n\nThe decoder turns OP into control lines: WRITE (ACC changes: opcodes 1 to 5), PASS (ACC takes N as it is: LDI), F1 F0 (the ALU operation: they're just OP2 and OP0) and JUMP." },
        new() { Id = "p-cpu", Kind = LevelKind.Lesson, Chapter = "Processor", Title = "CPU core",
            Inputs = ["OP0", "OP1", "OP2", "N"], InputWidths = [1, 1, 1, 4], Outputs = ["PC", "ACC"], OutputWidths = [4, 4],
            Sequence = Program([I(LDI, 5), I(ADD, 3), I(SUB, 1), I(AND, 6), I(OR, 1), I(NOP, 0), I(JZ, 0), I(SUB, 7),
                                I(JZ, 11), I(LDI, 15), I(NOP, 0), I(ADD, 2), I(JMP, 14), I(LDI, 9), I(SUB, 3), I(JMP, 1)], 24),
            Description = "Put it all together: a processor that runs a program.\n\nOn every tick the program memory hands you the instruction at address PC, as OP and N. Run it: the decoder sets the control lines, the ALU works out ACC (op) N, and the program counter moves on or jumps.\n\nPC and ACC both start at 0 and must show the values before each instruction runs. Z is whether ACC is 0 right now.\n\nParts: PC4, REG4 for ACC, DECODE, ALU4, ZERO4, and MUX4 to load N directly for LDI." },

        // ---------- Input and output: a processor that senses and acts ----------
        new() { Id = "io-decode", Kind = LevelKind.Lesson, Chapter = "Input and output", Title = "I/O decoder", Unlocks = "DECODE2",
            Inputs = ["OP0", "OP1", "OP2", "OP3", "Z"], Outputs = ["WRITE", "PASS", "F0", "F1", "JUMP", "IN", "OUT"], Spec = Chips["DECODE2"].Eval,
            Description = "A processor that only talks to itself isn't much use. Two new instructions connect it to the world:\n\n8 IN   ACC = the sensors on the IN port\n9 OUT  the OUT port = ACC\n\nThat needs a fourth opcode bit, OP3. Opcodes 0 to 7 work as before. For 8 and up, every old control line is 0, IN is 1 only for opcode 8, and OUT only for opcode 9. 10 to 15 do nothing.\n\nHint: your DECODE does the first eight. Switch its outputs off when OP3 is 1." },
        new() { Id = "io-cpu", Kind = LevelKind.Lesson, Chapter = "Input and output", Title = "CPU core 2",
            Inputs = Core2Inputs, InputWidths = [1, 1, 1, 1, 4, 4], Outputs = Core2Outputs, OutputWidths = [4, 4, 4],
            Sequence = Core2Test([Programs.Encode(Programs.IN, 0), Programs.Encode(Programs.OUT, 0), Programs.Encode(Programs.SUB, 5),
                Programs.Encode(Programs.JZ, 6), Programs.Encode(Programs.LDI, 9), Programs.Encode(Programs.OUT, 0), Programs.Encode(Programs.JMP, 0)],
                [5, 3, 5, 12, 0], 6),
            Description = "Your CPU core, with a way in and a way out.\n\nIN brings 4 bits from the sensors. On an IN instruction, ACC takes the value of IN instead of N or the ALU's result. OUT is the output port: a register that takes ACC on an OUT instruction and keeps it until the next one. Motors and lights hang off it.\n\nPC, ACC and OUT all start at 0. The test runs a program that reads the sensors while they change.\n\nParts: rebuild your CPU core with DECODE2, add a MUX4 so IN can reach ACC, and a REG4 for the OUT port." },

        // ---------- The bus: devices that share wires, and RAM ----------
        new() { Id = "bus-dec", Kind = LevelKind.Lesson, Chapter = "The bus", Title = "Address decoder", Unlocks = "DEC2",
            Inputs = ["A0", "A1", "EN"], Outputs = ["Y0", "Y1", "Y2", "Y3"], Spec = Chips["DEC2"].Eval,
            Description = "A processor talks to every device over the same wires and picks one with an address.\n\nWhile EN is 1, light the output numbered by A1 A0 (Y0 to Y3) and no other. While EN is 0, all four stay 0." },
        new() { Id = "bus-buf", Kind = LevelKind.Lesson, Chapter = "The bus", Title = "Bus driver", Unlocks = "BUF4",
            Inputs = ["D", "OE"], InputWidths = [4, 1], Outputs = ["Q"], OutputWidths = [4], Spec = Chips["BUF4"].Eval,
            Description = "A computer's devices share one set of data wires, the data bus. If two of them put a number on it at once, it's garbage, so each device needs a switch that keeps it quiet until it's asked.\n\nWhile OE (output enable) is 1, Q shows D. While OE is 0, Q is 0.\n\nHint: one AND gate per bit." },
        new() { Id = "bus-or", Kind = LevelKind.Lesson, Chapter = "The bus", Title = "Bus merge", Unlocks = "OR4",
            Inputs = ["A", "B"], InputWidths = [4, 4], Outputs = ["Q"], OutputWidths = [4], Spec = Chips["OR4"].Eval,
            Description = "Real chips let go of the bus wires when they're quiet. Here a quiet device puts 0 on its wires instead, so the bus is simply every device's output ORed together: the one that's talking gets through, and the others add nothing.\n\nEach bit of Q is A OR B.\n\nHint: split both buses, four OR gates, join them again." },
        new() { Id = "bus-ram", Kind = LevelKind.Lesson, Chapter = "The bus", Title = "RAM", Unlocks = "RAM16x4",
            Inputs = ["A0", "A1", "D", "WE"], InputWidths = [1, 1, 4, 1], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Run([1, 1, 4, 1], [4],
                [P("0101001100100111011"), P("0011010110011101100"), [6, 11, 3, 9, 0, 0, 0, 0, 14, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0], P("1111000010001000000")],
                (v, s) => ([W4(s, v[0] | v[1] << 1)], v[3] == 1 ? Put(s, v[0] | v[1] << 1, v[2]) : s)),
            Description = "Random-access memory: four words of 4 bits, any of which you can read or write by its address A1 A0.\n\nQ always shows the word at the address. On a tick where WE is 1, D is written there. Every word starts at 0.\n\nHint: four REG4s hold the words. A decoder picks which one gets LOAD (with WE as its enable), and MUX4s pick which word comes out. Finish this and you get RAM16x4: the same thing with 16 words." },
        new() { Id = "bus-map", Kind = LevelKind.Lesson, Chapter = "The bus", Title = "Memory map", Unlocks = "MAP",
            Inputs = ["P", "A"], InputWidths = [4, 4], Outputs = ["RAM", "VRAM", "KEYS", "DISP", "BEEP", "GPU", "COM"], Spec = Chips["MAP"].Eval,
            Description = "The computer you're building has an 8-bit address bus: a page P (the high 4 bits) and an address A within the page (the low 4). Every device owns part of that space:\n\npage 0: RAM, 16 words\npage 1: the screen's video memory, 16 words\npage 2: the keyboard at addresses 0 and 1, the display at address 2, a beeper at address 3\npage 3: the GPU, all 16 addresses\npage 4: the serial port, all 16 addresses\n\nTurn on the chip select of the device that owns P and A, and no other. Pages 5 to 15 belong to nobody yet.\n\nHint: ZERO4 tells you when P is 0. For pages 1 to 3, check that P's top two bits are 0 and decode the low two with a DEC2. Page 4 is P = 0100." },

        // ---------- Load and store: CPU core 3 reaches memory ----------
        new() { Id = "ls-decode", Kind = LevelKind.Lesson, Chapter = "Load and store", Title = "Decoder 3", Unlocks = "DECODE3",
            Inputs = ["OP0", "OP1", "OP2", "OP3", "Z"], Outputs = ["WRITE", "PASS", "F0", "F1", "JUMP", "MEM", "XA", "STORE", "PAGE", "TAX"], Spec = Chips["DECODE3"].Eval,
            Description = "CPU core 3 swaps IN and OUT for instructions that reach memory. Every memory access goes to address N + X in page P, where X is a new register, the index:\n\n10 LDA  ACC = M[N]\n11 STA  M[N] = ACC\n12 PAGE P = N\n13 ADM  ACC = ACC + M[N]\n14 TAX  X = ACC\n15 TXA  ACC = X\n\nOpcodes 0 to 7 work as before, and 8 and 9 now do nothing. The new control lines are MEM (the operand comes from memory: LDA, ADM), XA (it comes from X: TXA), STORE (STA), PAGE and TAX. LDA and TXA also set WRITE and PASS; ADM sets WRITE, with F1 F0 at 00 for an add.\n\nHint: your DECODE does the first eight. Switch it off when OP3 is 1, and decode 10 to 15 with gates." },
        new() { Id = "ls-au", Kind = LevelKind.Lesson, Chapter = "Load and store", Title = "Address unit", Unlocks = "AU",
            Inputs = ["N", "ACC", "PAGE", "TAX"], InputWidths = [4, 4, 1, 1], Outputs = ["A", "P", "X"], OutputWidths = [4, 4, 4],
            Sequence = Run([4, 4, 1, 1], [4, 4, 4],
                [[3, 7, 2, 9, 9, 0, 5, 1, 12, 4, 15, 6, 8, 2, 11, 0], [5, 1, 14, 8, 3, 6, 6, 10, 2, 7, 9, 0, 13, 4, 1, 12], P("0100100010000100"), P("0010010001001000")],
                (v, s) => ([(v[0] + (int)(s >> 4)) & 15, (int)s & 15, (int)(s >> 4)], (v[2] == 1 ? v[0] : s & 15) | (v[3] == 1 ? v[1] : s >> 4) << 4)),
            Description = "Memory addresses come from a small unit next to the processor. It holds two registers, the page P and the index X, which both start at 0.\n\nOn a tick where PAGE is 1, P takes N. On a tick where TAX is 1, X takes ACC. A, the address within the page, is N + X right away.\n\nHint: two REG4s and an ADD4." },
        new() { Id = "ls-cpu", Kind = LevelKind.Lesson, Chapter = "Load and store", Title = "CPU core 3", Unlocks = "CPU",
            Inputs = ["OP", "N", "DIN"], InputWidths = [4, 4, 4], Outputs = ["PC", "ACC", "A", "P", "WE", "RD"], OutputWidths = [4, 4, 4, 4, 1, 1],
            Sequence = Core3Test(Prog((LDI, 5), (STA, 3), (PAGE, 2), (LDA, 6), (ADM, 3), (TAX, 0), (LDA, 1), (STA, 0),
                (TXA, 0), (SUB, 1), (JZ, 13), (Programs.IN, 0), (JMP, 5), (PAGE, 0), (LDA, 3), (OR, 8)), 48),
            Description = "Your processor, with a bus. On every tick it gets the instruction OP N, and DIN: the word the bus reads at the address it points at.\n\nA and P are that address, N + X within page P. WE is 1 on STA, to write ACC there. RD is 1 when the instruction reads DIN (LDA and ADM).\n\nPC, ACC, P and X all start at 0. The test bench plays a memory of 16 pages.\n\nParts: PC4, a REG4 for ACC, the AU, DECODE3, ALU4 and ZERO4, and MUX4s to pick the operand (N, DIN or X) and what ACC takes." },
        new() { Id = "ls-ram", Kind = LevelKind.Lesson, Chapter = "Load and store", Title = "CPU meets RAM",
            Inputs = ["OP", "N"], InputWidths = [4, 4], Outputs = ["PC", "ACC"], OutputWidths = [4, 4],
            Sequence = MachineTest(Programs.RamLevel, RamTest, 40),
            Description = "Wire your CPU to a RAM16x4 and it has somewhere to keep things.\n\nThe RAM lives in page 0: the CPU's address A goes to its A and ACC to its D. It may only be written when the CPU writes to page 0, and its words may only reach DIN while the CPU points at page 0. Every other page reads 0.\n\nThe test feeds a program as before and checks PC and ACC. Later jobs run their programs on this computer.\n\nParts: CPU, RAM16x4, MAP to spot page 0, an AND for WE, and a BUF4 so the RAM only talks when it's picked." },

        // ---------- Memory-mapped I/O: the screen and the keyboard on the bus ----------
        new() { Id = "mm-pixel", Kind = LevelKind.Lesson, Chapter = "Memory-mapped I/O", Title = "Pixel address",
            Inputs = ["X", "Y"], InputWidths = [3, 3], Outputs = ["A", "MASK"], OutputWidths = [4, 4],
            Spec = i => { int x = N(i, 0, 3), y = N(i, 3, 3); return [.. B4(y * 2 + (x >> 2), 4), .. B4(1 << (x & 3), 4)]; },
            Description = "The 8×8 screen is a memory: 64 pixels, 4 to a word, so 16 words. Word A holds row A ÷ 2: its left four pixels when A is even, its right four when A is odd. In each word, bit 0 is the leftmost pixel.\n\nGiven a pixel's X and Y (0 to 7), work out the word A it's in, and MASK: a word with only that pixel's bit set.\n\nHint: no arithmetic needed, it's all wiring. A is X2 with Y's three bits above it, and MASK is a decoder on X1 X0." },
        new() { Id = "mm-vram", Kind = LevelKind.Lesson, Chapter = "Memory-mapped I/O", Title = "Video memory", Unlocks = "VRAM",
            Inputs = ["A", "D", "WE"], InputWidths = [4, 4, 1], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Run([4, 4, 1], [4],
                [[0, 1, 0, 6, 15, 6, 9, 9, 1, 3, 15, 0], [3, 12, 0, 9, 1, 0, 6, 0, 0, 0, 7, 0], P("110110100010"), ],
                (v, s) => ([W4(s, v[0])], v[2] == 1 ? Put(s, v[0], v[1]) : s)),
            Description = "Video memory is RAM that a screen reads too: whatever the processor writes there, the screen shows, 4 pixels per word.\n\nBuild one: 16 words of 4 bits. Q shows the word at A; on a tick where WE is 1, D is written there. Every word starts at 0.\n\nHint: a RAM16x4 does it. Finish this and you get VRAM, which draws its words as the 8×8 screen right on the board." },
        new() { Id = "mm-irq", Kind = LevelKind.Lesson, Chapter = "Memory-mapped I/O", Title = "Interrupt flag", Unlocks = "IRQ",
            Inputs = ["REQ", "ACK"], Outputs = ["INT"],
            Sequence = Seq(["0110000111111000011001100", "0000110000001100000100110"], (i, s) => ([Bit(s, 0)], IrqNext(i[0], i[1], s))),
            Description = "Instead of the processor asking every device \"anything new?\" over and over, a device can raise its hand.\n\nOn the tick REQ goes from 0 to 1, set INT from the next tick. INT stays set until a tick where the processor answers with ACK. If a new request and ACK come on the same tick, the request wins, so it never gets lost." },
        new() { Id = "mm-kbd", Kind = LevelKind.Lesson, Chapter = "Memory-mapped I/O", Title = "Keyboard controller", Unlocks = "KBD",
            Inputs = ["KEY", "DOWN", "A0", "RD"], InputWidths = [4, 1, 1, 1], Outputs = ["Q", "INT"], OutputWidths = [4, 1],
            Sequence = Run([4, 1, 1, 1], [4, 1],
                [[7, 7, 7, 7, 7, 2, 2, 2, 2, 12, 12, 12, 9, 9, 9, 9, 0, 0, 0, 5], P("01100000110010010000"), P("01110100011101010010"), P("00000110000100110011")],
                (v, s) =>
                {
                    int key = (int)s & 15, irq = (int)(s >> 4);
                    bool down = v[1] == 1, a0 = v[2] == 1, rd = v[3] == 1;
                    return ([a0 ? irq & 1 : key, irq & 1], (down && !Bit(irq, 1) ? v[0] : key) | IrqNext(down, rd && !a0, irq) << 4);
                }),
            Description = "The keyboard puts a key's number (0 to 15) on KEY and holds DOWN at 1 while it's pressed. The processor can't watch that all the time, so the controller keeps the key until it's read.\n\nWhen DOWN goes from 0 to 1, store KEY and raise the ready flag. Q shows the stored key when A0 is 0, and the flag (0 or 1) when A0 is 1. On a tick where the processor reads the key (RD is 1 and A0 is 0), clear the flag. A new key press beats the read. INT shows the flag as well.\n\nHint: the IRQ chip is the ready flag. A REG4 keeps the key; it loads on DOWN's rising edge, which you can spot with a REG remembering DOWN." },
        new() { Id = "mm-beep", Kind = LevelKind.Lesson, Chapter = "Memory-mapped I/O", Title = "Beeper", Unlocks = "BEEP",
            Inputs = ["D", "WE"], InputWidths = [4, 1], Outputs = ["NOTE", "PLAY"], OutputWidths = [4, 1],
            Sequence = Run([4, 1], [4, 1], [[5, 5, 0, 9, 9, 9, 0, 0, 12, 3, 3, 0, 7, 7], P("10011000110010")],
                (v, s) => ([(int)s & 15, (int)(s >> 4)], v[1] == 1 ? v[0] | 16 : s & 15)),
            Description = "A computer that can only show things is a quiet one. The beeper plays notes.\n\nOn a tick where WE is 1, store D as the NOTE, and set PLAY to 1 for the next tick only: that's when the speaker sounds it. Both start at 0. Notes 1 to 15 climb a major scale over two octaves, and 0 is silence.\n\nOn the bus it lives at page 2, address 3: your memory map now has a BEEP select for it.\n\nHint: a REG4 for the note, and a REG for PLAY." },
        new() { Id = "mm-board", Kind = LevelKind.Lesson, Chapter = "Memory-mapped I/O", Title = "Motherboard",
            Inputs = ["OP", "N", "KEY", "DOWN"], InputWidths = [4, 4, 4, 1], Outputs = ["PC", "ACC", "OUT"], OutputWidths = [4, 4, 4],
            Sequence = MachineTest(Programs.BoardLevel, BoardTest, 80, (3, 5), (30, 9), (52, 12)),
            Description = "Everything on one bus: the CPU, RAM in page 0, the screen in page 1, and in page 2 the keyboard and the display.\n\nThe CPU's address picks a device through the memory map. Each device that can be read drives DIN through a BUF4 only while it's picked, and OR4s merge them. Writes reach a device only when it's picked: the RAM, the VRAM, and the display, a REG4 at page 2, address 2, that shows on OUT. The keyboard's RD only counts when it's picked too.\n\nKEY and DOWN come from the keyboard, and the test bench feeds the program as before.\n\nParts: CPU, MAP, RAM16x4, VRAM, KBD, a REG4, BUF4s, OR4s and ANDs." },

        // ---------- Boot: the computer loads its own program ----------
        new() { Id = "bt-rom", Kind = LevelKind.Lesson, Chapter = "Boot", Title = "ROM",
            Inputs = ["A"], InputWidths = [4], Outputs = ["Q"], OutputWidths = [4], Spec = i => B4(RomWord(PiDigits, N(i, 0, 4)), 4),
            Description = "Read-only memory holds words that never change: start-up code, fonts, tables. You set its contents when you build the board.\n\nQ is digit number A of π: 3, 1, 4, 1, 5, 9, 2, 6, 5, 3, 5, 8, 9, 7, 9, 3 for A = 0 to 15.\n\nHint: you could work out every bit with gates, or place a ROM16x4, double-click it and type the 16 digits." },
        new() { Id = "bt-disk", Kind = LevelKind.Lesson, Chapter = "Boot", Title = "Program ROM", Unlocks = Disk,
            Inputs = ["A"], InputWidths = [4], Outputs = ["OP", "N"], OutputWidths = [4, 4],
            Spec = i => [.. B4(Programs.OpOf(EchoProgram[N(i, 0, 4)]), 4), .. B4(Programs.NOf(EchoProgram[N(i, 0, 4)]), 4)],
            Description = "Until now the test bench handed the CPU its instructions. A computer of its own keeps them in program memory: 16 instructions, each a 4-bit opcode and a 4-bit N.\n\nBuild one that holds this program, which waits for a key and shows it:\n\n0 PAGE 2\n1 LDA 1\n2 JZ 1\n3 LDA 0\n4 STA 2\n5 JMP 1\n\nOP and N show the instruction at address A. The other addresses hold NOP 0.\n\nHint: two ROM16x4s side by side, one for the opcodes (CA7AB6, then zeros) and one for the numbers (211021, then zeros). Finish this and you get DISK, which holds both." },
        new() { Id = "bt-boot", Kind = LevelKind.Lesson, Chapter = "Boot", Title = "Boot sequencer", Unlocks = "BOOT",
            Inputs = ["RST"], Outputs = ["A", "WE", "BUSY"], OutputWidths = [4, 1, 1],
            Sequence = Run([1], [4, 1, 1], [P("0000000000000000000010000000000000000000")],
                (v, s) => (s < 16 ? [(int)s, 1, 1] : [0, 0, 0], v[0] == 1 ? 0 : Math.Min(s + 1, 16))),
            Description = "When a computer switches on, its program is still on the disk. Before the CPU may start, the boot sequencer copies it into program memory, one instruction per tick.\n\nAt the start it shows address A = 0 with WE and BUSY at 1. Each tick A counts up, all the way to 15. Then BUSY and WE go to 0 and A to 0, and it rests there. On a tick where RST is 1, it starts over from address 0.\n\nHint: a REG4 counts with INC4. A HOLD remembers that it's done: set it on the tick A is 15." },
        new() { Id = "bt-pc", Kind = LevelKind.Lesson, Chapter = "Boot", Title = "Personal computer",
            Inputs = ["KEY", "DOWN"], InputWidths = [4, 1], Outputs = ["PC", "ACC", "OUT"], OutputWidths = [4, 4, 4],
            Disk = Programs.DiskImage(BoardTest),
            Sequence = MachineTest(Programs.PcLevel, BoardTest, 96, (5, 6), (44, 11), (70, 3)),
            Description = "The whole computer, starting itself. Its program sits on a DISK. At power-on the boot sequencer copies it into program memory: two RAM16x4s, one for the opcodes and one for the numbers. Program memory listens to the boot sequencer's address while it's BUSY, and to the CPU's PC after that.\n\nWhile it boots, the CPU must not run: feed it JMP 0 (opcode 6, N 0) until BUSY goes to 0, so it waits at address 0. After 16 ticks it starts the program on its own.\n\nLeave the DISK blank: the test puts its own program on it. Later jobs put yours there.\n\nParts: your motherboard, plus DISK, BOOT, two RAM16x4s, a MUX4 for the program memory's address and a way to feed JMP 0." },

        // ---------- Graphics: a GPU that draws pixels into video memory ----------
        new() { Id = "gx-plot", Kind = LevelKind.Lesson, Chapter = "Graphics", Title = "Plot unit", Unlocks = "PLOT",
            Inputs = ["D", "A0", "A1", "WE", "Q"], InputWidths = [4, 1, 1, 1, 4], Outputs = ["VA", "VD", "VWE"], OutputWidths = [4, 4, 1],
            Sequence = Run([4, 1, 1, 1, 4], [4, 4, 1],
                [[5, 2, 2, 6, 3, 3, 7, 0, 7, 1, 4, 4, 9, 2], P("01001001001011"), P("00100100100100"), P("11111101111011"),
                 [0, 0, 1, 4, 0, 15, 2, 6, 6, 0, 3, 8, 12, 5]],
                (v, s) => (PlotOutputs((int)s, v[0], v[1] == 1, v[2] == 1, v[3] == 1, v[4]).Chunk(4).Select(b => b.Select((x, k) => x ? 1 << k : 0).Sum()).ToArray(),
                    v[3] == 1 && v[1] == 0 && v[2] == 0 ? v[0] & 7 : s)),
            Description = "Drawing with STA means working out a word and a mask for every pixel. A GPU does that for the processor: it gets a pixel's X and Y and changes video memory itself.\n\nOn a tick where WE is 1: at address 0 (A1 A0 = 00), store X, the low three bits of D. At address 1, light pixel (X, Y), where Y is the low three bits of D. At address 2, darken it. X starts at 0.\n\nVA is the video word that holds pixel (X, Y), and Q is what the VRAM reads there. VD is that word with the pixel lit (address 1) or dark (address 2), and Q as it is otherwise. VWE is 1 when the word must be written: on a write to address 1 or 2.\n\nHint: the pixel address and mask from the Pixel address lesson, a REG4 for X, and a MUX4 to pick the lit or the dark word." },
        new() { Id = "gx-pc", Kind = LevelKind.Lesson, Chapter = "Graphics", Title = "Graphics card", StartsFrom = Programs.PcLevel,
            Inputs = ["KEY", "DOWN"], InputWidths = [4, 1], Outputs = ["PC", "ACC", "OUT"], OutputWidths = [4, 4, 4],
            Disk = Programs.DiskImage(GfxTest),
            Sequence = MachineTest(Programs.GfxLevel, GfxTest, 64),
            Description = "Put the GPU in your computer. It starts as your personal computer.\n\nThe GPU lives in page 3: the memory map's GPU select AND the CPU's WE is its WE, the CPU's A0 and A1 its address, and ACC its D. It shares the VRAM with the CPU: on a tick where VWE is 1, the VRAM's address, data and write come from the GPU instead (two MUX4s and an OR), and the GPU's Q is the VRAM's Q.\n\nLeave the DISK blank: the test puts its own program on it.\n\nParts: your computer, plus PLOT, two MUX4s and an OR." },

        // ---------- Interrupts: the keyboard taps the processor on the shoulder ----------
        new() { Id = "it-cpu", Kind = LevelKind.Lesson, Chapter = "Interrupts", Title = "CPU core 4", Unlocks = "CPU4",
            Inputs = ["OP", "N", "DIN", "INT"], InputWidths = [4, 4, 4, 1], Outputs = ["PC", "ACC", "A", "P", "WE", "RD"], OutputWidths = [4, 4, 4, 4, 1, 1],
            Sequence = Core4Test(Core4Program, "000000001100000000001000000000111111111111110000000000"),
            Description = "CPU core 3 has to keep asking the keyboard whether a key came. CPU core 4 gets tapped on the shoulder instead.\n\nOn a tick where INT is 1 and no handler is running, don't run the instruction. Save PC, ACC, P and X, mark that a handler is running, and jump to line 15. Nothing is read or written on that tick. Line 15 usually jumps on to the handler.\n\nRTI (opcode 8, IN's old number) ends the handler: PC, ACC, P and X get their saved values back, and the next interrupt may come. Outside a handler RTI does nothing, and INT is ignored while one runs.\n\nHint: start from CPU core 3's parts, but keep P and X in REG4s of your own (as in the Address unit lesson) so they can be restored. Four more REG4s hold the saved values, a HOLD says a handler runs, and while one is taken a BUF4 turns the instruction into a NOP." },
        new() { Id = "it-pc", Kind = LevelKind.Lesson, Chapter = "Interrupts", Title = "Interrupt PC", StartsFrom = Programs.GfxLevel,
            Inputs = ["KEY", "DOWN"], InputWidths = [4, 1], Outputs = ["PC", "ACC", "OUT"], OutputWidths = [4, 4, 4],
            Disk = Programs.DiskImage(IntTest),
            Sequence = MachineTest(Programs.IntLevel, IntTest, 90, (5, 7), (40, 3), (62, 12)),
            Description = "Swap your computer's CPU for CPU core 4 and let the keyboard interrupt it. It starts as your graphics card computer.\n\nThe keyboard's INT goes to the CPU's INT, but not while the computer boots: then the program isn't in memory yet. So INT is the keyboard's INT AND NOT BUSY.\n\nThe test program counts in ACC forever. A key pressed meanwhile interrupts it: the handler shows the key on the display and returns, and the count goes on where it was.\n\nLeave the DISK blank: the test puts its own program on it." },

        // ---------- Serial link: two computers talking over one wire ----------
        new() { Id = "sl-tx", Kind = LevelKind.Lesson, Chapter = "Serial link", Title = "UART transmitter", Unlocks = "TX4",
            Inputs = ["SEND", .. Pins("D", 4)], Outputs = ["TX"],
            Sequence = Seq(["010000000100000000100000", .. Nums(4, 3, 5, 3, 3, 0, 15, 8, 8, 1, 12, 12, 7, 7, 7, 0, 0, 2, 2, 9, 9, 9, 4, 4, 4)],
                (i, s) => ([TxLine(s)], TxNext(i, s))),
            Description = "A UART sends a number down a single wire. The line rests at 1.\n\nSEND is a one-tick pulse. On the tick after it, TX sends a start bit (0), then D0, D1, D2 and D3 on the next four ticks, as they were on the SEND tick. Then the line goes back to 1, which doubles as the stop bit.\n\nHint: keep the four data bits, flipped, in REGs that shift one place on each tick, so the zeros that come in come out as the resting 1." },
        new() { Id = "sl-rx", Kind = LevelKind.Lesson, Chapter = "Serial link", Title = "UART receiver", Unlocks = "RX4",
            Inputs = ["RX"], Outputs = [.. Pins("D", 4), "READY"],
            Sequence = Seq(["1100101111101110101100111"], (i, s) => (Bools(s, 5), RxNext(i[0], s))),
            Description = "Now the other end of the wire. While the line rests at 1, a 0 is a start bit, and the next four ticks bring D0, D1, D2 and D3.\n\nOn the tick after the last data bit, show all four on D0 to D3 and make READY 1 for that one tick. Keep D0 to D3 until the next frame is complete.\n\nHint: a busy flag, a counter for the data bits, three REGs remembering the last samples, and four HOLDs." },
        new() { Id = "sl-com", Kind = LevelKind.Lesson, Chapter = "Serial link", Title = "Serial port", Unlocks = "COM",
            Inputs = ["D", "A0", "WE", "RD", "RX"], InputWidths = [4, 1, 1, 1, 1], Outputs = ["Q", "TX", "INT"], OutputWidths = [4, 1, 1],
            Sequence = Run([4, 1, 1, 1, 1], [4, 1, 1],
                [[6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 9, 0, 0, 0, 0, 0, 0, 0],
                 P("000000000011100000000000"), P("100000000000000010000000"), P("000000000011110000000010"),
                 P("101101111111111110011011")],
                (v, s) => ([ComRead((int)s, v[1] == 1), ComLine((int)s) ? 1 : 0, (int)(s >> 17 & 1)], ComNext((int)s, v[0], v[1] == 1, v[2] == 1, v[3] == 1, v[4] == 1))),
            Description = "Put a transmitter and a receiver on the bus, like the keyboard: a serial port.\n\nA write (WE) to address 0 sends D down TX. A word arriving on RX raises a mail flag, the way a key press does: Q shows the last word received when A0 is 0 and the flag when A0 is 1, and reading the word (RD at A0 = 0) clears the flag. INT shows the flag as well.\n\nHint: TX4 and RX4 do the line. The flag is an IRQ whose REQ is the receiver's READY, and a MUX4 picks between the word and the flag." },
        new() { Id = "sl-pc", Kind = LevelKind.Lesson, Chapter = "Serial link", Title = "Online PC", StartsFrom = Programs.IntLevel,
            Inputs = ["KEY", "DOWN", "RX"], InputWidths = [4, 1, 1], Outputs = ["PC", "ACC", "OUT", "TX"], OutputWidths = [4, 4, 4, 1],
            Disk = Programs.DiskImage(NetTest),
            Sequence = MachineTest(Programs.NetLevel, NetTest, 100, [], [(20, 5), (45, 9), (72, 14)]),
            Description = "Connect your computer to another one. It starts as your interrupt PC, with a wire in (RX) and a wire out (TX).\n\nThe serial port lives in page 4: the memory map's COM select AND the CPU's WE is its WE, the same with RD, the CPU's A0 its A0, and ACC its D. It reads onto DIN through a BUF4 like the other devices. RX and TX go to the terminals.\n\nThe test's remote computer sends three words. The test program shows each one and sends back one more.\n\nLeave the DISK blank: the test puts its own program on it." },

        // ---------- Contracts: real devices for (fictional) clients ----------
        new() { Id = "fridge-door", Kind = LevelKind.Contract, Budget = 15, Title = "Fridge door module",
            Client = "FrostLine Appliances", Contact = "Mara Lind, product lead", Payout = 150,
            Inputs = ["DOOR", "TIMER"], Outputs = ["LIGHT", "ALARM"],
            Spec = i => [i[0], i[0] && i[1]],
            Description = "Our new smart fridge needs its door logic.\n\nWhen the DOOR is open (1), the LIGHT comes on. TIMER goes to 1 once the door has been open for 30 seconds: if the door is open and the timer has run out, sound the ALARM." },
        new() { Id = "brew", Kind = LevelKind.Contract, Budget = 30, Title = "Espresso interlock",
            Client = "Brewmaster", Contact = "Teo Vance, hardware", Payout = 200,
            Inputs = ["WATER", "BEANS", "CUP", "BUTTON"], Outputs = ["BREW", "REFILL"],
            Spec = i => [i[0] && i[1] && i[2] && i[3], !i[0] || !i[1]],
            Description = "Customers keep brewing onto the drip tray.\n\nOnly BREW when there is WATER, there are BEANS, a CUP is in place and the BUTTON is pressed. Light the REFILL lamp whenever the water or the beans run out." },
        new() { Id = "fridge-cool", Kind = LevelKind.Contract, Budget = 24, Title = "Compressor control",
            Client = "FrostLine Appliances", Contact = "Mara Lind, product lead", Payout = 250,
            Inputs = ["TEMP_HI", "DEFROST", "DOOR"], Outputs = ["COOL", "FAN"],
            Spec = i => { bool cool = i[0] && !i[1]; return [cool, cool || i[2]]; },
            Description = "The door module was perfect. Now the cooling.\n\nRun the compressor (COOL) when the temperature is too high (TEMP_HI), but never during a DEFROST cycle. The FAN runs whenever the compressor does, and also while the DOOR is open so cold air keeps circulating." },
        new() { Id = "garage", Kind = LevelKind.Contract, Budget = 40, Title = "Garage door safety",
            Client = "SafeHaven Doors", Contact = "Ruth Okafor, safety engineer", Payout = 300, MinCredits = 250,
            Inputs = ["OPEN", "CLOSE", "BLOCKED"], Outputs = ["UP", "DOWN"],
            Spec = i => [i[0] || (i[1] && i[2]), i[1] && !i[2] && !i[0]],
            Description = "Safety first. The door has two buttons and a light beam that reports BLOCKED when something is under it.\n\nDrive the motor UP when OPEN is pressed, or when CLOSE is pressed but the path is blocked (back off!). Drive it DOWN only when CLOSE is pressed, nothing is blocking, and OPEN is not pressed." },
        new() { Id = "keypad", Kind = LevelKind.Contract, Budget = 35, Title = "Keypad lock",
            Client = "Harbor Security", Contact = "Ines Duarte, field ops", Payout = 350, MinCredits = 250,
            Inputs = ["K0", "K1", "K2", "ARMED"], Outputs = ["UNLOCK", "ALARM"],
            Spec = i => { bool code = i[0] && !i[1] && i[2]; return [code, i[3] && !code]; },
            Description = "Our warehouse keypad sends a 3-bit code on K0 (low bit) to K2. The secret code is 5, which is 101 in binary.\n\nUNLOCK when the code is exactly 5. If the system is ARMED and the code is wrong, raise the ALARM." },
        new() { Id = "elevator", Kind = LevelKind.Contract, Budget = 30, Title = "Floor arrival",
            Client = "Skyward Lifts", Contact = "Jun Park, controls", Payout = 400, MinCredits = 700,
            Inputs = ["CUR0", "CUR1", "CUR2", "DST0", "DST1", "DST2"], Outputs = ["STOP"],
            Spec = i => [N(i, 0, 3) == N(i, 3, 3)],
            Description = "Our lifts serve 8 floors. The car reports its current floor on CUR (3 bits, CUR0 is the low bit) and the passenger's destination on DST.\n\nSignal STOP when the car has arrived at the destination floor." },
        new() { Id = "icemaker", Kind = LevelKind.Contract, Budget = 30, Title = "Ice dispenser",
            Client = "FrostLine Appliances", Contact = "Mara Lind, product lead", Payout = 380, MinCredits = 700,
            Inputs = ["MODE", "CUBED", "CRUSHED", "LOCK"], Outputs = ["CHUTE"],
            Spec = i => [!i[3] && (i[0] ? i[2] : i[1])],
            Description = "Premium models dispense two kinds of ice.\n\nMODE picks the type: 0 means cubed, 1 means crushed. Open the CHUTE when the selected type is requested (CUBED or CRUSHED), unless the child LOCK is on." },
        new() { Id = "vending", Kind = LevelKind.Contract, Budget = 50, Title = "Coin counter",
            Client = "CoinOp Vending", Contact = "Sal Moreno, owner", Payout = 450, MinCredits = 700,
            Inputs = ["A0", "A1", "B0", "B1"], Outputs = ["T0", "T1", "T2", "VEND"],
            Spec = i => { int t = N(i, 0, 2) + N(i, 2, 2); return [Bit(t, 0), Bit(t, 1), Bit(t, 2), t >= 3]; },
            Description = "Our machines take coins in two slots. Each slot reports how many coins it holds, 0 to 3, as a 2-bit number (A1 A0 and B1 B0).\n\nShow the TOTAL on T2 T1 T0 and VEND once the total reaches 3 coins, the price of a snack." },
        new() { Id = "crossing", Kind = LevelKind.Contract, Budget = 40, Title = "Pedestrian crossing",
            Client = "Metro Transit", Contact = "Dana Wiik, traffic systems", Payout = 500, MinCredits = 700,
            Inputs = ["WALK", "NIGHT", "SIREN"], Outputs = ["WALK_GO", "CAR_GO", "ALL_RED"],
            Spec = i => { bool walk = i[0] && !i[1] && !i[2]; return [walk, !walk && !i[2], i[2]]; },
            Description = "A crossing for a busy street.\n\nPedestrians get WALK_GO when someone pressed WALK, except at NIGHT (the crossing is closed) and whenever an emergency SIREN is near. Cars get CAR_GO whenever pedestrians don't, except during a siren: then every light shows ALL_RED." },

        // ---------- More jobs for the random contract board ----------
        new() { Id = "seatbelt", Kind = LevelKind.Contract, Budget = 20, Title = "Seatbelt chime",
            Client = "Northway Motors", Contact = "Ola Brandt, cabin electronics", Payout = 160,
            Inputs = ["IGNITION", "SEAT", "BELT"], Outputs = ["CHIME"],
            Spec = i => [i[0] && i[1] && !i[2]],
            Description = "Every car needs one.\n\nSound the CHIME when the IGNITION is on and someone is in the SEAT, but their BELT isn't buckled." },
        new() { Id = "stairs", Kind = LevelKind.Contract, Budget = 24, Title = "Two-way stair light",
            Client = "Casa Lights", Contact = "Pia Romero, installer", Payout = 180,
            Inputs = ["DOWN_SW", "UP_SW", "MASTER"], Outputs = ["LIGHT"],
            Spec = i => [(i[0] ^ i[1]) && !i[2]],
            Description = "A light switch at the bottom of the stairs and one at the top. Flipping either one must toggle the LIGHT.\n\nThe house also has a MASTER off switch: when it's on, the light stays off whatever the stair switches say." },
        new() { Id = "doorbell", Kind = LevelKind.Contract, Budget = 20, Title = "Smart doorbell",
            Client = "Porchlight", Contact = "Eli Hart, firmware", Payout = 170,
            Inputs = ["PRESS", "MOTION", "NIGHT"], Outputs = ["CHIME", "CAMERA", "LAMP"],
            Spec = i => [i[0], i[0] || i[1], i[1] && i[2]],
            Description = "Our doorbell does three things.\n\nCHIME when the button is PRESSed. Turn the CAMERA on when the button is pressed or there is MOTION on the porch. Switch the porch LAMP on for motion, but only at NIGHT." },
        new() { Id = "sprinkler", Kind = LevelKind.Contract, Budget = 26, Title = "Garden sprinkler",
            Client = "GreenThumb", Contact = "Noor Aziz, irrigation", Payout = 190,
            Inputs = ["DRY", "RAIN", "DAY"], Outputs = ["WATER"],
            Spec = i => [i[0] && !i[1] && !i[2]],
            Description = "Water the lawn only when it needs it.\n\nOpen the valve (WATER) when the soil is DRY, it isn't RAINing, and it isn't DAYtime (watering at night wastes less)." },
        new() { Id = "washer", Kind = LevelKind.Contract, Budget = 24, Title = "Washer door lock",
            Client = "Spinner Home", Contact = "Lena Voss, appliance safety", Payout = 260, MinCredits = 250,
            Inputs = ["RUNNING", "WATER", "HANDLE"], Outputs = ["LOCKED", "OPEN"],
            Spec = i => { bool locked = i[0] || i[1]; return [locked, i[2] && !locked]; },
            Description = "Nobody wants a flooded laundry room.\n\nKeep the door LOCKED while the drum is RUNNING or there is still WATER inside. When the HANDLE is pulled and the door isn't locked, OPEN it." },
        new() { Id = "microwave", Kind = LevelKind.Contract, Budget = 32, Title = "Microwave interlock",
            Client = "Kitchenly", Contact = "Omar Said, product safety", Payout = 280, MinCredits = 250,
            Inputs = ["SHUT", "START", "TIME_LEFT"], Outputs = ["HEAT", "LAMP"],
            Spec = i => { bool heat = i[0] && i[1] && i[2]; return [heat, !i[0] || heat]; },
            Description = "The magnetron must never run with the door open.\n\nHEAT only when the door is SHUT, START was pressed and there is TIME_LEFT on the timer. The inside LAMP is on while the door is open, and while heating." },
        new() { Id = "charger", Kind = LevelKind.Contract, Budget = 32, Title = "Battery charger",
            Client = "VoltCell", Contact = "Tariq Lund, power systems", Payout = 300, MinCredits = 250,
            Inputs = ["PLUGGED", "FULL", "HOT"], Outputs = ["CHARGE", "GREEN", "RED"],
            Spec = i => [i[0] && !i[1] && !i[2], i[0] && i[1], i[2]],
            Description = "A charger for our power banks.\n\nCHARGE while PLUGGED in, unless the battery is already FULL or running HOT. Light the GREEN lamp when it's plugged in and full. Light the RED lamp whenever it's too hot." },
        new() { Id = "drone", Kind = LevelKind.Contract, Budget = 24, Title = "Return-to-home",
            Client = "SkyBee Drones", Contact = "Mei Tan, flight software", Payout = 280, MinCredits = 250,
            Inputs = ["BATT_LOW", "NO_SIG", "MANUAL"], Outputs = ["RETURN", "BEEP"],
            Spec = i => [(i[0] || i[1]) && !i[2], i[0]],
            Description = "Our drones keep flying away.\n\nFly home (RETURN) when the battery is low (BATT_LOW) or the controller signal is lost (NO_SIG), unless the pilot has taken MANUAL control. BEEP whenever the battery is low." },
        new() { Id = "pool", Kind = LevelKind.Contract, Budget = 24, Title = "Pool gate alarm",
            Client = "AquaSafe", Contact = "Ivo Petrov, safety", Payout = 260, MinCredits = 250,
            Inputs = ["GATE", "ADULT", "NIGHT"], Outputs = ["ALARM"],
            Spec = i => [i[0] && (!i[1] || i[2])],
            Description = "Kids and pools don't mix.\n\nSound the ALARM when the pool GATE opens and no ADULT is nearby. At NIGHT the alarm sounds for any open gate, adult or not." },
        new() { Id = "voter", Kind = LevelKind.Contract, Budget = 40, Title = "Triple-redundant sensor",
            Client = "Orbital Avionics", Contact = "Freya Holm, avionics", Payout = 480, MinCredits = 700,
            Inputs = ["A", "B", "C"], Outputs = ["VOTE", "FAULT"],
            Spec = i => { int n = (i[0] ? 1 : 0) + (i[1] ? 1 : 0) + (i[2] ? 1 : 0); return [n >= 2, n is 1 or 2]; },
            Description = "Aircraft carry three copies of every critical sensor.\n\nVOTE is whatever at least two of A, B and C agree on. Raise FAULT when the three sensors don't all agree.\n\nHint: count the ones. You have a chip that counts three bits." },
        new() { Id = "parity", Kind = LevelKind.Contract, Budget = 30, Title = "Parity bit",
            Client = "DataStream Networks", Contact = "Sana Iqbal, protocols", Payout = 420, MinCredits = 700,
            Inputs = ["D0", "D1", "D2", "D3"], Outputs = ["PARITY"],
            Spec = i => [i[0] ^ i[1] ^ i[2] ^ i[3]],
            Description = "We add a check bit to every packet so we can spot flipped bits.\n\nPARITY must be 1 when an odd number of D0 to D3 are 1, so the total count of ones (data plus parity) is always even." },
        new() { Id = "decoder", Kind = LevelKind.Contract, Budget = 60, Title = "Sign segment decoder",
            Client = "Lumina Signs", Contact = "Rafael Cruz, LED signs", Payout = 520, MinCredits = 700,
            Inputs = ["S0", "S1", "EN"], Outputs = ["L0", "L1", "L2", "L3"],
            Spec = i => { int s = N(i, 0, 2); return [i[2] && s == 0, i[2] && s == 1, i[2] && s == 2, i[2] && s == 3]; },
            Description = "Our shop sign has four lamps. The controller sends a lamp number on S1 S0 (0 to 3).\n\nLight exactly that lamp (L0 to L3) while the sign is ENabled, and none of them when it isn't." },
        new() { Id = "greenhouse", Kind = LevelKind.Contract, Budget = 30, Title = "Greenhouse climate",
            Client = "GreenThumb", Contact = "Noor Aziz, irrigation", Payout = 450, MinCredits = 700,
            Inputs = ["T0", "T1", "WIND"], Outputs = ["VENT", "HEATER"],
            Spec = i => { int t = N(i, 0, 2); return [t >= 2 && !i[2], t == 0]; },
            Description = "The sprinklers worked out. Now the greenhouse.\n\nThe thermometer reports a temperature level from 0 (cold) to 3 (hot) on T1 T0. Open the VENT at level 2 or above, but never in strong WIND. Run the HEATER at level 0." },
        new() { Id = "mux4", Kind = LevelKind.Contract, Budget = 45, Title = "4-way data selector",
            Client = "DataStream Networks", Contact = "Sana Iqbal, protocols", Payout = 650, MinCredits = 1400,
            Inputs = ["SEL0", "SEL1", "D0", "D1", "D2", "D3"], Outputs = ["OUT"],
            Spec = i => [i[2 + N(i, 0, 2)]],
            Description = "Our router picks one of four data lines.\n\nSEL1 SEL0 is a line number from 0 to 3. Pass that data line (D0 to D3) through to OUT." },
        new() { Id = "pinball", Kind = LevelKind.Contract, Budget = 45, Title = "Score adder",
            Client = "Arcadia Pinball", Contact = "Bea Lindqvist, cabinet hardware", Payout = 650, MinCredits = 1400,
            Inputs = ["A0", "A1", "B0", "B1", "CIN"], Outputs = ["S0", "S1", "COUT"],
            Spec = i => { int t = N(i, 0, 2) + N(i, 2, 2) + (i[4] ? 1 : 0); return [Bit(t, 0), Bit(t, 1), Bit(t, 2)]; },
            Description = "Our score counter is built from 2-bit slices chained together.\n\nAdd A (A1 A0) and B (B1 B0) plus the carry coming in from the slice below (CIN). Output the 2-bit sum on S1 S0 and the carry out to the next slice on COUT." },
        new() { Id = "vault", Kind = LevelKind.Contract, Budget = 36, Title = "Two-person vault",
            Client = "Ironclad Bank", Contact = "Victor Hale, security", Payout = 600, MinCredits = 1400,
            Inputs = ["KEY_A", "KEY_B", "TIMELOCK"], Outputs = ["OPEN", "ALERT"],
            Spec = i => [i[0] && i[1] && !i[2], i[2] && (i[0] || i[1])],
            Description = "Our vault needs two managers turning their keys at the same time.\n\nOPEN only when KEY_A and KEY_B are both turned and the TIMELOCK isn't active. If anyone turns a key while the time lock is active, send an ALERT to the security desk." },

        // ---------- Clocked contracts (need the memory chapter) ----------
        new() { Id = "bike-light", Kind = LevelKind.Contract, Budget = 12, Title = "Bike light",
            Client = "Pedalo Bikes", Contact = "Finn Ekberg, e-bikes", Payout = 140,
            Inputs = ["DARK", "MOVING", "BUTTON"], Outputs = ["LIGHT"],
            Spec = i => [i[2] || (i[0] && i[1])],
            Description = "Our e-bike headlight should look after itself.\n\nSwitch the LIGHT on when it's DARK and the bike is MOVING. The rider can also force it on with the BUTTON at any time." },
        new() { Id = "dryer", Kind = LevelKind.Contract, Budget = 10, Title = "Hand dryer",
            Client = "DryJet", Contact = "Kim Sandoval, product design", Payout = 130,
            Inputs = ["HANDS", "HOT"], Outputs = ["FAN", "HEATER"],
            Spec = i => [i[0], i[0] && !i[1]],
            Description = "A dryer for public washrooms.\n\nRun the FAN while HANDS are under it. The HEATER runs too, except when the element is already too HOT." },
        new() { Id = "gray", Kind = LevelKind.Contract, Budget = 14, Title = "Rotary encoder",
            Client = "Rotor Instruments", Contact = "Hugo Feld, sensors", Payout = 400, MinCredits = 700,
            Inputs = ["B0", "B1", "B2"], Outputs = ["G0", "G1", "G2"],
            Spec = i => [i[0] ^ i[1], i[1] ^ i[2], i[2]],
            Description = "Our volume knob reports its position as a 3-bit number on B2 B1 B0. When two bits flip at once, the reader sometimes catches one before the other and the volume jumps.\n\nConvert the position to Gray code, where only one bit changes per step: G2 = B2, G1 = B2 XOR B1 and G0 = B1 XOR B0." },
        new() { Id = "press", Kind = LevelKind.Contract, Budget = 20, Title = "Press detector",
            Client = "Porchlight", Contact = "Eli Hart, firmware", Payout = 460, MinCredits = 700, Requires = ["m-delay"],
            Inputs = ["PRESS"], Outputs = ["PULSE"],
            Sequence = Seq(["0111001101000111"], (i, s) => ([i[0] && s == 0], i[0] ? 1 : 0)),
            Description = "Holding the doorbell button rings it over and over. We only want one ring per press.\n\nSend a PULSE on the tick the button goes from released to PRESSed, and only on that tick." },
        new() { Id = "blinker", Kind = LevelKind.Contract, Budget = 24, Title = "Turn signal",
            Client = "Northway Motors", Contact = "Ola Brandt, cabin electronics", Payout = 500, MinCredits = 700, Requires = ["m-toggle"],
            Inputs = ["TURN"], Outputs = ["LAMP"],
            Sequence = Seq(["0111111100111110"], (i, s) => ([s == 1], i[0] ? 1 - s : 0)),
            Description = "The seatbelt chime was spot on. Now the indicator.\n\nWhile the TURN stalk is on, the LAMP blinks: on one tick, off the next, starting with off. When the stalk goes back, the lamp turns off and the next blink starts from off again." },
        new() { Id = "turnstile", Kind = LevelKind.Contract, Budget = 30, Title = "Metro turnstile",
            Client = "Metro Transit", Contact = "Dana Wiik, traffic systems", Payout = 520, MinCredits = 700, Requires = ["m-hold"],
            Inputs = ["COIN", "PUSH"], Outputs = ["OPEN"],
            Sequence = Seq(["0100001000100100", "0010010100110010"], (i, s) => ([s == 1], i[0] ? 1 : i[1] ? 0 : s)),
            Description = "The classic.\n\nThe turnstile starts locked. A COIN unlocks it (OPEN from the next tick). Pushing through (PUSH) while it's open locks it again. Pushing a locked turnstile does nothing, and a coin always wins if both happen at once." },
        new() { Id = "traffic", Kind = LevelKind.Contract, Budget = 50, Title = "Traffic light cycle",
            Client = "Metro Transit", Contact = "Dana Wiik, traffic systems", Payout = 650, MinCredits = 1400, Requires = ["m-count"],
            Inputs = ["RUN"], Outputs = ["GREEN", "AMBER", "RED"],
            Sequence = Seq(["1111111101111111"], (i, s) => ([s == 0, s is 1 or 3, s is 2 or 3], i[0] ? (s + 1) & 3 : s)),
            Description = "A four-phase traffic light: GREEN, then AMBER, then RED, then RED and AMBER together, then back to GREEN.\n\nThe light moves to the next phase on every tick while RUN is on, and stays put while it's off. It starts on GREEN." },
        new() { Id = "credit", Kind = LevelKind.Contract, Budget = 50, Title = "Coin credit",
            Client = "CoinOp Vending", Contact = "Sal Moreno, owner", Payout = 620, MinCredits = 1400, Requires = ["m-count"],
            Inputs = ["COIN"], Outputs = ["VEND"],
            Sequence = Seq(["0101101100111010"], (i, s) => ([i[0] && s == 2], i[0] ? (s == 2 ? 0 : s + 1) : s)),
            Description = "The coin counter was a hit. The new machines take one coin at a time.\n\nCount the coins as they come in. On the tick the third coin arrives, VEND, and start counting from zero again." },

        new() { Id = "debounce", Kind = LevelKind.Contract, Budget = 16, Title = "Button debouncer",
            Client = "Arcadia Pinball", Contact = "Bea Lindqvist, cabinet hardware", Payout = 460, MinCredits = 700, Requires = ["m-delay"],
            Inputs = ["IN"], Outputs = ["OUT"],
            Sequence = Seq(["0101100111011110"], (i, s) => ([i[0] && s == 1], i[0] ? 1 : 0)),
            Description = "Our flipper buttons chatter: one press flickers on and off for a moment before it settles.\n\nOnly pass a press through when it's real: OUT is 1 on a tick where IN is 1 and was also 1 on the tick before." },

        // ---------- Board jobs for the processor era: buses, arithmetic and registers ----------
        new() { Id = "checksum", Kind = LevelKind.Contract, Budget = 20, Title = "Packet checksum",
            Client = "NetCore Routers", Contact = "Amir Haddad, firmware", Payout = 420, MinCredits = 700, Requires = ["a-bus"],
            Inputs = ["A", "B"], InputWidths = [4, 4], Outputs = ["C"], OutputWidths = [4],
            Spec = i => B4(N(i, 0, 4) ^ N(i, 4, 4), 4), Cases = Cases(8, 24, 501, 0, 255, 0x0F, 0xF0, 0x5A, 0xA5),
            Description = "Our routers check every packet. The checksum of two 4-bit words is A XOR B, bit by bit: C0 = A0 XOR B0, and so on.\n\nA and B come in on buses; C goes out on one." },
        new() { Id = "popcount", Kind = LevelKind.Contract, Budget = 40, Title = "Bit counter",
            Client = "NetCore Routers", Contact = "Amir Haddad, firmware", Payout = 480, MinCredits = 700, Requires = ["a-bus"],
            Inputs = ["A"], InputWidths = [4], Outputs = ["N"], OutputWidths = [4],
            Spec = i => B4(i.Take(4).Count(b => b), 4),
            Description = "Our error checker needs to know how many bits of a word are 1.\n\nN (0 to 4) is the number of 1s in A.\n\nHint: a full adder adds three single bits. Add up the bits, then add the partial sums." },
        new() { Id = "shifter", Kind = LevelKind.Contract, Budget = 30, Title = "Scrolling ticker",
            Client = "Lumina Signs", Contact = "Rafael Cruz, LED signs", Payout = 500, MinCredits = 700, Requires = ["a-bus", "m-delay"],
            Inputs = ["IN"], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Ticks(1, [1, 0, 1, 1, 0, 0, 0, 1, 1, 1, 1, 0, 1, 0, 0, 0], (i, s) => (B4(s, 4), ((s << 1) | (i[0] ? 1 : 0)) & 15)),
            Description = "Our ticker scrolls text one column per tick. Every tick, shift the 4 stored bits up by one: the new bit from IN goes into Q0, Q0 moves to Q1, and so on. Q3 falls off the end.\n\nQ starts at 0. This is a shift register." },
        new() { Id = "highscore", Kind = LevelKind.Contract, Budget = 90, Title = "High-score keeper",
            Client = "Arcadia Pinball", Contact = "Bea Lindqvist, cabinet hardware", Payout = 650, MinCredits = 1400, Requires = ["a-sub", "u-mux4"],
            Inputs = ["A", "B"], InputWidths = [4, 4], Outputs = ["MAX"], OutputWidths = [4],
            Spec = i => B4(Math.Max(N(i, 0, 4), N(i, 4, 4)), 4), Cases = Cases(8, 24, 502, 0, 255, 0x0F, 0xF0, 0x55, 0x56, 0x65, 0x9E),
            Description = "The table shows the higher of two scores. MAX is the bigger of A and B (either one when they're equal).\n\nHint: subtract and look at the carry. When subtracting, it's 1 exactly when A is at least B. HIGH gives a steady 1." },
        new() { Id = "distance", Kind = LevelKind.Contract, Budget = 140, Title = "Distance meter",
            Client = "Rotor Instruments", Contact = "Hugo Feld, sensors", Payout = 750, MinCredits = 1400, Requires = ["a-sub", "u-mux4"],
            Inputs = ["A", "B"], InputWidths = [4, 4], Outputs = ["D"], OutputWidths = [4],
            Spec = i => B4(Math.Abs(N(i, 0, 4) - N(i, 4, 4)), 4), Cases = Cases(8, 24, 503, 0, 255, 0x0F, 0xF0, 0x37, 0x73, 0x88),
            Description = "Two position sensors, A and B. We need how far apart they are: D = A − B or B − A, whichever isn't negative.\n\nHint: work out both, then let the carry decide. HIGH gives a steady 1." },
        new() { Id = "totaliser", Kind = LevelKind.Contract, Budget = 90, Title = "Coin totaliser",
            Client = "CoinOp Vending", Contact = "Sal Moreno, owner", Payout = 700, MinCredits = 1400, Requires = ["r-reg4", "a-add4"],
            Inputs = ["COIN", "CLEAR"], InputWidths = [4, 1], Outputs = ["TOTAL"], OutputWidths = [4],
            Sequence = Ticks(5, [2, 3, 0, 5, 16, 1, 1, 4, 0, 8, 7, 16, 9, 9, 0, 3],
                (i, s) => (B4(s, 4), i[4] ? 0 : (s + N(i, 0, 4)) & 15)),
            Description = "The new machines take coins worth 0 to 15 and keep a running total.\n\nOn every tick, add COIN to TOTAL (wrapping past 15, the display only has one digit). On a tick where CLEAR is 1, set TOTAL back to 0 instead.\n\nTOTAL starts at 0.\n\nHint: a REG4 whose LOAD is held at 1 stores every tick. HIGH gives a steady 1." },
        // The computer era: jobs for the bus.
        new() { Id = "mirror", Kind = LevelKind.Contract, Budget = 5, Title = "Sprite mirror",
            Client = "Lumen Games", Contact = "Kira Sato, tech art", Payout = 300, MinCredits = 250, Requires = ["a-bus"],
            Inputs = ["D"], InputWidths = [4], Outputs = ["Q"], OutputWidths = [4],
            Spec = i => [i[3], i[2], i[1], i[0]],
            Description = "Our game characters face right. To make them walk left we flip their sprites, 4 pixels at a time.\n\nQ is D with its bits in the opposite order: D0 goes to Q3, D1 to Q2, and so on." },
        new() { Id = "port-select", Kind = LevelKind.Contract, Budget = 30, Title = "Printer port",
            Client = "Inkwell Printers", Contact = "Odile Marchand, interfaces", Payout = 420, MinCredits = 700, Requires = ["bus-dec"],
            Inputs = ["P", "A", "WE"], InputWidths = [4, 4, 1], Outputs = ["STROBE"],
            Spec = i => [i[8] && N(i, 0, 4) == 2 && N(i, 4, 4) == 5],
            Description = "Our printers plug into home computers that put every device on the bus. The printer listens at page 2, address 5.\n\nRaise STROBE on a write (WE is 1) to exactly that address, and never otherwise." },
        new() { Id = "bus-fault", Kind = LevelKind.Contract, Budget = 25, Title = "Bus fault",
            Client = "Orbital Avionics", Contact = "Freya Holm, avionics", Payout = 480, MinCredits = 700, Requires = ["bus-map"],
            Inputs = ["P", "RD", "WE"], InputWidths = [4, 1, 1], Outputs = ["FAULT"],
            Spec = i => [(i[4] || i[5]) && N(i, 0, 4) >= 3],
            Description = "In orbit, a stray read from an empty page can crash a flight computer. Ours maps its devices to pages 0, 1 and 2 only.\n\nRaise FAULT when the processor reads (RD) or writes (WE) anywhere in pages 3 to 15." },
        new() { Id = "arbiter", Kind = LevelKind.Contract, Budget = 40, Title = "Bus arbiter",
            Client = "NetCore Routers", Contact = "Amir Haddad, firmware", Payout = 650, MinCredits = 1400, Requires = ["m-hold"],
            Inputs = ["REQ0", "REQ1"], Outputs = ["GNT0", "GNT1"],
            Sequence = Seq(["0110111011000111", "0011011110110101"], (i, s) =>
            {
                bool g0 = i[0] && (!i[1] || s == 1), g1 = i[1] && (!i[0] || s == 0);
                return ([g0, g1], g0 ? 0 : g1 ? 1 : s);
            }),
            Description = "Two network chips share one bus in our router, and only one may use it at a time.\n\nA chip that wants the bus raises its REQ and may use it while its GNT is 1. If only one asks, it gets the bus. If both ask, the one that didn't have it last gets it, so neither waits forever. At the start, chip 0 counts as the last one to have had it. Never grant both." },

        // Bitsy Robotics: a garage startup and its parcel robot, from the first job to the production run.
        new() { Id = "bitsy-bump", Kind = LevelKind.Contract, Budget = 20, Story = true, Title = "Bumpers",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 200,
            Inputs = ["BUMP_L", "BUMP_R"], Outputs = ["STOP", "TURN_L", "TURN_R"],
            Spec = i => [i[0] || i[1], i[1] && !i[0], i[0] && !i[1]],
            Description = "We're two people in a garage building Bitsy, a little robot that carries parcels around offices. Our prototype keeps driving into walls.\n\nBitsy has a bumper on each side. STOP whenever either one is pressed. If only the left bumper (BUMP_L) hits, TURN_R away from it; if only the right one hits, TURN_L. If both hit, just stop." },
        new() { Id = "bitsy-line", Kind = LevelKind.Contract, Budget = 20, Story = true, Title = "Line follower",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 240, Requires = ["bitsy-bump"],
            Inputs = ["SEN_L", "SEN_C", "SEN_R"], Outputs = ["MOTOR_L", "MOTOR_R", "LOST"],
            Spec = i => [i[1] || i[2], i[1] || i[0], !i[0] && !i[1] && !i[2]],
            Description = "No more dents in the walls, thank you! Next, Bitsy should follow the tape lines we stuck on the office floor.\n\nThree sensors look down: SEN_L, SEN_C and SEN_R are 1 when they see the line. Run the left motor (MOTOR_L) when the centre or right sensor sees it, and the right motor (MOTOR_R) when the centre or left one does. That steers Bitsy back onto the line. If no sensor sees it, Bitsy is LOST." },
        new() { Id = "bitsy-battery", Kind = LevelKind.Contract, Budget = 24, Story = true, Title = "Battery check",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 320, MinCredits = 250, Requires = ["bitsy-line"],
            Inputs = ["B0", "B1", "DOCKED"], Outputs = ["GO_HOME", "CHARGE", "LOW"],
            Spec = i => { int b = N(i, 0, 2); return [b <= 1 && !i[2], i[2] && b < 3, b == 0]; },
            Description = "We showed Bitsy to our first real customer, and it ran out of power halfway across their office. Embarrassing.\n\nThe battery reports its level from 0 (empty) to 3 (full) on B1 B0. At level 1 or below, GO_HOME unless Bitsy is already DOCKED. While docked, CHARGE until the level reaches 3. Light the LOW lamp at level 0." },
        new() { Id = "bitsy-brake", Kind = LevelKind.Contract, Budget = 32, Story = true, Title = "Safe distance",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 460, MinCredits = 700, Requires = ["bitsy-battery"],
            Inputs = ["D0", "D1", "S0", "S1"], Outputs = ["BRAKE"],
            Spec = i => [N(i, 0, 2) < N(i, 2, 2)],
            Description = "Good news: we signed our first customer, and Bitsy now drives between real people with real coffee.\n\nThe front sensor reports the distance to whatever is ahead on D1 D0 (0 to 3), and the wheels report the speed on S1 S0 (0 to 3). BRAKE when the distance is less than the speed." },
        new() { Id = "bitsy-warn", Kind = LevelKind.Contract, Budget = 22, Story = true, Title = "Bump memory",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 520, MinCredits = 700, Requires = ["bitsy-brake", "m-hold"],
            Inputs = ["HIT", "RESET"], Outputs = ["WARN"],
            Sequence = Seq(["0100000010001000", "0000100000000110"], (i, s) => ([s == 1], i[1] ? 0 : i[0] ? 1 : s)),
            Description = "A customer says Bitsy nudged their desk while nobody was watching. They want to know when it happens.\n\nWhen HIT is 1, turn the WARN lamp on from the next tick and keep it on, even after the bump is over, until someone presses RESET. If both happen on the same tick, RESET wins." },
        new() { Id = "bitsy-parcels", Kind = LevelKind.Contract, Budget = 80, Story = true, Title = "Parcel slots",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 950, MinCredits = 1400, Requires = ["bitsy-warn", "m-count"],
            Inputs = ["LOAD", "DROP"], Outputs = ["FULL", "EMPTY"],
            Sequence = Seq(["1101100011101000", "0000110110010111"], (i, s) =>
                ([s == 3, s == 0], i[0] && !i[1] ? Math.Min(s + 1, 3) : i[1] && !i[0] ? Math.Max(s - 1, 0) : s)),
            Description = "Bitsy is going into production! One last job before the first hundred roll off the line.\n\nBitsy carries up to 3 parcels. Keep count: LOAD adds one and DROP takes one away. The count can't go above 3 or below 0, and if both happen on the same tick it stays the same. Light FULL at 3 parcels and EMPTY at 0. The count starts at 0." },

        // Bitsy Robotics, a year later: the robot gets a brain. These jobs are programs for the processor the
        // player built in the CPU core lesson; ACC drives Bitsy's status lights.
        new() { Id = "bp-hello", Kind = LevelKind.Contract, Story = true, Title = "Hello, brain",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 600, MinCredits = 1400, Requires = ["bitsy-parcels", Programs.CoreLevel],
            Inputs = CoreInputs, InputWidths = [1, 1, 1, 4], Outputs = CoreOutputs, OutputWidths = [4, 4],
            Program = new([0, 5, 9], []),
            Description = "It's been a year. Bitsy sells, but every new trick means a new board, and we're out of room. Then we saw your processor: one board, and the behaviour lives in a program. Let's try it.\n\nBitsy's status light shows ACC. As a first test, make it show 5, then 9, and stay on 9.\n\nWrite one instruction per line, like LDI 5. Line 0 runs first, then line 1 and so on; after line 15 the processor wraps round to line 0. To stop, end with a JMP to its own line." },
        new() { Id = "bp-countdown", Kind = LevelKind.Contract, Story = true, Title = "Countdown",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 750, MinCredits = 1400, Requires = ["bp-hello"],
            Inputs = CoreInputs, InputWidths = [1, 1, 1, 4], Outputs = CoreOutputs, OutputWidths = [4, 4],
            Program = new([0, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0], []),
            Description = "It works! Now something a board can't easily do: Bitsy counts down before it sets off, so people can step aside.\n\nCount ACC down from 9 to 0, then stop at 0.\n\nHint: a loop. SUB 1, then jump back, until JZ sees zero. A JMP to its own line stops the program." },
        new() { Id = "bp-blink", Kind = LevelKind.Contract, Story = true, Title = "Hazard lights",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 800, MinCredits = 1400, Requires = ["bp-countdown"],
            Inputs = CoreInputs, InputWidths = [1, 1, 1, 4], Outputs = CoreOutputs, OutputWidths = [4, 4],
            Program = new([0], [15, 0]),
            Description = "When Bitsy is stuck, its lights should flash: all on (15), all off (0), on, off, for as long as it runs.\n\nA program that never ends is fine here. It's what most programs in machines do." },
        new() { Id = "bp-odometer", Kind = LevelKind.Contract, Story = true, Title = "Odometer",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 900, MinCredits = 1400, Requires = ["bp-blink"],
            Inputs = CoreInputs, InputWidths = [1, 1, 1, 4], Outputs = CoreOutputs, OutputWidths = [4, 4],
            Program = new([], [0, 2, 4, 6, 8, 10, 12, 14]),
            Description = "The wheel sensor ticks every 10 cm, and the display counts in twos: 0, 2, 4 up to 14, then back to 0 and on again.\n\nYou'll be surprised how short this can be. What happens when you add 2 to 14 on 4 bits?" },
        new() { Id = "bp-patrol", Kind = LevelKind.Contract, Story = true, Title = "Patrol lights",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 2000, MinCredits = 1400, Requires = ["bp-odometer"],
            Inputs = CoreInputs, InputWidths = [1, 1, 1, 4], Outputs = CoreOutputs, OutputWidths = [4, 4],
            Program = new([0], [1, 2, 4, 8, 4, 2]),
            Description = "Bitsy 2 is nearly ready, with your processor inside. Next up: the light bar. One light runs from end to end and back, like a scanner: 1, 2, 4, 8, 4, 2, then 1 again, forever.\n\nThe four lights are the four bits of ACC." },

        // Bitsy 2: programs that read the robot's sensors and drive its motors through CPU core 2.
        new() { Id = "b2-echo", Kind = LevelKind.Contract, Story = true, Title = "Remote control",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 900, MinCredits = 1400, Requires = ["bp-patrol", "io-cpu"],
            Inputs = Core2Inputs, InputWidths = [1, 1, 1, 1, 4, 4], Outputs = Core2Outputs, OutputWidths = [4, 4, 4],
            Program = ProgramJob.React([3, 0, 9, 15, 6, 1], s => s),
            Description = "Bitsy 2 has your new core inside, wired to the robot: the radio receiver on IN, the four motor and light outputs on OUT.\n\nFirst, plain remote control: whatever comes in on IN goes straight out on OUT. The radio changes its value every 24 ticks, and by the end of each stretch OUT must show it." },
        new() { Id = "b2-bumper", Kind = LevelKind.Contract, Story = true, Title = "Bumper reflex",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 1000, MinCredits = 1400, Requires = ["b2-echo"],
            Inputs = Core2Inputs, InputWidths = [1, 1, 1, 1, 4, 4], Outputs = Core2Outputs, OutputWidths = [4, 4, 4],
            Program = ProgramJob.React([0, 1, 0, 2, 3, 0, 2], s => s == 0 ? 3 : 0),
            Description = "Remember the bumper board you built for the first Bitsy? Now it's a few lines of code.\n\nIN: bit 0 is the left bumper, bit 1 the right one. OUT: bits 0 and 1 drive the two motors.\n\nWhile no bumper is pressed, drive (OUT = 3). As soon as either one is, stop (OUT = 0)." },
        new() { Id = "b2-battery", Kind = LevelKind.Contract, Story = true, Title = "Battery saver",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 1100, MinCredits = 1400, Requires = ["b2-bumper"],
            Inputs = Core2Inputs, InputWidths = [1, 1, 1, 1, 4, 4], Outputs = Core2Outputs, OutputWidths = [4, 4, 4],
            Program = ProgramJob.React([15, 9, 4, 3, 7, 1, 0, 12], s => s < 4 ? 8 : 3),
            Description = "IN now carries the battery level, 0 (empty) to 15 (full).\n\nAbove 3, keep driving: OUT = 3. At 3 or below, head for the charger: OUT = 8 (bit 3 is the go-home signal).\n\nHint: there's no compare instruction. Which bits does a number below 4 have?" },
        new() { Id = "b2-line", Kind = LevelKind.Contract, Story = true, Title = "Line follower 2",
            Client = "Bitsy Robotics", Contact = "Juno Reyes, founder", Payout = 2500, MinCredits = 1400, Requires = ["b2-battery"],
            Inputs = Core2Inputs, InputWidths = [1, 1, 1, 1, 4, 4], Outputs = Core2Outputs, OutputWidths = [4, 4, 4],
            Program = ProgramJob.React([2, 1, 2, 4, 0, 2, 4, 1], s => s switch { 2 => 3, 1 => 2, 4 => 1, _ => 0 }),
            Description = "The job that started it all, back as a program: follow the tape on the floor. This is the last one before Bitsy 2 ships.\n\nIN: bit 0 is the left sensor, bit 1 the centre, bit 2 the right. One of them sees the line, or none.\n\nOUT: centre → 3 (straight ahead), left → 2 (turn left), right → 1 (turn right), no line → 0 (stop).\n\nYour program has 16 lines and 24 ticks to answer each reading. Keep it tight." },

        // Kestrel Computers: a home computer from the bus up, ending with the player's own PC on sale.
        new() { Id = "k-clash", Kind = LevelKind.Contract, Budget = 40, Story = true, Title = "Bus clash detector",
            Client = "Kestrel Computers", Contact = "Lea Fischer, board design", Payout = 600, MinCredits = 700, Requires = ["bus-or"],
            Inputs = ["X", "OX", "Y", "OY"], InputWidths = [4, 1, 4, 1], Outputs = ["BUS", "CLASH"], OutputWidths = [4, 1],
            Spec = i => [.. B4((i[4] ? N(i, 0, 4) : 0) | (i[9] ? N(i, 5, 4) : 0), 4), i[4] && i[9]],
            Description = "Kestrel builds home computers, and our next one is the first with a shared bus. My engineers keep wiring two chips onto it at once.\n\nTwo devices, X and Y, each with an output enable, OX and OY. BUS is what the bus carries: X while OX is 1 and Y while OY is 1, ORed together. Raise CLASH whenever both are enabled at once, so the test rig can flag the board." },
        new() { Id = "k-card", Kind = LevelKind.Contract, Budget = 360, Story = true, Title = "Memory card",
            Client = "Kestrel Computers", Contact = "Lea Fischer, board design", Payout = 800, MinCredits = 1400, Requires = ["k-clash", "bus-ram"],
            Inputs = ["P", "A", "D", "WE"], InputWidths = [4, 4, 4, 1], Outputs = ["Q"], OutputWidths = [4],
            Sequence = Run([4, 4, 4, 1], [4],
                [[3, 3, 0, 3, 3, 1, 3, 3, 2, 3, 3, 3], [5, 9, 5, 5, 9, 9, 2, 2, 2, 2, 5, 9], [7, 4, 1, 0, 0, 15, 11, 0, 6, 0, 0, 0], P("110001101000")],
                (v, s) => ([v[0] == 3 ? W4(s, v[1]) : 0], v[3] == 1 && v[0] == 3 ? Put(s, v[1], v[2]) : s)),
            Description = "Our customers want more memory, so we're selling a plug-in card: 16 more words that live in page 3.\n\nQ shows the word at address A while P is 3, and 0 otherwise, so the card stays off the bus. On a tick where WE is 1 and P is 3, D is written to address A. Every word starts at 0." },
        new() { Id = "k-fib", Kind = LevelKind.Contract, Story = true, Title = "Fibonacci",
            Client = "Kestrel Computers", Contact = "Lea Fischer, board design", Payout = 1000, MinCredits = 1400, Requires = ["k-card", Programs.RamLevel],
            Inputs = ["OP", "N"], Outputs = ["PC", "ACC"],
            Program = new([0], FibCycle, 128) { Core = Programs.RamLevel },
            Description = "Time for the CPU itself. Our engineers want a burn-in test that keeps the memory busy: the Fibonacci numbers, where each one is the sum of the two before it: 0, 1, 1, 2, 3, 5, 8, 13, 21 and so on.\n\nACC has to go through them, counting in 4 bits (so 21 shows as 5), for good. There are more of them than lines in your program, so keep the last two in RAM and add them with ADM." },
        new() { Id = "k-echo", Kind = LevelKind.Contract, Story = true, Title = "Key echo",
            Client = "Kestrel Computers", Contact = "Lea Fischer, board design", Payout = 1100, MinCredits = 1400, Requires = ["k-fib", Programs.BoardLevel],
            Inputs = ["OP", "N", "KEY", "DOWN"], Outputs = ["PC", "ACC", "OUT"],
            Program = ProgramJob.Keys(Programs.BoardLevel, EchoKeys, k => EchoKeys[k]),
            Description = "The motherboard is on my desk. First test: press a key and see it.\n\nWhenever a key is pressed, show its number on the display. Wait for the keyboard's ready flag (page 2, address 1), read the key (address 0) and write it to the display (address 2)." },
        new() { Id = "k-total", Kind = LevelKind.Contract, Story = true, Title = "Adding machine",
            Client = "Kestrel Computers", Contact = "Lea Fischer, board design", Payout = 1200, MinCredits = 1400, Requires = ["k-echo"],
            Inputs = ["OP", "N", "KEY", "DOWN"], Outputs = ["PC", "ACC", "OUT"],
            Program = ProgramJob.Keys(Programs.BoardLevel, TotalKeys, k => RunningTotal(TotalKeys, k)),
            Description = "A shopkeeper in town wants our computer as a till. Each key is an amount: add it to the total and show the total on the display, counting in 4 bits (so it wraps from 15 to 0). The total starts at 0.\n\nKeep it in RAM, page 0." },
        new() { Id = "k-paint", Kind = LevelKind.Contract, Story = true, Title = "Light board",
            Client = "Kestrel Computers", Contact = "Lea Fischer, board design", Payout = 1300, MinCredits = 1400, Requires = ["k-total"],
            Inputs = ["OP", "N", "KEY", "DOWN"], Outputs = ["PC", "ACC", "OUT"],
            Program = ProgramJob.Keys(Programs.BoardLevel, PaintKeys, screen: k => PaintKeys.Take(k + 1).Aggregate(0UL, (a, key) => a | 0xFUL << 4 * key)),
            Description = "Marketing wants a demo for the trade fair. The screen's 16 words are 16 blocks of 4 pixels: key k lights block k (all four pixels of video memory word k), and lit blocks stay lit.\n\nHint: TAX turns the key into an address." },
        new() { Id = "k-splash", Kind = LevelKind.Contract, Story = true, Title = "Splash screen",
            Client = "Kestrel Computers", Contact = "Lea Fischer, board design", Payout = 1500, MinCredits = 1400, Requires = ["k-paint", Programs.PcLevel],
            Inputs = ["KEY", "DOWN"], Outputs = ["PC", "ACC", "OUT"],
            Program = ProgramJob.Keys(Programs.PcLevel, [0], screen: _ => Checker, segment: 96),
            Description = "The finished machine boots from a disk. Before we ship, it needs a start-up screen: a checkerboard of 2×2 squares, the same one Lumen Games put on their console.\n\nYour program goes on the computer's disk. Draw the checkerboard, then stop. The keyboard doesn't matter here." },
        new() { Id = "k-launch", Kind = LevelKind.Contract, Story = true, Finale = true, Title = "Launch day",
            Client = "Kestrel Computers", Contact = "Lea Fischer, board design", Payout = 3000, MinCredits = 1400, Requires = ["k-splash"],
            Inputs = ["KEY", "DOWN"], Outputs = ["PC", "ACC", "OUT"],
            Program = ProgramJob.Keys(Programs.PcLevel, LaunchKeys, k => RunningTotal(LaunchKeys, k),
                k => (ulong)RunningTotal(LaunchKeys, k) | (ulong)LaunchKeys[k] << 8, segment: 32),
            Description = "Launch day. The Kestrel 1 goes on sale tomorrow, and the demo on the shop counter is yours: a calculator.\n\nEach key is a number to add. Keep the running total in RAM and show it on the display. On the screen, the left half of the top row shows the total and the left half of the second row shows the last key, 4 pixels each.\n\nIt all has to fit on one disk: 16 instructions." },

        // Kestrel Net: the Kestrel 1 goes online.
        new() { Id = "k-net-echo", Kind = LevelKind.Contract, Story = true, Title = "Echo server",
            Client = "Kestrel Computers", Contact = "Lea Fischer, board design", Payout = 1600, MinCredits = 1400, Requires = ["k-launch", Programs.NetLevel],
            Inputs = ["KEY", "DOWN", "RX"], Outputs = ["PC", "ACC", "OUT", "TX"],
            Program = ProgramJob.Remote(EchoWords, k => EchoWords[k]),
            Description = "The Kestrel 1 sold out, so the Kestrel 2 gets a serial port: two of them can talk down a wire. Our test rig is a Kestrel at the other end.\n\nWhenever a word arrives, send it straight back. The serial port is page 4: address 1 is the mail flag, reading address 0 gives the word, and writing address 0 sends one." },
        new() { Id = "k-net-ping", Kind = LevelKind.Contract, Story = true, Title = "Ping",
            Client = "Kestrel Computers", Contact = "Lea Fischer, board design", Payout = 1800, MinCredits = 1400, Requires = ["k-net-echo"],
            Inputs = ["KEY", "DOWN", "RX"], Outputs = ["PC", "ACC", "OUT", "TX"],
            Program = ProgramJob.Remote(PingWords, k => (PingWords[k] + 1) & 15, k => PingWords[k]),
            Description = "Next we check that both ends are alive and counting. Whenever a word arrives, show it on the display and send back one more (15 comes back as 0)." },

        // Pier 9 Arcade: little games on the player's own computers, after launch day.
        new() { Id = "ar-paint", Kind = LevelKind.Contract, Story = true, Title = "Pixel paint",
            Client = "Pier 9 Arcade", Contact = "Rosa Kim, owner", Payout = 1200, MinCredits = 1400, Requires = ["k-launch", Programs.GfxLevel],
            Inputs = ["KEY", "DOWN"], Outputs = ["PC", "ACC", "OUT"],
            Program = ProgramJob.Keys(Programs.GfxLevel, PixelKeys, screen: k => PixelKeys.Take(k + 1).Aggregate(0UL, (a, key) => a | 1UL << ((key >> 3) * 8 + (key & 7))), segment: 32),
            Description = "I run the arcade on the old pier, and I bought six Kestrels with graphics cards. Before the real games, a drawing toy for the kids.\n\nKey k lights the pixel in column k mod 8 of row k ÷ 8: keys 0 to 7 the top row, 8 to 15 the second. Lit pixels stay lit.\n\nThe GPU in page 3 does the drawing: address 0 takes X, and writing Y to address 1 lights pixel (X, Y)." },
        new() { Id = "ar-runner", Kind = LevelKind.Contract, Story = true, Title = "Dot runner",
            Client = "Pier 9 Arcade", Contact = "Rosa Kim, owner", Payout = 1500, MinCredits = 1400, Requires = ["ar-paint"],
            Inputs = ["KEY", "DOWN"], Outputs = ["PC", "ACC", "OUT"],
            Program = ProgramJob.Keys(Programs.GfxLevel, RunnerKeys, screen: k => 1UL << (3 * 8 + RunnerX(k)), segment: 40),
            Description = "The kids loved it. Now something that moves: a dot on row 3 that starts in column 0. Key 6 moves it one column right, key 4 one column left, wrapping round at the edges.\n\nOnly the dot may be lit: darken its old place before you light the new one (writing Y to address 2 darkens pixel (X, Y)).\n\nIt's a squeeze to fit in 16 lines. Remember that after line 15 the program goes on at line 0 by itself." },
        new() { Id = "ar-busy", Kind = LevelKind.Contract, Story = true, Title = "Busy painter",
            Client = "Pier 9 Arcade", Contact = "Rosa Kim, owner", Payout = 2000, MinCredits = 1400, Requires = ["ar-runner", Programs.IntLevel],
            Inputs = ["KEY", "DOWN"], Outputs = ["PC", "ACC", "OUT"],
            Program = ProgramJob.Keys(Programs.IntLevel, BusyKeys, k => BusyKeys[k], _ => ulong.MaxValue, segment: 24) with { ScreenAtEnd = true },
            Description = "For the opening night the machines must look busy and still answer the players. Fill the whole screen, word by word, and meanwhile show every key on the display before the next one comes.\n\nOnly the full screen at the very end counts. The keys come every 24 ticks, and drawing takes longer than that, so let the keyboard interrupt the drawing: line 15 jumps to a handler that shows the key and returns with RTI.\n\nCareful: the handler runs with the main program's X, and every address has X added to it." },

        new() { Id = "sandbox", Kind = LevelKind.Sandbox, Title = "Sandbox",
            Inputs = ["IN0", "IN1", "IN2", "IN3"], Outputs = ["OUT0", "OUT1", "OUT2", "OUT3"],
            Description = "Free build with every chip you've unlocked. No tests: click inputs to toggle them and watch the signals flow." },
        new() { Id = "pc-play", Kind = LevelKind.Sandbox, Title = "Kestrel 1",
            Inputs = ["KEY", "DOWN"], Outputs = ["PC", "ACC", "OUT"],
            Program = new([], []) { Core = Programs.PcLevel, FreePlay = true },
            Description = "Your own computer, to play with. Write any program and press Play on the board: the computer boots from its disk and runs it. Type 0 to 9 and A to F on your keyboard to press its keys, and watch the display and the screen. With a beeper on your computer's bus, writing a note to page 2, address 3 plays it. Once you've built the graphics card or the interrupt PC, Kestrel 1 runs on that one.\n\nChanged the program? Reset the clock, and the computer boots again with the new disk." },
    ];

    public static int InCount(Node n) => n.Type switch
    {
        "IN" => 0,
        "OUT" => 1,
        _ => Chips[n.Type].Inputs.Length,
    };

    public static int OutCount(Node n) => n.Type switch
    {
        "IN" => 1,
        "OUT" => 0,
        _ => Chips[n.Type].Outputs.Length,
    };

    /// <summary>Parts the player may use in a level: NAND plus everything unlocked by other solved levels.</summary>
    public static List<string> Available(Level level, ISet<string> completed)
    {
        var list = new List<string> { "NAND" };
        // Memory parts come with the memory chapter and are then usable in the clocked chapters, contracts, the
        // sandbox and the workshop (not in the lessons that test a truth table).
        bool memory = Career.TutorialDone(completed) &&
            (level.Kind == LevelKind.Lesson && Career.ClockedChapters.Contains(level.Chapter) || level.Kind is LevelKind.Contract or LevelKind.Sandbox or LevelKind.Workshop);
        if (memory) list.Add("REG");
        // Splitting and joining buses: plain wiring, there from the first lesson with bus terminals on.
        if (Career.TutorialDone(completed) || level.HasBuses) list.AddRange(["HIGH", "SPLIT4", "JOIN4"]);
        // The bare clock signal, for latches built from gates: only where loops are allowed.
        if (memory && (level.IsSequential || level.IsSandbox)) list.Add("CLK");
        // ROM isn't built from gates: it comes with the Boot chapter.
        if (level.Kind == LevelKind.Lesson && level.Chapter == "Boot"
            || completed.Contains("bt-rom") && level.Kind is LevelKind.Contract or LevelKind.Sandbox or LevelKind.Workshop)
            list.Add(Rom);
        foreach (var l in Levels)
            if (l.Unlocks is { } u && completed.Contains(l.Id) && u != level.Unlocks)
                list.Add(u);
        if (!memory) list.RemoveAll(p => Chips[p].IsStateful);
        return list;
    }

    public static CircuitData NewCircuit(Level level)
    {
        var c = new CircuitData();
        double inTop = 48, outTop = 48 + (level.Inputs.Length - level.Outputs.Length) * 36;
        for (int i = 0; i < level.Inputs.Length; i++) c.Add("IN", 0, inTop + i * 72, i);
        for (int i = 0; i < level.Outputs.Length; i++) c.Add("OUT", 528, Math.Max(48, outTop) + i * 72, i);
        return c;
    }

    /// <summary>Adds the terminals a board is missing for a level (a lesson that starts from a smaller board).</summary>
    public static CircuitData WithTerminals(CircuitData c, Level level)
    {
        double Below(string type) => c.Nodes.Where(n => n.Type == type).Select(n => n.Y + 72).DefaultIfEmpty(48).Max();
        for (int i = c.Nodes.Count(n => n.Type == "IN"); i < level.Inputs.Length; i++) c.Add("IN", 0, Below("IN"), i);
        double outX = c.Nodes.Where(n => n.Type == "OUT").Select(n => n.X).DefaultIfEmpty(528).Max();
        for (int i = c.Nodes.Count(n => n.Type == "OUT"); i < level.Outputs.Length; i++) c.Add("OUT", outX, Below("OUT"), i);
        return c;
    }

    /// <summary>Checks that a saved circuit still matches the level definition.</summary>
    public static bool IsValid(CircuitData c, Level level)
    {
        if (c.Nodes.Any(n => !n.IsIO && !Chips.ContainsKey(n.Type))) return false;
        var ins = c.Nodes.Where(n => n.Type == "IN").Select(n => n.Index).Order().ToList();
        var outs = c.Nodes.Where(n => n.Type == "OUT").Select(n => n.Index).Order().ToList();
        return ins.SequenceEqual(Enumerable.Range(0, level.Inputs.Length))
            && outs.SequenceEqual(Enumerable.Range(0, level.Outputs.Length));
    }
}
