// Copyright (c) 2026 Moonspace Labs, LLC
// Licensed under the MIT License. See LICENSE in the project root for license information.

using ReadyCode.Assembler;

namespace ReadyCode.C64U;

/// <summary>
/// C128U2 version of the machine-code stub <see cref="C128U2DebugSession"/> injects to hook the
/// BASIC interpreter's GONE vector ($0308-$0309). The C128 stores CURLIN at $3B/$3C rather than
/// the C64's $39/$3A.
/// </summary>
public static class C128U2DebugStub
{
    public const byte Bank1ReadCommand = 1;
    public const byte Bank1WriteCommand = 2;
    public const byte Bank1RequestPending = 1;
    public const byte Bank1RequestComplete = 2;
    public const byte Bank1RequestError = 0xFF;
    public const int MaximumTransferLength = 32;
    public const ushort FetchVectorOperandAddress = 0x02AA;  // FETCH
    public const ushort StoreVectorOperandAddress = 0x02B9;  // STASH

    /// <summary>
    /// The number of breakpoint slots reserved in the stub's data area.
    /// </summary>
    public const int MaxBreakpoints = 8;

    private static readonly string _source = $@"
; ── C128U2 BASIC debug stub ────────────────────────────────────────────
; Hooked into the GONE vector ($0308-$0309), which the BASIC interpreter jumps through
; indirectly before executing every statement.

START:
    LDA #$00
    STA RESUME_FLAG

    LDA $3B
    CMP LAST_LINE_LO
    BNE NEW_LINE
    LDA $3C
    CMP LAST_LINE_HI
    BEQ CHECK_BREAK

NEW_LINE:
    LDA $3B
    STA LAST_LINE_LO
    LDA $3C
    STA LAST_LINE_HI

    LDA STEP_MODE
    BNE DO_HALT

CHECK_BREAK:
    LDX #$00

CHECK_BREAK_LOOP:
    CPX BREAK_COUNT
    BCS NOT_NEW_LINE

    LDA $3B
    CMP BREAK_LINES_LO,X
    BNE CHECK_BREAK_NEXT
    LDA $3C
    CMP BREAK_LINES_HI,X
    BEQ DO_HALT

CHECK_BREAK_NEXT:
    INX
    JMP CHECK_BREAK_LOOP

DO_HALT:
    LDA #$FF
    STA HALTED_FLAG
    INC HALT_COUNT

WAIT_RESUME:
    JSR PROCESS_BANK1_REQUEST
    LDA RESUME_FLAG
    BEQ WAIT_RESUME
    LDA #$00
    STA RESUME_FLAG
    STA HALTED_FLAG

NOT_NEW_LINE:
    JMP (ORIG_GONE_LO)

; respond to a request from the host to read or write a block of memory in bank 1.
PROCESS_BANK1_REQUEST:
    LDA BANK1_COMMAND
    BEQ BANK1_REQUEST_RETURN
; use X to set ($FA) to BANK1_ADDRESS
    LDX BANK1_ADDRESS_LO
    STX $FA
    LDX BANK1_ADDRESS_HI
    STX $FB
    CMP #{Bank1ReadCommand}
    BEQ BANK1_READ_REQUEST
    CMP #{Bank1WriteCommand}
    BEQ BANK1_WRITE_REQUEST
    LDA #{Bank1RequestError}
    STA BANK1_STATUS
    LDA #$00
    STA BANK1_COMMAND
    RTS

BANK1_READ_REQUEST:
    LDA ${FetchVectorOperandAddress:X4}
    STA SAVED_FETCH_VECTOR
    LDY #$00
BANK1_READ_LOOP:
    CPY BANK1_LENGTH
    BEQ BANK1_READ_DONE
    LDA #$FA
    LDX #$01
    JSR $FF74
    STA BANK1_DATA,Y
    INY
    BNE BANK1_READ_LOOP
BANK1_READ_DONE:
    LDA SAVED_FETCH_VECTOR
    STA ${FetchVectorOperandAddress:X4}
    JMP BANK1_REQUEST_FINISH

BANK1_WRITE_REQUEST:
    LDA ${StoreVectorOperandAddress:X4}
    STA SAVED_STORE_VECTOR
    LDA #$FA
    STA ${StoreVectorOperandAddress:X4}
    LDY #$00
BANK1_WRITE_LOOP:
    CPY BANK1_LENGTH
    BEQ BANK1_WRITE_DONE
    LDA BANK1_DATA,Y
    LDX #$01
    JSR $FF77
    INY
    BNE BANK1_WRITE_LOOP
BANK1_WRITE_DONE:
    LDA SAVED_STORE_VECTOR
    STA ${StoreVectorOperandAddress:X4}
    JMP BANK1_REQUEST_FINISH

BANK1_REQUEST_FINISH:
    LDA #$00
    STA BANK1_COMMAND
    LDA #{Bank1RequestComplete}
    STA BANK1_STATUS
BANK1_REQUEST_RETURN:
    RTS


ORIG_GONE_LO:   .byte 0
ORIG_GONE_HI:   .byte 0
LAST_LINE_LO:   .byte 0
LAST_LINE_HI:   .byte 0
BREAK_COUNT:    .byte 0
BREAK_LINES_LO: .byte {ZeroList()}
BREAK_LINES_HI: .byte {ZeroList()}
STEP_MODE:      .byte 0
HALTED_FLAG:    .byte 0
RESUME_FLAG:    .byte 0
HALT_COUNT:     .byte 0
SAVED_FETCH_VECTOR: .byte 0
SAVED_STORE_VECTOR: .byte 0
BANK1_COMMAND:  .byte 0
BANK1_STATUS:   .byte 0
BANK1_ADDRESS_LO: .byte 0
BANK1_ADDRESS_HI: .byte 0
BANK1_LENGTH:   .byte 0
BANK1_DATA:     .byte {string.Join(",", Enumerable.Repeat("0", MaximumTransferLength))}
";

    private static string ZeroList() => string.Join(",", Enumerable.Repeat("0", MaxBreakpoints));

    /// <summary>
    /// Assembles the stub for the given base address.
    /// </summary>
    /// <param name="baseAddress">The address the stub will be uploaded to.</param>
    /// <returns>The raw code and data bytes and their resolved memory labels.</returns>
    public static (byte[] Bytes, IReadOnlyDictionary<string, ushort> Labels) Assemble(ushort baseAddress)
    {
        var result = new Asm6502Assembler().Assemble(_source, standaloneOutput: true, defaultOriginAddress: baseAddress);

        if (!result.Success)
        {
            string errors = string.Join("; ", result.Errors.Select(e => $"line {e.LineNumber}: {e.Message}"));
            throw new InvalidOperationException($"Internal error: the C128U2 debug stub failed to assemble ({errors}).");
        }

        byte[] bytes = result.PrgBytes![2..];
        return (bytes, result.Labels);
    }
}
