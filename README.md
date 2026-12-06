# BytePC

![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/language-C%23-239120?style=flat-square)
![Avalonia 12](https://img.shields.io/badge/UI-Avalonia%2012-8B44AC?style=flat-square)
![OpenAL](https://img.shields.io/badge/audio-OpenAL%20%28Silk.NET%29-555555?style=flat-square)
![Platforms](https://img.shields.io/badge/platforms-Linux%20%7C%20Windows%20%7C%20macOS-1677FF?style=flat-square)
![License](https://img.shields.io/badge/license-PolyForm%20Strict%201.0.0-FF3B55?style=flat-square)

A logic-circuit puzzle game, and the last of a series: start with a single NAND gate and end with a whole computer you built yourself. A CPU, RAM, a screen and a keyboard share one bus, the machine boots its program from a disk, and the program is yours.

Built with C#, .NET 11 and [Avalonia](https://avaloniaui.net). BytePC shares its simulator, chip format and save format with its sister games ByteGPU, ByteCPU, ByteMemory and ByteIO.

## The game

- **Tutorial.** Eleven basics lessons take you from a lone NAND gate to inverters, every two-input gate, adders, a selector and a comparator. Every chip you build is added to your parts, and an on-board coach walks you through the first steps.
- **Memory.** A clock and the REG memory part: delay lines, toggles, registers and counters. Clocked tests are shown as a timing diagram, tick by tick.
- **The processor.** Arithmetic, ALU, Registers and Processor build a 4-bit CPU from your own parts: an adder, subtraction, the zero flag, an ALU, the program counter, an accumulator, an instruction decoder and CPU core 1, tested by running a real program. Input and output adds IN and OUT, and CPU core 2 reads sensors and drives an output port.
- **The bus.** Devices that share wires: an address decoder, a bus driver that only talks when it's picked, merging devices onto one bus, RAM, and the memory map that hands every address of the 8-bit address space (16 pages of 16) to one device.
- **Load and store.** CPU core 3 reaches memory. Six new instructions, LDA, STA, PAGE, ADM (add from memory), TAX and TXA, go through an address unit with a page register and an index register X, so a loop can walk through memory. Wire the CPU to a RAM16x4 and you have your first computer.
- **Memory-mapped I/O.** The screen is memory: an 8×8 screen as 16 words of video memory, drawn right on the board. The keyboard is memory too: a controller that latches each key and raises a ready flag (the interrupt flag from ByteIO). A beeper plays notes. The motherboard puts the CPU, RAM, the screen, the keyboard and a display on one bus.
- **Boot.** ROM, a program ROM that becomes the DISK part, a boot sequencer that copies the disk into program memory at power-on while the CPU waits on JMP 0, and finally the personal computer that starts itself.
- **Graphics.** A plot unit, the GPU in page 3: give it X and Y and it lights or darkens a pixel by reading, changing and writing back a video word. The graphics card puts it in your PC; the lesson starts from your PC's board.
- **Interrupts.** CPU core 4 stops polling: a key makes it save PC, ACC, P and X, jump to line 15 and run a handler, and RTI goes back. The interrupt PC wires the keyboard to it, held off while the computer boots.
- **Serial link.** ByteIO's UART transmitter and receiver, unchanged, then a serial port in page 4 that works like the keyboard (a word arrives, a mail flag goes up), and the online PC that talks to another computer down a single wire.
- **Contracts.** After the tutorial, clients post jobs on a contract board: fridge door logic, an espresso machine interlock, a drone that flies home, a bank vault, then processor-era jobs like a packet checksum, a high-score keeper and a coin totaliser, and computer-era jobs like a sprite mirror, a printer port, a bus fault detector for a flight computer and a fair bus arbiter. Offers are drawn at random from what your rank allows.
- **Company money.** Your company starts with 100 cr. Clients pay the fee as soon as you accept a job, and the parts you build with are paid when you deliver, so cheaper builds keep more. Any working build is accepted. Rebuild a delivered job more cheaply to raise your best profit, which counts toward your rank.
- **Bitsy Robotics.** A storyline that starts right after the tutorial: a garage startup's parcel robot, from bumpers and line following to a parcel counter, then programs for Bitsy 2 that run on your own CPU cores and react to its sensors.
- **Kestrel Computers.** The main storyline: a home-computer maker hires you to build the Kestrel 1. A bus clash detector and a memory card, then programs on the computers you built: Fibonacci numbers kept in RAM, a key echo, an adding machine, a light board on the screen, a splash screen on the machine that boots from its disk, and on launch day a calculator that reads keys, adds them up in RAM and draws on the screen. Then the Kestrel 2 goes online: an echo server and a ping over the serial line.
- **Pier 9 Arcade.** After launch day, an arcade owner on the old pier wants games for her Kestrels: a drawing toy and a dot that runs left and right with the GPU, then a busy screen that keeps drawing while an interrupt handler answers every key.
- **Programming.** Programming jobs open a program editor: 16 lines, one instruction each. Programs run tick by tick on the processor or computer you built, with the timing diagram, the display and the screen updating as they go. Screen jobs show the target picture next to yours for every key. Programs are scored twice: by lines and by ticks. Name lines with labels (`wait: LDA 1`, then `JZ wait`), and share a program as a `BPC1:` code that pastes into any programming job. If your hardware has a bug, the program shows it.
- **Kestrel 1.** Once your PC boots, it's yours to play with: write any program, press Play, and type on your real keyboard (0 to 9, A to F) to press its keys. Watch the display and the screen, and play notes on the beeper.
- **Buses.** Numbers travel on buses: one thick wire carrying 4 bits, with its value shown on the board. Click a bus input to count it up (Ctrl + click counts down). SPLIT4 and JOIN4 turn a bus into wires and back, HIGH gives a steady 1, and your own chips can have bus pins too (write `A:4` when you name the pins).
- **Chip workshop.** Design your own parts: name a chip, choose its pins, build what's inside and save it. Custom chips appear in your parts bar for contracts and the sandbox, cost what their insides cost, can be built from other custom chips, and can hold as much memory as you like.
- **Look inside.** Double-click any part to open the board it was built from: your lesson or contract build, your own chip, or a NAND flip-flop for REG. Double-click a ROM or DISK to type its contents in hex.
- **Debugger.** In the sandbox and the chip workshop, press Debug (or F10) to step through your circuit one layer of parts at a time. Run all inputs plays every input combination through the board and fills in the truth table.
- **Achievements.** 42 local achievements for progress, frugal or clever builds and using the tools, a couple of them secret.
- **Ranks.** Profits raise your rank from Apprentice to Chip architect, and higher ranks unlock bigger clients.

### The computer

| Page | Device |
| --- | --- |
| 0 | RAM, 16 words of 4 bits |
| 1 | Video memory: the 8×8 screen, 4 pixels per word (word A is row A ÷ 2, left half for even A) |
| 2 | Keyboard: address 0 is the last key (reading it clears the ready flag), 1 is ready; address 2 is the display, address 3 the beeper (notes 1 to 15, a major scale over two octaves) |
| 3 | The GPU (from the graphics card on): address 0 sets X, 1 lights pixel (X, Y), 2 darkens it, with Y the value written |
| 4 | The serial port (on the online PC): writing address 0 sends a word, reading it gives the last word received and clears the mail flag; address 1 is the mail flag |
| 5–15 | Unused, reads 0 |

| Opcode | Instruction | Opcode | Instruction |
| --- | --- | --- | --- |
| 0 | NOP | 8, 9 | IN, OUT on CPU core 2; 8 is RTI on CPU core 4 |
| 1 | LDI n: ACC = n | 10 | LDA n: ACC = M[n] |
| 2 | ADD n | 11 | STA n: M[n] = ACC |
| 3 | SUB n | 12 | PAGE n: page = n |
| 4 | AND n | 13 | ADM n: ACC = ACC + M[n] |
| 5 | OR n | 14 | TAX: X = ACC |
| 6 | JMP n | 15 | TXA: ACC = X |
| 7 | JZ n (if ACC is 0) | | M[n] is address n + X in the current page |

### Compatibility with the sister games

BytePC uses the same chip and save format as the rest of the series, with ByteMemory's engine (64-bit memory per part and live chips). Parts with the same name (DEC2, RAM16x4, ROM16x4, IRQ, MUX4, REG4 and the rest) have the same pins, cost and behaviour in every game. A board or chip only opens where all its parts exist: one using ByteIO's SEG7 doesn't open here, and one using BytePC's CPU, AU, MAP, VRAM, KBD, DISK, BOOT, BUF4, OR4 or DECODE3 doesn't open in the other games. Chips too big for a table (live chips, as in ByteMemory) show 0 on their outputs in ByteGPU, ByteCPU and ByteIO.

Test results only appear once you run the tests. The run plays every input combination through your board while signals flow along the wires.

## Install

Download the latest version from [Releases](https://github.com/DevStarByte/BytePC/releases/latest):

| System | File |
| --- | --- |
| Windows | `BytePC-win-x64-Setup.exe` |
| macOS (Apple Silicon) | `BytePC-osx-arm64-Setup.pkg` |
| macOS (Intel) | `BytePC-osx-x64-Setup.pkg` |
| Linux | `BytePC-linux-x64.AppImage` |

### Arch Linux

BytePC is in the signed `[devstarbyte]` pacman repo. Add it to `/etc/pacman.conf`:

```ini
[devstarbyte]
SigLevel = Required
Server = https://raw.githubusercontent.com/DevStarByte/arch-repo/master/$arch
```

trust its signing key once:

```sh
curl -sL https://raw.githubusercontent.com/DevStarByte/arch-repo/master/devstarbyte.asc | sudo pacman-key --add -
sudo pacman-key --lsign-key 2F59DCCF36A08B6C4BB5556DF8E225736ED216F0
```

then install it (or `bytepc-beta` for pre-releases):

```sh
sudo pacman -Sy bytepc
```

pacman keeps it up to date with `sudo pacman -Syu`.

### Updates

Installed copies update themselves: new versions download in the background and install when you choose **Restart to update** on the main menu. You can turn this off in Settings.

The installers aren't code-signed yet. On macOS, right-click the installer and choose **Open** the first time; on Windows, choose **More info → Run anyway** if SmartScreen warns you.

## Build and run

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download).

```sh
dotnet run
```

Check that every lesson and job can still be solved (the release workflow runs this too):

```sh
dotnet run --project Tests/Checks
```

Progress is saved to your local app data folder (`~/.local/share/BytePC/save.json` on Linux).

## Controls

| Input | Action |
| --- | --- |
| Drag from pin to pin | Connect a wire |
| Ctrl + drop on a pin | Connect and keep the wire for more pins |
| Click an input | Flip it between 0 and 1, or count a bus input up (Ctrl + click counts down) |
| Right-click | Remove a part or wire |
| Drag empty space | Select parts (Shift adds to the selection) |
| Right-drag | Pan the board |
| Ctrl + Z / Ctrl + Shift + Z | Undo / redo |
| Ctrl + C / X / V | Copy, cut and paste parts |
| Ctrl + D | Duplicate the selection |
| Enter / Ctrl + Enter | Run the tests (Ctrl + Enter works in the program editor too) |
| 0 to 9, A to F | Press the computer's keys (in program view, or while the clock plays) |
| Delete | Remove the selected parts |
| C over a wire | Cycle the wire's color (all wires from that output change together) |
| C over a part | Cycle the part's color (over a selected part, every selected part changes together) |
| Share / import buttons | Copy the board as a code, or import a code from the clipboard |
| Pencil button / double-click a note | Add a note to the board / edit it |
| Shift + click | Place several of the same part |
| Scroll / Home | Zoom / fit the board to the view |
| Esc | Pause menu |
| F1 | Show the controls in-game (also in the pause and title menus) |
| F11 | Fullscreen |

## License

Copyright (c) 2026 DevStarByte

BytePC is source-available under the [PolyForm Strict License 1.0.0](LICENSE.md): you may use it for noncommercial purposes, but not distribute it, modify it or build on it.

Bundled fonts, icons and libraries keep their own licenses. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
