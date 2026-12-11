using System;
using System.Linq;
using HslCommunication;
using HslCommunication.Profinet.Melsec;

namespace VisionViewers.Services
{
    public sealed class HslPlcClient : IPlcClient
    {
        private readonly MelsecMcNet _client;
        public HslPlcClient(string host, int port) { _client = new MelsecMcNet(host, port) { ConnectTimeOut = 3000, ReceiveTimeOut = 3000 }; }
        // Last known state, maintained by this adapter; not a live cable-status sensor.
        private bool _isConnected;
        private OperateResult _lastResult;
        public bool IsConnected
        {
            get { return _lastResult?.IsSuccess ?? false; }
            set { _isConnected = value; }
        }
        public bool Connect()
        {
            _isConnected = false;
            try
            {
                _lastResult = _client.ConnectServer();
                _isConnected = _lastResult.IsSuccess;
                return _isConnected;
            }
            catch (Exception)
            {
                return false;
            }
            
        }
        public ushort[] ReadWords(string device, int start, int count)
        {
            var r = _client.ReadInt16(device + start, (ushort)count); if (!r.IsSuccess) { _isConnected = false; throw new Exception(r.Message); }
            return r.Content.Select(x => unchecked((ushort)x)).ToArray();
        }
        public bool[] ReadBits(string device, int start, int count)
        { var r = _client.ReadBool(device + start, (ushort)count); if (!r.IsSuccess) { _isConnected = false; throw new Exception(r.Message); } return r.Content; }
        public void WriteWords(string device, int start, ushort[] values)
        { var r = _client.Write(device + start, values.Select(x => unchecked((short)x)).ToArray()); if (!r.IsSuccess) { _isConnected = false; throw new Exception(r.Message); } }
        public void WriteBits(string device, int start, bool[] values)
        { var r = _client.Write(device + start, values); if (!r.IsSuccess) { _isConnected = false; throw new Exception(r.Message); } }
        public void Dispose() { try { _client.ConnectClose(); } catch { } _isConnected = false; }
    }
}

