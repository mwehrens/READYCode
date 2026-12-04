// Copyright (c) 2026 Moonspace Labs, LLC
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Net.Http;

namespace ReadyCode.C64U;

/// <summary>
/// REST client configuration for a C128 Ultimate II+.
/// </summary>
public sealed class C128U2UltimateClient : C64UltimateClient
{
    private static readonly HttpClient _httpClient = new();
    public const ushort C128KeyboardBufferAddress = 0x034A;
    public const ushort C128KeyboardBufferLengthAddress = 0x00D0;
    public const string C128TargetDisplayName = "The C128 UltimateII+";

    protected override string TargetDisplayName => C128TargetDisplayName;
    protected override ushort KeyboardBufferAddress => C128KeyboardBufferAddress;
    protected override ushort KeyboardBufferLengthAddress => C128KeyboardBufferLengthAddress;

   /// <summary>
    /// Uploads a tokenized BASIC program without running it via 
    /// not POST /v1/runners:load_prg - the C64 Ultimate's REST API has no way to do that, so this client does it manually:
    /// call reset
    /// poke keyboard buffer with 'load'
    /// user (or calling code) can start it afterward with a typed RUN, or with TypeAsync
    /// Contrast RunPrgAsync, which runs it immediately.
    /// </summary>
    /// <param name="baseUrl">Base URL of the C64 Ultimate's REST API.</param>
    /// <param name="prgData">The PRG-format program data to upload.</param>
    /// <returns>The response body returned by the device.</returns>
    public override async Task<string> LoadPrgAsync(string baseUrl, byte[] prgData)
    {
        await MachineActionAsync(baseUrl, "reset"); // reset the machine first, so the keyboard buffer is empty and ready for the 'load' command
        await Task.Delay(1500); // c128 reset takes time
        // overwrite the PRG's load address with 00 01, this should make basic see the prg
        prgData[1] = 0x00;
        await WriteMemory(baseUrl, 0x1C00, prgData[1..]); // write the PRG data to memory starting at 1C00
        // and skip the first two bytes (load address) and convert the rest to hex

        // write the TEXT_TOP end of basic 1210 1211 to 1C01+length
        var cnt = 0x1c00 + prgData.Length - 1;
        byte[] prgend = [(byte)(cnt & 0xFF), (byte)((cnt >> 8) & 0xFF)];
        await WriteMemoryAsync(baseUrl, 0x1210, prgend); // write the end-of-basic

        string body = "";
        return body;
    }

    /// <summary>
    /// Uploads a tokenized BASIC program and runs it immediately via keyboard buffer pokes.
    /// </summary>
    /// <param name="baseUrl">Base URL of the C128 UltimateII+ REST API.</param>
    /// <param name="prgData">The PRG-format program data to upload.</param>
    /// <returns>The response body returned by the device.</returns>
    public override async Task<string> RunPrgAsync(string baseUrl, byte[] prgData)
    {
        string body = await LoadPrgAsync(baseUrl, prgData); // load the PRG into memory first

        // write RUN into keyboard buffer at 034A
        await TypeAsync(baseUrl, "RUN\r"); // type RUN + newline into the keyboard buffer

        return body;
    }


    /// <summary>
    /// Writes bytes in chunks of 128 byte to WriteMemAsync
    /// </summary>
    /// <param name="baseUrl">Base URL of the C128 UltimateII+ REST API.</param>
    /// <param name="address">The memory address to start writing at.</param>
    /// <param name="data">The bytes to write.</param>
    public async Task WriteMemory(string baseUrl, ushort address, byte[] data)
    {
        var to_do = data.Length;
        while (to_do > 128) // write in chunks of 128 bytes (limit of Ultimate REST)
        {
            await WriteMemoryAsync(baseUrl, address, data[..128]);
            to_do -= 128;
            address += 128;
            data = data[128..]; // the rest
        }
        await WriteMemoryAsync(baseUrl, address, data);  // final chunk
    }

}
