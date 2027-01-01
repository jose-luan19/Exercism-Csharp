public static class TelemetryBuffer
{
    public static byte[] ToBuffer(long reading)
    {
        (var payload, var bytesUsados, var unsigned) = reading switch
        {
            long v when v >= ushort.MinValue && v <= ushort.MaxValue =>
                (BitConverter.GetBytes((ushort)v), 2, true),
            long v when v >= short.MinValue && v <= short.MaxValue =>
                (BitConverter.GetBytes((short)v), 2, false),
            long v when v >= int.MinValue && v <= int.MaxValue =>
                (BitConverter.GetBytes((int)v), 4, false),
            long v when v >= uint.MinValue && v <= uint.MaxValue =>
                (BitConverter.GetBytes((uint)v), 4, true),
            _ => (BitConverter.GetBytes(reading), 8, false)
        };
        byte[] buffer = new byte[9];
        Buffer.BlockCopy(payload, 0, buffer, 1, bytesUsados);
        
        buffer[0] = unsigned ?  (byte)(bytesUsados) : (byte)(256 - bytesUsados);
        return buffer;
    }

    public static long FromBuffer(byte[] buffer)
    {
        if (buffer == null || buffer.Length < 9)
            return 0;

        return buffer[0] switch
        {
            0x02 => BitConverter.ToUInt16(buffer, 1),
            0xFE => BitConverter.ToInt16(buffer, 1),

            0x04 => BitConverter.ToUInt32(buffer, 1),
            0xFC => BitConverter.ToInt32(buffer, 1),

            0xF8 => BitConverter.ToInt64(buffer, 1),

            _ => 0
        };
    }
}
