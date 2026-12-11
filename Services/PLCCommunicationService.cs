using System;
using HslCommunication;
using HslCommunication.Profinet.Melsec;

namespace VisionViewers.Services
{
    /// <summary>
    /// Kết nối PLC Mitsubishi qua driver MelsecMcNet của HslCommunication (không dùng MC tự viết).
    /// Địa chỉ thanh ghi truyền theo cú pháp HslCommunication, ví dụ D0 hoặc D100.
    /// </summary>
    public sealed class PLCCommunicationService : IDisposable
    {
        private readonly MelsecMcNet _client;
        private bool _disposed;

        public PLCCommunicationService(string ip, int port)
            : this(ip, port, null)
        {
        }

        private PLCCommunicationService(string ip, int port, int? timeoutMilliseconds)
        {
            if (string.IsNullOrWhiteSpace(ip)) throw new ArgumentException("PLC IP is required.", "ip");
            if (port < 1 || port > 65535) throw new ArgumentOutOfRangeException("port");

            // Same HSL driver as RemotePLC.HslPlcClient; HSL handles MC framing and transport.
            _client = new MelsecMcNet(ip, port);
            if (timeoutMilliseconds.HasValue)
            {
                _client.ConnectTimeOut = timeoutMilliseconds.Value;
                _client.ReceiveTimeOut = timeoutMilliseconds.Value;
            }
        }

        internal static string TestConnection(string ip, int port)
        {
            try
            {
                using (var service = new PLCCommunicationService(ip, port, 3000))
                {
                    var connection = service.Connect();
                    if (!connection.IsSuccess)
                        return $"HSL connection failed ({connection.ErrorCode}): {connection.Message}";

                    // ConnectServer alone only opens TCP for MC. Verify a read-only MC request.
                    var read = service.ReadRegister("D0");
                    if (!read.IsSuccess)
                        return $"HSL TCP connected. Read D0 failed ({read.ErrorCode}): {read.Message}";

                    return $"HSL connected and read verified. D0 = {read.Content}. No data written.";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning(ex.ToString());
                return $"HSL connection test failed: {ex.Message}";
            }
        }

        /// <summary>Thiết lập kết nối đến PLC.</summary>
        public OperateResult Connect()
        {
            ThrowIfDisposed();
            return _client.ConnectServer();
        }

        /// <summary>Đọc một thanh ghi word 16-bit có dấu (2 byte) theo địa chỉ HSL.</summary>
        public OperateResult<short> ReadRegister(string address)
        {
            ThrowIfDisposed();
            ValidateAddress(address);
            return _client.ReadInt16(address);
        }

        /// <summary>Ghi một giá trị word 16-bit có dấu (2 byte) theo địa chỉ HSL.</summary>
        public OperateResult WriteRegister(string address, short value)
        {
            ThrowIfDisposed();
            ValidateAddress(address);
            return _client.Write(address, value);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _client.ConnectClose();
            _disposed = true;
        }

        private static void ValidateAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("PLC register address is required.", "address");
        }

        private void ThrowIfDisposed()
        {
            if (_disposed) throw new ObjectDisposedException("PLCCommunicationService");
        }
    }
}
