// Copyright (c) 2026 Moonspace Labs, LLC
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace ReadyCode.C64U;

/// <summary>
/// C64 Ultimate debug session configured for a C128U2 running BASIC 7.0.
/// </summary>
public sealed class C128U2DebugSession : C64UDebugSession
{
    /// <summary>
    /// Memory address used to upload the debugger stub on a C128U2.
    /// </summary>
    public const ushort StubBaseAddress = 0x1600;
    private static readonly TimeSpan _requestTimeout = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan _requestPollInterval = TimeSpan.FromMilliseconds(10);

    private readonly SemaphoreSlim _bankRequestLock = new(1, 1);

    private C128U2DebugSession(
        string baseUrl,
        IReadOnlyDictionary<string, ushort> labels,
        byte[] originalGoneVector,
        C64UltimateClient client)
        : base(baseUrl, labels, originalGoneVector, client)
    {
    }

    /// <summary>
    /// Starts a C128U2 debug session with the stub at its C128-safe memory address.
    /// </summary>
    public static Task<C128U2DebugSession> StartAsync(string baseUrl) =>
        StartCoreAsync(
            baseUrl,
            StubBaseAddress,
            C128U2DebugStub.Assemble,
            new C128U2UltimateClient(),
            (url, labels, originalGoneVector, client) => new C128U2DebugSession(url, labels, originalGoneVector, client));

    /// <summary>
    /// Reads CURLIN from the C128 BASIC 7 zero-page locations.
    /// </summary>
    public async Task<ushort> ReadCurlinAsync()
    {
        byte[] data = await ReadMemoryAsync(0x3B, 2);
        return (ushort)(data[0] | (data[1] << 8));
    }

    /// <summary>
    /// Reads BASIC variable data from C128 RAM block 1.
    /// </summary>
    public override async Task<byte[]> ReadBasicMemoryAsync(ushort startAddress, int length)
    {
        if (length < 0 || (long)startAddress + length > 0x10000)
            throw new ArgumentOutOfRangeException(nameof(length));
        if (length == 0)
            return Array.Empty<byte>();
        if (!IsHalted)
            throw new InvalidOperationException("C128 BASIC memory can only be read while the debug session is halted.");

        await _bankRequestLock.WaitAsync();
        try
        {
            byte[] result = new byte[length];
            int offset = 0;
            while (offset < length)
            {
                int chunkLength = Math.Min(C128U2DebugStub.MaximumTransferLength, length - offset);
                ushort address = (ushort)(startAddress + offset);
                await WriteBankRequestAsync(C128U2DebugStub.Bank1ReadCommand, address, chunkLength);
                byte[] chunk = await Client.ReadMemoryAsync(BaseUrl, GetLabel("BANK1_DATA"), chunkLength);
                Array.Copy(chunk, 0, result, offset, chunkLength);
                offset += chunkLength;
            }

            return result;
        }
        finally
        {
            _bankRequestLock.Release();
        }
    }

    /// <summary>
    /// Writes BASIC variable data to C128 RAM block 1.
    /// </summary>
    public override async Task WriteBasicMemoryAsync(ushort startAddress, byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if ((long)startAddress + data.Length > 0x10000)
            throw new ArgumentOutOfRangeException(nameof(data));
        if (data.Length == 0)
            return;
        if (!IsHalted)
            throw new InvalidOperationException("C128 BASIC memory can only be written while the debug session is halted.");

        await _bankRequestLock.WaitAsync();
        try
        {
            int offset = 0;
            while (offset < data.Length)
            {
                int chunkLength = Math.Min(C128U2DebugStub.MaximumTransferLength, data.Length - offset);
                ushort address = (ushort)(startAddress + offset);
                await Client.WriteMemoryAsync(BaseUrl, GetLabel("BANK1_DATA"), data.AsMemory(offset, chunkLength).ToArray());
                await WriteBankRequestAsync(C128U2DebugStub.Bank1WriteCommand, address, chunkLength);
                offset += chunkLength;
            }
        }
        finally
        {
            _bankRequestLock.Release();
        }
    }

    protected override async Task OnBeforeResumeAsync()
    {
        await _bankRequestLock.WaitAsync();
        _bankRequestLock.Release();
    }

    private async Task WriteBankRequestAsync(byte command, ushort address, int length)
    {
        await Client.WriteMemoryAsync(BaseUrl, GetLabel("BANK1_STATUS"), new byte[] { 0 });
        await Client.WriteMemoryAsync(BaseUrl, GetLabel("BANK1_ADDRESS_LO"), new byte[] { (byte)address, (byte)(address >> 8) });
        await Client.WriteMemoryAsync(BaseUrl, GetLabel("BANK1_LENGTH"), new byte[] { (byte)length });
        await Client.WriteMemoryAsync(BaseUrl, GetLabel("BANK1_COMMAND"), new[] { command });

        var deadline = DateTime.UtcNow + _requestTimeout;
        while (DateTime.UtcNow < deadline)
        {
            byte[] status = await Client.ReadMemoryAsync(BaseUrl, GetLabel("BANK1_STATUS"), 1);
            if (status[0] == C128U2DebugStub.Bank1RequestComplete)
                return;
            if (status[0] == C128U2DebugStub.Bank1RequestError)
                throw new InvalidOperationException("The C128 debug stub rejected a bank-1 memory request.");
            await Task.Delay(_requestPollInterval);
        }

        throw new TimeoutException("The C128 debug stub did not complete its bank-1 memory request within two seconds.");
    }

    private ushort GetLabel(string name) => GetStubLabel(name);
}
