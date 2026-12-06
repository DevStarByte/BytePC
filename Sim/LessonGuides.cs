namespace BytePC.Sim;

/// <summary>A multiple-choice question; <see cref="Why"/> is shown once it's answered correctly.</summary>
public sealed record QuizQuestion(string Question, string[] Answers, int Correct, string Why);

/// <summary>
/// The guide shown before a tutorial lesson: how the idea works, some tips, then a short quiz.
/// </summary>
/// <param name="Heading">The idea in a few words.</param>
/// <param name="Explain">Paragraphs explaining how it works.</param>
/// <param name="Reference">A part whose truth table helps, shown next to the lesson's own table.</param>
public sealed record LessonGuide(string Heading, string[] Explain, string[] Tips, QuizQuestion[] Quiz, string? Reference = null);

public static class LessonGuides
{
    public static LessonGuide? For(string levelId) => All.TryGetValue(levelId, out var g) ? g : null;

    static QuizQuestion Q(string question, string[] answers, int correct, string why) => new(question, answers, correct, why);

    static readonly Dictionary<string, LessonGuide> All = new()
    {
        ["not"] = new("One gate to start from",
            [
                "Everything in a computer is built from tiny switches called gates. Every wire carries one bit: 0 (off) or 1 (on).",
                "You start with a single gate, NAND. Its output is 0 only when both of its inputs are 1. In every other case it outputs 1.",
                "A NOT gate (an inverter) flips a bit: 0 becomes 1 and 1 becomes 0. Look at the NAND table: when both inputs are the same, the output is the opposite of them.",
            ],
            [
                "Drag from one pin to another to draw a wire. One output can feed as many inputs as you like.",
                "Click an input terminal on the left to flip it between 0 and 1, and watch the signals light up.",
                "Feed the same signal into both of the NAND's inputs.",
            ],
            [
                Q("A NAND gets A = 1 and B = 1. What does it output?", ["0", "1"], 0,
                    "NAND outputs 0 only when both inputs are 1, and that's this case."),
                Q("You wire A into both inputs of a NAND. What comes out when A is 0?", ["0", "1"], 1,
                    "NAND(0, 0) = 1. So 0 in gives 1 out, and 1 in gives 0 out: that's a NOT."),
            ],
            Reference: "NAND"),

        ["and"] = new("Undoing the NOT in NAND",
            [
                "AND outputs 1 only when A and B are both 1. It's how a circuit says \"this AND that must be true\".",
                "NAND literally means NOT-AND: it's an AND with its answer flipped. Flip the answer back and you have AND.",
            ],
            [
                "NOT is in your parts bar now: it's the circuit you just built, packed into one part.",
                "Two parts are enough.",
                "Want a challenge? Use nothing but NAND gates in every lesson for the Madness achievement.",
            ],
            [
                Q("A NAND outputs 0. What are its inputs?", ["Both 0", "Exactly one of them is 1", "Both 1"], 2,
                    "NAND only outputs 0 when both inputs are 1."),
                Q("What do you get when you put a NOT after a NAND?", ["OR", "AND", "NAND again"], 1,
                    "NAND is AND flipped. Flipping it again gives AND back."),
            ],
            Reference: "NAND"),

        ["or"] = new("At least one",
            [
                "OR outputs 1 when A is 1, when B is 1, or when both are. It's 0 only when both inputs are 0.",
                "A handy trick called De Morgan's law: \"A or B\" is the same as \"not (not A and not B)\". In words: the output is 0 only when A is 0 and B is 0.",
                "A NAND already gives you \"not (... and ...)\". So you only need to flip the inputs before they go into a NAND.",
            ],
            [
                "Put a NOT on each input, then feed both into one NAND.",
                "Check all four input combinations with the switches before you run the tests.",
            ],
            [
                Q("A = 0 and B = 1. What does OR output?", ["0", "1"], 1,
                    "OR needs only one of its inputs to be 1."),
                Q("Which of these is the same as A OR B?", ["NAND(NOT A, NOT B)", "NOT(NAND(A, B))", "NAND(A, B)"], 0,
                    "The NAND of the flipped inputs is 0 only when both flipped inputs are 1, which means A and B were both 0. That's exactly OR."),
            ]),

        ["nor"] = new("Not OR",
            [
                "NOR is OR with its answer flipped: it outputs 1 only when both inputs are 0.",
                "Like NAND, NOR is a universal gate: you could build a whole computer from NORs alone. The computer that guided the Apollo missions to the Moon was built almost entirely from NOR gates.",
            ],
            [
                "You have OR and NOT now. What's the quickest way to flip OR's answer?",
                "From NANDs only it takes four gates: three for the OR and one more to flip it.",
            ],
            [
                Q("A = 1 and B = 0. What does NOR output?", ["0", "1"], 0,
                    "Any 1 on the inputs makes OR give 1, so NOR gives 0."),
                Q("For how many of the four input combinations does NOR output 1?", ["One", "Two", "Three"], 0,
                    "Only for A = 0, B = 0."),
            ]),

        ["xor"] = new("Different or the same?",
            [
                "XOR (exclusive OR) outputs 1 when A and B are different, and 0 when they're the same.",
                "It's OR without the \"both\" case: (A OR B) AND NOT (A AND B).",
                "XOR is at the heart of adding numbers. In binary 1 + 1 = 10, so the low bit of a sum is 0 when both bits are 1: exactly XOR.",
            ],
            [
                "One way: feed A and B into an OR and into a NAND, then AND the two results together.",
                "From NANDs only it takes just four gates: share the first NAND's output with two of the others.",
            ],
            [
                Q("A = 1 and B = 1. What does XOR output?", ["0", "1"], 0,
                    "The inputs are the same, so XOR gives 0."),
                Q("Which of these is A XOR B?", ["(A OR B) AND (A NAND B)", "(A AND B) OR (A NAND B)", "NOT (A OR B)"], 0,
                    "OR says at least one is 1, NAND says they're not both 1. Together: exactly one is 1."),
            ]),

        ["xnor"] = new("An equality check",
            [
                "XNOR is XOR flipped: it outputs 1 when A and B are the same.",
                "That makes it a comparator for single bits: XNOR answers \"are these two bits equal?\". You'll need that for EQ3 soon.",
            ],
            [
                "You have XOR and NOT.",
                "From NANDs only: the four-NAND XOR, plus one more NAND used as a NOT.",
            ],
            [
                Q("A = 0 and B = 0. What does XNOR output?", ["0", "1"], 1,
                    "Both are 0, so they're equal and XNOR gives 1."),
                Q("XNOR(A, B) is 1. What do you know?", ["A and B are both 1", "A and B are equal", "A and B are different"], 1,
                    "XNOR is 1 for 0, 0 and for 1, 1: whenever the bits match."),
            ]),

        ["half"] = new("Adding two bits",
            [
                "Binary has only two digits, 0 and 1, but adding works just like on paper: 0 + 0 = 0, 0 + 1 = 1, and 1 + 1 = 10 (that's 2 in binary).",
                "So adding two bits gives a two-bit answer. The low bit is SUM. The high bit is CARRY: the 1 you carry into the next column.",
                "Look at the table: SUM is 1 when exactly one input is 1. CARRY is 1 only when both are.",
            ],
            [
                "This chip has two outputs, and each one gets its own gate.",
                "SUM behaves like a gate you already know. So does CARRY.",
            ],
            [
                Q("What is 1 + 1 in binary?", ["2", "10", "11"], 1,
                    "Binary 10 means one 2 and no 1s. So SUM is 0 and CARRY is 1."),
                Q("Which gate gives a half adder's CARRY?", ["XOR", "AND", "OR"], 1,
                    "CARRY is 1 only when both bits are 1: that's AND."),
            ]),

        ["full"] = new("Carrying the one",
            [
                "When you add numbers with more than one bit, every column has to add three bits: A, B and the carry coming in from the column on its right (CIN).",
                "The result is still at most 3, so two output bits are enough: SUM, the low bit, and COUT, the carry out to the next column.",
                "Chain full adders, each COUT into the next one's CIN, and you can add numbers of any width. That's called a ripple-carry adder.",
            ],
            [
                "First add A and B with one half adder. Then add CIN to that sum with a second half adder.",
                "There's a carry out if either half adder carried. They can never both carry, so one OR joins them.",
            ],
            [
                Q("A = 1, B = 1 and CIN = 1. What are SUM and COUT?", ["SUM 1, COUT 1", "SUM 0, COUT 1", "SUM 1, COUT 0"], 0,
                    "1 + 1 + 1 = 3, which is 11 in binary."),
                Q("In a chain of full adders, where does COUT go?", ["Into the next column's CIN", "Back into its own A", "Into its own SUM"], 0,
                    "The carry moves one column to the left, just like on paper."),
            ]),

        ["mux"] = new("A switch for signals",
            [
                "A multiplexer (MUX) picks one of two inputs and passes it through. SEL is the selector: SEL = 0 lets A through, SEL = 1 lets B through.",
                "Processors are full of them: a MUX chooses which value goes into a register, which result an instruction returns, which colour a pixel gets.",
                "Think of it as two gates that each let their input through only when it's chosen, and an OR that merges what comes out.",
            ],
            [
                "A AND (NOT SEL) is A when SEL is 0, and 0 otherwise.",
                "B AND SEL is B when SEL is 1, and 0 otherwise.",
                "OR the two together.",
            ],
            [
                Q("SEL = 1, A = 0 and B = 1. What does OUT show?", ["0", "1"], 1,
                    "SEL = 1 picks B, and B is 1."),
                Q("What does A AND (NOT SEL) give when SEL is 1?", ["Always 0", "A", "NOT A"], 0,
                    "NOT SEL is 0, and anything AND 0 is 0. That blocks A whenever B is chosen."),
            ]),

        ["add2"] = new("Adding real numbers",
            [
                "Two bits hold a number from 0 to 3: 00 = 0, 01 = 1, 10 = 2, 11 = 3. A0 and B0 are the low bits (worth 1), A1 and B1 the high bits (worth 2).",
                "Add column by column, just like on paper: the low column first, then the high column plus any carry. The last carry becomes S2.",
                "The biggest possible sum is 3 + 3 = 6, which is 110 in binary.",
            ],
            [
                "Nothing carries into the low column, so a half adder is enough there.",
                "The high column adds A1, B1 and the low column's carry: a job for a full adder.",
                "The high column's COUT is S2.",
            ],
            [
                Q("What is 2 + 3 as a three-bit binary number?", ["101", "110", "011"], 0,
                    "2 + 3 = 5 = 4 + 1, which is 101."),
                Q("The low column carries a 1. Where does it go?", ["Into the high column's CIN", "Straight to S2", "Nowhere, it's dropped"], 0,
                    "It's added into the next column, just like carrying on paper."),
            ]),

        ["eq3"] = new("Comparing numbers",
            [
                "Two numbers are equal when every one of their bits matches: A0 with B0, A1 with B1 and A2 with B2.",
                "You already have a one-bit equality check: XNOR. Check each pair of bits, then make sure all three checks say yes.",
                "This is the last lesson of the basics. Finish it and the contract board opens: real clients who pay up front.",
            ],
            [
                "Three XNORs, one per pair of bits.",
                "Two ANDs combine three results: (x AND y) AND z.",
                "Watch the wiring: A0 pairs with B0, not with A1.",
            ],
            [
                Q("A = 101 and B = 100. Which bit is different?", ["Bit 0 (the lowest)", "Bit 1", "Bit 2"], 0,
                    "The rightmost bits are 1 and 0. The other two pairs match."),
                Q("Which gate tells you whether two bits are equal?", ["XOR", "XNOR", "NAND"], 1,
                    "XNOR is 1 when the bits match."),
            ]),

        ["m-delay"] = new("Circuits that remember",
            [
                "So far every output followed the inputs instantly. To count, store or animate anything, a circuit needs memory.",
                "Clocked boards run in ticks. On each tick the logic settles, the outputs are read, and then every memory part stores what's on its input.",
                "A REG (register) holds one bit. Its Q output shows what its D input was on the previous tick. Use Step on the board to move the clock one tick at a time, and the timing diagram to see every tick of the test.",
            ],
            [
                "One REG does the whole job: IN into D, Q out to OUT.",
                "Memory starts at 0, so OUT is 0 on the very first tick.",
                "Feeling brave? Use CLK and NAND gates wired in loops instead of the REG. Double-click a REG to see how it's done.",
            ],
            [
                Q("IN was 1 on the last tick and is 0 now. What does a REG wired to IN show on Q right now?", ["0", "1"], 1,
                    "Q shows what D was one tick ago."),
                Q("When does a REG store a new value?", ["Whenever its input changes", "On every clock tick", "Only when the tests start"], 1,
                    "Memory parts only store on a tick, so the logic has time to settle first."),
            ]),

        ["m-toggle"] = new("Feedback",
            [
                "A wire may loop from a REG's output back into the logic that feeds its own input. That's feedback: the next value can depend on the current one.",
                "TOGGLE flips its stored bit on every tick where T is 1, and keeps it when T is 0.",
                "Ask yourself: given the current value Q and the input T, what should the next value be?",
            ],
            [
                "The next Q is Q when T is 0, and NOT Q when T is 1.",
                "That's a gate you know: Q XOR T.",
                "Wire the REG's own q output back into that gate.",
            ],
            [
                Q("Q is 1 and T is 1. What is Q after the tick?", ["0", "1"], 0,
                    "T = 1 flips it."),
                Q("Which gate flips a bit only when its other input is 1?", ["AND", "XOR", "OR"], 1,
                    "X XOR 0 = X, and X XOR 1 = NOT X."),
            ]),

        ["m-hold"] = new("Load or keep",
            [
                "Real registers don't take a new value on every tick. They have a LOAD (or enable) signal: only when it's 1 do they store something new.",
                "When LOAD is 0 the register has to keep its value, which means feeding its own output back into itself.",
                "So on every tick there's a choice between two values: the new D or the old Q. Choosing between two values is something you've already built.",
            ],
            [
                "A MUX with LOAD on its SEL input.",
                "When LOAD is 0, pass the REG's own Q. When it's 1, pass D.",
                "Mind the MUX's pin order: A is picked when SEL is 0.",
            ],
            [
                Q("LOAD = 0, D = 1, and the stored value is 0. What's stored after the tick?", ["0", "1"], 0,
                    "LOAD is 0, so it keeps the 0."),
                Q("What goes into the MUX's A input (picked when SEL is 0)?", ["D", "The REG's own Q", "LOAD"], 1,
                    "When LOAD is 0 the register keeps its value, so its own output is fed back in."),
            ]),

        ["m-count"] = new("Counting ticks",
            [
                "A counter is a register that adds 1 to itself. With two bits it counts 0, 1, 2, 3 and then wraps back to 0.",
                "On each tick the next value is the current value plus EN: 1 while counting, 0 while paused. Adding one bit to a number is what a half adder does.",
                "Q0 flips on every counted tick. Q1 flips only when Q0 rolls over from 1 back to 0.",
            ],
            [
                "Two REGs: one for Q0 and one for Q1.",
                "One half adder for bit 0: Q0 + EN. Its SUM is the next Q0, and its CARRY moves on to bit 1.",
                "A second half adder for bit 1: Q1 + that carry. Its own carry is dropped, and that's the wrap-around.",
            ],
            [
                Q("The count is 3 (Q1 = 1, Q0 = 1) and EN = 1. What is it after the tick?", ["0", "4", "3"], 0,
                    "Two bits can't hold 4, so the count wraps around to 0."),
                Q("When does Q1 change?", ["On every tick", "When Q0 and EN are both 1", "When EN is 0"], 1,
                    "That's exactly when bit 0 carries."),
            ]),

        // ---------- Arithmetic: numbers four bits wide ----------
        ["a-bus"] = new("Numbers on buses",
            [
                "One wire carries one bit. A 4-bit number needs four wires, and a processor moves numbers around all the time, so wiring them one bit at a time gets tiring fast.",
                "A bus is a bundle of wires drawn as one thick trace. It carries a whole number, and the board shows its value. Bus pins are drawn as tall pads and connect only to buses of the same width.",
                "When you need the bits themselves, SPLIT4 unbundles a bus into its four wires, and JOIN4 bundles four wires back into a bus.",
            ],
            [
                "Bit 0 of A becomes bit 1 of D, bit 1 becomes bit 2, and so on. Bit 3 falls off the top: that's C.",
                "Nothing goes into bit 0 of D. An unwired pin reads 0, which is exactly what doubling needs.",
                "Click the A terminal to count it up and watch D: 1, 2, 3 become 2, 4, 6.",
            ],
            [
                Q("A = 6 (0110). What is D?", ["12", "3", "7"], 0,
                    "Every bit moves up one place: 0110 becomes 1100 = 12."),
                Q("Which part turns a 4-bit bus into four separate wires?", ["JOIN4", "SPLIT4", "MUX4"], 1,
                    "SPLIT4 splits a bus apart; JOIN4 does the opposite."),
            ]),

        ["a-add4"] = new("Adding bigger numbers",
            [
                "One wire holds one bit, so a bigger number travels on several wires side by side. Four wires make a 4-bit number: A0 is worth 1, A1 is worth 2, A2 is worth 4 and A3 is worth 8. That gives 0 to 15.",
                "You add 4-bit numbers the way you add on paper: column by column from the right, carrying into the next column. Each column is a full adder, which adds its two bits plus the carry coming in.",
                "Chain four full adders and the carry ripples from bit 0 up to bit 3. That's a ripple-carry adder, the simplest way computers add.",
            ],
            [
                "Wire each full adder's COUT into the CIN of the adder for the next bit up.",
                "The first adder's carry in is the level's CIN, and the last adder's carry out is COUT.",
                "Flip a few inputs by hand: set A to 15 and B to 1, and watch the carry ripple all the way up.",
            ],
            [
                Q("A3 A2 A1 A0 = 0 1 1 0. What number is A?", ["3", "6", "12"], 1,
                    "A2 is worth 4 and A1 is worth 2, so A = 4 + 2 = 6."),
                Q("What do you get for 9 + 9 with CIN = 0?", ["S = 2, COUT = 1", "S = 18, COUT = 0", "S = 9, COUT = 1"], 0,
                    "9 + 9 = 18 = 16 + 2. Four bits only hold the 2; the 16 goes out as COUT."),
            ],
            Reference: "FULL ADD"),

        ["a-inc"] = new("Counting up",
            [
                "Adding 1 is so common that processors have a circuit just for it. The program counter uses one to step from one instruction to the next.",
                "You don't need full adders for it. The first column adds A0 + 1, and every column after that only adds its bit and the carry from below: two bits, so a half adder will do.",
            ],
            [
                "Adding 1 to bit 0 just flips it, and it carries when A0 was 1.",
                "There's no constant 1 to wire in, and you don't need one: the new bit 0 is NOT A0, and A0 itself is the carry into bit 1.",
                "C is the carry out of the top bit: 15 + 1 wraps to 0 with C = 1.",
            ],
            [
                Q("A = 7 (0111). What is A + 1?", ["1000", "0110", "1111"], 0,
                    "0111 + 1: every 1 turns into 0 and carries, until the 0 in bit 3 takes it. 8 = 1000."),
                Q("When does bit 2 of the result change?", ["Always", "When A1 and A0 are both 1", "When A2 is 1"], 1,
                    "The carry reaches bit 2 only when both bits below it are 1."),
            ],
            Reference: "HALF ADD"),

        ["a-sub"] = new("Subtracting by adding",
            [
                "Computers don't need a separate subtracting circuit. With 4 bits, numbers wrap around: 15 + 1 is 0. So subtracting 1 is the same as adding 15, and subtracting B is the same as adding 16 − B.",
                "16 − B is easy to make: flip every bit of B (that gives 15 − B) and add 1. This trick is called two's complement, and it's how practically every processor subtracts.",
                "So A − B = A + NOT B + 1. Your ADD4 already has a carry input for the + 1.",
            ],
            [
                "XOR with SUB flips each bit of B only when SUB is 1, and passes it through unchanged when SUB is 0.",
                "Feed SUB into the adder's CIN too: that's the + 1 when subtracting, and + 0 when adding.",
            ],
            [
                Q("How do you get 16 − 5 from 5 (0101)?", ["Flip its bits and add 1", "Shift it left", "Add 5 again"], 0,
                    "Flipped, 0101 is 1010 = 10. Add 1 and you have 11 = 16 − 5."),
                Q("SUB = 1, A = 3, B = 5. What is S?", ["2", "14", "8"], 1,
                    "3 − 5 = −2, which wraps around to 16 − 2 = 14."),
            ],
            Reference: "XOR"),

        ["a-zero"] = new("Is it zero?",
            [
                "After a calculation, a program often needs to know whether the result was 0. Did the countdown run out? Were the two numbers equal (is A − B zero)?",
                "Processors keep the answer in a one-bit zero flag. Your processor will use it to decide whether to jump.",
            ],
            [
                "A is 0 when no bit is 1. OR tells you if any bit is 1.",
                "Three gates and a NOT do it, or fewer if you pick your gates well.",
            ],
            [
                Q("Which A gives Z = 1?", ["0000", "1111", "1000"], 0,
                    "Only 0000 is zero."),
                Q("A − B gives Z = 1. What do you know?", ["A is bigger", "A and B are equal", "B is zero"], 1,
                    "The difference is zero only when the two numbers are the same."),
            ]),

        // ---------- ALU ----------
        ["u-mux4"] = new("Choosing a whole number",
            [
                "A processor is full of choices: keep the adder's result or the AND result? Count up or jump? Each choice is a selector, a MUX, and for 4-bit numbers you need four of them working together.",
                "All four share the same SEL, so the whole number switches at once.",
            ],
            [
                "MUX picks A when SEL is 0 and B when SEL is 1. Use one per bit.",
                "Wire SEL to all four MUXes. Ctrl + drop keeps the wire for more pins.",
            ],
            [
                Q("SEL = 1, A = 3, B = 12. What is O?", ["3", "12", "15"], 1,
                    "SEL = 1 picks B."),
                Q("How many MUX parts does an 8-bit selector need?", ["1", "4", "8"], 2,
                    "One for each bit."),
            ],
            Reference: "MUX"),

        ["u-alu"] = new("The arithmetic logic unit",
            [
                "Every processor has an ALU: one unit that can do several different sums and logic operations, picked by a few control bits. Ours knows four, chosen by F1 F0.",
                "There's no cleverness in picking one: the ALU works out every answer at the same time and then selects the one F asks for. Hardware is cheap, and it's faster than deciding first.",
                "AND and OR work bit by bit: R0 = A0 AND B0, R1 = A1 AND B1, and so on.",
            ],
            [
                "ADDSUB4 covers both 00 and 01: F0 is exactly its SUB input.",
                "F1 chooses between arithmetic (0) and logic (1). F0 chooses between AND and OR within the logic.",
                "C is 0 for the logic operations. Z comes from the final result, so it goes after the selectors.",
            ],
            [
                Q("F1 F0 = 10, A = 6 (0110), B = 3 (0011). What is R?", ["9", "2", "7"], 1,
                    "AND bit by bit: 0110 AND 0011 = 0010 = 2."),
                Q("Which F gives Z = 1 for A = 5, B = 5?", ["00 (add)", "01 (subtract)", "11 (OR)"], 1,
                    "5 − 5 = 0."),
            ]),

        // ---------- Registers ----------
        ["r-reg4"] = new("A whole number that stays",
            [
                "The values in a processor have to live somewhere between instructions. A register is a row of memory cells that hold one number together.",
                "Like HOLD, a register only takes a new value when told to. Otherwise it keeps what it has, tick after tick.",
            ],
            [
                "Four HOLDs side by side, all listening to the same LOAD.",
                "Run the clock with Step and watch Q change only on ticks where LOAD is 1.",
            ],
            [
                Q("Q is 9. On the next tick LOAD = 0 and D = 4. What is Q after the tick?", ["9", "4", "0"], 0,
                    "With LOAD at 0, the register keeps its value."),
                Q("How many bits of memory does REG4 hold?", ["1", "4", "16"], 1,
                    "One bit per memory cell, four cells."),
            ]),

        ["r-pc"] = new("Where am I in the program?",
            [
                "A program is a list of instructions stored at addresses 0, 1, 2 and so on. The program counter, PC, holds the address of the instruction running now.",
                "Normally PC just counts up, so instructions run one after another. A jump instruction loads a new address into it, so the program can loop or skip ahead.",
            ],
            [
                "The register's output goes through INC4 and back into its input: that's the counting.",
                "MUX4 decides what goes back in: the incremented value, or A when JUMP is 1.",
                "Plain REGs store every tick, so you don't need a LOAD here.",
            ],
            [
                Q("PC = 6 and JUMP = 0. What is PC on the next tick?", ["0", "6", "7"], 2,
                    "Without a jump it counts up by one."),
                Q("PC = 15 and JUMP = 0. What is PC on the next tick?", ["16", "0", "15"], 1,
                    "Four bits can't hold 16, so it wraps around to 0."),
            ]),

        ["r-acc"] = new("A running total",
            [
                "Simple processors keep their working value in one special register, the accumulator. Every calculation takes the accumulator and one more number, and puts the result back into the accumulator.",
                "That's a loop: the register feeds the ALU, and the ALU feeds the register. It's allowed because the register only changes on the clock tick.",
            ],
            [
                "REG4 holds ACC. Its output goes to the ALU's A and to the outputs.",
                "N goes to the ALU's B, and WRITE to the register's LOAD.",
            ],
            [
                Q("ACC = 5. F1 F0 = 00, N = 4, WRITE = 1. What is ACC after the tick?", ["4", "9", "5"], 1,
                    "Add: 5 + 4 = 9."),
                Q("ACC = 5. F1 F0 = 01, N = 4, WRITE = 0. What is ACC after the tick?", ["1", "5", "9"], 1,
                    "WRITE is 0, so nothing is stored."),
            ]),

        // ---------- Processor ----------
        ["p-decode"] = new("Reading an instruction",
            [
                "A processor reads its program as numbers. Each instruction here is 7 bits: a 3-bit opcode that says what to do, and a 4-bit number N to do it with. LDI 5, \"load 5\", is opcode 1 with N = 5.",
                "The decoder turns the opcode into control lines, the wires that switch the rest of the processor: should the accumulator change? Should the ALU add or subtract? Should we jump?",
                "Good instruction sets are numbered to make decoding cheap. Here the ALU's F bits are just bits of the opcode.",
            ],
            [
                "WRITE is 1 for opcodes 1 to 5. PASS only for LDI (1).",
                "F0 is OP0 and F1 is OP2, for every opcode.",
                "JUMP is 1 for JMP (6), and for JZ (7) only when Z is 1.",
            ],
            [
                Q("Which opcode is SUB?", ["2", "3", "5"], 1,
                    "0 NOP, 1 LDI, 2 ADD, 3 SUB."),
                Q("OP = 7 (JZ) and Z = 0. What is JUMP?", ["0", "1"], 0,
                    "JZ only jumps when the accumulator is zero."),
            ]),

        ["p-cpu"] = new("A processor that runs a program",
            [
                "This is it: a whole processor. Each tick it fetches the instruction at address PC, decodes it, executes it, and moves PC on. Fetch, decode, execute: every CPU ever made works this way, just faster and wider.",
                "The test plays a real program into your processor from program memory. It uses every instruction, including a loop with a conditional jump.",
                "If your processor goes wrong, the program goes off the rails: PC or ACC won't match on the next tick.",
            ],
            [
                "Start with the accumulator lesson's wiring, then add DECODE to drive the ALU and WRITE.",
                "LDI loads N directly: put a MUX4 in front of the register, picking N when PASS is 1.",
                "N is also the jump address: wire it to the program counter's A. Z comes from ZERO4 on ACC.",
            ],
            [
                Q("The program runs LDI 5, then ADD 3. What is ACC after both?", ["3", "5", "8"], 2,
                    "Load 5, then add 3."),
                Q("PC = 8, the instruction is JZ 11, and ACC = 0. What is PC next?", ["9", "11", "0"], 1,
                    "ACC is zero, so JZ jumps to 11."),
            ]),

        // ---------- Input and output ----------
        ["io-decode"] = new("Talking to the world",
            [
                "So far your processor can only change its own accumulator. Real processors read buttons, sensors and keyboards, and drive motors, lights and screens. They do it through ports: a few wires in, a few wires out.",
                "Two instructions do the job here. IN copies what the sensors read into ACC, where the program can work with it. OUT copies ACC to the output port, which holds it for the motors until the next OUT.",
                "Eight opcodes need three bits; ten need four. The new bit OP3 tells the old instructions (OP3 = 0) apart from the new ones.",
            ],
            [
                "When OP3 is 0, every output is DECODE's. When it's 1, WRITE, PASS, F0, F1 and JUMP must all be 0: AND each with NOT OP3.",
                "IN is opcode 8 = 1000, OUT is 9 = 1001. Both have OP3 = 1 and OP2 = OP1 = 0; OP0 tells them apart.",
            ],
            [
                Q("Which opcode is OUT?", ["8", "9", "10"], 1,
                    "IN is 8 and OUT is 9."),
                Q("OP = 12. What does the decoder do?", ["The same as 4 (AND)", "Nothing: all outputs are 0", "IN"], 1,
                    "Opcodes 10 to 15 do nothing on this processor."),
            ]),

        ["io-cpu"] = new("A processor with senses",
            [
                "Two small changes turn your core into one that can sense and act. On an IN instruction, ACC must take the value of the IN port: one more MUX4 in front of the accumulator picks it. And ACC has to load on IN as well as on WRITE.",
                "The output port is a REG4 of its own. Its D is ACC; it loads only on OUT. Whatever it holds stays on the OUT pins, so a motor keeps running while the program gets on with other things.",
            ],
            [
                "Start from your CPU core: double-click it in a contract to look inside, or rebuild it here.",
                "ACC's LOAD is WRITE OR IN.",
                "The test plays a program with IN and OUT while the sensors change every few ticks.",
            ],
            [
                Q("ACC = 5 and the instruction is OUT. What happens to ACC?", ["It becomes 0", "It stays 5", "It takes IN"], 1,
                    "OUT only copies ACC to the port. ACC doesn't change."),
                Q("The program did OUT with ACC = 3, then LDI 7. What does the OUT port show?", ["3", "7", "0"], 0,
                    "The port keeps what it got on the last OUT until the next one."),
            ]),

        ["bus-dec"] = new("One line per address",
            [
                "Memory gives every word a number, its address. To write a word, the address has to wake up exactly one of them.",
                "A decoder does that: two address bits give four combinations, and each combination switches on its own output line. Address 2 (A1 = 1, A0 = 0) lights Y2 and nothing else.",
                "EN (enable) switches the whole decoder off. That's how memory writes only when it's told to.",
            ],
            [
                "Each output is an AND of three things: EN and the two address bits, some of them flipped.",
                "Y0 needs NOT A0 and NOT A1. Y3 needs A0 and A1.",
                "Two NOTs are enough for the whole decoder: share them.",
            ],
            [
                Q("A1 = 0, A0 = 1, EN = 1. Which output is 1?", ["Y0", "Y1", "Y2"], 1,
                    "A1 A0 = 01 is address 1."),
                Q("How many outputs does a decoder with 3 address bits need?", ["3", "6", "8"], 2,
                    "3 bits give 2 × 2 × 2 = 8 addresses."),
            ],
            Reference: "AND"),

        ["bus-buf"] = new("Speak only when asked",
            [
                "A bus is a set of wires that many devices share: the processor, the memory, the keyboard. Only one of them may put a number on it at a time.",
                "So every device that can talk on the bus sits behind a driver with an output enable, OE. While OE is 0 the device stays silent, and when it's picked, OE goes to 1 and its number gets through.",
                "Real drivers let go of the wires completely when they're silent. Here a silent driver shows 0, which comes to the same thing once the bus is built.",
            ],
            [
                "A AND 1 is A, and A AND 0 is 0: an AND gate is a switch.",
                "Split D, give each bit its own AND with OE, and join the results.",
            ],
            [
                Q("D = 9 and OE = 0. What is Q?", ["9", "0", "15"], 1,
                    "The driver is silent, so it shows 0."),
                Q("Why can't two devices drive the bus at once?", ["Their numbers would mix into garbage", "The bus would get too slow", "It's fine, they take turns"], 0,
                    "The wires can only carry one number, so the reader would get a mix of both."),
            ],
            Reference: "AND"),

        ["bus-or"] = new("Many voices, one line",
            [
                "Behind their drivers, all devices but one show 0. Join their outputs with OR and you get exactly the one that's talking: anything OR 0 is itself.",
                "That OR is the bus. With more devices you chain more of them: the bus is A OR B OR C OR whatever else is plugged in.",
            ],
            [
                "Bit by bit: Q0 is A0 OR B0, and so on.",
                "Two SPLIT4s, four ORs and a JOIN4.",
            ],
            [
                Q("Device A shows 6, device B is silent. What does the bus carry?", ["6", "0", "15"], 0,
                    "6 OR 0 is 6."),
                Q("Both devices talk at once, A = 5 and B = 2. What does the bus carry?", ["7", "5", "2"], 0,
                    "0101 OR 0010 is 0111: neither number, which is why only one may talk."),
            ],
            Reference: "OR"),

        ["bus-ram"] = new("Random-access memory",
            [
                "Put the last few lessons together and you have RAM: words in registers, a decoder to pick which one is written, and selectors to pick which one is read.",
                "Random access means you can reach any word in one step, just by its address, rather than waiting for it to come round.",
                "Reading happens straight away: change the address and Q shows the new word in the same tick. Writing happens on the tick, like every register.",
            ],
            [
                "Four REG4s, each one's D wired to D.",
                "DEC2 with A0, A1 and WE as its enable: each Y goes to one register's LOAD.",
                "Three MUX4s read: two pick within a pair using A0, the third picks the pair using A1.",
            ],
            [
                Q("A1 A0 = 10 and WE = 1. Which word is written?", ["Word 1", "Word 2", "All of them"], 1,
                    "10 in binary is 2."),
                Q("You write 7 to word 3 on one tick. When does Q show 7 at address 3?", ["The same tick", "From the next tick"], 1,
                    "Like every register, the word is stored on the tick."),
            ]),

        ["bus-map"] = new("Who lives where",
            [
                "A processor doesn't know about RAM, screens or keyboards. It only knows addresses: it reads from one, or writes to one. The memory map decides which device answers each address.",
                "With 4-bit addresses there would only be 16, not even enough for the RAM. So addresses get a second half, the page P: 16 pages of 16 addresses, 256 in all.",
                "The map turns P and A into chip selects, one per device. Exactly one is on, or none at all for addresses nobody owns.",
            ],
            [
                "RAM is simply \"P is 0\": that's ZERO4.",
                "For pages 1 and 2, P2 and P3 must be 0. Use that as the enable of a DEC2 on P0 P1.",
                "In page 2, a second DEC2 on A0 A1 splits the keys (0 and 1) from the display (2). A2 and A3 must be 0 there too.",
            ],
            [
                Q("P = 1, A = 9. Which device answers?", ["RAM", "The screen", "Nobody"], 1,
                    "Page 1 is the screen, all 16 addresses of it."),
                Q("P = 2, A = 7. Which device answers?", ["The keyboard", "The display", "Nobody"], 2,
                    "Page 2 only uses addresses 0, 1 and 2."),
            ],
            Reference: "DEC2"),

        ["ls-decode"] = new("Instructions that reach memory",
            [
                "CPU core 1 could only compute with the numbers written into its program. Now it gets instructions that fetch numbers from memory and put them back: load (LDA) and store (STA).",
                "PAGE picks the page every load and store goes to. ADM adds a word from memory to ACC. TAX and TXA copy between ACC and X, an index that gets added to every address, so one instruction can reach a different word each time round a loop.",
                "The trick that keeps the decoder small: LDA, ADM and TXA work just like LDI, ADD and LDI, only the operand comes from somewhere else. MEM and XA say where.",
            ],
            [
                "AND each of DECODE's outputs with NOT OP3: opcodes 8 to 15 must leave them at 0.",
                "With OP3 = 1, a DEC2 on OP1 OP2 sorts 10 to 15 into three pairs. OP0 picks within each pair.",
                "WRITE and PASS each collect several instructions: OR them together.",
            ],
            [
                Q("Which instruction puts ACC into memory?", ["LDA", "STA", "TAX"], 1,
                    "STA, store ACC."),
                Q("X = 3 and the program says LDA 4. Which address in the page is read?", ["4", "7", "3"], 1,
                    "Every address is N + X: 4 + 3."),
            ],
            Reference: "DECODE"),

        ["ls-au"] = new("Working out the address",
            [
                "Next to the processor sits a small unit that only does addresses. It keeps the page P and the index X, and adds X to the N of every instruction.",
                "The registers change on the tick, like ACC. The address A is worked out straight away, so memory can answer within the same tick.",
            ],
            [
                "P is a REG4 that loads N when PAGE is 1.",
                "X is a REG4 that loads ACC when TAX is 1.",
                "A = N + X: an ADD4 with its carry left unwired.",
            ],
            [
                Q("X = 14 and N = 5. What is A?", ["19", "3", "5"], 1,
                    "19 doesn't fit in 4 bits: it wraps round to 3."),
                Q("On the tick PAGE is 1 with N = 2, when does P show 2?", ["The same tick", "From the next tick"], 1,
                    "P is a register: it stores on the tick."),
            ]),

        ["ls-cpu"] = new("A processor with a bus",
            [
                "This is CPU core 1 with a door to the outside. The address unit says where, WE says \"write\", and DIN brings back what's there.",
                "Everything ACC can take now goes through two switches: first pick the operand (N, or DIN for MEM), then X instead for XA. The ALU works on that operand, and PASS lets it through unchanged.",
                "A store doesn't change anything inside the CPU: it just raises WE while ACC sits on the data wires. The memory does the rest on the tick.",
            ],
            [
                "Start from your CPU core: PC4, REG4, ALU4, ZERO4, with DECODE3 in place of DECODE.",
                "A SPLIT4 turns OP into the decoder's four opcode bits.",
                "The jump target is still N, not N + X.",
            ],
            [
                Q("The instruction is STA 6. Which outputs show it?", ["WE = 1, A = 6 + X", "RD = 1", "PC jumps to 6"], 0,
                    "STA writes ACC to N + X."),
                Q("Which instructions read DIN?", ["LDA and ADM", "STA and LDA", "All of them"], 0,
                    "Those two take their operand from memory."),
            ]),

        ["ls-ram"] = new("The first computer",
            [
                "A processor plus memory is a computer. The CPU's address goes to the RAM, ACC goes to its data input, and what the RAM reads comes back on DIN.",
                "The RAM only owns page 0, so the memory map's RAM select guards both directions: no write unless it's picked, and nothing on the bus unless it's picked.",
            ],
            [
                "RAM16x4's WE is the CPU's WE AND the RAM select.",
                "A BUF4 with the RAM select as OE sits between the RAM's Q and the CPU's DIN.",
            ],
            [
                Q("The CPU runs STA 3 while P is 1. What happens to RAM word 3?", ["It gets ACC", "Nothing", "It's cleared"], 1,
                    "Page 1 isn't the RAM's, so its WE stays 0."),
                Q("Why does the RAM need a driver in front of DIN?", ["So it only talks when picked", "To make it faster", "To store the word"], 0,
                    "Later other devices share DIN."),
            ]),

        ["mm-pixel"] = new("Pixels in memory",
            [
                "A screen is just memory that something keeps drawing. Each pixel is one bit: 1 lit, 0 dark. Our 8×8 screen packs 4 pixels into a word, so a row takes two words.",
                "To change one pixel, a program needs its word and a mask with just that pixel's bit. Then it can read the word, OR in the mask, and write it back.",
            ],
            [
                "A = 2 × Y + X ÷ 4. Multiplying by 2 and dividing by 4 are just moving bits.",
                "SPLIT4 also takes a 3-bit bus: its top bit stays 0.",
                "A DEC2 with EN on HIGH turns X1 X0 into the four mask bits.",
            ],
            [
                Q("Which word holds the pixel X = 5, Y = 2?", ["5", "4", "10"], 0,
                    "Row 2 starts at word 4, and X = 5 is in the right half: word 5."),
                Q("What's the MASK for X = 6?", ["4 (bit 2)", "6", "1 (bit 0)"], 0,
                    "X = 6 is the third pixel of the right half: bit 2, worth 4."),
            ],
            Reference: "DEC2"),

        ["mm-vram"] = new("Memory you can see",
            [
                "Video memory behaves exactly like RAM. The difference is outside: a screen reads it all the time and turns its bits into light.",
                "So drawing is just storing. A program that writes 15 to word 0 lights the four pixels at the top left.",
            ],
            [
                "One RAM16x4 with its pins wired straight through.",
                "Once you have VRAM, watch it on the board: it shows its 64 pixels.",
            ],
            [
                Q("The program writes 9 (1001) to word 1. Which pixels light up?", ["x = 4 and x = 7 in row 0", "x = 0 and x = 3 in row 0", "Row 1"], 0,
                    "Word 1 is the right half of row 0, and bits 0 and 3 are its first and last pixel."),
            ]),

        ["mm-irq"] = new("Polling or interrupts",
            [
                "A processor can find out about a key press in two ways. Polling: check the keyboard over and over, every few instructions. Easy, but most checks find nothing and waste time.",
                "Interrupts: the device raises a request line, and the processor drops what it's doing to serve it. No time is wasted on empty checks.",
                "A request can be a short pulse, gone before the processor looks. So an interrupt flag catches the rising edge of REQ and holds it until the processor says ACK: \"seen it\".",
            ],
            [
                "A REG remembering REQ spots the rising edge: REQ is 1 now and was 0 a tick ago.",
                "The flag is a REG: next = edge OR (flag AND NOT ACK).",
                "Putting the edge first in the OR makes a new request beat ACK.",
            ],
            [
                Q("A processor checks a button 1000 times a second, and it's pressed once a minute. Which approach wastes more time?", ["Polling", "Interrupts"], 0,
                    "Almost every one of those checks finds nothing."),
                Q("REQ pulses for one tick while the processor is busy. Is the request lost?", ["Yes", "No, the flag holds it"], 1,
                    "That's the whole point of the flag."),
            ]),

        ["mm-kbd"] = new("A key that waits",
            [
                "Your computer will poll the keyboard: it asks the controller \"anything new?\" and reads the key when there is. The controller holds the key and a ready flag until then.",
                "It takes two addresses on the bus: one for the key and one for the flag. Reading the key clears the flag, so each press is read once.",
            ],
            [
                "IRQ with DOWN as REQ is the ready flag. Its ACK is RD AND NOT A0.",
                "The key REG4 loads on DOWN AND NOT (DOWN a tick ago).",
                "A MUX4 picks between the key and the flag (joined into a 4-bit bus) with A0.",
            ],
            [
                Q("A key is pressed and the processor reads address 1 twice. What does it see?", ["1, then 1", "1, then 0", "The key"], 0,
                    "Only reading the key (address 0) clears the flag."),
                Q("Why store the key instead of passing KEY straight through?", ["The key may be released before it's read", "To make it faster", "KEY is too wide"], 0,
                    "The processor only looks now and then."),
            ]),

        ["mm-board"] = new("Everything on one bus",
            [
                "This is the motherboard: the board every part of a computer plugs into. The CPU drives the address and data wires, and the memory map hands each address to one device.",
                "Each device gets the same treatment: its select guards its writes, and a driver guards what it puts on DIN. That's why adding a device is easy: one more select, one more driver, one more OR.",
                "The display can only be written, so it needs no driver: a REG4 that loads when the CPU writes to it.",
            ],
            [
                "Wire the CPU's A to every device's address, and ACC to every device's data input.",
                "The keyboard's A0 is bit 0 of A: a SPLIT4.",
                "Three drivers, two OR4s: that's DIN.",
            ],
            [
                Q("The CPU runs STA 2 in page 2. Which device takes ACC?", ["The display", "The keyboard", "RAM"], 0,
                    "Page 2, address 2 is the display."),
                Q("Why isn't the display behind a BUF4?", ["It can't be read", "It's too slow", "It has no select"], 0,
                    "Only devices that put data on DIN need a driver."),
            ]),

        ["bt-rom"] = new("Memory you can't write",
            [
                "Some words never change: the code a computer runs when it switches on, the shapes of letters, tables of numbers. They go into ROM, read-only memory, set when the chip is made.",
                "A ROM is really just a truth table: for each address it gives a word. You could build it from gates, but a ROM part lets you type the table in.",
                "Place a ROM16x4 and double-click it to type its contents: one hex digit per address, address 0 first. Hex digits go from 0 to 9 and then A (10) to F (15).",
            ],
            [
                "The digits of π are 3141592653589793. All of them are below 10, so each is one hex digit.",
                "The ROM shows its contents on the part, with the word at the current address lit.",
            ],
            [
                Q("What does a ROM do with the word on its input?", ["Stores it", "Nothing: its input is an address", "Adds it"], 1,
                    "A ROM only has an address input. Its words are fixed."),
                Q("Which hex digit stands for 12?", ["C", "B", "12"], 0,
                    "A is 10, B is 11, C is 12."),
            ]),

        ["bt-disk"] = new("A program you can hold",
            [
                "A program is just numbers: each instruction is an opcode and an N. Written down in hex, PAGE 2 is C2 and JMP 1 is 61.",
                "An instruction has 8 bits, and a ROM16x4 holds 4-bit words. So program memory is two of them side by side: one holds the opcodes, the other the numbers, and both get the same address.",
            ],
            [
                "Opcodes: PAGE 12 (C), LDA 10 (A), JZ 7, LDA A, STA 11 (B), JMP 6.",
                "You only need to type the first six digits of each ROM: the rest reads 0.",
            ],
            [
                Q("How is STA 2 written in hex, opcode first?", ["B2", "2B", "112"], 0,
                    "STA is 11, B in hex."),
                Q("Why two ROMs rather than one?", ["An instruction has 8 bits, a ROM word 4", "For speed", "One for each half of the program"], 0,
                    "Each ROM holds one half of every instruction."),
            ]),

        ["bt-boot"] = new("Pulling itself up by its bootstraps",
            [
                "Booting comes from \"pulling yourself up by your bootstraps\": a computer has to load its program before it can run anything, so a tiny piece of fixed hardware does the first step.",
                "Ours walks through the 16 addresses, one per tick, with WE on, so each word of the disk lands in the same address of program memory. BUSY tells the rest of the computer to wait.",
            ],
            [
                "The counter is a REG4 fed by INC4. INC4's C is 1 exactly when the counter shows 15.",
                "A HOLD for \"done\": load it on RST or on C, with D = NOT RST. WE and BUSY are NOT done.",
                "A MUX4 with RST on SEL feeds 0 into the counter on a reset.",
            ],
            [
                Q("How many ticks does copying 16 instructions take?", ["1", "16", "256"], 1,
                    "One instruction per tick."),
                Q("What does A show once BUSY is 0?", ["15", "0", "It keeps counting"], 1,
                    "It rests at 0."),
            ]),

        ["bt-pc"] = new("Switch it on",
            [
                "Your motherboard still got its instructions from the test bench. Now the computer feeds itself: at power-on the boot sequencer copies the disk into program memory, and then the CPU runs it.",
                "Program memory has two masters: the boot sequencer while it's busy, and the CPU's PC after that. A MUX4 on its address, switched by BUSY, settles it.",
                "Meanwhile the CPU must stand still. JMP 0 does exactly that: it jumps to where it already is and changes nothing else.",
            ],
            [
                "6 as a bus: a JOIN4 with HIGH on B1 and B2.",
                "For N, a BUF4 with NOT BUSY as OE gives 0 while booting.",
            ],
            [
                Q("What does the CPU run while the disk is being copied?", ["JMP 0", "The program", "Nothing at all"], 0,
                    "It waits at address 0 without changing anything."),
                Q("Where does program memory get its address from after booting?", ["The CPU's PC", "The boot sequencer", "The disk"], 0,
                    "From then on the CPU fetches its own instructions."),
            ]),

        ["mm-beep"] = new("A computer that makes noise",
            [
                "The first home computers had a tiny speaker that could only click. Click it fast enough at the right rate and you get a note.",
                "Ours is friendlier: the program writes a note number, and the beeper plays it once. Writing the same note again plays it again.",
                "That's why PLAY is a pulse rather than a level: it says \"a new note was written\", for exactly one tick.",
            ],
            [
                "The note is a REG4 that loads D when WE is 1.",
                "PLAY is a REG with WE on its D: it shows a tick later whether WE was 1.",
            ],
            [
                Q("The program writes 8 on tick 4. On which tick is PLAY 1?", ["4", "5", "Every tick from 5 on"], 1,
                    "PLAY shows whether WE was 1 on the tick before, and only for that one tick."),
                Q("Which note is one octave above note 1?", ["2", "8", "15"], 1, "A major scale has seven notes, so the eighth is the octave."),
            ]),

        ["gx-plot"] = new("Let the GPU draw",
            [
                "A GPU, a graphics processing unit, takes drawing off the processor. Ours is the smallest useful one: tell it where, and it lights or darkens one pixel.",
                "It can't change one bit of a word on its own: it reads the whole word, changes the pixel's bit and writes the word back, all in one tick. Read, modify, write.",
                "Lighting is an OR with the mask, darkening an AND with the mask flipped.",
            ],
            [
                "X loads on a write to address 0: WE AND NOT A0 AND NOT A1.",
                "VA is X2 with D's three low bits above it, the same wiring as the pixel address.",
                "VWE is WE AND (A0 XOR A1): addresses 1 and 2 write, 0 and 3 don't.",
            ],
            [
                Q("The word reads 0101 and the mask is 0010. What does lighting the pixel write?", ["0111", "0101", "0010"], 0,
                    "0101 OR 0010 is 0111."),
                Q("Why must the GPU read the word before it writes?", ["To keep the other three pixels", "To be faster", "It doesn't need to"], 0,
                    "A word holds four pixels; only one of them should change."),
            ]),

        ["gx-pc"] = new("Two masters for one memory",
            [
                "The VRAM now has two users: the CPU, which reads and writes words, and the GPU, which changes single pixels. Only one can drive the VRAM's pins at a time.",
                "That's easy here, because the GPU only works on a tick where the CPU writes to page 3, and then the CPU isn't using the VRAM. VWE says whose turn it is.",
                "Your board starts as your personal computer, so you only add the GPU.",
            ],
            [
                "Two MUX4s with VWE on SEL pick the VRAM's address and data.",
                "The VRAM's WE becomes the old WE OR VWE.",
                "The GPU's A0 and A1 are bits 0 and 1 of the CPU's A.",
            ],
            [
                Q("The program runs PAGE 3, LDI 4, STA 0. What happens?", ["The GPU's X becomes 4", "Pixel (0, 4) lights", "Word 0 of the VRAM becomes 4"], 0,
                    "Address 0 of the GPU sets X."),
                Q("Then STA 1 with ACC = 2. Which pixel lights?", ["(4, 2)", "(2, 4)", "(0, 2)"], 0,
                    "X is 4 from before, and Y is the value written."),
            ]),

        ["it-cpu"] = new("Tapped on the shoulder",
            [
                "Polling means asking \"key yet?\" in a loop, and the program can't do anything else meanwhile. An interrupt lets the program get on with its work: when a key comes, the CPU drops what it's doing, runs a handler and comes back.",
                "Coming back is the hard part: the program was in the middle of something. So the CPU saves everything the handler could change, PC, ACC, P and X, and RTI puts it all back.",
                "While a handler runs, further interrupts wait. That's why the handler must read the key: otherwise the flag stays up and the CPU interrupts again right after RTI.",
            ],
            [
                "Taking an interrupt: INT AND NOT the handler flag. While it's 1, a BUF4 with NOT take as OE turns OP into 0, a NOP.",
                "RTI is OP = 8 while the handler flag is 1. It loads ACC, P and X from the saved copies and jumps to the saved PC.",
                "PC4's jump target: N normally, the saved PC on RTI, 15 when an interrupt is taken. Two MUX4s.",
            ],
            [
                Q("The main program has ACC = 5 when a key comes. The handler loads the key, 9. What is ACC after RTI?", ["9", "5", "0"], 1,
                    "RTI brings back the ACC saved when the interrupt was taken."),
                Q("Where does the CPU go when it takes an interrupt?", ["Line 15", "Line 0", "The handler's first line"], 0,
                    "Line 15 is the vector: put a JMP to your handler there."),
            ]),

        ["it-pc"] = new("Keys that interrupt",
            [
                "The keyboard already has the flag an interrupt needs: its ready flag, on the INT pin. Wire it to the CPU and keys interrupt the program.",
                "One catch: a key pressed while the computer boots would interrupt a program that isn't there yet. So the boot sequencer's BUSY holds INT down until the program is loaded.",
                "Your board starts as your graphics card computer: swap the CPU for CPU4 and add the INT wiring.",
            ],
            [
                "CPU4 has the same pins as CPU plus INT, so every wire can stay.",
                "INT = KBD's INT AND NOT BUSY.",
            ],
            [
                Q("A key is pressed on tick 3, while the computer boots. When does the handler run?", ["Right after booting", "On tick 3", "Never"], 0,
                    "The flag stays up; INT reaches the CPU once BUSY is 0."),
                Q("What must the handler do with the key?", ["Read it", "Nothing", "Press it again"], 0,
                    "Reading the key clears the flag, or the next interrupt comes straight away."),
            ]),

        ["sl-tx"] = new("A UART frame",
            [
                "A UART (universal asynchronous receiver-transmitter) is the oldest trick in serial: printers, modems, GPS modules and debug ports all speak it.",
                "The line rests at 1. To send, the transmitter pulls it to 0 for one tick, the start bit, so the receiver knows data is coming. Then it sends the data bits, lowest first, and finally returns to 1, the stop bit.",
                "Keep the data in four REGs that pass it down one place on each tick, with a 0 coming in at the top. The line must rest at 1, so store the data flipped and flip the line back: the zeros that come in then go out as ones.",
            ],
            [
                "A REG remembers SEND, so on the next tick you know to send the start bit.",
                "The line is 0 for the start bit OR for an inverted data bit that is 1: that's a NOR.",
                "A MUX in front of each REG picks the flipped data bit on SEND, and the REG above otherwise. One more REG after the bottom one puts each bit on the line a tick later.",
            ],
            [
                Q("What does the line look like while nothing is being sent?", ["0", "1"], 1,
                    "It rests at 1, so a start bit (0) stands out."),
                Q("You send the number 6 (0110). What goes down the line, start to stop?", ["0, 0, 1, 1, 0, 1", "0, 0, 1, 1, 0, 0", "1, 0, 1, 1, 0, 1"], 0,
                    "Start 0, then D0 = 0, D1 = 1, D2 = 1, D3 = 0, then the stop bit 1."),
            ]),

        ["sl-rx"] = new("Listening on the line",
            [
                "The receiver watches the resting line. When it drops to 0, that's a start bit, and the next four ticks bring the data bits.",
                "While a frame is coming in, the receiver is busy and must not mistake a 0 data bit for a new start bit. A busy flag and a counter keep track.",
                "When the last data bit arrives, copy all four into HOLDs and raise READY so the processor knows a new number is waiting.",
            ],
            [
                "busy goes to 1 on a 0 while idle, and back to 0 on the last data bit.",
                "COUNT2 with EN = busy counts the data bits: the last one comes when the count is 3.",
                "On that tick, three REGs in a row (each taking the one before) hold the first three bits, and RX itself is the fourth.",
                "READY is just the \"last bit\" signal stored in a REG for one tick.",
            ],
            [
                Q("The line is idle and reads 0. What is that?", ["A data bit", "A start bit", "The stop bit"], 1,
                    "An idle line rests at 1, so a 0 can only start a frame."),
                Q("During a frame, a data bit is 0. Should that start a new frame?", ["Yes", "No"], 1,
                    "That's why the receiver needs to know it's busy."),
            ]),

        ["sl-com"] = new("A port for the wire",
            [
                "The serial port is the keyboard controller's twin. Instead of a key, a word arrives over a wire; instead of the ready flag, it raises a mail flag; and reading the word clears it.",
                "Sending is a write: the word goes into the transmitter, which needs six ticks to get it down the wire. A program that sends again too soon cuts the word off.",
            ],
            [
                "SEND is WE AND NOT A0; the IRQ's ACK is RD AND NOT A0.",
                "The receiver's READY is one tick long: exactly the rising edge the IRQ waits for.",
            ],
            [
                Q("A word arrived and the program reads address 1 twice. What does it see?", ["1, then 1", "1, then 0", "The word"], 0,
                    "Only reading the word (address 0) clears the flag."),
            ]),

        ["sl-pc"] = new("Two computers, one wire",
            [
                "Your computer gets a wire in and a wire out. At the other end of them sits another computer, in the test the bench plays it, and every word goes down the wire bit by bit.",
                "The serial port goes on the bus like every device before it: a select from the memory map, ANDed with WE and RD, and a driver onto DIN.",
            ],
            [
                "The memory map's COM output is page 4.",
                "A third BUF4 and one more OR4 bring its Q onto DIN.",
            ],
            [
                Q("How many ticks does it take to send one word?", ["1", "6", "16"], 1,
                    "A start bit, four data bits, and the tick that loads the transmitter."),
            ]),
    };
}
