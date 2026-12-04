// Copyright (c) 2026 Moonspace Labs, LLC
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace ReadyCode.Tokenizer;

/// <summary>
/// CBM BASIC 7.0 tokens beyond the shared BASIC V2 token range.
/// </summary>
internal static class CbmBasic7Tokens
{
    public static readonly IReadOnlyDictionary<string, byte[]> TokenMap = CreateTokenMap();

    private static readonly IReadOnlyDictionary<byte, string> SingleByteReverseTokenMap;
    private static readonly IReadOnlyDictionary<(byte Prefix, byte Suffix), string> TwoByteReverseTokenMap;

    public static readonly IReadOnlyList<string> KeywordsLongestFirst =
        TokenMap.Keys
            .OrderByDescending(keyword => keyword.Length)
            .ThenBy(keyword => keyword, StringComparer.Ordinal)
            .ToArray();

    public static readonly IReadOnlyList<string> WordKeywordsLongestFirst =
        TokenMap.Keys
            .Where(keyword => char.IsLetter(keyword[0]))
            .OrderByDescending(keyword => keyword.Length)
            .ThenBy(keyword => keyword, StringComparer.Ordinal)
            .ToArray();

    static CbmBasic7Tokens()
    {
        var singleByteTokens = new Dictionary<byte, string>();
        var twoByteTokens = new Dictionary<(byte Prefix, byte Suffix), string>();

        foreach (var (keyword, tokens) in TokenMap)
        {
            if (tokens.Length == 1)
                singleByteTokens.Add(tokens[0], keyword);
            else if (tokens.Length == 2)
                twoByteTokens.Add((tokens[0], tokens[1]), keyword);
            else
                throw new InvalidOperationException($"Unexpected token length for BASIC 7.0 keyword {keyword}.");
        }

        SingleByteReverseTokenMap = singleByteTokens;
        TwoByteReverseTokenMap = twoByteTokens;
    }

    public static readonly IReadOnlyDictionary<string, string> SyntaxInfo =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["RGR"] = "RGR ( dummy )",
            ["RCLR"] = "RCLR ( colorSource )",
            ["JOY"] = "JOY ( gamePort )",
            ["RDOT"] = "RDOT ( dotAttribute )",
            ["DEC"] = "DEC ( hexadecimal )",
            ["HEX$"] = "HEX$ ( number )",
            ["ERR$"] = "ERR$ ( errorNumber )",
            ["INSTR"] = "INSTR ( haystack , needle [ , start ] )",
            ["ELSE"] = "IF condition { GOTO lineNumTrue | THEN [ lineNumTrue | BEGIN ] } [ statementT ] [ : statementT ] ... [ statementT : ] ... BEND [ junk1 ] [ : ELSE [ lineNumFalse | BEGIN ] [ statementF ] [ : statementF ] ... [ statementF : ] ... BEND [ junk2 ] ]",
            ["RESUME"] = "RESUME [ { lineNumber | NEXT } ]",
            ["TRAP"] = "TRAP [ lineNumber ]",
            ["TRON"] = "TRON",
            ["TROFF"] = "TROFF",
            ["SOUND"] = "SOUND voice , frequency , duration [ , [ direction ] [ , [ minFrequency ] [ , [ stepFrequency ] [ , [ waveform ] [ , pulseWidth ] ] ] ] ]",
            ["VOL"] = "VOL amplitude",
            ["AUTO"] = "AUTO [ increment ]",
            ["PUDEF"] = "PUDEF logicalChars",
            ["GRAPHIC"] = "GRAPHIC { CLR | mode [ , clear [ , rows ] ] }",
            ["PAINT"] = "PAINT [ colorSource ] [ , { [ + | - ] xVal [ , [ + | - ] yVal ] | distance ; angle } [ , stopMode ] ] ...",
            ["CHAR"] = "CHAR [ colorSource ] , column , row [ , printString [ , reverse ] ]",
            ["BOX"] = "BOX [ colorSource ] , { [ + | - ] xValA [ , [ + | - ] yValA ] | distanceA ; angleA } [ , { [ + | - ] xValB [ , [ + | - ] yValB ] | distanceB ; angleB } [ , [ rotation ] [ , fill ] ] ]",
            ["CIRCLE"] = "CIRCLE [ colorSource ] [ , { [ + | - ] xVal [ , [ + | - ] yVal ] | distance ; angle } [ , [ xRadius ] [ , [ yRadius ] [ , [ startArc ] [ , [ endArc ] [ , [ rotation ] [ , stepAngle ] ] ] ] ] ] ]",
            ["GSHAPE"] = "GSHAPE image [ , { [ + | - ] xVal [ , [ + | - ] yVal ] | distance ; angle } [ , renderMode ] ]",
            ["SSHAPE"] = "SSHAPE image , { [ + | - ] xValA [ , [ + | - ] yValA ] | distanceA ; angleA } [ , { [ + | - ] xValB [ , [ + | - ] yValB ] | distanceB ; angleB } ]",
            ["DRAW"] = "DRAW [ colorSource ] [ { TO | , } { [ + | - ] xVal [ , [ + | - ] yVal ] | distance ; angle } ] ...",
            ["LOCATE"] = "LOCATE { [ + | - ] xVal , [ + | - ] yVal | distance ; angle }",
            ["COLOR"] = "COLOR colorSource , chipColor [ , chipLuminance ]",
            ["SCNCLR"] = "SCNCLR [ mode ]",
            ["SCALE"] = "SCALE active [ , vWidth , vHeight ]",
            ["HELP"] = "HELP",
            ["DO"] = "DO [ { UNTIL | WHILE } startTest ] [ : statement ] ... [ statement : ] ... [ EXIT ] [ : statement ] ... [ statement : ] ... LOOP [ { UNTIL | WHILE } endTest ] [ : otherCode ] ...",
            ["LOOP"] = "DO [ { UNTIL | WHILE } startTest ] [ : statement ] ... [ statement : ] ... [ EXIT ] [ : statement ] ... [ statement : ] ... LOOP [ { UNTIL | WHILE } endTest ] [ : otherCode ] ...",
            ["EXIT"] = "DO [ { UNTIL | WHILE } startTest ] [ : statement ] ... [ statement : ] ... [ EXIT ] [ : statement ] ... [ statement : ] ... LOOP [ { UNTIL | WHILE } endTest ] [ : otherCode ] ...",
            ["DIRECTORY"] = "DIRECTORY [ search ] [ , D driveNumber ] [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ...",
            ["DSAVE"] = "DSAVE fileName [ , D driveNumber ] [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ...",
            ["DLOAD"] = "DLOAD fileName [ , D driveNumber ] [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ...",
            ["HEADER"] = "HEADER diskName [ D fileDrive ] [ { , | ON } U unitNumber ] ... [ , I diskID ] [ , R ] ...",
            ["SCRATCH"] = "SCRATCH fileName [ D fileDrive ] [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ...",
            ["COLLECT"] = "COLLECT [ D driveNumber ] [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ...",
            ["COPY"] = "COPY originalFile [ D originalDrive ] [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ... TO copyFile [ D copyDrive ] [ { , | ON } U unitNumber ] ...",
            ["RENAME"] = "RENAME oldName [ D fileDrive ] [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ... TO newName [ { , | ON } U unitNumber ] ...",
            ["BACKUP"] = "BACKUP D originalDrive [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ... TO D copyDrive [ { , | ON } U unitNumber ] ...",
            ["DELETE"] = "DELETE { firstLine [ - [ lastLine ] ] | - lastLine }",
            ["RENUMBER"] = "RENUMBER [ [ newLineNumber ] [ , [ increment ] [ , startingLine ] ] ]",
            ["KEY"] = "KEY [ { keyNumber , definition } | ON | OFF ]",
            ["MONITOR"] = "MONITOR [ junk ]",
            ["USING"] = "CMD fileNumber [ , USING format ; expression [ , expression ] ... ] [ { , | ; } ] ~ or ~ PRINT [ USING format ; expression [ , expression ] ... ] [ { , | ; } ] ~ or ~ PRINT # fileNumber [ , USING format ; expression [ , expression ] ... ] [ { , | ; } ]",
            ["UNTIL"] = "DO [ { UNTIL | WHILE } startTest ] [ : statement ] ... [ statement : ] ... [ EXIT ] [ : statement ] ... [ statement : ] ... LOOP [ { UNTIL | WHILE } endTest ] [ : otherCode ] ...",
            ["WHILE"] = "DO [ { UNTIL | WHILE } startTest ] [ : statement ] ... [ statement : ] ... [ EXIT ] [ : statement ] ... [ statement : ] ... LOOP [ { UNTIL | WHILE } endTest ] [ : otherCode ] ...",
            ["POT"] = "POT ( adcChannel )",
            ["BUMP"] = "BUMP ( videoType )",
            ["PEN"] = "PEN ( infoType )",
            ["RSPPOS"] = "RSPPOS ( sprite , info )",
            ["RSPRITE"] = "RSPRITE ( sprite , info )",
            ["RSPCOLOR"] = "RSPCOLOR ( mcNumber )",
            ["XOR"] = "XOR ( subject , mask )",
            ["RWINDOW"] = "RWINDOW ( info )",
            ["POINTER"] = "POINTER ( variable )",
            ["BANK"] = "BANK configuration",
            ["FILTER"] = "FILTER [ cutFrequency ] [ , [ lowPass ] [ , [ bandPass ] [ , [ highPass ] [ , resonance ] ] ] ]",
            ["PLAY"] = "PLAY music",
            ["TEMPO"] = "TEMPO playRate",
            ["MOVSPR"] = "MOVSPR sprite , { { xVal , yVal } | { distance ; angle } | { angle # speed } }",
            ["SPRITE"] = "SPRITE sprite [ , [ enable ] [ , [ chipColor ] [ , [ behind ] [ , [ expandX ] [ , [ expandY ] [ , multiColor ] ] ] ] ] ]",
            ["SPRCOLOR"] = "SPRCOLOR [ mcColor1 ] [ , mcColor2 ]",
            ["RREG"] = "RREG [ registerA ] [ , [ registerX ] [ , [ registerY ] [ , [ registerP ] ] ] ]",
            ["ENVELOPE"] = "ENVELOPE toneNum [ , [ attack ] [ , [ decay ] [ , [ sustain ] [ , [ release ] [ , [ waveform ] [ , pulseWidth ] ] ] ] ] ]",
            ["SLEEP"] = "SLEEP seconds",
            ["CATALOG"] = "CATALOG [ search ] [ , D driveNumber ] [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ...",
            ["DOPEN"] = "DOPEN # fileNumber , fileName [ , D driveNumber ] [ { , | ON } U unitNumber ] ... [ , { W | L recordLength } ] [ , I twoChar ] [ , R ] ...",
            ["APPEND"] = "APPEND # fileNumber , fileName [ , D driveNumber ] [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ...",
            ["DCLOSE"] = "DCLOSE [ # fileNumver ] [ , D driveNumber ] [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ...",
            ["BSAVE"] = "BSAVE fileName , P startAddress [ , D driveNumber ] [ { , | ON } U unitNumber ] ... [ { , | ON } B saveBank ] [ , I twoChar ] [ , R ] ... TO P limitAddress [ { , | ON } U unitNumber ] ... [ { , | ON } B saveBank ] [ , R ] ...",
            ["BLOAD"] = "BLOAD fileName [ , D driveNumber ] [ { , | ON } U unitNumber ] ... [ , P loadAddress ] [ { , | ON } B loadBank ] [ , I twoChar ] [ , R ] ...",
            ["RECORD"] = "RECORD # fileNumber , recordNumber [ , byteNumber ]",
            ["CONCAT"] = "CONCAT tailFile [ D tailDrive ] [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ... TO headFile [ D headDrive ] [ { , | ON } U unitNumber ] ...",
            ["DVERIFY"] = "DVERIFY fileName [ , D driveNumber ] [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ...",
            ["DCLEAR"] = "DCLEAR [ D driveNumber ] [ { , | ON } U unitNumber ] ... [ , I twoChar ] [ , R ] ...",
            ["SPRSAV"] = "SPRSAV { { sourceSprite , { saveSprite | image2 } } | { image1 , { saveSprite | image2 } } }",
            ["COLLISION"] = "COLLISION interruptType [ , lineNumber ]",
            ["BEGIN"] = "IF condition { GOTO lineNumTrue | THEN [ lineNumTrue | BEGIN ] } [ statementT ] [ : statementT ] ... [ statementT : ] ... BEND [ junk1 ] [ : ELSE [ lineNumFalse | BEGIN ] [ statementF ] [ : statementF ] ... [ statementF : ] ... BEND [ junk2 ] ]",
            ["BEND"] = "IF condition { GOTO lineNumTrue | THEN [ lineNumTrue | BEGIN ] } [ statementT ] [ : statementT ] ... [ statementT : ] ... BEND [ junk1 ] [ : ELSE [ lineNumFalse | BEGIN ] [ statementF ] [ : statementF ] ... [ statementF : ] ... BEND [ junk2 ] ]",
            ["WINDOW"] = "WINDOW left , top , right , bottom",
            ["BOOT"] = "BOOT [ fileName ] [ , D driveNumber ] [ { , | ON } U unitNumber ] ... [ , P loadAddress ] [ { , | ON } B loadBank ] [ , I twoChar ] [ , R ] ...",
            ["WIDTH"] = "WIDTH horizontal_pixels_per_point",
            ["SPRDEF"] = "SPRDEF",
            ["QUIT"] = "QUIT",
            ["STASH"] = "STASH byteCount , systemAddress , externalAddress , externalBank",
            ["FETCH"] = "FETCH byteCount , systemAddress , externalAddress , externalBank",
            ["SWAP"] = "SWAP byteCount , systemAddress , externalAddress , externalBank",
            ["OFF"] = "KEY [ { ON | OFF | { key_number , definition } ]",
            ["FAST"] = "FAST",
            ["SLOW"] = "SLOW",
        };

    public static readonly IReadOnlyDictionary<string, (string Snippet, string Description, string Category)> CompletionInfo =
        new Dictionary<string, (string Snippet, string Description, string Category)>(StringComparer.OrdinalIgnoreCase)
        {
            ["RGR"] = ("RGR(|)", "Returns the graphics mode: 0-9 on C128.", "Graphics & Sprites"),
            ["RCLR"] = ("RCLR(|)", "Returns a chip color (1-16). Color source is 0-6; sources 5-6 are 80 column C128.", "Graphics & Sprites"),
            ["JOY"] = ("JOY(|)", "Reads joystick port 1-2. Returns direction 0-8, plus 128 when the fire button is pressed.", "Input & Output"),
            ["RDOT"] = ("RDOT(|)", "Reads the pixel cursor: X/Y coordinates (-32768 to 32767), or color source (0-1 high-resolution; 0-3 multicolor).", "Graphics & Sprites"),
            ["DEC"] = ("DEC(\"|\")", "Converts 1-4 hexadecimal digits to an integer from 0 to 65535.", "Math Functions"),
            ["HEX$"] = ("HEX$(|)", "Converts an integer from 0 to 65535 to a four-character hexadecimal string.", "String Functions"),
            ["ERR$"] = ("ERR$(|)", "Returns the error message for an error number. BASIC 7.0 error numbers range from 1 to 41.", "String Functions"),
            ["INSTR"] = ("INSTR(\"|\", \"|\", |)", "Finds a string within another string. Start position: 1-255; result: 0-255 (0 means not found).", "String Functions"),
            ["ELSE"] = ("ELSE |", "Introduces the alternate branch of an IF statement.", "Control Flow"),
            ["RESUME"] = ("RESUME |", "Continues execution after an error handled by TRAP.", "Control Flow"),
            ["TRAP"] = ("TRAP |", "Sets the line number of the error-handling routine.", "Control Flow"),
            ["TRON"] = ("TRON", "Enables execution tracing by displaying line numbers as they run.", "Program Editing"),
            ["TROFF"] = ("TROFF", "Disables execution tracing enabled by TRON.", "Program Editing"),
            ["SOUND"] = ("SOUND |, |, |", "Plays a tone on voice 1-3. BASIC 7.0 frequency range: 0-65535; duration: 0-32767.", "Sound & Music"),
            ["VOL"] = ("VOL |", "Sets master volume from 0 to 15.", "Sound & Music"),
            ["AUTO"] = ("AUTO |, |", "Automatically generates sequential program line numbers.", "Program Editing"),
            ["PUDEF"] = ("PUDEF \"|\"", "Defines the characters used for numeric output formatting.", "Input & Output"),
            ["GRAPHIC"] = ("GRAPHIC |", "Selects a graphics mode (0-5); mode 5 selects the C128 80-column text screen.", "Graphics & Sprites"),
            ["PAINT"] = ("PAINT |, |, |", "Fills an enclosed graphics area with the selected color.", "Graphics & Sprites"),
            ["CHAR"] = ("CHAR |, |, \"|\"", "Draws text at a character position in graphics mode.", "Graphics & Sprites"),
            ["BOX"] = ("BOX |, |, |, |", "Draws a box in graphics mode.", "Graphics & Sprites"),
            ["CIRCLE"] = ("CIRCLE |, |, |, |", "Draws a circle or ellipse in graphics mode.", "Graphics & Sprites"),
            ["GSHAPE"] = ("GSHAPE |, |, |", "Draws a previously saved graphics shape.", "Graphics & Sprites"),
            ["SSHAPE"] = ("SSHAPE |, |, |, |", "Saves a rectangular graphics area as a shape string.", "Graphics & Sprites"),
            ["DRAW"] = ("DRAW |, |, |, |", "Draws a line or shape in graphics mode.", "Graphics & Sprites"),
            ["LOCATE"] = ("LOCATE |, |", "Moves the graphics pixel cursor to the specified coordinates.", "Graphics & Sprites"),
            ["COLOR"] = ("COLOR |, |", "Sets a graphics or text color source.", "Graphics & Sprites"),
            ["SCNCLR"] = ("SCNCLR", "Clears the active text screen.", "Input & Output"),
            ["SCALE"] = ("SCALE |", "Enables or disables scaled graphics coordinates.", "Graphics & Sprites"),
            ["HELP"] = ("HELP", "Displays the source line associated with the most recent error.", "Program Editing"),
            ["DO"] = ("DO", "Begins a DO...LOOP block.", "Control Flow"),
            ["LOOP"] = ("LOOP", "Ends a DO...LOOP block.", "Control Flow"),
            ["EXIT"] = ("EXIT", "Exits the innermost DO...LOOP block.", "Control Flow"),
            ["DIRECTORY"] = ("DIRECTORY", "Lists the files on a disk.", "Files & Devices"),
            ["DSAVE"] = ("DSAVE \"|\"", "Saves a BASIC program to disk.", "Files & Devices"),
            ["DLOAD"] = ("DLOAD \"|\"", "Loads a BASIC program from disk.", "Files & Devices"),
            ["HEADER"] = ("HEADER \"|\", |", "Formats a disk and assigns its name and ID.", "Files & Devices"),
            ["SCRATCH"] = ("SCRATCH \"|\"", "Removes files from a disk.", "Files & Devices"),
            ["COLLECT"] = ("COLLECT", "Validates and rebuilds a disk's block allocation data.", "Files & Devices"),
            ["COPY"] = ("COPY \"|\" TO \"|\"", "Copies a file on disk.", "Files & Devices"),
            ["RENAME"] = ("RENAME \"|\" TO \"|\"", "Renames a file on disk.", "Files & Devices"),
            ["BACKUP"] = ("BACKUP", "Copies one disk to another.", "Files & Devices"),
            ["DELETE"] = ("DELETE |-|", "Deletes a range of program lines.", "Program Editing"),
            ["RENUMBER"] = ("RENUMBER |, |, |", "Renumbers program lines and updates line references.", "Program Editing"),
            ["KEY"] = ("KEY |, \"|\"", "Assigns a string to one of the function keys.", "Program Editing"),
            ["MONITOR"] = ("MONITOR", "Enters the machine-language monitor.", "System & Memory"),
            ["USING"] = ("USING |", "Introduces a numeric or string format pattern for PRINT.", "Input & Output"),
            ["UNTIL"] = ("UNTIL |", "Ends a DO...LOOP condition that repeats until the expression is true.", "Control Flow"),
            ["WHILE"] = ("WHILE |", "Sets a DO...LOOP condition that repeats while the expression is true.", "Control Flow"),
            ["POT"] = ("POT(|)", "Reads analog channel 1-4. Returns 0-255, plus 256 when the corresponding paddle button is pressed.", "Input & Output"),
            ["BUMP"] = ("BUMP(|)", "Reads sprite collisions: type 1 is sprite-sprite; type 2 is sprite-foreground. Result is a sprite bit mask from 0 to 255.", "Graphics & Sprites"),
            ["PEN"] = ("PEN(|)", "Reads light-pen data; info type is 0-4. VIC-II X: 8-364, Y: 20-255; VDC X: about 1-100, Y: about 1-32; VDC latch: 0 or 1.", "Graphics & Sprites"),
            ["RSPPOS"] = ("RSPPOS(|, |)", "Reads sprite 1-8 position or speed (info 0-2). Result: 0-511.", "Graphics & Sprites"),
            ["RSPRITE"] = ("RSPRITE(|, |)", "Reads sprite 1-8 settings (info 0-5). Most results are 0 or 1; the sprite color is 1-16.", "Graphics & Sprites"),
            ["RSPCOLOR"] = ("RSPCOLOR(|)", "Reads shared multicolor 1 or 2. Resulting chip color: 1-16.", "Graphics & Sprites"),
            ["XOR"] = ("XOR ", "Combines conditions using exclusive OR.", "Logical Operators"),
            ["RWINDOW"] = ("RWINDOW(|)", "Reads window height, width, or screen width (info 0-2). Result: 0-79; screen width is 40 or 80.", "System & Memory"),
            ["POINTER"] = ("POINTER(|)", "Returns the RAM address of a variable, from 0 to 65535.", "System & Memory"),
            ["BANK"] = ("BANK |", "Selects the memory configuration for memory-related commands and functions (0-15).", "System & Memory"),
            ["FILTER"] = ("FILTER |, |, |", "Sets SID filtering: cutoff 0-2047, low/band/high-pass flags 0-1, and resonance 0-15.", "Sound & Music"),
            ["PLAY"] = ("PLAY \"|\"", "Plays a sequence of notes and sound effects.", "Sound & Music"),
            ["TEMPO"] = ("TEMPO |", "Sets the tempo used by PLAY.", "Sound & Music"),
            ["MOVSPR"] = ("MOVSPR |, |, |", "Positions or moves a sprite.", "Graphics & Sprites"),
            ["SPRITE"] = ("SPRITE |, |, |", "Sets sprite visibility, color, priority, size, and display mode.", "Graphics & Sprites"),
            ["SPRCOLOR"] = ("SPRCOLOR |, |", "Sets the shared multicolor sprite colors (1-16).", "Graphics & Sprites"),
            ["RREG"] = ("RREG |, |, |, |", "Stores the A, X, Y, and processor-status registers from the most recent SYS in numeric variables (each value is 0-255).", "System & Memory"),
            ["ENVELOPE"] = ("ENVELOPE |, |, |, |, |", "Defines a PLAY instrument (tone number 0-9); attack, decay, sustain, and release levels are 0-15.", "Sound & Music"),
            ["SLEEP"] = ("SLEEP |", "Pauses program execution for 0-65535 seconds.", "Control Flow"),
            ["CATALOG"] = ("CATALOG", "Lists the files on a disk.", "Files & Devices"),
            ["DOPEN"] = ("DOPEN |, \"|\"", "Opens a disk file for reading or writing.", "Files & Devices"),
            ["APPEND"] = ("APPEND |, \"|\"", "Opens a disk file for appending data.", "Files & Devices"),
            ["DCLOSE"] = ("DCLOSE |", "Closes a disk file opened with DOPEN.", "Files & Devices"),
            ["BSAVE"] = ("BSAVE \"|\", B|, P| TO P|", "Saves a block of memory to disk.", "System & Memory"),
            ["BLOAD"] = ("BLOAD \"|\", B|", "Loads a block of memory from disk.", "System & Memory"),
            ["RECORD"] = ("RECORD |, |, |", "Positions a relative file at a record and position.", "Files & Devices"),
            ["CONCAT"] = ("CONCAT \"|\"", "Adds one sequential file to another.", "Files & Devices"),
            ["DVERIFY"] = ("DVERIFY \"|\"", "Verifies a disk file against memory.", "Files & Devices"),
            ["DCLEAR"] = ("DCLEAR", "Closes all open disk channels.", "Files & Devices"),
            ["SPRSAV"] = ("SPRSAV |, |", "Saves sprite data to or loads it from a variable.", "Graphics & Sprites"),
            ["COLLISION"] = ("COLLISION |, |", "Sets a line to run when the selected collision event occurs.", "Graphics & Sprites"),
            ["BEGIN"] = ("BEGIN", "Preposition after THEN or ELSE that allows an IF clause to span multiple program lines; pair it with BEND.", "Control Flow"),
            ["BEND"] = ("BEND", "Ends an IF clause begun with BEGIN; it may be followed by ELSE.", "Control Flow"),
            ["WINDOW"] = ("WINDOW |, |, |, |", "Sets the text window boundaries.", "Input & Output"),
            ["BOOT"] = ("BOOT", "Boots the system from the selected device.", "System & Memory"),
            ["WIDTH"] = ("WIDTH |", "Sets the width of the active text display.", "Input & Output"),
            ["SPRDEF"] = ("SPRDEF", "Opens the sprite editor.", "Graphics & Sprites"),
            ["QUIT"] = ("QUIT", "On BASIC 7.0, reports UNIMPLEMENTED COMMAND rather than exiting the BASIC interpreter.", "System & Memory"),
            ["STASH"] = ("STASH |, |, |, |", "Copies system RAM to an REU. Byte count and addresses: 0-65535 (0 bytes means 65536); REU bank: 0-15.", "System & Memory"),
            ["FETCH"] = ("FETCH |, |, |, |", "Copies data from an REU into system RAM. Byte count and addresses: 0-65535 (0 bytes means 65536); REU bank: 0-15.", "System & Memory"),
            ["SWAP"] = ("SWAP |, |, |, |", "Exchanges data between system RAM and an REU. Byte count and addresses: 0-65535 (0 bytes means 65536); REU bank: 0-15.", "System & Memory"),
            ["OFF"] = ("OFF", "Preposition used with KEY; on BASIC 7.0, KEY OFF reports UNIMPLEMENTED COMMAND.", "Program Editing"),
            ["FAST"] = ("FAST", "Switches the processor to 2 MHz mode.", "System & Memory"),
            ["SLOW"] = ("SLOW", "Switches the processor to 1 MHz mode.", "System & Memory"),
        };

    public static bool TryGetKeyword(byte[] tokens, int position, out string keyword, out int tokenLength)
    {
        if (position >= 0 && position + 1 < tokens.Length &&
            TwoByteReverseTokenMap.TryGetValue((tokens[position], tokens[position + 1]), out string? twoByteKeyword) &&
            twoByteKeyword is not null)
        {
            keyword = twoByteKeyword;
            tokenLength = 2;
            return true;
        }

        if (position >= 0 && position < tokens.Length &&
            SingleByteReverseTokenMap.TryGetValue(tokens[position], out string? singleByteKeyword) &&
            singleByteKeyword is not null)
        {
            keyword = singleByteKeyword;
            tokenLength = 1;
            return true;
        }

        keyword = "";
        tokenLength = 0;
        return false;
    }

    private static Dictionary<string, byte[]> CreateTokenMap()
    {
        var tokens = BasicTokens.TokenMap.ToDictionary(
            pair => pair.Key,
            pair => new[] { pair.Value },
            StringComparer.OrdinalIgnoreCase);

        foreach (var (keyword, token) in new (string, byte[])[]
        {
            ("RGR", [0xCC]), ("RCLR", [0xCD]), ("JOY", [0xCF]), ("RDOT", [0xD0]),
            ("DEC", [0xD1]), ("HEX$", [0xD2]), ("ERR$", [0xD3]), ("INSTR", [0xD4]),
            ("ELSE", [0xD5]), ("RESUME", [0xD6]), ("TRAP", [0xD7]), ("TRON", [0xD8]),
            ("TROFF", [0xD9]), ("SOUND", [0xDA]), ("VOL", [0xDB]), ("AUTO", [0xDC]),
            ("PUDEF", [0xDD]), ("GRAPHIC", [0xDE]), ("PAINT", [0xDF]), ("CHAR", [0xE0]),
            ("BOX", [0xE1]), ("CIRCLE", [0xE2]), ("GSHAPE", [0xE3]), ("SSHAPE", [0xE4]),
            ("DRAW", [0xE5]), ("LOCATE", [0xE6]), ("COLOR", [0xE7]), ("SCNCLR", [0xE8]),
            ("SCALE", [0xE9]), ("HELP", [0xEA]), ("DO", [0xEB]), ("LOOP", [0xEC]),
            ("EXIT", [0xED]), ("DIRECTORY", [0xEE]), ("DSAVE", [0xEF]), ("DLOAD", [0xF0]),
            ("HEADER", [0xF1]), ("SCRATCH", [0xF2]), ("COLLECT", [0xF3]), ("COPY", [0xF4]),
            ("RENAME", [0xF5]), ("BACKUP", [0xF6]), ("DELETE", [0xF7]), ("RENUMBER", [0xF8]),
            ("KEY", [0xF9]), ("MONITOR", [0xFA]), ("USING", [0xFB]), ("UNTIL", [0xFC]),
            ("WHILE", [0xFD]),

            ("POT", [0xCE, 0x02]), ("BUMP", [0xCE, 0x03]), ("PEN", [0xCE, 0x04]),
            ("RSPPOS", [0xCE, 0x05]), ("RSPRITE", [0xCE, 0x06]), ("RSPCOLOR", [0xCE, 0x07]),
            ("XOR", [0xCE, 0x08]), ("RWINDOW", [0xCE, 0x09]), ("POINTER", [0xCE, 0x0A]),

            ("BANK", [0xFE, 0x02]), ("FILTER", [0xFE, 0x03]), ("PLAY", [0xFE, 0x04]),
            ("TEMPO", [0xFE, 0x05]), ("MOVSPR", [0xFE, 0x06]), ("SPRITE", [0xFE, 0x07]),
            ("SPRCOLOR", [0xFE, 0x08]), ("RREG", [0xFE, 0x09]), ("ENVELOPE", [0xFE, 0x0A]),
            ("SLEEP", [0xFE, 0x0B]), ("CATALOG", [0xFE, 0x0C]), ("DOPEN", [0xFE, 0x0D]),
            ("APPEND", [0xFE, 0x0E]), ("DCLOSE", [0xFE, 0x0F]), ("BSAVE", [0xFE, 0x10]),
            ("BLOAD", [0xFE, 0x11]), ("RECORD", [0xFE, 0x12]), ("CONCAT", [0xFE, 0x13]),
            ("DVERIFY", [0xFE, 0x14]), ("DCLEAR", [0xFE, 0x15]), ("SPRSAV", [0xFE, 0x16]),
            ("COLLISION", [0xFE, 0x17]), ("BEGIN", [0xFE, 0x18]), ("BEND", [0xFE, 0x19]),
            ("WINDOW", [0xFE, 0x1A]), ("BOOT", [0xFE, 0x1B]), ("WIDTH", [0xFE, 0x1C]),
            ("SPRDEF", [0xFE, 0x1D]), ("QUIT", [0xFE, 0x1E]), ("STASH", [0xFE, 0x1F]),
            ("FETCH", [0xFE, 0x21]), ("SWAP", [0xFE, 0x23]), ("OFF", [0xFE, 0x24]),
            ("FAST", [0xFE, 0x25]), ("SLOW", [0xFE, 0x26]),
        })
        {
            tokens.Add(keyword, token);
        }

        return tokens;
    }
}
