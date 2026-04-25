using ConPtySharp.Native;
using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
namespace ConPtySharp.Session
{
    public class ConPtySession : IDisposable
    {
        public string Id { get; }

        private IntPtr _hPC;
        private SafeFileHandle _inputWrite;
        private SafeFileHandle _outputRead;

        private CancellationTokenSource _cts = new();
        private readonly List<string> _buffer = new();
        private readonly object _lock = new();

        private System.Timers.Timer _timer;

        // Event for output
        public Action<string> OnOutput { get; set; }

        // Create session, start process and reading loop
        public ConPtySession(string id, string command, int x = 120, int y = 30)
        {
            Id = id;

            // Create pipes
            Kernel32.CreatePipe(out var inputRead, out _inputWrite, IntPtr.Zero, 0);
            Kernel32.CreatePipe(out _outputRead, out var outputWrite, IntPtr.Zero, 0);

            // Create PTY
            var size = new Kernel32.COORD { X = (short)x, Y = (short)y };
            Kernel32.CreatePseudoConsole(size, inputRead.DangerousGetHandle(), outputWrite.DangerousGetHandle(), 0, out _hPC);

            // Attribute list
            IntPtr attrSize = IntPtr.Zero;
            Kernel32.InitializeProcThreadAttributeList(IntPtr.Zero, 1, 0, ref attrSize);

            var attrList = Marshal.AllocHGlobal(attrSize);
            Kernel32.InitializeProcThreadAttributeList(attrList, 1, 0, ref attrSize);

            Kernel32.UpdateProcThreadAttribute(attrList, 0, (IntPtr)Kernel32.PROC_THREAD_ATTRIBUTE_PSEUDOCONSOLE, _hPC, (IntPtr)IntPtr.Size, IntPtr.Zero, IntPtr.Zero);

            var si = new Kernel32.STARTUPINFOEX();
            si.StartupInfo.cb = Marshal.SizeOf<Kernel32.STARTUPINFOEX>();
            si.lpAttributeList = attrList;

            // Start process
            Kernel32.CreateProcess(null, command, IntPtr.Zero, IntPtr.Zero, false, 0x00080000, IntPtr.Zero, null, ref si, out var pi);

            StartReading();
        }

        // =========================
        // Reading loop
        // =========================
        private void StartReading()
        {
            _ = Task.Run(() =>
            {
                var buffer = new byte[1024 * 16];

                while (!_cts.Token.IsCancellationRequested)
                {
                    if (!Kernel32.ReadFile(_outputRead, buffer, (uint)buffer.Length, out uint read, IntPtr.Zero))
                        break;

                    if (read > 0)
                    {
                        var text = Encoding.UTF8.GetString(buffer, 0, (int)read);

                        lock (_lock)
                            _buffer.Add(text);

                        OnOutput?.Invoke(text);
                    }
                }
            }, _cts.Token);
        }


        // =========================
        // Get output
        // =========================
        public string GetOutput()
        {
            lock (_lock)
            {
                var output = string.Join("", _buffer);
                return output;
            }
        }
        public string GetOutputAndClear()
        {
            lock (_lock)
            {
                var output = string.Join("", _buffer);
                _buffer.Clear();
                return output;
            }
        }

        // =========================
        // Send input
        // =========================
        public void Send(string input)
        {
            var bytes = Encoding.UTF8.GetBytes(input);
            Kernel32.WriteFile(_inputWrite, bytes, (uint)bytes.Length, out _, IntPtr.Zero);
        }
        public void SendLine(string input)
        {
            var bytes = Encoding.UTF8.GetBytes(input + "\r\n");
            Kernel32.WriteFile(_inputWrite, bytes, (uint)bytes.Length, out _, IntPtr.Zero);
        }

        // =========================
        // Stop / Dispose
        // =========================
        public void Stop()
        {
            Dispose();
        }

        public void Dispose()
        {
            _cts.Cancel();

            _timer?.Stop();
            _timer?.Dispose();

            _inputWrite?.Dispose();
            _outputRead?.Dispose();

            if (_hPC != IntPtr.Zero)
            {
                Kernel32.ClosePseudoConsole(_hPC);
                _hPC = IntPtr.Zero;
            }
        }
    }
}
