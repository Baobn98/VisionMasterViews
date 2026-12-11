using System;

namespace VisionViewers.Services
{
    public interface IPlcClient : IDisposable
    {
        bool IsConnected { get; }
        void Connect();
        ushort[] ReadWords(string device, int start, int count);
        bool[] ReadBits(string device, int start, int count);
        void WriteWords(string device, int start, ushort[] values);
        void WriteBits(string device, int start, bool[] values);
        bool ReadTrigger(string address);
        void ResetTrigger(string address);
    }
}
