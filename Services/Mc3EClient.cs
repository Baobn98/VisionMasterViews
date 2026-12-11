using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;

namespace VisionViewers.Services
{
    public sealed class Mc3EClient : IPlcClient
    {
        private TcpClient _tcp;
        private NetworkStream _stream;
        private readonly object _sync = new object();
        public string Host { get; private set; }
        public int Port { get; private set; }
        public int Timeout { get; set; } = 3000;
        public bool IsConnected
        {
            get
            {
                var tcp = _tcp;
                return tcp != null && tcp.Connected;
            }
        }

        public Mc3EClient(string host, int port)
        {
            Host = host; Port = port;
        }
        public void Connect()
        {
            Disconnect();
            _tcp = new TcpClient();
            var ar = _tcp.BeginConnect(Host, Port, null, null);
            if (!ar.AsyncWaitHandle.WaitOne(Timeout))
            {
                _tcp.Close();
                throw new TimeoutException("Timeout khi kết nối PLC.");
            }
            _tcp.EndConnect(ar);
            _tcp.ReceiveTimeout = Timeout;
            _tcp.SendTimeout = Timeout;
            _stream = _tcp.GetStream();
            _stream.ReadTimeout = Timeout;
            _stream.WriteTimeout = Timeout;
        }
        public void Disconnect()
        {
            try
            {
                if (_stream != null) _stream.Close();
            }
            catch { }
            try
            {
                if (_tcp != null) _tcp.Close();
            }
            catch { }
            _stream = null; _tcp = null;
        }
        public void Dispose() { Disconnect(); }

        public ushort[] ReadWords(string device, int start, int count)
        {
            var p = BuildRead(device, start, count, false); var r = Transact(p);
            CheckEndCode(r);
            if (r.Length != 2 + count * 2) throw new InvalidDataException("Số word trong phản hồi MC 3E không khớp yêu cầu.");
            var data = new ushort[(r.Length - 2) / 2];
            for (int i = 0; i < data.Length; i++) data[i] = BitConverter.ToUInt16(r, 2 + i * 2);
            return data;
        }
        public bool[] ReadBits(string device, int start, int count)
        {
            var p = BuildRead(device, start, count, true);
            var r = Transact(p);
            CheckEndCode(r);
            if (r.Length != 2 + (count + 1) / 2) throw new InvalidDataException("Số byte dữ liệu bit trong phản hồi MC 3E không khớp yêu cầu.");
            var bits = new bool[count];
            for (int i = 0; i < count; i++)
            {
                int b = i / 2;
                bits[i] = (i % 2 == 0 ? (r[2 + b] & 0x10) != 0 : (r[2 + b] & 0x01) != 0);
            }
            return bits;
        }
        public void WriteWords(string device, int start, ushort[] values)
        {
            CheckEndCode(Transact(BuildWrite(device, start, values, false)));
        }
        public void WriteBits(string device, int start, bool[] values)
        {
            CheckEndCode(Transact(BuildWrite(device, start, values, true)));
        }

        public bool ReadTrigger(string address)
        {
            var parsed = ParseRegisterAddress(address);
            return IsBitDevice(parsed.Device)
                ? ReadBits(parsed.Device, parsed.Address, 1)[0]
                : ReadWords(parsed.Device, parsed.Address, 1)[0] != 0;
        }

        public void ResetTrigger(string address)
        {
            var parsed = ParseRegisterAddress(address);
            if (IsBitDevice(parsed.Device)) WriteBits(parsed.Device, parsed.Address, new[] { false });
            else WriteWords(parsed.Device, parsed.Address, new ushort[] { 0 });
        }

        public static (string Device, int Address) ParseRegisterAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address)) throw new ArgumentException("PLC trigger address is required.", nameof(address));
            var value = address.Trim().ToUpperInvariant();
            string device = value.StartsWith("ZR", StringComparison.Ordinal) ? "ZR" : value.Substring(0, 1);
            if (!int.TryParse(value.Substring(device.Length), out var number) || number < 0)
                throw new ArgumentException("Invalid PLC trigger address: " + address, nameof(address));
            DeviceCode(device);
            return (device, number);
        }

        private byte[] BuildRead(string device, int start, int count, bool bit)
        {
            var body = new List<byte>();
            AddHeader(body, 0x0401, bit ? (ushort)0x0001 : (ushort)0x0000, 0x0010);
            AddAddress(body, start);
            body.Add(DeviceCode(device));
            AddU16(body, (ushort)count);
            return Frame(body);
        }
        private byte[] BuildWrite(string device, int start, ushort[] values, bool bit)
        {
            var body = new List<byte>();
            AddHeader(body, 0x1401, 0x0000, 0x0010);
            AddAddress(body, start);
            body.Add(DeviceCode(device));
            AddU16(body, (ushort)values.Length);
            foreach (var v in values) AddU16(body, v);
            return Frame(body);
        }
        private byte[] BuildWrite(string device, int start, bool[] values, bool bit)
        {
            var body = new List<byte>(); AddHeader(body, 0x1401, 0x0001, 0x0010); AddAddress(body, start); body.Add(DeviceCode(device)); AddU16(body, (ushort)values.Length);
            for (int i = 0; i < values.Length; i += 2) body.Add((byte)((values[i] ? 0x10 : 0) | (i + 1 < values.Length && values[i + 1] ? 1 : 0)));
            return Frame(body);
        }
        private void AddHeader(List<byte> b, ushort command, ushort sub, ushort monitor) { AddU16(b, 0x0050); b.Add(0); b.Add(0xFF); AddU16(b, 0x03FF); b.Add(0); AddU16(b, 0); AddU16(b, monitor); AddU16(b, command); AddU16(b, sub); }
        private static void AddAddress(List<byte> b, int address) { b.Add((byte)(address & 255)); b.Add((byte)((address >> 8) & 255)); b.Add((byte)((address >> 16) & 255)); }
        private static void AddU16(List<byte> b, ushort n) { b.Add((byte)(n & 255)); b.Add((byte)(n >> 8)); }
        private static byte[] Frame(List<byte> body)
        {
            // The length field excludes the 9-byte header and includes the monitoring timer.
            var frame = body.ToArray();
            ushort length = checked((ushort)(frame.Length - 9));
            frame[7] = (byte)length;
            frame[8] = (byte)(length >> 8);
            return frame;
        }

        private byte[] Transact(byte[] request)
        {
            lock (_sync)
            {
                var stream = _stream;
                if (stream == null || !IsConnected) throw new InvalidOperationException("Chưa kết nối PLC.");
                try
                {
                    stream.Write(request, 0, request.Length);
                    var header = ReadExact(stream, 9);
                    if (header[0] != 0xD0 || header[1] != 0x00)
                        throw new InvalidDataException("Phản hồi không đúng khung MC 3E Binary.");
                    ushort length = BitConverter.ToUInt16(header, 7);
                    if (length < 2)
                        throw new InvalidDataException("Phản hồi MC 3E thiếu mã kết quả.");
                    return ReadExact(stream, length);
                }
                catch (IOException ex) when (ex.InnerException is SocketException socketError && socketError.SocketErrorCode == SocketError.TimedOut)
                {
                    Disconnect();
                    throw new TimeoutException($"MC 3E timeout sau {Timeout} ms tại {Host}:{Port}. Kiểm tra cổng MC Protocol, TCP và chế độ Binary trên PLC.", ex);
                }
                catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is ObjectDisposedException)
                {
                    Disconnect();
                    throw;
                }
            }
        }

        private static byte[] ReadExact(NetworkStream stream, int length)
        {
            var buffer = new byte[length];
            int offset = 0;
            while (offset < length)
            {
                int received = stream.Read(buffer, offset, length - offset);
                if (received == 0) throw new EndOfStreamException("PLC đã đóng kết nối khi đang nhận phản hồi MC 3E.");
                offset += received;
            }
            return buffer;
        }

        private static void CheckEndCode(byte[] response)
        {
            ushort code = BitConverter.ToUInt16(response, 0); 
            if (code != 0) throw new Exception("PLC trả về mã lỗi: 0x" + code.ToString("X4"));
        }
        public static byte DeviceCode(string d)
        {
            switch (d.ToUpperInvariant()) { case "M": return 0x90; case "L": return 0x92; case "X": return 0x9C; case "Y": return 0x9D; case "B": return 0xA0; case "D": return 0xA8; case "W": return 0xB4; case "R": return 0xAF; case "ZR": return 0xB0; default: throw new ArgumentException("Thiết bị chưa hỗ trợ: " + d); }
        }
        public static bool IsBitDevice(string d) { return "M L X Y B".Split(' ').Contains(d.ToUpperInvariant()); }
    }
}


