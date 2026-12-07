using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace AgyConPtyPop
{
    internal static class NativeMethods
    {
        public const int STD_INPUT_HANDLE = -10;
        public const int STD_OUTPUT_HANDLE = -11;

        public const uint ENABLE_EXTENDED_FLAGS = 0x0080;
        public const uint ENABLE_VIRTUAL_TERMINAL_INPUT = 0x0200;

        public const uint ENABLE_PROCESSED_OUTPUT = 0x0001;
        public const uint ENABLE_VIRTUAL_TERMINAL_PROCESSING = 0x0004;

        public const uint EXTENDED_STARTUPINFO_PRESENT = 0x00080000;
        public const uint STARTF_USESTDHANDLES = 0x00000100;
        public static readonly IntPtr PROC_THREAD_ATTRIBUTE_PSEUDOCONSOLE = new IntPtr(0x00020016);
        public const uint INFINITE = 0xFFFFFFFF;

        [StructLayout(LayoutKind.Sequential)]
        public struct COORD
        {
            public short X;
            public short Y;
            public COORD(short x, short y) { X = x; Y = y; }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SMALL_RECT
        {
            public short Left;
            public short Top;
            public short Right;
            public short Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CONSOLE_SCREEN_BUFFER_INFO
        {
            public COORD dwSize;
            public COORD dwCursorPosition;
            public ushort wAttributes;
            public SMALL_RECT srWindow;
            public COORD dwMaximumWindowSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SECURITY_ATTRIBUTES
        {
            public int nLength;
            public IntPtr lpSecurityDescriptor;
            public bool bInheritHandle;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct STARTUPINFO
        {
            public int cb;
            public string lpReserved;
            public string lpDesktop;
            public string lpTitle;
            public int dwX;
            public int dwY;
            public int dwXSize;
            public int dwYSize;
            public int dwXCountChars;
            public int dwYCountChars;
            public int dwFillAttribute;
            public uint dwFlags;
            public short wShowWindow;
            public short cbReserved2;
            public IntPtr lpReserved2;
            public IntPtr hStdInput;
            public IntPtr hStdOutput;
            public IntPtr hStdError;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct STARTUPINFOEX
        {
            public STARTUPINFO StartupInfo;
            public IntPtr lpAttributeList;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct PROCESS_INFORMATION
        {
            public IntPtr hProcess;
            public IntPtr hThread;
            public uint dwProcessId;
            public uint dwThreadId;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr GetStdHandle(int nStdHandle);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool GetConsoleScreenBufferInfo(IntPtr hConsoleOutput, out CONSOLE_SCREEN_BUFFER_INFO lpConsoleScreenBufferInfo);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetConsoleCP(uint wCodePageID);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetConsoleOutputCP(uint wCodePageID);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CreatePipe(out IntPtr hReadPipe, out IntPtr hWritePipe, ref SECURITY_ATTRIBUTES lpPipeAttributes, uint nSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern int CreatePseudoConsole(COORD size, IntPtr hInput, IntPtr hOutput, uint dwFlags, out IntPtr phPC);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern int ResizePseudoConsole(IntPtr hPC, COORD size);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern void ClosePseudoConsole(IntPtr hPC);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool InitializeProcThreadAttributeList(IntPtr lpAttributeList, int dwAttributeCount, int dwFlags, ref IntPtr lpSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool UpdateProcThreadAttribute(IntPtr lpAttributeList, uint dwFlags, IntPtr Attribute, IntPtr lpValue, IntPtr cbSize, IntPtr lpPreviousValue, IntPtr lpReturnSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern void DeleteProcThreadAttributeList(IntPtr lpAttributeList);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern bool CreateProcessW(
            string lpApplicationName,
            StringBuilder lpCommandLine,
            IntPtr lpProcessAttributes,
            IntPtr lpThreadAttributes,
            bool bInheritHandles,
            uint dwCreationFlags,
            IntPtr lpEnvironment,
            string lpCurrentDirectory,
            ref STARTUPINFOEX lpStartupInfo,
            out PROCESS_INFORMATION lpProcessInformation);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool GetExitCodeProcess(IntPtr hProcess, out uint lpExitCode);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool ReadFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToRead, out uint lpNumberOfBytesRead, IntPtr lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool WriteFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToWrite, out uint lpNumberOfBytesWritten, IntPtr lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern IntPtr CreateJobObjectW(IntPtr lpJobAttributes, string lpName);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool SetInformationJobObject(IntPtr hJob, int JobObjectInfoClass, ref JOBOBJECT_EXTENDED_LIMIT_INFORMATION lpJobObjectInfo, uint cbJobObjectInfoLength);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool AssignProcessToJobObject(IntPtr hJob, IntPtr hProcess);

        [StructLayout(LayoutKind.Sequential)]
        public struct JOBOBJECT_BASIC_LIMIT_INFORMATION
        {
            public long PerProcessUserTimeLimit;
            public long PerJobUserTimeLimit;
            public uint LimitFlags;
            public UIntPtr MinimumWorkingSetSize;
            public UIntPtr MaximumWorkingSetSize;
            public uint ActiveProcessLimit;
            public UIntPtr Affinity;
            public uint PriorityClass;
            public uint SchedulingClass;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct IO_COUNTERS
        {
            public ulong ReadOperationCount;
            public ulong WriteOperationCount;
            public ulong OtherOperationCount;
            public ulong ReadTransferCount;
            public ulong WriteTransferCount;
            public ulong OtherTransferCount;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct JOBOBJECT_EXTENDED_LIMIT_INFORMATION
        {
            public JOBOBJECT_BASIC_LIMIT_INFORMATION BasicLimitInformation;
            public IO_COUNTERS IoInfo;
            public UIntPtr ProcessMemoryLimit;
            public UIntPtr JobMemoryLimit;
            public UIntPtr PeakProcessMemoryUsed;
            public UIntPtr PeakJobMemoryUsed;
        }
    }

    public sealed class QuotaWindow
    {
        public int UsedPct;
        public bool HasResetUtc;
        public DateTime ResetUtc;
    }

    public sealed class QuotaPool
    {
        public QuotaWindow FiveHour;
        public QuotaWindow Weekly;
    }

    internal sealed class OneProcessJob : IDisposable
    {
        private const int JobObjectExtendedLimitInformation = 9;
        private const uint JOB_OBJECT_LIMIT_ACTIVE_PROCESS = 0x00000008;
        private const uint JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE = 0x00002000;

        private IntPtr _handle;

        private OneProcessJob(IntPtr handle)
        {
            _handle = handle;
        }

        public static OneProcessJob TryAssign(Process process)
        {
            IntPtr hJob = NativeMethods.CreateJobObjectW(IntPtr.Zero, null);
            if (hJob == IntPtr.Zero) return null;

            NativeMethods.JOBOBJECT_EXTENDED_LIMIT_INFORMATION info = new NativeMethods.JOBOBJECT_EXTENDED_LIMIT_INFORMATION();
            info.BasicLimitInformation.LimitFlags = JOB_OBJECT_LIMIT_ACTIVE_PROCESS | JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE;
            info.BasicLimitInformation.ActiveProcessLimit = 1;

            uint size = (uint)Marshal.SizeOf(typeof(NativeMethods.JOBOBJECT_EXTENDED_LIMIT_INFORMATION));
            if (NativeMethods.SetInformationJobObject(hJob, JobObjectExtendedLimitInformation, ref info, size) &&
                NativeMethods.AssignProcessToJobObject(hJob, process.Handle))
            {
                return new OneProcessJob(hJob);
            }

            NativeMethods.CloseHandle(hJob);
            return null;
        }

        public void Dispose()
        {
            if (_handle != IntPtr.Zero)
            {
                NativeMethods.CloseHandle(_handle);
                _handle = IntPtr.Zero;
            }
        }
    }

    public static class QuotaSync
    {
        private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        private static readonly string CacheDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "antigravity-cli-theme");

        public static long ToUnixSeconds(DateTime utc)
        {
            return (long)Math.Floor((utc.ToUniversalTime() - UnixEpoch).TotalSeconds);
        }

        public static DateTime FromUnixSeconds(long secs)
        {
            if (secs <= 0) return DateTime.MinValue;
            return UnixEpoch.AddSeconds(secs);
        }

        public static string GetProfileHash8()
        {
            string profile = Environment.GetEnvironmentVariable("USERPROFILE");
            if (profile == null) profile = "";
            profile = profile.Trim().TrimEnd('\\', '/').ToLowerInvariant();
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(profile));
                StringBuilder sb = new StringBuilder(8);
                for (int i = 0; i < 4; i++)
                {
                    sb.Append(hash[i].ToString("x2", CultureInfo.InvariantCulture));
                }
                return sb.ToString();
            }
        }

        public static string GetCachePath()
        {
            return Path.Combine(CacheDir, "quota-cache-" + GetProfileHash8() + ".tsv");
        }

        public static string GetPollLockPath()
        {
            return Path.Combine(CacheDir, "quota-poll-" + GetProfileHash8() + ".lock");
        }

        public static bool TryParseIsoUtc(string text, out DateTime utc)
        {
            utc = DateTime.MinValue;
            if (string.IsNullOrEmpty(text)) return false;
            string s = text.Trim();
            if (s.Length == 0) return false;
            DateTimeOffset dto;
            if (DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out dto))
            {
                utc = dto.UtcDateTime;
                return true;
            }
            return false;
        }

        public static Dictionary<string, QuotaPool> ParseAgyUsageOutput(string output)
        {
            Dictionary<string, QuotaPool> pools = new Dictionary<string, QuotaPool>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrEmpty(output)) return pools;

            string[] lines = output.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0) continue;
                string[] parts = line.Split('\t');
                if (parts.Length < 3) continue;

                string poolLabel = parts[0].Trim().ToLowerInvariant();
                string limitLabel = parts[1].Trim();
                string pctRaw = parts[2].Trim().TrimEnd('%').Trim();

                double val;
                if (!double.TryParse(pctRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out val))
                    continue;

                bool isUsed = limitLabel.IndexOf("Used", StringComparison.OrdinalIgnoreCase) >= 0
                           && limitLabel.IndexOf("Remaining", StringComparison.OrdinalIgnoreCase) < 0;
                double usedDbl = isUsed ? val : (100.0 - val);
                if (usedDbl < 0.0) usedDbl = 0.0;
                if (usedDbl > 100.0) usedDbl = 100.0;
                int usedPct = (int)Math.Round(usedDbl);

                bool isFiveHour = limitLabel.IndexOf("Five Hour", StringComparison.OrdinalIgnoreCase) >= 0
                               || limitLabel.IndexOf("5 Hour", StringComparison.OrdinalIgnoreCase) >= 0
                               || limitLabel.IndexOf("5h", StringComparison.OrdinalIgnoreCase) >= 0
                               || limitLabel.IndexOf("Hourly", StringComparison.OrdinalIgnoreCase) >= 0;
                bool isWeekly = limitLabel.IndexOf("Weekly", StringComparison.OrdinalIgnoreCase) >= 0
                             || limitLabel.IndexOf("7 Day", StringComparison.OrdinalIgnoreCase) >= 0
                             || limitLabel.IndexOf("Week", StringComparison.OrdinalIgnoreCase) >= 0;
                if (!isFiveHour && !isWeekly) continue;

                QuotaWindow win = new QuotaWindow();
                win.UsedPct = usedPct;
                if (parts.Length >= 4)
                {
                    DateTime resetUtc;
                    if (TryParseIsoUtc(parts[3], out resetUtc))
                    {
                        win.HasResetUtc = true;
                        win.ResetUtc = resetUtc;
                    }
                }

                List<string> families = new List<string>(2);
                if (poolLabel.IndexOf("claude", StringComparison.Ordinal) >= 0) families.Add("claude");
                if (poolLabel.IndexOf("gpt", StringComparison.Ordinal) >= 0 || poolLabel.IndexOf("openai", StringComparison.Ordinal) >= 0) families.Add("gpt");
                if (poolLabel.IndexOf("gemini", StringComparison.Ordinal) >= 0) families.Add("gemini");
                if (families.Count == 0) families.Add("other");

                // Antigravity groups Claude + GPT together; if labeled Claude Models without separate GPT row, allow fallback in lookup
                for (int f = 0; f < families.Count; f++)
                {
                    string fam = families[f];
                    QuotaPool p;
                    if (!pools.TryGetValue(fam, out p))
                    {
                        p = new QuotaPool();
                        pools[fam] = p;
                    }
                    if (isFiveHour) p.FiveHour = win;
                    else if (isWeekly) p.Weekly = win;
                }
            }
            return pools;
        }

        public static Dictionary<string, QuotaPool> LoadCacheFile(string path, out DateTime updatedUtc, out string agySig)
        {
            updatedUtc = DateTime.MinValue;
            agySig = "";
            Dictionary<string, QuotaPool> pools = new Dictionary<string, QuotaPool>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (!File.Exists(path)) return pools;
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    string raw = lines[i];
                    string trimmed = raw.Trim();
                    if (trimmed.Length == 0) continue;
                    if (trimmed.StartsWith("# updated_unix=", StringComparison.Ordinal))
                    {
                        long u;
                        if (long.TryParse(trimmed.Substring("# updated_unix=".Length).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out u))
                            updatedUtc = FromUnixSeconds(u);
                        continue;
                    }
                    if (trimmed.StartsWith("# agy_sig=", StringComparison.Ordinal))
                    {
                        agySig = trimmed.Substring("# agy_sig=".Length).Trim();
                        continue;
                    }
                    if (trimmed[0] == '#') continue;

                    string[] parts = raw.Split('\t');
                    if (parts.Length < 3) continue;
                    string fam = parts[0].Trim().ToLowerInvariant();
                    string winKey = parts[1].Trim().ToLowerInvariant();
                    int pct;
                    if (!int.TryParse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out pct))
                        continue;
                    if (pct < 0) pct = 0;
                    if (pct > 100) pct = 100;

                    QuotaWindow w = new QuotaWindow();
                    w.UsedPct = pct;
                    if (parts.Length >= 4)
                    {
                        DateTime rUtc;
                        if (TryParseIsoUtc(parts[3], out rUtc))
                        {
                            w.HasResetUtc = true;
                            w.ResetUtc = rUtc;
                        }
                    }

                    QuotaPool p;
                    if (!pools.TryGetValue(fam, out p))
                    {
                        p = new QuotaPool();
                        pools[fam] = p;
                    }
                    if (winKey == "5h") p.FiveHour = w;
                    else if (winKey == "weekly") p.Weekly = w;
                }
            }
            catch
            {
            }
            return pools;
        }

        public static void SaveCacheFile(string path, DateTime updatedUtc, string agySig, Dictionary<string, QuotaPool> pools)
        {
            try
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                List<string> keys = new List<string>(pools.Keys);
                keys.Sort(StringComparer.Ordinal);

                StringBuilder sb = new StringBuilder(256);
                sb.Append("# updated_unix=").Append(ToUnixSeconds(updatedUtc).ToString(CultureInfo.InvariantCulture)).Append('\n');
                sb.Append("# agy_sig=").Append(agySig ?? "").Append('\n');

                for (int i = 0; i < keys.Count; i++)
                {
                    string fam = keys[i];
                    QuotaPool p = pools[fam];
                    if (p == null) continue;
                    if (p.FiveHour != null)
                    {
                        string iso = p.FiveHour.HasResetUtc ? p.FiveHour.ResetUtc.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture) : "";
                        sb.Append(fam).Append("\t5h\t").Append(p.FiveHour.UsedPct.ToString(CultureInfo.InvariantCulture)).Append('\t').Append(iso).Append('\n');
                    }
                    if (p.Weekly != null)
                    {
                        string iso = p.Weekly.HasResetUtc ? p.Weekly.ResetUtc.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture) : "";
                        sb.Append(fam).Append("\tweekly\t").Append(p.Weekly.UsedPct.ToString(CultureInfo.InvariantCulture)).Append('\t').Append(iso).Append('\n');
                    }
                }

                string tmp = path + ".tmp." + Process.GetCurrentProcess().Id.ToString(CultureInfo.InvariantCulture);
                File.WriteAllText(tmp, sb.ToString(), new UTF8Encoding(false));
                if (File.Exists(path)) File.Delete(path);
                File.Move(tmp, path);
            }
            catch
            {
            }
        }

        public static bool TryAcquirePollClaim(string lockPath, DateTime nowUtc)
        {
            try
            {
                string dir = Path.GetDirectoryName(lockPath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                if (File.Exists(lockPath))
                {
                    string existing = File.ReadAllText(lockPath, Encoding.UTF8).Trim();
                    long ts;
                    if (long.TryParse(existing, NumberStyles.Integer, CultureInfo.InvariantCulture, out ts))
                    {
                        DateTime claimedAt = FromUnixSeconds(ts);
                        if ((nowUtc - claimedAt).TotalSeconds < 25.0)
                            return false;
                    }
                }
                File.WriteAllText(lockPath, ToUnixSeconds(nowUtc).ToString(CultureInfo.InvariantCulture), new UTF8Encoding(false));
                return true;
            }
            catch
            {
                return true;
            }
        }

        public static bool HasUnpolledResetExpiry(Dictionary<string, QuotaPool> pools, DateTime updatedUtc, DateTime nowUtc)
        {
            if (pools == null || pools.Count == 0) return false;
            foreach (KeyValuePair<string, QuotaPool> kv in pools)
            {
                QuotaPool p = kv.Value;
                if (p == null) continue;
                if (p.FiveHour != null && p.FiveHour.HasResetUtc && nowUtc >= p.FiveHour.ResetUtc.AddSeconds(3) && updatedUtc < p.FiveHour.ResetUtc)
                    return true;
                if (p.Weekly != null && p.Weekly.HasResetUtc && nowUtc >= p.Weekly.ResetUtc.AddSeconds(3) && updatedUtc < p.Weekly.ResetUtc)
                    return true;
            }
            return false;
        }

        public static string ResolveAgyExecutable(string primaryArg)
        {
            if (!string.IsNullOrEmpty(primaryArg) &&
                primaryArg.EndsWith("agy.exe", StringComparison.OrdinalIgnoreCase) &&
                File.Exists(primaryArg))
            {
                return primaryArg;
            }
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (!string.IsNullOrEmpty(localAppData))
            {
                string defPath = Path.Combine(Path.Combine(localAppData, "agy"), Path.Combine("bin", "agy.exe"));
                if (File.Exists(defPath)) return defPath;
            }
            return null;
        }

        public static string RunSilentAgyUsage(string agyExePath)
        {
            if (string.IsNullOrEmpty(agyExePath) || !File.Exists(agyExePath)) return "";
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = agyExePath;
                psi.Arguments = "-p \"/usage\"";
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.CreateNoWindow = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                psi.EnvironmentVariables["AGY_CLI_DISABLE_AUTO_UPDATE"] = "1";

                using (Process proc = new Process())
                {
                    proc.StartInfo = psi;
                    if (!proc.Start()) return "";
                    using (OneProcessJob job = OneProcessJob.TryAssign(proc))
                    {
                        StringBuilder outSb = new StringBuilder(512);
                        proc.OutputDataReceived += delegate (object s, DataReceivedEventArgs e)
                        {
                            if (e.Data != null)
                            {
                                lock (outSb) { outSb.AppendLine(e.Data); }
                            }
                        };
                        proc.ErrorDataReceived += delegate (object s, DataReceivedEventArgs e) { };
                        proc.BeginOutputReadLine();
                        proc.BeginErrorReadLine();

                        if (!proc.WaitForExit(15000))
                        {
                            try { proc.Kill(); } catch { }
                            return "";
                        }
                        proc.WaitForExit();
                        lock (outSb) { return outSb.ToString(); }
                    }
                }
            }
            catch
            {
                return "";
            }
        }
    }

    public sealed class VtShadowPopEngine
    {
        private enum ParseState { Normal, Esc, EscInter, Csi, Osc, OscEsc, Dcs, DcsEsc }

        public enum CardStyle : byte
        {
            None = 0,
            HiddenDivider = 1,
            UserMessage = 2,
            ConfirmHeader = 3,
            ConfirmSelected = 4,
            ConfirmOption = 5,
            QuestionHeader = 6,
            QuestionSelected = 7,
            QuestionOption = 8,
            UserPadTop = 9,
            UserPadBottom = 10,
            UserQuestionHeader = 11,
            UserQuestionPadTop = 12,
            ActivityRow = 13
        }

        private struct Cell
        {
            public string Text;
            public bool IsBrightBlue;
            public string Sgr;
            public string OscLink;
        }

        private const int MAX_ROWS = 300;
        private const int MAX_COLS = 400;

        private readonly object _sync = new object();
        private readonly Cell[,] _grid = new Cell[MAX_ROWS + 2, MAX_COLS + 2];
        private readonly CardStyle[] _appliedStyle = new CardStyle[MAX_ROWS + 2];
        private readonly bool[] _dirtyRows = new bool[MAX_ROWS + 2];
        private readonly CardStyle[] _desiredStyle = new CardStyle[MAX_ROWS + 2];

        private int _rows;
        private int _cols;
        private int _curRow = 1;
        private int _curCol = 0;
        private int _savedRow = 1;
        private int _savedCol = 0;
        private int _scrollTop = 1;
        private int _scrollBottom;
        private bool _pendingWrap = false;
        private bool _cursorVisible = true;
        private bool _inAltScreen = false;
        private bool _inSyncUpdate = false;
        private bool _scrolledOffTopWasUserMsg = false;
        private bool _scrolledOffTopWasActivity = false;

        private ParseState _parseState = ParseState.Normal;
        private readonly StringBuilder _seqBuf = new StringBuilder(256);
        private readonly StringBuilder _passBuf = new StringBuilder(16384);
        private char _pendingHighSurrogate = '\0';

        private bool _childFgIsBrightBlue = false;
        private string _activeSgr = "\x1b[0m";
        private string _activeOscLink = "";

        private readonly string _userBgSgr;
        private readonly string _userBgAsFgSgr;
        private readonly string _userFgSgr;
        private readonly string _userBarSgr;
        private readonly string _activityBgSgr;

        // Subtle cool-grey band for AI thinking & tool-activity rows ("Thought for ...", "● Edited ...", "● Messaged ...")
        // Lifted gently above Tokyo Night V2 (#131620 = 19;22;32) so active work is easy to scan while preserving original dot/dim colors.
        private const string DEFAULT_ACTIVITY_BG_RGB = "38;41;50";

        // Unified Q+A answered-question header above purple user answers: dark emerald green matching live questionnaires
        private const string USER_Q_BG = "\x1b[48;2;16;38;31m";
        private const string USER_Q_BG_AS_FG = "\x1b[38;2;16;38;31m";
        private const string USER_Q_BAR = "\x1b[38;2;52;211;153m";
        private const string USER_Q_MARK = "\x1b[1;38;2;255;196;92m";
        private const string USER_Q_FG = "\x1b[38;2;184;238;214m";

        // Permission prompts ("Run this command?", Allow/Deny): warm gold/amber caution card
        private const string CONFIRM_HDR_BG = "\x1b[48;2;46;34;20m";
        private const string CONFIRM_HDR_FG = "\x1b[1;38;2;255;210;110m";
        private const string CONFIRM_SEL_BG = "\x1b[48;2;62;45;24m";
        private const string CONFIRM_SEL_BAR = "\x1b[38;2;255;186;73m";
        private const string CONFIRM_SEL_FG = "\x1b[1;38;2;255;248;236m";
        private const string CONFIRM_OPT_BG = "\x1b[48;2;27;31;48m";
        private const string CONFIRM_OPT_FG = "\x1b[38;2;214;220;238m";

        // Decision questionnaires (ask_question choices): deep emerald green so gold ★ Recommended pops
        private const string QUEST_HDR_BG = "\x1b[48;2;18;44;36m";
        private const string QUEST_HDR_FG = "\x1b[1;38;2;116;238;184m";
        private const string QUEST_SEL_BG = "\x1b[48;2;22;58;44m";
        private const string QUEST_SEL_BAR = "\x1b[38;2;52;211;153m";
        private const string QUEST_SEL_FG = "\x1b[1;38;2;238;255;247m";
        private const string QUEST_OPT_BG = "\x1b[48;2;20;31;36m";
        private const string QUEST_OPT_FG = "\x1b[38;2;208;228;222m";

        public VtShadowPopEngine(string bgRgb, string fgRgb, string barRgb, int cols, int rows)
        {
            _userBgSgr = "\x1b[48;2;" + bgRgb + "m";
            _userBgAsFgSgr = "\x1b[38;2;" + bgRgb + "m";
            _userFgSgr = "\x1b[38;2;" + fgRgb + "m";
            _userBarSgr = "\x1b[38;2;" + barRgb + "m";
            string actRgb = Environment.GetEnvironmentVariable("AGY_ACTIVITY_BG");
            if (string.IsNullOrEmpty(actRgb)) actRgb = DEFAULT_ACTIVITY_BG_RGB;
            if (string.Equals(actRgb, "off", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(actRgb, "none", StringComparison.OrdinalIgnoreCase))
                _activityBgSgr = "";
            else
                _activityBgSgr = "\x1b[48;2;" + actRgb + "m";
            _cols = Clamp(cols, 20, MAX_COLS);
            _rows = Clamp(rows, 10, MAX_ROWS);
            _scrollBottom = _rows;
            ClearRange(1, _rows);
        }

        private static int Clamp(int v, int lo, int hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }

        public void Resize(int newCols, int newRows)
        {
            lock (_sync)
            {
                int c = Clamp(newCols, 20, MAX_COLS);
                int r = Clamp(newRows, 10, MAX_ROWS);
                if (r > _rows) ClearRange(_rows + 1, r);
                _cols = c;
                _rows = r;
                _scrollTop = 1;
                _scrollBottom = _rows;
                _curRow = Clamp(_curRow, 1, _rows);
                _curCol = Clamp(_curCol, 0, _cols - 1);
                _pendingWrap = false;
            }
        }

        private void ClearRowCells(int r, int cStart, int cEnd)
        {
            if (r < 1 || r > MAX_ROWS) return;
            int s = Clamp(cStart, 0, MAX_COLS);
            int e = Clamp(cEnd, 0, MAX_COLS);
            for (int c = s; c <= e; c++)
            {
                _grid[r, c].Text = " ";
                _grid[r, c].IsBrightBlue = false;
                _grid[r, c].Sgr = "\x1b[0m";
                _grid[r, c].OscLink = "";
            }
        }

        private void ClearRange(int rStart, int rEnd)
        {
            for (int r = rStart; r <= rEnd; r++)
            {
                ClearRowCells(r, 0, MAX_COLS);
                _appliedStyle[r] = CardStyle.None;
                _dirtyRows[r] = false;
            }
        }

        private void ScrollUpRegion(int top, int bottom, int count)
        {
            int t = Clamp(top, 1, _rows);
            int b = Clamp(bottom, t, _rows);
            int n = Clamp(count, 1, b - t + 1);

            if (t == 1)
            {
                _scrolledOffTopWasUserMsg = (_appliedStyle[n] == CardStyle.UserMessage);
                _scrolledOffTopWasActivity = (_appliedStyle[n] == CardStyle.ActivityRow);
            }

            for (int r = t; r <= b - n; r++)
            {
                for (int c = 0; c < MAX_COLS; c++)
                {
                    _grid[r, c] = _grid[r + n, c];
                }
                _appliedStyle[r] = _appliedStyle[r + n];
                _dirtyRows[r] = _dirtyRows[r + n];
            }
            for (int r = b - n + 1; r <= b; r++)
            {
                ClearRowCells(r, 0, MAX_COLS);
                _appliedStyle[r] = CardStyle.None;
                _dirtyRows[r] = false;
            }
        }

        private void ScrollDownRegion(int top, int bottom, int count)
        {
            int t = Clamp(top, 1, _rows);
            int b = Clamp(bottom, t, _rows);
            int n = Clamp(count, 1, b - t + 1);

            for (int r = b; r >= t + n; r--)
            {
                for (int c = 0; c < MAX_COLS; c++)
                {
                    _grid[r, c] = _grid[r - n, c];
                }
                _appliedStyle[r] = _appliedStyle[r - n];
                _dirtyRows[r] = _dirtyRows[r - n];
            }
            for (int r = t; r < t + n; r++)
            {
                ClearRowCells(r, 0, MAX_COLS);
                _appliedStyle[r] = CardStyle.None;
                _dirtyRows[r] = false;
            }
        }

        private void TrackOsc(string oscSeq)
        {
            // OSC 8 hyperlinks: \x1b]8;params;uri\x07 or \x1b]8;;\x07 (or \x1b\\)
            if (oscSeq.StartsWith("\x1b]8;", StringComparison.Ordinal))
            {
                int secondSemi = oscSeq.IndexOf(';', 4);
                if (secondSemi >= 4)
                {
                    int termLen = oscSeq.EndsWith("\x1b\\", StringComparison.Ordinal) ? 2 : 1;
                    int uriLen = oscSeq.Length - (secondSemi + 1) - termLen;
                    _activeOscLink = uriLen > 0 ? oscSeq : "";
                }
            }
        }

        private bool NeedsPreScrollFlush()
        {
            if (_inAltScreen || _inSyncUpdate || _scrollTop != 1) return false;
            if (_dirtyRows[1] || (_rows >= 2 && _dirtyRows[2]) || (_rows >= 3 && _dirtyRows[3])) return true;
            if (_appliedStyle[1] == CardStyle.None && _rows >= 2 &&
                (_appliedStyle[2] == CardStyle.UserMessage || _appliedStyle[2] == CardStyle.UserQuestionHeader))
                return true;
            return false;
        }

        private void FlushBeforePendingWrapScroll()
        {
            if (!_pendingWrap || _inAltScreen || _curRow != _scrollBottom || _scrollTop != 1) return;
            if (!NeedsPreScrollFlush()) return;
            // Repaint row 1 purple BEFORE the wrap-scroll pushes it into scrollback.
            // Because AppendOverlayRepaints restores cursor via CUP (which clears VT delayed-wrap),
            // emit explicit "\r\n" right after so Windows Terminal performs the exact 1-line wrap-scroll
            // and stays 100% row-synced with WriteGrapheme's ScrollUpRegion.
            AppendOverlayRepaints(_passBuf);
            _passBuf.Append("\r\n");
        }

        public string ProcessChars(char[] chars, int count)
        {
            lock (_sync)
            {
                _passBuf.Length = 0;

                for (int i = 0; i < count; i++)
                {
                    char ch = chars[i];

                    if (_pendingHighSurrogate != '\0')
                    {
                        char high = _pendingHighSurrogate;
                        _pendingHighSurrogate = '\0';
                        if (char.IsLowSurrogate(ch))
                        {
                            string pair = new string(new char[] { high, ch });
                            FlushBeforePendingWrapScroll();
                            _passBuf.Append(pair);
                            WriteGrapheme(pair, 2);
                            continue;
                        }
                        else
                        {
                            FlushBeforePendingWrapScroll();
                            _passBuf.Append(high);
                            WriteGrapheme(high.ToString(), 1);
                        }
                    }

                    switch (_parseState)
                    {
                        case ParseState.Normal:
                            if (ch == '\x1b')
                            {
                                _seqBuf.Length = 0;
                                _seqBuf.Append(ch);
                                _parseState = ParseState.Esc;
                            }
                            else if (ch == '\r')
                            {
                                _passBuf.Append(ch);
                                _curCol = 0;
                                _pendingWrap = false;
                            }
                            else if (ch == '\n')
                            {
                                // Flush pending purple cards BEFORE a bulk burst (e.g. `agy --conversation` replay)
                                // scrolls row 1 off into Windows Terminal scrollback!
                                if (_curRow == _scrollBottom && NeedsPreScrollFlush())
                                {
                                    AppendOverlayRepaints(_passBuf);
                                }
                                _passBuf.Append(ch);
                                _pendingWrap = false;
                                if (_curRow == _scrollBottom)
                                    ScrollUpRegion(_scrollTop, _scrollBottom, 1);
                                else if (_curRow < _rows)
                                    _curRow++;
                            }
                            else if (ch == '\b')
                            {
                                _passBuf.Append(ch);
                                _pendingWrap = false;
                                if (_curCol > 0) _curCol--;
                            }
                            else if (ch == '\t')
                            {
                                _passBuf.Append(ch);
                                _pendingWrap = false;
                                int nextTab = ((_curCol / 8) + 1) * 8;
                                _curCol = Math.Min(_cols - 1, nextTab);
                            }
                            else if (ch < ' ')
                            {
                                _passBuf.Append(ch);
                            }
                            else if (char.IsHighSurrogate(ch))
                            {
                                _pendingHighSurrogate = ch;
                            }
                            else if (IsZeroWidthBmp(ch))
                            {
                                _passBuf.Append(ch);
                                AppendZeroWidthToPrevCell(ch);
                            }
                            else
                            {
                                FlushBeforePendingWrapScroll();
                                _passBuf.Append(ch);
                                WriteGrapheme(ch.ToString(), IsWideBmp(ch) ? 2 : 1);
                            }
                            break;

                        case ParseState.Esc:
                            _seqBuf.Append(ch);
                            if (ch == '[') _parseState = ParseState.Csi;
                            else if (ch == ']') _parseState = ParseState.Osc;
                            else if (ch == 'P' || ch == 'X' || ch == '^' || ch == '_') _parseState = ParseState.Dcs;
                            else if (ch >= 0x20 && ch <= 0x2F) _parseState = ParseState.EscInter;
                            else
                            {
                                if ((ch == 'D' || ch == 'E') && _curRow == _scrollBottom && NeedsPreScrollFlush())
                                {
                                    AppendOverlayRepaints(_passBuf);
                                }
                                _passBuf.Append(_seqBuf.ToString());
                                if (ch == '7') { _savedRow = _curRow; _savedCol = _curCol; }
                                else if (ch == '8') { _curRow = Clamp(_savedRow, 1, _rows); _curCol = Clamp(_savedCol, 0, _cols - 1); _pendingWrap = false; }
                                else if (ch == 'D')
                                {
                                    _pendingWrap = false;
                                    if (_curRow == _scrollBottom) ScrollUpRegion(_scrollTop, _scrollBottom, 1);
                                    else if (_curRow < _rows) _curRow++;
                                }
                                else if (ch == 'E')
                                {
                                    _pendingWrap = false;
                                    _curCol = 0;
                                    if (_curRow == _scrollBottom) ScrollUpRegion(_scrollTop, _scrollBottom, 1);
                                    else if (_curRow < _rows) _curRow++;
                                }
                                else if (ch == 'M')
                                {
                                    _pendingWrap = false;
                                    if (_curRow == _scrollTop) ScrollDownRegion(_scrollTop, _scrollBottom, 1);
                                    else if (_curRow > 1) _curRow--;
                                }
                                _parseState = ParseState.Normal;
                            }
                            break;

                        case ParseState.EscInter:
                            _seqBuf.Append(ch);
                            if (ch >= 0x30 && ch <= 0x7E)
                            {
                                _passBuf.Append(_seqBuf.ToString());
                                _parseState = ParseState.Normal;
                            }
                            break;

                        case ParseState.Csi:
                            _seqBuf.Append(ch);
                            if (ch >= 0x40 && ch <= 0x7E)
                            {
                                string fullCsi = _seqBuf.ToString();
                                if (ch == 'S' && !_pendingWrap && NeedsPreScrollFlush())
                                {
                                    AppendOverlayRepaints(_passBuf);
                                }
                                _passBuf.Append(fullCsi);
                                _parseState = ParseState.Normal;
                                HandleCsi(fullCsi, ch);
                            }
                            break;

                        case ParseState.Osc:
                            _seqBuf.Append(ch);
                            if (ch == '\x07')
                            {
                                string osc = _seqBuf.ToString();
                                _passBuf.Append(osc);
                                TrackOsc(osc);
                                _parseState = ParseState.Normal;
                            }
                            else if (ch == '\x1b') _parseState = ParseState.OscEsc;
                            break;

                        case ParseState.OscEsc:
                            _seqBuf.Append(ch);
                            if (ch == '\\')
                            {
                                string osc = _seqBuf.ToString();
                                _passBuf.Append(osc);
                                TrackOsc(osc);
                                _parseState = ParseState.Normal;
                            }
                            else if (ch != '\x1b') _parseState = ParseState.Osc;
                            break;

                        case ParseState.Dcs:
                            _seqBuf.Append(ch);
                            if (ch == '\x07')
                            {
                                _passBuf.Append(_seqBuf.ToString());
                                _parseState = ParseState.Normal;
                            }
                            else if (ch == '\x1b') _parseState = ParseState.DcsEsc;
                            break;

                        case ParseState.DcsEsc:
                            _seqBuf.Append(ch);
                            if (ch == '\\')
                            {
                                _passBuf.Append(_seqBuf.ToString());
                                _parseState = ParseState.Normal;
                            }
                            else if (ch != '\x1b') _parseState = ParseState.Dcs;
                            break;
                    }
                }

                if (_parseState == ParseState.Normal && _pendingHighSurrogate == '\0' && !_inAltScreen && !_inSyncUpdate && (!_pendingWrap || IsFullWidthBorderRow(_curRow)))
                {
                    AppendOverlayRepaints(_passBuf);
                }

                return _passBuf.ToString();
            }
        }

        private static bool IsZeroWidthBmp(char ch)
        {
            if (ch >= 0xFE00 && ch <= 0xFE0F) return true; // Variation selectors
            if (ch >= 0x200B && ch <= 0x200D) return true; // ZWSP / ZWNJ / ZWJ
            if (ch >= 0x0300 && ch <= 0x036F) return true; // Combining diacritics
            return false;
        }

        private void AppendZeroWidthToPrevCell(char ch)
        {
            if (_inAltScreen) return;
            int r = Clamp(_curRow, 1, _rows);
            int c = _pendingWrap ? (_cols - 1) : (_curCol - 1);
            if (c < 0) return;
            if (_grid[r, c].Text != null && _grid[r, c].Text.Length == 0 && c > 0) c--;
            if (_grid[r, c].Text != null && _grid[r, c].Text.Length > 0)
            {
                _grid[r, c].Text = _grid[r, c].Text + ch;
            }
        }

        private static bool IsWideBmp(char ch)
        {
            if (ch >= 0x1100 && ch <= 0x115F) return true;
            if (ch >= 0x2E80 && ch <= 0xA4CF && ch != 0x303F) return true;
            if (ch >= 0xAC00 && ch <= 0xD7A3) return true;
            if (ch >= 0xF900 && ch <= 0xFAFF) return true;
            if (ch >= 0xFE10 && ch <= 0xFE6F) return true;
            if (ch >= 0xFF01 && ch <= 0xFF60) return true;
            if (ch == 0x2705 || ch == 0x274C || ch == 0x2B1B || ch == 0x2B1C || ch == 0x2B50 || ch == 0x2728 || ch == 0x26A1 || ch == 0x23F3 || ch == 0x23ED) return true;
            return false;
        }

        private void WriteGrapheme(string grapheme, int width)
        {
            if (_inAltScreen) return;

            if (_pendingWrap)
            {
                _pendingWrap = false;
                _curCol = 0;
                if (_curRow == _scrollBottom)
                    ScrollUpRegion(_scrollTop, _scrollBottom, 1);
                else if (_curRow < _rows)
                    _curRow++;
            }

            int r = Clamp(_curRow, 1, _rows);
            int c = Clamp(_curCol, 0, _cols - 1);

            _grid[r, c].Text = grapheme;
            _grid[r, c].IsBrightBlue = _childFgIsBrightBlue;
            _grid[r, c].Sgr = _activeSgr;
            _grid[r, c].OscLink = _activeOscLink;

            if (width == 2 && c + 1 < _cols)
            {
                _grid[r, c + 1].Text = "";
                _grid[r, c + 1].IsBrightBlue = _childFgIsBrightBlue;
                _grid[r, c + 1].Sgr = _activeSgr;
                _grid[r, c + 1].OscLink = _activeOscLink;
            }

            _dirtyRows[r] = true;

            int nextCol = c + width;
            if (nextCol >= _cols)
            {
                _curCol = _cols - 1;
                _pendingWrap = true;
            }
            else
            {
                _curCol = nextCol;
            }
        }

        private static int ParseParamOrDefault(string[] parts, int idx, int defVal)
        {
            if (idx >= parts.Length || parts[idx].Length == 0) return defVal;
            int v;
            if (int.TryParse(parts[idx], out v) && v > 0) return v;
            return defVal;
        }

        private void HandleCsi(string fullCsi, char finalChar)
        {
            string body = fullCsi.Substring(2, fullCsi.Length - 3);

            if ((finalChar == 'h' || finalChar == 'l') && body.StartsWith("?", StringComparison.Ordinal))
            {
                bool enable = (finalChar == 'h');
                string priv = body.Substring(1);
                string[] modes = priv.Split(';');
                for (int i = 0; i < modes.Length; i++)
                {
                    if (modes[i] == "25")
                    {
                        _cursorVisible = enable;
                    }
                    else if (modes[i] == "2026")
                    {
                        _inSyncUpdate = enable;
                    }
                    else if (modes[i] == "1049" || modes[i] == "1047" || modes[i] == "47")
                    {
                        _inAltScreen = enable;
                        if (!enable)
                        {
                            ClearRange(1, _rows);
                            _curRow = 1;
                            _curCol = 0;
                            _pendingWrap = false;
                        }
                    }
                }
                return;
            }

            if (finalChar == 'm')
            {
                UpdateSgr(body, fullCsi);
                return;
            }

            if (_inAltScreen) return;

            string[] parts = body.Length > 0 ? body.Split(';') : new string[0];

            switch (finalChar)
            {
                case 'H':
                case 'f':
                    _curRow = Clamp(ParseParamOrDefault(parts, 0, 1), 1, _rows);
                    _curCol = Clamp(ParseParamOrDefault(parts, 1, 1) - 1, 0, _cols - 1);
                    _pendingWrap = false;
                    break;

                case 'A':
                    _curRow = Clamp(_curRow - ParseParamOrDefault(parts, 0, 1), 1, _rows);
                    _pendingWrap = false;
                    break;

                case 'B':
                    _curRow = Clamp(_curRow + ParseParamOrDefault(parts, 0, 1), 1, _rows);
                    _pendingWrap = false;
                    break;

                case 'C':
                    _curCol = Clamp(_curCol + ParseParamOrDefault(parts, 0, 1), 0, _cols - 1);
                    _pendingWrap = false;
                    break;

                case 'D':
                    _curCol = Clamp(_curCol - ParseParamOrDefault(parts, 0, 1), 0, _cols - 1);
                    _pendingWrap = false;
                    break;

                case 'E':
                    _curRow = Clamp(_curRow + ParseParamOrDefault(parts, 0, 1), 1, _rows);
                    _curCol = 0;
                    _pendingWrap = false;
                    break;

                case 'F':
                    _curRow = Clamp(_curRow - ParseParamOrDefault(parts, 0, 1), 1, _rows);
                    _curCol = 0;
                    _pendingWrap = false;
                    break;

                case 'G':
                case '`':
                    _curCol = Clamp(ParseParamOrDefault(parts, 0, 1) - 1, 0, _cols - 1);
                    _pendingWrap = false;
                    break;

                case 'd':
                    _curRow = Clamp(ParseParamOrDefault(parts, 0, 1), 1, _rows);
                    _pendingWrap = false;
                    break;

                case 's':
                    _savedRow = _curRow;
                    _savedCol = _curCol;
                    break;

                case 'u':
                    _curRow = Clamp(_savedRow, 1, _rows);
                    _curCol = Clamp(_savedCol, 0, _cols - 1);
                    _pendingWrap = false;
                    break;

                case 'K':
                    {
                        int mode = 0;
                        if (parts.Length > 0) int.TryParse(parts[0], out mode);
                        if (mode == 0)
                        {
                            ClearRowCells(_curRow, _curCol, _cols - 1);
                            if (_curCol == 0) _appliedStyle[_curRow] = CardStyle.None;
                        }
                        else if (mode == 1)
                        {
                            ClearRowCells(_curRow, 0, _curCol);
                        }
                        else if (mode == 2)
                        {
                            ClearRowCells(_curRow, 0, _cols - 1);
                            _appliedStyle[_curRow] = CardStyle.None;
                        }
                        _dirtyRows[_curRow] = true;
                    }
                    break;

                case 'J':
                    {
                        int mode = 0;
                        if (parts.Length > 0) int.TryParse(parts[0], out mode);
                        if (mode == 0)
                        {
                            ClearRowCells(_curRow, _curCol, _cols - 1);
                            if (_curCol == 0) _appliedStyle[_curRow] = CardStyle.None;
                            _dirtyRows[_curRow] = true;
                            for (int r = _curRow + 1; r <= _rows; r++)
                            {
                                ClearRowCells(r, 0, _cols - 1);
                                _appliedStyle[r] = CardStyle.None;
                                _dirtyRows[r] = false;
                            }
                        }
                        else if (mode == 1)
                        {
                            for (int r = 1; r < _curRow; r++)
                            {
                                ClearRowCells(r, 0, _cols - 1);
                                _appliedStyle[r] = CardStyle.None;
                            }
                            ClearRowCells(_curRow, 0, _curCol);
                            _dirtyRows[_curRow] = true;
                        }
                        else if (mode == 2 || mode == 3)
                        {
                            ClearRange(1, _rows);
                            _scrolledOffTopWasUserMsg = false;
                        }
                    }
                    break;

                case 'X':
                    {
                        int n = ParseParamOrDefault(parts, 0, 1);
                        ClearRowCells(_curRow, _curCol, Math.Min(_cols - 1, _curCol + n - 1));
                        _dirtyRows[_curRow] = true;
                    }
                    break;

                case 'L':
                    ScrollDownRegion(_curRow, _scrollBottom, ParseParamOrDefault(parts, 0, 1));
                    break;

                case 'M':
                    ScrollUpRegion(_curRow, _scrollBottom, ParseParamOrDefault(parts, 0, 1));
                    break;

                case 'S':
                    ScrollUpRegion(_scrollTop, _scrollBottom, ParseParamOrDefault(parts, 0, 1));
                    break;

                case 'T':
                    ScrollDownRegion(_scrollTop, _scrollBottom, ParseParamOrDefault(parts, 0, 1));
                    break;

                case 'r':
                    _scrollTop = Clamp(ParseParamOrDefault(parts, 0, 1), 1, _rows);
                    _scrollBottom = Clamp(ParseParamOrDefault(parts, 1, _rows), _scrollTop, _rows);
                    _curRow = 1;
                    _curCol = 0;
                    _pendingWrap = false;
                    break;
            }
        }

        private void UpdateSgr(string body, string fullCsi)
        {
            if (body.Length == 0 || body == "0")
            {
                _childFgIsBrightBlue = false;
                _activeSgr = "\x1b[0m";
                return;
            }

            string normalized = body.IndexOf(':') >= 0 ? body.Replace(':', ';') : body;
            string[] parts = normalized.Split(';');
            bool resetsFirst = false;

            for (int i = 0; i < parts.Length; i++)
            {
                int code;
                if (!int.TryParse(parts[i], out code)) continue;

                if (code == 0)
                {
                    _childFgIsBrightBlue = false;
                    resetsFirst = true;
                }
                else if (code == 39)
                {
                    _childFgIsBrightBlue = false;
                }
                else if (code == 94)
                {
                    _childFgIsBrightBlue = true;
                }
                else if ((code >= 30 && code <= 37) || (code >= 90 && code <= 97 && code != 94))
                {
                    _childFgIsBrightBlue = false;
                }
                else if (code == 38 && i + 1 < parts.Length)
                {
                    int mode;
                    if (int.TryParse(parts[i + 1], out mode))
                    {
                        if (mode == 5 && i + 2 < parts.Length)
                        {
                            int idx;
                            if (int.TryParse(parts[i + 2], out idx))
                                _childFgIsBrightBlue = (idx == 12);
                            i += 2;
                        }
                        else if (mode == 2 && i + 4 < parts.Length)
                        {
                            _childFgIsBrightBlue = false;
                            i += 4;
                        }
                    }
                }
                else if (code == 48 && i + 1 < parts.Length)
                {
                    int mode;
                    if (int.TryParse(parts[i + 1], out mode))
                    {
                        if (mode == 5) i += 2;
                        else if (mode == 2) i += 4;
                    }
                }
            }

            if (resetsFirst || _activeSgr == "\x1b[0m")
                _activeSgr = fullCsi;
            else
                _activeSgr = _activeSgr + fullCsi;
        }

        private void GetRowMetrics(
            int r,
            out string text,
            out int lastNonSpaceCol,
            out int dashCount,
            out int nonSpaceCount,
            out bool hasBrightBlueAfterCol2)
        {
            StringBuilder sb = new StringBuilder(_cols);
            lastNonSpaceCol = -1;
            dashCount = 0;
            nonSpaceCount = 0;
            hasBrightBlueAfterCol2 = false;

            for (int c = 0; c < _cols; c++)
            {
                string t = _grid[r, c].Text;
                if (t == null) t = " ";
                if (t.Length == 0) continue;

                sb.Append(t);
                if (t != " ")
                {
                    lastNonSpaceCol = c;
                    nonSpaceCount++;
                    if (t == "\u2500") dashCount++;
                    if (c >= 2 && _grid[r, c].IsBrightBlue)
                        hasBrightBlueAfterCol2 = true;
                }
            }
            text = sb.ToString();
        }

        private bool RowHasBrightBlueContinuation(int r)
        {
            if (r < 1 || r > _rows) return false;
            int nsCount = 0;
            int bbCount = 0;
            bool firstChecked = false;
            for (int c = 0; c < _cols; c++)
            {
                string t = _grid[r, c].Text;
                if (t == null || t.Length == 0 || t == " ") continue;
                if (!firstChecked)
                {
                    firstChecked = true;
                    char f = t[0];
                    // Never treat an AI bullet/status line as a brightBlue user continuation even if it has inline code!
                    if (f == '\u2022' || f == '\u25CB' || f == '\u25CF' || f == '\u25B8')
                        return false;
                    if (!_grid[r, c].IsBrightBlue)
                        return false;
                }
                nsCount++;
                if (_grid[r, c].IsBrightBlue) bbCount++;
            }
            return nsCount > 0 && (bbCount * 4 >= nsCount * 3);
        }

        private bool IsFullWidthBorderRow(int r)
        {
            if (r < 1 || r > _rows) return false;
            string txt;
            int lastNs, dashes, nonSpaces;
            bool bb;
            GetRowMetrics(r, out txt, out lastNs, out dashes, out nonSpaces, out bb);
            int fullMin = Math.Max(45, _cols - 8);
            return dashes >= fullMin && dashes == nonSpaces;
        }

        private bool IsShortTurnDividerRow(int r)
        {
            if (r < 1 || r > _rows) return false;
            string txt;
            int lastNs, dashes, nonSpaces;
            bool bb;
            GetRowMetrics(r, out txt, out lastNs, out dashes, out nonSpaces, out bb);
            int fullMin = Math.Max(45, _cols - 8);
            return dashes >= 20 && dashes < fullMin && dashes == nonSpaces;
        }

        private bool LooksLikeSettingsMenuRow(int r)
        {
            // In /settings or /model inline menus, adjacent rows have "  Setting Name      value" alignment (4+ spaces gap BEFORE end of text)
            if (r < 1 || r > _rows) return false;
            string txt;
            int lastNs, dashes, nonSpaces;
            bool bb;
            GetRowMetrics(r, out txt, out lastNs, out dashes, out nonSpaces, out bb);
            if (nonSpaces == 0 || lastNs < 10) return false;
            string content = txt.Substring(0, Math.Min(txt.Length, lastNs + 1));
            return content.IndexOf("    ", 3, StringComparison.Ordinal) >= 0;
        }

        private static bool StartsWithNumberedChoice(string s, out bool hasArrow)
        {
            hasArrow = false;
            if (s.Length < 5) return false;

            int offset = 0;
            if ((s[0] == '>' || s[0] == '\u276F') && s[1] == ' ')
            {
                hasArrow = true;
                offset = 2;
            }
            else if (s[0] == ' ' && s[1] == ' ')
            {
                if (s.Length >= 7 && (s[2] == '>' || s[2] == '\u276F') && s[3] == ' ')
                {
                    hasArrow = true;
                    offset = 4;
                }
                else
                {
                    offset = 2;
                    while (offset < 4 && offset < s.Length && s[offset] == ' ') offset++;
                }
            }
            else
            {
                return false;
            }

            if (offset + 2 >= s.Length) return false;
            char d = s[offset];
            if (d >= '1' && d <= '9' && s[offset + 1] == '.' && s[offset + 2] == ' ')
                return true;
            if (offset + 3 < s.Length && d == '[' && s[offset + 2] == ']' && s[offset + 3] == ' ')
            {
                char chk = s[offset + 1];
                if (chk == ' ' || chk == 'x' || chk == 'X' || chk == '\u2713' || chk == '\u2714' || chk == '*')
                    return true;
            }
            if (offset + 1 < s.Length && (d == '\u2610' || d == '\u2611' || d == '\u2612') && s[offset + 1] == ' ')
                return true;
            return false;
        }

        private static bool LooksLikeMenuFooterHint(string trimmed)
        {
            if (trimmed.Length == 0) return false;
            if (trimmed.IndexOf("Esc", StringComparison.OrdinalIgnoreCase) >= 0 &&
                (trimmed.IndexOf("Enter", StringComparison.OrdinalIgnoreCase) >= 0 || trimmed.IndexOf("cancel", StringComparison.OrdinalIgnoreCase) >= 0))
                return true;
            if (trimmed.IndexOf("\u2191", StringComparison.Ordinal) >= 0 && trimmed.IndexOf("\u2193", StringComparison.Ordinal) >= 0)
                return true;
            return false;
        }

        private bool HasNearbyNumberedChoice(int row, int radius, int limitRow)
        {
            for (int r = row - 1; r >= Math.Max(1, row - radius); r--)
            {
                if (IsFullWidthBorderRow(r) || IsShortTurnDividerRow(r)) break;
                string t; int l, d, n; bool b;
                GetRowMetrics(r, out t, out l, out d, out n, out b);
                bool arr;
                if (n > 0 && StartsWithNumberedChoice(t, out arr))
                    return true;
            }
            int end = Math.Min(_rows, row + radius);
            if (limitRow > 0 && end >= limitRow) end = limitRow - 1;
            for (int r = row + 1; r <= end; r++)
            {
                if (IsFullWidthBorderRow(r) || IsShortTurnDividerRow(r)) break;
                string t; int l, d, n; bool b;
                GetRowMetrics(r, out t, out l, out d, out n, out b);
                bool arr;
                if (n > 0 && StartsWithNumberedChoice(t, out arr))
                    return true;
            }
            return false;
        }

        private bool HasNumberedChoiceBelow(int row, int maxDist, int limitRow)
        {
            int end = Math.Min(_rows, row + maxDist);
            if (limitRow > 0 && end >= limitRow) end = limitRow - 1;
            for (int r = row + 1; r <= end; r++)
            {
                if (IsFullWidthBorderRow(r) || IsShortTurnDividerRow(r)) break;
                string t; int l, d, n; bool b;
                GetRowMetrics(r, out t, out l, out d, out n, out b);
                bool arr;
                if (n > 0 && StartsWithNumberedChoice(t, out arr))
                    return true;
            }
            return false;
        }

        private bool RowIsChoiceBlockStart(int r, int limitRow, bool requireArrow)
        {
            if (r < 1 || r > _rows) return false;
            if (limitRow > 0 && r >= limitRow) return false;
            if (_desiredStyle[r] != CardStyle.None) return false;
            string txt; int lastNs, dashes, nonSpaces; bool bb;
            GetRowMetrics(r, out txt, out lastNs, out dashes, out nonSpaces, out bb);
            if (nonSpaces == 0) return false;
            bool hasArrow;
            if (!StartsWithNumberedChoice(txt, out hasArrow)) return false;
            return !requireArrow || hasArrow;
        }

        private bool TryClassifyChoiceBlockAt(int r, int liveInputTopBorderRow, bool requireHeaderOrMarker, out int blockBottomOut)
        {
            blockBottomOut = r;
            int blockTop = r;
            int blockBottom = r;
            bool hasConfirmContext = false;
            int confirmHeaderRow = -1;

            int blankStreak = 0;
            for (int up = r - 1; up >= Math.Max(1, r - 12); up--)
            {
                if (IsFullWidthBorderRow(up) || IsShortTurnDividerRow(up)) break;
                string uTxt;
                int uLast, uDash, uNs;
                bool uBb;
                GetRowMetrics(up, out uTxt, out uLast, out uDash, out uNs, out uBb);
                if (uNs == 0)
                {
                    blankStreak++;
                    if (blankStreak > 1) break;
                    continue;
                }
                blankStreak = 0;

                string uTrim = uTxt.Trim();
                bool uArrow;
                if (StartsWithNumberedChoice(uTxt, out uArrow))
                {
                    hasConfirmContext = true;
                    blockTop = up;
                }
                else if (LooksLikeConfirmHeaderText(uTrim) || uTrim.EndsWith("?", StringComparison.Ordinal))
                {
                    hasConfirmContext = true;
                    blockTop = up;
                    confirmHeaderRow = up;
                    break;
                }
                else if (uTxt.StartsWith("  ", StringComparison.Ordinal) && !LooksLikeMenuFooterHint(uTrim))
                {
                    blockTop = up;
                }
                else
                {
                    break;
                }
            }

            // Include a wrapped 1st line of a 2-line question header if cleanly bounded above by a blank/border row
            int wrappedHeaderTop = confirmHeaderRow;
            if (confirmHeaderRow > 1)
            {
                int prev = confirmHeaderRow - 1;
                if (!IsFullWidthBorderRow(prev) && !IsShortTurnDividerRow(prev))
                {
                    string pTxt; int pLast, pDash, pNs; bool pBb;
                    GetRowMetrics(prev, out pTxt, out pLast, out pDash, out pNs, out pBb);
                    string pTrim = pTxt.Trim();
                    bool prev2IsBoundary = (prev == 1) || IsFullWidthBorderRow(prev - 1) || IsShortTurnDividerRow(prev - 1);
                    if (!prev2IsBoundary && prev > 1)
                    {
                        string p2Txt; int p2Last, p2Dash, p2Ns; bool p2Bb;
                        GetRowMetrics(prev - 1, out p2Txt, out p2Last, out p2Dash, out p2Ns, out p2Bb);
                        prev2IsBoundary = (p2Ns == 0);
                    }
                    bool pArrow;
                    if (pNs > 0 && prev2IsBoundary && !StartsWithNumberedChoice(pTxt, out pArrow) && !pTrim.StartsWith("> ", StringComparison.Ordinal))
                    {
                        char firstCh = pTrim[0];
                        if (firstCh != '\u25CB' && firstCh != '\u25CF' && firstCh != '\u25B8' && firstCh != '\u2022')
                        {
                            wrappedHeaderTop = prev;
                            blockTop = prev;
                        }
                    }
                }
            }

            blankStreak = 0;
            int pendingEnd = blockBottom;
            for (int dn = r + 1; dn <= Math.Min(_rows, r + 24); dn++)
            {
                if (liveInputTopBorderRow > 0 && dn >= liveInputTopBorderRow) break;
                if (IsFullWidthBorderRow(dn) || IsShortTurnDividerRow(dn)) break;
                string dTxt;
                int dLast, dDash, dNs;
                bool dBb;
                GetRowMetrics(dn, out dTxt, out dLast, out dDash, out dNs, out dBb);
                if (dNs == 0)
                {
                    blankStreak++;
                    if (blankStreak > 1) break;
                    continue;
                }

                string dTrim = dTxt.Trim();
                if (LooksLikeMenuFooterHint(dTrim)) break;

                bool dArrow;
                if (StartsWithNumberedChoice(dTxt, out dArrow))
                {
                    hasConfirmContext = true;
                    blankStreak = 0;
                    blockBottom = dn;
                    pendingEnd = dn;
                }
                else if (blankStreak == 0 && dTxt.StartsWith("  ", StringComparison.Ordinal))
                {
                    blockBottom = dn;
                    pendingEnd = dn;
                }
                else if (blankStreak == 0 && dTrim.EndsWith("?", StringComparison.Ordinal))
                {
                    // Next question header directly below — stop this block so next iteration styles it separately
                    break;
                }
                else if (blankStreak == 0 && HasNumberedChoiceBelow(dn, 3, liveInputTopBorderRow))
                {
                    // Wrapped option continuation line without 2-space indent, followed by the next numbered choice
                    pendingEnd = dn;
                    blockBottom = dn;
                }
                else
                {
                    break;
                }
            }

            if (!hasConfirmContext) return false;

            if (requireHeaderOrMarker && confirmHeaderRow < 0)
            {
                bool foundMarker = false;
                for (int k = blockTop; k <= blockBottom; k++)
                {
                    string mTxt; int mLast, mDash, mNs; bool mBb;
                    GetRowMetrics(k, out mTxt, out mLast, out mDash, out mNs, out mBb);
                    if (mNs == 0) continue;
                    if (mTxt.IndexOf("(Recommended", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        mTxt.IndexOf("\u2605 Recommended", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        mTxt.IndexOf("[ ] ", StringComparison.Ordinal) >= 0 ||
                        mTxt.IndexOf("[x] ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        mTxt.IndexOf("\u2610 ", StringComparison.Ordinal) >= 0 ||
                        mTxt.IndexOf("\u2611 ", StringComparison.Ordinal) >= 0)
                    {
                        foundMarker = true;
                        break;
                    }
                }
                if (!foundMarker) return false;
            }

            bool hasRecommendedMarker = false;
            bool hasPermissionOption = false;
            for (int k = blockTop; k <= blockBottom; k++)
            {
                string mTxt; int mLast, mDash, mNs; bool mBb;
                GetRowMetrics(k, out mTxt, out mLast, out mDash, out mNs, out mBb);
                if (mNs == 0) continue;
                if (mTxt.IndexOf("(Recommended", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    mTxt.IndexOf("\u2605 Recommended", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    hasRecommendedMarker = true;
                }
                if (LooksLikePermissionOptionText(mTxt))
                {
                    hasPermissionOption = true;
                }
            }

            bool hasPermissionHeader = false;
            if (confirmHeaderRow > 0)
            {
                for (int h = wrappedHeaderTop; h <= confirmHeaderRow; h++)
                {
                    string hTxt; int hLast, hDash, hNs; bool hBb;
                    GetRowMetrics(h, out hTxt, out hLast, out hDash, out hNs, out hBb);
                    if (LooksLikeConfirmHeaderText(hTxt.Trim()))
                    {
                        hasPermissionHeader = true;
                        break;
                    }
                }
            }

            // Gold/amber for tool permission gates ("Run this command?", Allow/Deny);
            // Emerald green for decision questionnaires (ask_question choices & anything with Recommended).
            bool isPermissionMenu = !hasRecommendedMarker && (hasPermissionHeader || hasPermissionOption);
            CardStyle hdrStyle = isPermissionMenu ? CardStyle.ConfirmHeader : CardStyle.QuestionHeader;
            CardStyle selStyle = isPermissionMenu ? CardStyle.ConfirmSelected : CardStyle.QuestionSelected;
            CardStyle optStyle = isPermissionMenu ? CardStyle.ConfirmOption : CardStyle.QuestionOption;

            if (confirmHeaderRow > 0)
            {
                for (int h = wrappedHeaderTop; h <= confirmHeaderRow; h++)
                    _desiredStyle[h] = hdrStyle;
            }

            bool inSelectedChoice = false;
            for (int k = blockTop; k <= blockBottom; k++)
            {
                if (_desiredStyle[k] == hdrStyle) continue;
                string kTxt;
                int kLast, kDash, kNs;
                bool kBb;
                GetRowMetrics(k, out kTxt, out kLast, out kDash, out kNs, out kBb);
                if (kNs == 0) continue; // Keep blank spacer lines clean
                bool kArrow;
                if (StartsWithNumberedChoice(kTxt, out kArrow))
                {
                    inSelectedChoice = kArrow;
                    _desiredStyle[k] = kArrow ? selStyle : optStyle;
                }
                else
                {
                    _desiredStyle[k] = inSelectedChoice ? selStyle : optStyle;
                }
            }
            blockBottomOut = blockBottom;
            return true;
        }

        private static bool LooksLikeConfirmHeaderText(string trimmed)
        {
            if (trimmed.Length == 0) return false;
            if (trimmed.StartsWith("Run this command?", StringComparison.OrdinalIgnoreCase)) return true;
            if (trimmed.StartsWith("Allow ", StringComparison.OrdinalIgnoreCase) && trimmed.EndsWith("?", StringComparison.Ordinal)) return true;
            if (trimmed.StartsWith("Approve ", StringComparison.OrdinalIgnoreCase) && trimmed.EndsWith("?", StringComparison.Ordinal)) return true;
            if (trimmed.StartsWith("Overwrite ", StringComparison.OrdinalIgnoreCase) && trimmed.EndsWith("?", StringComparison.Ordinal)) return true;
            if (trimmed.StartsWith("Delete ", StringComparison.OrdinalIgnoreCase) && trimmed.EndsWith("?", StringComparison.Ordinal)) return true;
            if (trimmed.StartsWith("Apply ", StringComparison.OrdinalIgnoreCase) && trimmed.EndsWith("?", StringComparison.Ordinal)) return true;
            if (trimmed.StartsWith("Execute ", StringComparison.OrdinalIgnoreCase) && trimmed.EndsWith("?", StringComparison.Ordinal)) return true;
            if (trimmed.StartsWith("Grant ", StringComparison.OrdinalIgnoreCase) && trimmed.EndsWith("?", StringComparison.Ordinal)) return true;
            if (trimmed.StartsWith("Trust ", StringComparison.OrdinalIgnoreCase) && trimmed.EndsWith("?", StringComparison.Ordinal)) return true;
            if (trimmed.StartsWith("Do you want ", StringComparison.OrdinalIgnoreCase) && trimmed.EndsWith("?", StringComparison.Ordinal)) return true;
            return false;
        }

        private static bool LooksLikePermissionOptionText(string rawRow)
        {
            bool dummyArrow;
            if (!StartsWithNumberedChoice(rawRow, out dummyArrow)) return false;
            int p = 0;
            while (p < rawRow.Length && (rawRow[p] == ' ' || rawRow[p] == '>' || rawRow[p] == '\u276F')) p++;
            if (p + 2 < rawRow.Length && rawRow[p] >= '1' && rawRow[p] <= '9' && rawRow[p + 1] == '.' && rawRow[p + 2] == ' ')
                p += 3;
            while (p < rawRow.Length && rawRow[p] == ' ') p++;
            string body = rawRow.Substring(p).Trim();
            if (body.Length == 0) return false;
            return body.StartsWith("Yes, run", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("Yes, and always", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("Yes, allow", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("Yes, approve", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("Yes, overwrite", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("Yes, delete", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("Yes, apply", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("Yes, bypass", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("Always allow", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("Allow once", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("Allow for ", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("Allow this", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("No, cancel", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("No, deny", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("No, reject", StringComparison.OrdinalIgnoreCase)
                || body.StartsWith("No, don't", StringComparison.OrdinalIgnoreCase)
                || string.Equals(body, "Deny", StringComparison.OrdinalIgnoreCase)
                || string.Equals(body, "Reject", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsUserContinuationLine(int r, int liveInputTopBorderRow, string txt, int lastNs, bool hasBb, bool allowSoftWrap)
        {
            if (RowHasBrightBlueContinuation(r))
                return true;
            if (liveInputTopBorderRow > 0 && r >= liveInputTopBorderRow)
                return false;
            if (txt.Length >= 2 && txt[0] == '>' && txt[1] == ' ')
                return false;
            bool dummyArrow;
            if (StartsWithNumberedChoice(txt, out dummyArrow) && HasNearbyNumberedChoice(r, 5, liveInputTopBorderRow))
                return false;

            bool isIndentedCont = (txt.Length >= 3 && txt[0] == ' ' && txt[1] == ' ' && lastNs >= 2);
            bool isSoftWrapCont = false;
            if (allowSoftWrap && !isIndentedCont && r > 1)
            {
                string pTxt; int pLast, pDash, pNs; bool pBb;
                GetRowMetrics(r - 1, out pTxt, out pLast, out pDash, out pNs, out pBb);
                if (pLast >= _cols - 12)
                    isSoftWrapCont = true;
            }
            if (!isIndentedCont && !isSoftWrapCont)
                return false;

            string trimmed = txt.TrimStart(' ');
            char cFirst = trimmed.Length > 0 ? trimmed[0] : ' ';
            bool looksLikeAiStatus = (cFirst == '\u25CB' || cFirst == '\u25CF' || cFirst == '\u25B8' || cFirst == '\u2022'
                                   || cFirst == '\u2713' || cFirst == '\u2714' || cFirst == '\u2717' || cFirst == '\u2718'
                                   || cFirst == '\u250C' || cFirst == '\u2502' || cFirst == '\u251C' || cFirst == '\u2514');
            return !looksLikeAiStatus;
        }

        private void ClassifyViewport()
        {
            for (int r = 1; r <= _rows; r++)
            {
                _desiredStyle[r] = CardStyle.None;
            }

            // Find where the bottom live input box starts (its top full-width border).
            // Only look in the bottom region of the viewport, and never mistake a compact bordered
            // ask_question / confirmation box (<= 8 rows) for the typing box!
            int liveInputTopBorderRow = -1;
            int minBottomBorderRow = Math.Max(2, _rows - 8);
            for (int r = _rows; r >= minBottomBorderRow; r--)
            {
                if (IsFullWidthBorderRow(r))
                {
                    bool foundBoxPair = false;
                    for (int topCand = r - 1; topCand >= Math.Max(1, r - 8); topCand--)
                    {
                        if (IsFullWidthBorderRow(topCand))
                        {
                            foundBoxPair = true;
                            bool containsChoiceMenu = false;
                            for (int inside = topCand + 1; inside < r; inside++)
                            {
                                string iTxt; int iLast, iDash, iNs; bool iBb;
                                GetRowMetrics(inside, out iTxt, out iLast, out iDash, out iNs, out iBb);
                                bool iArrow;
                                if (iNs > 0 && StartsWithNumberedChoice(iTxt, out iArrow))
                                {
                                    containsChoiceMenu = true;
                                    break;
                                }
                            }
                            if (!containsChoiceMenu)
                            {
                                liveInputTopBorderRow = topCand;
                            }
                            break;
                        }
                    }
                    // Once we inspect the bottommost bordered box (either typing box or active choice box), stop
                    // so we never scan further up into old transcript dividers above a questionnaire.
                    if (foundBoxPair) break;
                }
            }

            // Pass 1a: Detect active interactive confirmation / questionnaire menus (rows with selection arrow)
            bool viewportHasActiveChoiceMenu = false;
            int activeChoiceBoxTopBorder = 0;
            for (int r = 1; r <= _rows; r++)
            {
                if (liveInputTopBorderRow > 0 && r >= liveInputTopBorderRow) break;
                if (RowIsChoiceBlockStart(r, liveInputTopBorderRow, true))
                {
                    int blockBottom;
                    if (TryClassifyChoiceBlockAt(r, liveInputTopBorderRow, false, out blockBottom))
                    {
                        viewportHasActiveChoiceMenu = true;
                        // Find any full-width border directly enclosing this choice box above so Pass 1b
                        // never crosses out of the prompt box into numbered lists in the AI reply above!
                        for (int up = r - 1; up >= 1; up--)
                        {
                            if (IsFullWidthBorderRow(up))
                            {
                                activeChoiceBoxTopBorder = up;
                                break;
                            }
                        }
                        r = blockBottom;
                    }
                }
            }

            // Pass 1b: In multi-question questionnaires, also style sibling Q2/Q3 blocks inside the same box
            if (viewportHasActiveChoiceMenu)
            {
                for (int r = activeChoiceBoxTopBorder + 1; r <= _rows; r++)
                {
                    if (liveInputTopBorderRow > 0 && r >= liveInputTopBorderRow) break;
                    if (RowIsChoiceBlockStart(r, liveInputTopBorderRow, false))
                    {
                        int blockBottom;
                        if (TryClassifyChoiceBlockAt(r, liveInputTopBorderRow, true, out blockBottom))
                        {
                            r = blockBottom;
                        }
                    }
                }
            }

            // Pass 2: Detect Sent User Messages (both committed AND instant t=0.0s active submitted messages!)
            for (int r = 1; r <= _rows; r++)
            {
                if (_desiredStyle[r] != CardStyle.None) continue;
                if (liveInputTopBorderRow > 0 && r >= liveInputTopBorderRow) continue;

                string txt;
                int lastNs, dashes, nonSpaces;
                bool hasBb;
                GetRowMetrics(r, out txt, out lastNs, out dashes, out nonSpaces, out hasBb);

                bool prevIsUserMsg = (r > 1 && _desiredStyle[r - 1] == CardStyle.UserMessage)
                                  || (r == 1 && _scrolledOffTopWasUserMsg);

                // Blank paragraph spacer INSIDE a pasted multi-line brightBlue user message:
                // ONLY bridge across a blank line when the next non-blank line carries brightBlue (94m) —
                // never bridge plain white 2-space-indented lines, because agy indents normal AI replies by 2 spaces too!
                if (nonSpaces == 0)
                {
                    if (prevIsUserMsg && !IsFullWidthBorderRow(r + 1) && !IsShortTurnDividerRow(r + 1))
                    {
                        for (int la = r + 1; la <= Math.Min(_rows, r + 2); la++)
                        {
                            if (liveInputTopBorderRow > 0 && la >= liveInputTopBorderRow) break;
                            if (IsFullWidthBorderRow(la) || IsShortTurnDividerRow(la)) break;
                            if (_desiredStyle[la] != CardStyle.None) break;
                            string laTxt; int laLast, laDash, laNs; bool laBb;
                            GetRowMetrics(la, out laTxt, out laLast, out laDash, out laNs, out laBb);
                            if (laNs == 0) continue;
                            if (RowHasBrightBlueContinuation(la)
                                && !(laTxt.Length >= 2 && laTxt[0] == '>' && laTxt[1] == ' '))
                            {
                                _desiredStyle[r] = CardStyle.UserMessage;
                            }
                            break;
                        }
                    }
                    continue;
                }

                if (IsFullWidthBorderRow(r - 1) || IsFullWidthBorderRow(r + 1)) continue;
                if (IsFullWidthBorderRow(r) || IsShortTurnDividerRow(r)) continue;

                bool aboveIsShortDivider = IsShortTurnDividerRow(r - 1);

                // Row 1 of a Sent User Message:
                // Either colored brightBlue, preceded by the 40-dash divider, OR sitting above the live input box
                // as a submitted "> message" (while excluding /settings multi-column rows and choice menus).
                if (txt.Length >= 3 && txt[0] == '>' && txt[1] == ' ' && lastNs >= 2)
                {
                    bool dummyArrow;
                    if (StartsWithNumberedChoice(txt, out dummyArrow) && HasNearbyNumberedChoice(r, 5, liveInputTopBorderRow))
                    {
                        continue;
                    }
                    bool isSettingsRow = !hasBb && !aboveIsShortDivider
                                      && LooksLikeSettingsMenuRow(r)
                                      && (LooksLikeSettingsMenuRow(r - 1) || LooksLikeSettingsMenuRow(r + 1));

                    if (!isSettingsRow && (hasBb || aboveIsShortDivider || liveInputTopBorderRow < 0 || liveInputTopBorderRow > r))
                    {
                        _desiredStyle[r] = CardStyle.UserMessage;
                        if (aboveIsShortDivider && _desiredStyle[r - 1] == CardStyle.None)
                        {
                            _desiredStyle[r - 1] = CardStyle.HiddenDivider;
                        }
                        continue;
                    }
                }

                // Continuation line of a Sent User Message (brightBlue, indented "  ...", or full-width soft wrap)
                if (prevIsUserMsg && IsUserContinuationLine(r, liveInputTopBorderRow, txt, lastNs, hasBb, true))
                {
                    _desiredStyle[r] = CardStyle.UserMessage;
                }
            }

            // Pass 2b: Unified Q+A header ("? Question" above purple answer) + sleek half-row padding (▄ above, ▀ below)
            for (int r = 1; r <= _rows; r++)
            {
                if (_desiredStyle[r] != CardStyle.UserMessage) continue;

                bool isFirstLine = (r == 1) ? !_scrolledOffTopWasUserMsg : (_desiredStyle[r - 1] != CardStyle.UserMessage);
                bool isLastLine = (r == _rows) || (_desiredStyle[r + 1] != CardStyle.UserMessage);

                if (isFirstLine && r > 1)
                {
                    int topRow = r - 1;
                    if (_desiredStyle[topRow] == CardStyle.HiddenDivider)
                    {
                        _desiredStyle[topRow] = CardStyle.UserPadTop;
                    }
                    else if (_desiredStyle[topRow] == CardStyle.None)
                    {
                        string tTxt; int tLast, tDash, tNs; bool tBb;
                        GetRowMetrics(topRow, out tTxt, out tLast, out tDash, out tNs, out tBb);
                        if (tNs == 0 && !IsFullWidthBorderRow(topRow - 1))
                        {
                            _desiredStyle[topRow] = CardStyle.UserPadTop;
                        }
                        else if (tNs > 0 && !IsFullWidthBorderRow(topRow) && !IsShortTurnDividerRow(topRow))
                        {
                            int qTop = -1;
                            if (tTxt.Length >= 3 && tTxt[0] == '?' && tTxt[1] == ' ')
                            {
                                qTop = topRow;
                            }
                            else if (topRow >= 2 && _desiredStyle[topRow - 1] == CardStyle.None &&
                                     !IsFullWidthBorderRow(topRow - 1) && !IsShortTurnDividerRow(topRow - 1) &&
                                     !(tTxt.Length >= 2 && tTxt[0] == '>' && tTxt[1] == ' '))
                            {
                                string p2Txt; int p2Last, p2Dash, p2Ns; bool p2Bb;
                                GetRowMetrics(topRow - 1, out p2Txt, out p2Last, out p2Dash, out p2Ns, out p2Bb);
                                if (p2Ns > 0 && p2Txt.Length >= 3 && p2Txt[0] == '?' && p2Txt[1] == ' ')
                                {
                                    qTop = topRow - 1;
                                }
                            }

                            if (qTop > 0)
                            {
                                for (int qr = qTop; qr <= topRow; qr++)
                                    _desiredStyle[qr] = CardStyle.UserQuestionHeader;
                                if (qTop > 1 && _desiredStyle[qTop - 1] == CardStyle.None && !IsFullWidthBorderRow(qTop - 2))
                                {
                                    string padTxt; int padLast, padDash, padNs; bool padBb;
                                    GetRowMetrics(qTop - 1, out padTxt, out padLast, out padDash, out padNs, out padBb);
                                    if (padNs == 0)
                                        _desiredStyle[qTop - 1] = CardStyle.UserQuestionPadTop;
                                }
                            }
                        }
                    }
                }

                if (isLastLine && r < _rows)
                {
                    int botRow = r + 1;
                    if ((liveInputTopBorderRow < 0 || botRow < liveInputTopBorderRow) && _desiredStyle[botRow] == CardStyle.None)
                    {
                        string bTxt; int bLast, bDash, bNs; bool bBb;
                        GetRowMetrics(botRow, out bTxt, out bLast, out bDash, out bNs, out bBb);
                        if (bNs == 0)
                        {
                            _desiredStyle[botRow] = CardStyle.UserPadBottom;
                        }
                    }
                }
            }

            // Pass 3: Subtle greyish background for AI thinking / tool-activity rows
            // ("○ Thought for ...", "▸ Thought for ...", "● Edited 1 file ...", "● Messaged ...", live spinners)
            if (_activityBgSgr.Length > 0)
            {
                for (int r = 1; r <= _rows; r++)
                {
                    if (_desiredStyle[r] != CardStyle.None) continue;
                    if (liveInputTopBorderRow > 0 && r >= liveInputTopBorderRow) break;
                    if (IsFullWidthBorderRow(r) || IsShortTurnDividerRow(r)) continue;

                    string txt;
                    int lastNs, dashes, nonSpaces;
                    bool hasBb;
                    GetRowMetrics(r, out txt, out lastNs, out dashes, out nonSpaces, out hasBb);
                    if (nonSpaces == 0) continue;

                    if (IsActivityLineStart(txt, nonSpaces))
                    {
                        _desiredStyle[r] = CardStyle.ActivityRow;
                        continue;
                    }

                    bool prevIsActivity = (r > 1 && _desiredStyle[r - 1] == CardStyle.ActivityRow)
                                       || (r == 1 && _scrolledOffTopWasActivity);
                    if (prevIsActivity && IsActivityContinuationLine(r, txt, nonSpaces, liveInputTopBorderRow))
                    {
                        _desiredStyle[r] = CardStyle.ActivityRow;
                    }
                }
            }
        }

        private static bool IsActivityGlyph(char ch)
        {
            if (ch == '\u25CB' || ch == '\u25CF' || ch == '\u25B8' || ch == '\u25BE' ||
                ch == '\u25B6' || ch == '\u25BC')
                return true;
            if (ch >= '\u2800' && ch <= '\u28FF') return true; // Braille spinners (⠋⠙⠹⠸⠼⠴⠦⠧⠇⠏)
            if (ch >= '\u25D0' && ch <= '\u25D3') return true; // Quarter-circle spinners (◐◓◑◒)
            return false;
        }

        private static bool IsActivityLineStart(string txt, int nonSpaces)
        {
            if (nonSpaces <= 0 || string.IsNullOrEmpty(txt)) return false;
            int p = 0;
            while (p < txt.Length && txt[p] == ' ') p++;
            if (p > 2 || p >= txt.Length) return false;

            char ch = txt[p];
            if (IsActivityGlyph(ch))
            {
                if (p + 2 < txt.Length && txt[p + 1] == ' ')
                {
                    // Must have real text after the icon + space (not an empty decorative icon)
                    for (int k = p + 2; k < txt.Length; k++)
                    {
                        if (txt[k] != ' ') return true;
                    }
                }
                return false;
            }

            // Also catch bare "Thought for 16.9s ..." or "Thinking..." lines at col 0-2
            if (txt.Length - p >= 13 &&
                string.Compare(txt, p, "Thought for ", 0, 12, StringComparison.Ordinal) == 0 &&
                txt[p + 12] >= '0' && txt[p + 12] <= '9')
            {
                return true;
            }
            if (txt.Length - p >= 9 &&
                (string.Compare(txt, p, "Thinking...", 0, 11, StringComparison.Ordinal) == 0 ||
                 string.Compare(txt, p, "Thinking\u2026", 0, 9, StringComparison.Ordinal) == 0))
            {
                return true;
            }
            return false;
        }

        private bool IsActivityContinuationLine(int r, string txt, int nonSpaces, int liveInputTopBorderRow)
        {
            if (nonSpaces <= 0 || string.IsNullOrEmpty(txt)) return false;
            if (txt.Length >= 2 && txt[0] == '>' && txt[1] == ' ') return false;
            bool dummyArrow;
            if (StartsWithNumberedChoice(txt, out dummyArrow) && HasNearbyNumberedChoice(r, 5, liveInputTopBorderRow))
                return false;

            int p = 0;
            while (p < txt.Length && txt[p] == ' ') p++;
            if (p >= txt.Length) return false;

            // Tree sub-lines inside an expanded tool block (e.g. "  └ ...", "  ├ ...", "  │ ...")
            char first = txt[p];
            if (p >= 1 && p <= 4 && (first == '\u2502' || first == '\u251C' || first == '\u2514' || first == '\u2570' || first == '\u2503'))
                return true;

            // Soft-wrapped continuation line directly below a near-full-width activity line
            if (r > 1)
            {
                string pTxt; int pLast, pDash, pNs; bool pBb;
                GetRowMetrics(r - 1, out pTxt, out pLast, out pDash, out pNs, out pBb);
                if (pLast >= _cols - 12 && first != '\u2022')
                    return true;
            }
            return false;
        }

        private static bool SgrSetsBackground(string sgr)
        {
            if (string.IsNullOrEmpty(sgr) || sgr == "\x1b[0m") return false;
            if (sgr.IndexOf("48;", StringComparison.Ordinal) >= 0) return true;
            int len = sgr.Length;
            for (int i = 0; i < len - 2; i++)
            {
                char prev = sgr[i];
                if (prev != '[' && prev != ';') continue;
                char d1 = sgr[i + 1];
                char d2 = sgr[i + 2];
                if (d1 == '4' && d2 >= '0' && d2 <= '7')
                {
                    if (i + 3 >= len || sgr[i + 3] == ';' || sgr[i + 3] == 'm') return true;
                }
                else if (d1 == '1' && d2 == '0' && i + 3 < len && sgr[i + 3] >= '0' && sgr[i + 3] <= '7')
                {
                    if (i + 4 >= len || sgr[i + 4] == ';' || sgr[i + 4] == 'm') return true;
                }
            }
            return false;
        }

        private string ExtractRowPlainSlice(int r, int startCol, int endCol)
        {
            if (endCol < startCol) return "";
            StringBuilder sb = new StringBuilder(endCol - startCol + 2);
            for (int c = startCol; c <= endCol && c < _cols; c++)
            {
                string t = _grid[r, c].Text;
                if (t == null) sb.Append(' ');
                else if (t.Length > 0) sb.Append(t);
            }
            return sb.ToString();
        }

        private void AppendRowWithOriginalCellSgrAndLinks(StringBuilder sb, int r, int endCol, string overrideBgSgr = null)
        {
            string lastSgr = "";
            string lastOsc = "";
            bool hasOverrideBg = !string.IsNullOrEmpty(overrideBgSgr);
            for (int c = 0; c <= endCol && c < _cols; c++)
            {
                string t = _grid[r, c].Text;
                if (t == null) t = " ";
                if (t.Length == 0) continue;

                string cellOsc = _grid[r, c].OscLink ?? "";
                if (cellOsc != lastOsc)
                {
                    sb.Append(cellOsc.Length > 0 ? cellOsc : "\x1b]8;;\x07");
                    lastOsc = cellOsc;
                }

                string cellSgr = _grid[r, c].Sgr ?? "\x1b[0m";
                if (cellSgr != lastSgr)
                {
                    sb.Append("\x1b[0m");
                    if (cellSgr != "\x1b[0m") sb.Append(cellSgr);
                    if (hasOverrideBg && !SgrSetsBackground(cellSgr))
                        sb.Append(overrideBgSgr);
                    lastSgr = cellSgr;
                }
                sb.Append(t);
            }
            if (lastOsc.Length > 0)
            {
                sb.Append("\x1b]8;;\x07");
            }
        }

        private bool IsWrappedChoiceContinuationRow(int nextRow, CardStyle parentStyle)
        {
            if (nextRow < 1 || nextRow > _rows) return false;
            if (_desiredStyle[nextRow] != parentStyle) return false;
            string nTxt; int nLast, nDash, nNs; bool nBb;
            GetRowMetrics(nextRow, out nTxt, out nLast, out nDash, out nNs, out nBb);
            if (nNs == 0) return false;
            bool nArrow;
            return !StartsWithNumberedChoice(nTxt, out nArrow);
        }

        private bool IsWrappedUserContinuationRow(int nextRow)
        {
            if (nextRow < 1 || nextRow > _rows) return false;
            if (_desiredStyle[nextRow] != CardStyle.UserMessage) return false;
            string nTxt; int nLast, nDash, nNs; bool nBb;
            GetRowMetrics(nextRow, out nTxt, out nLast, out nDash, out nNs, out nBb);
            if (nNs == 0 || nTxt.Length < 2) return false;
            return !(nTxt[0] == '>' && nTxt[1] == ' ');
        }

        private static void AppendConfirmOptionText(StringBuilder sb, string text, string baseFgSgr, int maxWidth, bool forceFrontBadge, bool allowTrailingMatch)
        {
            if (string.IsNullOrEmpty(text)) return;

            // Match recommendation markers ONLY right after the option prefix ("1. " / "[ ] " / "A1: ") or (when allowed) at the very end,
            // never mid-sentence when an option merely mentions the word Recommended.
            string working = text;
            string badgeText = "\u2605 Recommended";
            bool hasRec = false;

            int p = 0;
            while (p < working.Length && working[p] == ' ') p++;
            if (p + 2 < working.Length && working[p] >= '1' && working[p] <= '9' && working[p + 1] == '.' && working[p + 2] == ' ')
            {
                p += 3;
            }
            else if (p + 3 < working.Length && (working[p] == 'A' || working[p] == 'Q') && working[p + 1] >= '1' && working[p + 1] <= '9' && working[p + 2] == ':' && working[p + 3] == ' ')
            {
                p += 4;
            }
            if (p + 3 < working.Length && working[p] == '[' && working[p + 2] == ']' && working[p + 3] == ' ')
            {
                char chk = working[p + 1];
                if (chk == ' ' || chk == 'x' || chk == 'X' || chk == '\u2713' || chk == '\u2714' || chk == '*')
                    p += 4;
            }
            else if (p + 1 < working.Length && (working[p] == '\u2610' || working[p] == '\u2611' || working[p] == '\u2612') && working[p + 1] == ' ')
            {
                p += 2;
            }
            int prefixEnd = p;

            string rest = working.Substring(prefixEnd);
            string restTrimmedEnd = rest.TrimEnd();

            if (rest.StartsWith("(Recommended", StringComparison.OrdinalIgnoreCase))
            {
                int closeParen = rest.IndexOf(')');
                if (closeParen > 0 && closeParen <= 48)
                {
                    string inner = rest.Substring(1, closeParen - 1).Trim();
                    badgeText = "\u2605 " + inner;
                    string after = rest.Substring(closeParen + 1).TrimStart(' ', '-', ':', '\u2014', '\u2013');
                    working = working.Substring(0, prefixEnd) + after;
                    hasRec = true;
                }
            }
            else if (rest.StartsWith("\u2605 Recommended", StringComparison.OrdinalIgnoreCase))
            {
                string after = rest.Substring("\u2605 Recommended".Length).TrimStart(' ', '-', ':', '\u2014', '\u2013');
                working = working.Substring(0, prefixEnd) + after;
                hasRec = true;
            }
            else if (allowTrailingMatch && restTrimmedEnd.EndsWith("(Recommended)", StringComparison.OrdinalIgnoreCase))
            {
                string before = restTrimmedEnd.Substring(0, restTrimmedEnd.Length - "(Recommended)".Length).TrimEnd(' ', '-', ':');
                working = working.Substring(0, prefixEnd) + before;
                hasRec = true;
            }
            else if (allowTrailingMatch && restTrimmedEnd.EndsWith("\u2605 Recommended", StringComparison.OrdinalIgnoreCase))
            {
                string before = restTrimmedEnd.Substring(0, restTrimmedEnd.Length - "\u2605 Recommended".Length).TrimEnd(' ', '-', ':');
                working = working.Substring(0, prefixEnd) + before;
                hasRec = true;
            }

            if (hasRec)
            {
                string trimmedWorking = working.TrimEnd();
                string trailingBadge = "  " + badgeText;
                if (!forceFrontBadge && trimmedWorking.Length + trailingBadge.Length <= maxWidth)
                {
                    sb.Append(trimmedWorking);
                    sb.Append("\x1b[1;38;2;255;210;90m").Append(trailingBadge).Append("\x1b[22m").Append(baseFgSgr);
                    return;
                }

                // Long or wrapped multi-line option: keep gold "★ Recommended" right at the front so the star never disappears or lands mid-sentence!
                string prefix = working.Substring(0, prefixEnd);
                string body = working.Substring(prefixEnd).TrimEnd();
                string frontBadge = badgeText + " ";
                int availBody = maxWidth - prefix.Length - frontBadge.Length;
                if (availBody > 0)
                {
                    sb.Append(prefix);
                    sb.Append("\x1b[1;38;2;255;210;90m").Append(frontBadge).Append("\x1b[22m").Append(baseFgSgr);
                    sb.Append(body.Length <= availBody ? body : body.Substring(0, availBody));
                    return;
                }
            }

            sb.Append(text);
        }

        private void AppendOverlayRepaints(StringBuilder sb)
        {
            ClassifyViewport();

            bool anyWork = false;
            for (int r = 1; r <= _rows; r++)
            {
                CardStyle want = _desiredStyle[r];
                CardStyle had = _appliedStyle[r];
                if ((want != CardStyle.None && (had != want || _dirtyRows[r])) ||
                    (want == CardStyle.None && had != CardStyle.None))
                {
                    anyWork = true;
                    break;
                }
            }

            if (!anyWork)
            {
                for (int r = 1; r <= _rows; r++) _dirtyRows[r] = false;
                return;
            }

            sb.Append("\x1b[?25l");

            for (int r = 1; r <= _rows; r++)
            {
                CardStyle want = _desiredStyle[r];
                CardStyle had = _appliedStyle[r];

                bool needsPaint = (want != CardStyle.None && (had != want || _dirtyRows[r]))
                               || (want == CardStyle.None && had != CardStyle.None);

                if (needsPaint)
                {
                    string txt;
                    int lastNs, dashes, nonSpaces;
                    bool bb;
                    GetRowMetrics(r, out txt, out lastNs, out dashes, out nonSpaces, out bb);

                    switch (want)
                    {
                        case CardStyle.HiddenDivider:
                            sb.Append("\x1b[").Append(r).Append(";1H\x1b[0m\x1b[K");
                            break;

                        case CardStyle.UserPadTop:
                        case CardStyle.UserPadBottom:
                        case CardStyle.UserQuestionPadTop:
                        {
                            char blk = (want == CardStyle.UserPadBottom) ? '\u2580' : '\u2584';
                            string padFg = (want == CardStyle.UserQuestionPadTop) ? USER_Q_BG_AS_FG : _userBgAsFgSgr;
                            int padCols = (r < _rows) ? _cols : Math.Max(1, _cols - 1);
                            sb.Append("\x1b[").Append(r).Append(";1H\x1b[0m\x1b[49m").Append(padFg);
                            sb.Append(blk, padCols);
                            if (padCols < _cols) sb.Append("\x1b[K");
                            sb.Append("\x1b[0m");
                            break;
                        }

                        case CardStyle.UserQuestionHeader:
                        {
                            sb.Append("\x1b[").Append(r).Append(";1H");
                            sb.Append(USER_Q_BG).Append(USER_Q_BAR).Append("\u258E ");
                            if (lastNs >= 0)
                            {
                                if (txt.Length >= 2 && txt[0] == '?' && txt[1] == ' ')
                                {
                                    sb.Append(USER_Q_MARK).Append("?\x1b[22m").Append(USER_Q_FG).Append(' ');
                                    if (lastNs >= 2)
                                    {
                                        int qEnd = Math.Min(lastNs, _cols - 3);
                                        sb.Append(ExtractRowPlainSlice(r, 2, qEnd));
                                    }
                                }
                                else
                                {
                                    sb.Append(USER_Q_FG);
                                    int qStart = (txt.Length >= 2 && txt[0] == ' ' && txt[1] == ' ') ? 2 : 0;
                                    if (lastNs >= qStart)
                                    {
                                        int qEnd = (qStart == 0) ? Math.Min(lastNs, _cols - 3) : lastNs;
                                        sb.Append(ExtractRowPlainSlice(r, qStart, qEnd));
                                    }
                                }
                            }
                            if (lastNs < _cols - 1)
                                sb.Append(USER_Q_BG).Append("\x1b[K");
                            sb.Append("\x1b[0m");
                            break;
                        }

                        case CardStyle.UserMessage:
                            sb.Append("\x1b[").Append(r).Append(";1H");
                            sb.Append(_userBgSgr).Append(_userBarSgr).Append("\u258E ");
                            sb.Append(_userFgSgr);
                            if (lastNs >= 0)
                            {
                                int msgStartCol = (txt.Length >= 2 && (txt[0] == '>' || txt[0] == ' ') && txt[1] == ' ') ? 2 : 0;
                                if (lastNs >= msgStartCol)
                                {
                                    int msgEndCol = (msgStartCol == 0) ? Math.Min(lastNs, _cols - 3) : lastNs;
                                    bool userWrapped = IsWrappedUserContinuationRow(r + 1);
                                    AppendConfirmOptionText(sb, ExtractRowPlainSlice(r, msgStartCol, msgEndCol), _userFgSgr, Math.Max(10, _cols - 2), userWrapped, false);
                                }
                            }
                            if (lastNs < _cols - 1)
                                sb.Append(_userBgSgr).Append("\x1b[K");
                            sb.Append("\x1b[0m");
                            break;

                        case CardStyle.ConfirmHeader:
                        case CardStyle.QuestionHeader:
                        {
                            string hBg = (want == CardStyle.ConfirmHeader) ? CONFIRM_HDR_BG : QUEST_HDR_BG;
                            string hFg = (want == CardStyle.ConfirmHeader) ? CONFIRM_HDR_FG : QUEST_HDR_FG;
                            sb.Append("\x1b[").Append(r).Append(";1H");
                            sb.Append(hBg).Append(hFg);
                            if (lastNs >= 0)
                                sb.Append(ExtractRowPlainSlice(r, 0, lastNs));
                            if (lastNs < _cols - 1)
                                sb.Append(hBg).Append("\x1b[K");
                            sb.Append("\x1b[0m");
                            break;
                        }

                        case CardStyle.ConfirmSelected:
                        case CardStyle.QuestionSelected:
                        {
                            string sBg = (want == CardStyle.ConfirmSelected) ? CONFIRM_SEL_BG : QUEST_SEL_BG;
                            string sBar = (want == CardStyle.ConfirmSelected) ? CONFIRM_SEL_BAR : QUEST_SEL_BAR;
                            string sFg = (want == CardStyle.ConfirmSelected) ? CONFIRM_SEL_FG : QUEST_SEL_FG;
                            sb.Append("\x1b[").Append(r).Append(";1H");
                            sb.Append(sBg).Append(sBar).Append("\u258E ");
                            sb.Append(sFg);
                            if (lastNs >= 0)
                            {
                                int selStartCol = 0;
                                if (txt.Length >= 4 && txt[0] == ' ' && txt[1] == ' ' && (txt[2] == '>' || txt[2] == '\u276F') && txt[3] == ' ')
                                    selStartCol = 4;
                                else if (txt.Length >= 2 && (txt[0] == '>' || txt[0] == '\u276F' || txt[0] == ' ') && txt[1] == ' ')
                                    selStartCol = 2;
                                if (lastNs >= selStartCol)
                                {
                                    bool selWrapped = IsWrappedChoiceContinuationRow(r + 1, want);
                                    AppendConfirmOptionText(sb, ExtractRowPlainSlice(r, selStartCol, lastNs), sFg, Math.Max(10, _cols - 2), selWrapped, true);
                                }
                            }
                            if (lastNs < _cols - 1)
                                sb.Append(sBg).Append("\x1b[K");
                            sb.Append("\x1b[0m");
                            break;
                        }

                        case CardStyle.ConfirmOption:
                        case CardStyle.QuestionOption:
                        {
                            string oBg = (want == CardStyle.ConfirmOption) ? CONFIRM_OPT_BG : QUEST_OPT_BG;
                            string oFg = (want == CardStyle.ConfirmOption) ? CONFIRM_OPT_FG : QUEST_OPT_FG;
                            sb.Append("\x1b[").Append(r).Append(";1H");
                            sb.Append(oBg).Append(oFg);
                            if (lastNs >= 0)
                            {
                                bool optWrapped = IsWrappedChoiceContinuationRow(r + 1, want);
                                AppendConfirmOptionText(sb, ExtractRowPlainSlice(r, 0, lastNs), oFg, Math.Max(10, _cols), optWrapped, true);
                            }
                            if (lastNs < _cols - 1)
                                sb.Append(oBg).Append("\x1b[K");
                            sb.Append("\x1b[0m");
                            break;
                        }

                        case CardStyle.ActivityRow:
                            sb.Append("\x1b[").Append(r).Append(";1H\x1b[0m").Append(_activityBgSgr);
                            if (lastNs >= 0)
                                AppendRowWithOriginalCellSgrAndLinks(sb, r, lastNs, _activityBgSgr);
                            if (lastNs < _cols - 1)
                                sb.Append(_activityBgSgr).Append("\x1b[K");
                            sb.Append("\x1b[0m");
                            break;

                        case CardStyle.None:
                            sb.Append("\x1b[").Append(r).Append(";1H\x1b[0m");
                            if (lastNs >= 0)
                                AppendRowWithOriginalCellSgrAndLinks(sb, r, lastNs);
                            if (lastNs < _cols - 1)
                                sb.Append("\x1b[0m\x1b[K");
                            else
                                sb.Append("\x1b[0m");
                            break;
                    }

                    _appliedStyle[r] = want;
                }

                _dirtyRows[r] = false;
            }

            int restoreCol1Based = _pendingWrap ? _cols : (_curCol + 1);
            sb.Append("\x1b[").Append(_curRow).Append(';').Append(restoreCol1Based).Append('H');
            sb.Append("\x1b[0m");
            if (!string.IsNullOrEmpty(_activeSgr) && _activeSgr != "\x1b[0m")
                sb.Append(_activeSgr);
            if (!string.IsNullOrEmpty(_activeOscLink))
                sb.Append(_activeOscLink);
            if (_cursorVisible)
                sb.Append("\x1b[?25h");
        }

        private static bool IsStatusQuotaRowText(string txt, int lastNs, out int firstPipeCol)
        {
            firstPipeCol = -1;
            if (lastNs < 14 || txt.Length < 15) return false;
            for (int c = 0; c < 10; c++)
            {
                char ch = txt[c];
                if (ch != '\u2588' && ch != '\u2591') return false;
            }
            if (txt[10] != ' ') return false;

            int pos = 11;
            int digits = 0;
            while (pos <= lastNs && pos < txt.Length && txt[pos] >= '0' && txt[pos] <= '9')
            {
                digits++;
                pos++;
            }
            if (digits < 1 || digits > 3) return false;
            if (pos + 5 > lastNs + 1) return false;
            if (string.CompareOrdinal(txt, pos, "% ctx", 0, 5) != 0) return false;

            string content = txt.Substring(0, Math.Min(txt.Length, lastNs + 1));
            firstPipeCol = content.IndexOf(" | ", pos + 5, StringComparison.Ordinal);
            return true;
        }

        private static QuotaPool PickPoolForScreenModel(Dictionary<string, QuotaPool> pools, string modelHint)
        {
            if (pools == null || pools.Count == 0) return null;
            string hint = (modelHint ?? "").ToLowerInvariant();
            string[] order;
            if (hint.IndexOf("claude", StringComparison.Ordinal) >= 0)
                order = new string[] { "claude", "gpt", "other", "gemini" };
            else if (hint.IndexOf("gpt", StringComparison.Ordinal) >= 0 || hint.IndexOf("openai", StringComparison.Ordinal) >= 0)
                order = new string[] { "gpt", "claude", "other", "gemini" };
            else
                order = new string[] { "gemini", "other", "claude", "gpt" };

            for (int i = 0; i < order.Length; i++)
            {
                QuotaPool p;
                if (pools.TryGetValue(order[i], out p) && p != null && (p.FiveHour != null || p.Weekly != null))
                    return p;
            }
            foreach (KeyValuePair<string, QuotaPool> kv in pools)
            {
                if (kv.Value != null && (kv.Value.FiveHour != null || kv.Value.Weekly != null))
                    return kv.Value;
            }
            return null;
        }

        private static void FormatQuotaSegment(QuotaWindow win, string label, DateTime nowUtc, bool includeReset, out string plain, out string colorSgr)
        {
            int pct = Clamp(win.UsedPct, 0, 100);
            string resetStr = "";
            if (win.HasResetUtc)
            {
                double secs = Math.Floor((win.ResetUtc - nowUtc).TotalSeconds);
                if (secs <= 0.0)
                {
                    pct = 0;
                }
                else if (includeReset)
                {
                    int totalMins = (int)(secs / 60.0);
                    int hours = totalMins / 60;
                    int mins = totalMins % 60;
                    resetStr = hours > 0
                        ? string.Format(CultureInfo.InvariantCulture, " (resets {0}h{1:D2}m)", hours, mins)
                        : string.Format(CultureInfo.InvariantCulture, " (resets {0}m)", mins);
                }
            }

            int filled = (int)Math.Round((pct / 100.0) * 10.0);
            if (filled < 0) filled = 0;
            if (filled > 10) filled = 10;
            string bar = new string('\u2588', filled) + new string('\u2591', 10 - filled);
            // Keep footer secondary/dimmed across idle quota repaints (matches Claude Code).
            colorSgr = pct < 60 ? "\x1b[2m" : (pct < 80 ? "\x1b[2;33m" : "\x1b[2;31m");
            plain = string.Format(CultureInfo.InvariantCulture, "{0} {1}% {2}{3}", bar, pct, label, resetStr);
        }

        private void WriteGridAsciiSpan(int r, ref int col, string text, string sgr)
        {
            for (int i = 0; i < text.Length && col < _cols; i++)
            {
                _grid[r, col].Text = text[i].ToString();
                _grid[r, col].Sgr = sgr;
                _grid[r, col].IsBrightBlue = false;
                _grid[r, col].OscLink = "";
                col++;
            }
        }

        private void AppendQuotaTailSegment(int statusRow, ref int writeCol, string segPlain, string segSgr, StringBuilder ansiTail)
        {
            WriteGridAsciiSpan(statusRow, ref writeCol, " | ", "\x1b[2m");
            WriteGridAsciiSpan(statusRow, ref writeCol, segPlain, segSgr);
            ansiTail.Append(" \x1b[2m|\x1b[0m ").Append(segSgr).Append(segPlain).Append("\x1b[0m");
        }

        public string TryBuildStatusQuotaRepaint(Dictionary<string, QuotaPool> pools, DateTime nowUtc)
        {
            if (pools == null || pools.Count == 0) return "";

            lock (_sync)
            {
                if (_parseState != ParseState.Normal || _pendingHighSurrogate != '\0' || _inAltScreen || _inSyncUpdate || _pendingWrap)
                    return "";

                int liveInputBottomBorderRow = -1;
                for (int r = _rows; r >= 2; r--)
                {
                    if (IsFullWidthBorderRow(r))
                    {
                        for (int topCand = r - 1; topCand >= Math.Max(1, r - 8); topCand--)
                        {
                            if (IsFullWidthBorderRow(topCand))
                            {
                                liveInputBottomBorderRow = r;
                                break;
                            }
                        }
                        if (liveInputBottomBorderRow > 0) break;
                    }
                }

                int statusRow = -1;
                int firstPipeCol = -1;
                int statusLastNs = -1;
                string statusTxt = "";

                int minRow = Math.Max(1, _rows - 10);
                for (int r = _rows; r >= minRow; r--)
                {
                    if (liveInputBottomBorderRow > 0 && r <= liveInputBottomBorderRow)
                        break;

                    string txt;
                    int lastNs, dashes, nonSpaces;
                    bool bb;
                    GetRowMetrics(r, out txt, out lastNs, out dashes, out nonSpaces, out bb);
                    int pipeCol;
                    if (IsStatusQuotaRowText(txt, lastNs, out pipeCol))
                    {
                        statusRow = r;
                        firstPipeCol = pipeCol;
                        statusLastNs = lastNs;
                        statusTxt = txt;
                        break;
                    }
                }

                if (statusRow < 1) return "";

                string modelHint = "";
                if (statusRow + 1 <= _rows)
                {
                    string m1; int l1, d1, n1; bool b1;
                    GetRowMetrics(statusRow + 1, out m1, out l1, out d1, out n1, out b1);
                    if (l1 >= 0) modelHint = m1.Substring(0, Math.Min(m1.Length, l1 + 1));
                }
                if (statusRow - 2 >= 1)
                {
                    string m2; int l2, d2, n2; bool b2;
                    GetRowMetrics(statusRow - 2, out m2, out l2, out d2, out n2, out b2);
                    if (l2 >= 0) modelHint = modelHint + " " + m2.Substring(0, Math.Min(m2.Length, l2 + 1));
                }

                QuotaPool pool = PickPoolForScreenModel(pools, modelHint);
                if (pool == null) return "";

                int ctxEndCol = (firstPipeCol >= 0) ? (firstPipeCol - 1) : statusLastNs;
                string currentContent = statusTxt.Substring(0, Math.Min(statusTxt.Length, statusLastNs + 1));
                string ctxPlain = currentContent.Substring(0, Math.Min(currentContent.Length, ctxEndCol + 1));

                int maxCols = _cols - 1;
                bool[][] modes = new bool[][]
                {
                    new bool[] { true, true, true },
                    new bool[] { true, false, true },
                    new bool[] { false, false, true },
                    new bool[] { true, false, false },
                    new bool[] { false, false, false }
                };

                string seg5Plain = "", seg5Sgr = "";
                string segWPlain = "", segWSgr = "";
                bool use5 = false, useW = false;
                string tailPlain = "";

                for (int m = 0; m < modes.Length; m++)
                {
                    bool inc5Reset = modes[m][0];
                    bool incWReset = modes[m][1];
                    bool incWeekly = modes[m][2];

                    use5 = (pool.FiveHour != null);
                    useW = incWeekly && (pool.Weekly != null);
                    if (!use5 && !useW) continue;

                    StringBuilder tp = new StringBuilder(96);
                    if (use5)
                    {
                        FormatQuotaSegment(pool.FiveHour, "5h", nowUtc, inc5Reset, out seg5Plain, out seg5Sgr);
                        tp.Append(" | ").Append(seg5Plain);
                    }
                    if (useW)
                    {
                        FormatQuotaSegment(pool.Weekly, "weekly", nowUtc, incWReset, out segWPlain, out segWSgr);
                        tp.Append(" | ").Append(segWPlain);
                    }

                    if (ctxPlain.Length + tp.Length <= maxCols)
                    {
                        tailPlain = tp.ToString();
                        break;
                    }
                }

                if (tailPlain.Length == 0) return "";
                if (string.Equals(currentContent, ctxPlain + tailPlain, StringComparison.Ordinal))
                    return "";

                int writeCol = ctxEndCol + 1;
                StringBuilder ansiTail = new StringBuilder(160);
                if (use5)
                    AppendQuotaTailSegment(statusRow, ref writeCol, seg5Plain, seg5Sgr, ansiTail);
                if (useW)
                    AppendQuotaTailSegment(statusRow, ref writeCol, segWPlain, segWSgr, ansiTail);
                if (writeCol <= _cols - 1)
                {
                    ClearRowCells(statusRow, writeCol, _cols - 1);
                }

                StringBuilder sb = new StringBuilder(256);
                sb.Append("\x1b[?25l");
                sb.Append("\x1b[").Append(statusRow).Append(';').Append(ctxEndCol + 2).Append('H');
                sb.Append(ansiTail.ToString()).Append("\x1b[0m\x1b[K");

                int restoreCol1Based = _pendingWrap ? _cols : (_curCol + 1);
                sb.Append("\x1b[").Append(_curRow).Append(';').Append(restoreCol1Based).Append('H');
                sb.Append("\x1b[0m");
                if (!string.IsNullOrEmpty(_activeSgr) && _activeSgr != "\x1b[0m")
                    sb.Append(_activeSgr);
                if (!string.IsNullOrEmpty(_activeOscLink))
                    sb.Append(_activeOscLink);
                if (_cursorVisible)
                    sb.Append("\x1b[?25h");

                return sb.ToString();
            }
        }

        public CardStyle GetAppliedStyleForTest(int row)
        {
            return _appliedStyle[row];
        }
    }

    internal static class Program
    {
        private static string QuoteArg(string arg)
        {
            if (string.IsNullOrEmpty(arg)) return "\"\"";
            if (arg.IndexOfAny(new char[] { ' ', '\t', '"' }) < 0) return arg;
            return "\"" + arg.Replace("\"", "\\\"") + "\"";
        }

        private static int RunSelfTest()
        {
            VtShadowPopEngine eng = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 30);

            // 1. Live typing box at rows 25-27: full-width borders above & below "> hi" -> MUST NOT get purple card!
            string typingFrame =
                "\x1b[25;1H\x1b[90m" + new string('\u2500', 100) +
                "\x1b[26;1H\x1b[90m> \x1b[0mhi" +
                "\x1b[27;1H\x1b[90m" + new string('\u2500', 100);
            eng.ProcessChars(typingFrame.ToCharArray(), typingFrame.Length);
            bool t1 = (eng.GetAppliedStyleForTest(26) == VtShadowPopEngine.CardStyle.None);

            // 2. Instant t=0.0s Enter EVEN BEFORE brightBlue or 40-dash divider exists (white "> hi" above input box)!
            string enterWhite =
                "\x1b[10;1H\x1b[90m> \x1b[0mhi\r\n  wrapped active prompt line" +
                "\x1b[13;1H\u280B Thinking..." +
                "\x1b[26;3H\x1b[K";
            eng.ProcessChars(enterWhite.ToCharArray(), enterWhite.Length);
            bool t2 = (eng.GetAppliedStyleForTest(10) == VtShadowPopEngine.CardStyle.UserMessage)
                   && (eng.GetAppliedStyleForTest(11) == VtShadowPopEngine.CardStyle.UserMessage)
                   && (eng.GetAppliedStyleForTest(26) == VtShadowPopEngine.CardStyle.None);

            // 3. Partial diff at col 3 + 45-dash short divider -> UserPadTop (hides divider + ▄ half-pad) + UserMessage + UserPadBottom!
            string enterPartial =
                "\x1b[9;1H\x1b[90m" + new string('\u2500', 45) +
                "\x1b[10;3H\x1b[94mhi\x1b[0m\x1b[11;1H\x1b[K";
            string outPartial = eng.ProcessChars(enterPartial.ToCharArray(), enterPartial.Length);
            bool t3 = (eng.GetAppliedStyleForTest(9) == VtShadowPopEngine.CardStyle.UserPadTop)
                   && (eng.GetAppliedStyleForTest(10) == VtShadowPopEngine.CardStyle.UserMessage)
                   && (eng.GetAppliedStyleForTest(11) == VtShadowPopEngine.CardStyle.UserPadBottom)
                   && outPartial.Contains("\x1b[9;1H\x1b[0m\x1b[49m\x1b[38;2;41;29;71m\u2584");

            // 4. Stair-step test: agy shifts "> hi" down from Row 10 -> Row 11 and draws 45 dashes on Row 10 WITHOUT \x1b[K!
            string shiftStair =
                "\x1b[10;1H\x1b[90m" + new string('\u2500', 45) +
                "\x1b[11;1H\x1b[90m> \x1b[94mhi\x1b[0m\x1b[K" +
                "\x1b[13;1HINFO: Hi! \x1b]8;;file:///C:/Work/CLAUDE.md\x07\x1b[34;4mCLAUDE.md\x1b[0m\x1b]8;;\x07 ok.";
            string outShift = eng.ProcessChars(shiftStair.ToCharArray(), shiftStair.Length);
            bool t4 = (eng.GetAppliedStyleForTest(10) == VtShadowPopEngine.CardStyle.UserPadTop)
                   && (eng.GetAppliedStyleForTest(11) == VtShadowPopEngine.CardStyle.UserMessage)
                   && (eng.GetAppliedStyleForTest(12) == VtShadowPopEngine.CardStyle.UserPadBottom)
                   && outShift.Contains("\x1b[10;1H\x1b[0m\x1b[49m\x1b[38;2;41;29;71m\u2584")
                   && (eng.GetAppliedStyleForTest(13) == VtShadowPopEngine.CardStyle.None);

            // 5. Yes/No Confirmation Menu ("Run this command?") + Down Arrow + Dismiss wipe!
            string menuShow =
                "\x1b[18;1HRun this command?" +
                "\x1b[19;1H\x1b[94m> 1. Yes, run command\x1b[0m" +
                "\x1b[20;1H  2. Yes, and always allow" +
                "\x1b[21;1H  3. No, cancel";
            eng.ProcessChars(menuShow.ToCharArray(), menuShow.Length);
            bool t5 = (eng.GetAppliedStyleForTest(18) == VtShadowPopEngine.CardStyle.ConfirmHeader)
                   && (eng.GetAppliedStyleForTest(19) == VtShadowPopEngine.CardStyle.ConfirmSelected)
                   && (eng.GetAppliedStyleForTest(20) == VtShadowPopEngine.CardStyle.ConfirmOption)
                   && (eng.GetAppliedStyleForTest(21) == VtShadowPopEngine.CardStyle.ConfirmOption);

            string menuDown = "\x1b[19;1H\x1b[0m \x1b[20;1H\x1b[94m>";
            eng.ProcessChars(menuDown.ToCharArray(), menuDown.Length);
            bool t6 = (eng.GetAppliedStyleForTest(19) == VtShadowPopEngine.CardStyle.ConfirmOption)
                   && (eng.GetAppliedStyleForTest(20) == VtShadowPopEngine.CardStyle.ConfirmSelected);

            string menuDismiss = "\x1b[18;1H\x1b[32m\u25CF Ran\x1b[0m cmd\x1b[K\x1b[19;1H\x1b[0m\x1b[K\x1b[20;1H\x1b[0m\x1b[K\x1b[21;1H\x1b[0m\x1b[K";
            eng.ProcessChars(menuDismiss.ToCharArray(), menuDismiss.Length);
            bool t7 = (eng.GetAppliedStyleForTest(18) == VtShadowPopEngine.CardStyle.ActivityRow)
                   && (eng.GetAppliedStyleForTest(19) == VtShadowPopEngine.CardStyle.None)
                   && (eng.GetAppliedStyleForTest(20) == VtShadowPopEngine.CardStyle.None);

            // 6. /settings inline rows ("  Verbosity          medium" / "> Voice Mode         auto") must NOT get UserMessage card!
            string settingsRows =
                "\x1b[15;1H  Verbosity                     medium" +
                "\x1b[16;1H> Voice Mode                    auto" +
                "\x1b[17;1H  Voice Mode > Full Duplex      off";
            eng.ProcessChars(settingsRows.ToCharArray(), settingsRows.Length);
            bool t8 = (eng.GetAppliedStyleForTest(16) == VtShadowPopEngine.CardStyle.None);

            // 7. "(Recommended) ..." at front of option moves to "★ Recommended" at end!
            string recMenu =
                "\x1b[22;1HWhich option?\r\n" +
                "\x1b[23;1H\x1b[94m> 1. (Recommended) Keep it clean\x1b[0m\r\n" +
                "\x1b[24;1H  2. Change colors";
            string outRec = eng.ProcessChars(recMenu.ToCharArray(), recMenu.Length);
            bool t9 = outRec.Contains("1. Keep it clean\x1b[1;38;2;255;210;90m  \u2605 Recommended");

            // 8. Parse `agy -p "/usage"` TSV output + idle statusline quota repaint + idempotency + expired reset -> 0%
            string sampleUsage =
                "Gemini Models\tFive Hour Limit Remaining\t57%\t2026-11-25T15:30:00Z\n" +
                "Gemini Models\tWeekly Limit Remaining\t76%\t2026-12-01T23:00:00Z\n" +
                "Claude Models\tFive Hour Limit Remaining\t88%\t2026-11-25T16:00:00Z\n";
            Dictionary<string, QuotaPool> parsedPools = QuotaSync.ParseAgyUsageOutput(sampleUsage);
            bool t10 = parsedPools.ContainsKey("gemini")
                    && parsedPools["gemini"].FiveHour != null
                    && parsedPools["gemini"].FiveHour.UsedPct == 43
                    && parsedPools["gemini"].Weekly != null
                    && parsedPools["gemini"].Weekly.UsedPct == 24
                    && parsedPools.ContainsKey("claude")
                    && parsedPools["claude"].FiveHour.UsedPct == 12;

            string statusLines =
                "\x1b[28;1H\U0001F4C1 00-workspace | (new chat)" +
                "\x1b[29;1H\u2588\u2588\u2588\u2588\u2591\u2591\u2591\u2591\u2591\u2591 40% ctx (415k/1049k) | \u2588\u2588\u2588\u2588\u2588\u2588\u2588\u2588\u2588\u2588 96% 5h | \u2588\u2588\u2591\u2591\u2591\u2591\u2591\u2591\u2591\u2591 24% weekly (resets 153h29m)" +
                "\x1b[30;1Hauto \u00B7 Gemini 4 Carbon \u00B7 high" +
                "\x1b[26;5H";
            eng.ProcessChars(statusLines.ToCharArray(), statusLines.Length);
            DateTime fakeNow = new DateTime(2026, 11, 25, 14, 0, 0, DateTimeKind.Utc);
            string repaint1 = eng.TryBuildStatusQuotaRepaint(parsedPools, fakeNow);
            string repaint2 = eng.TryBuildStatusQuotaRepaint(parsedPools, fakeNow);
            bool t11 = repaint1.Contains("\x1b[29;32H")
                    && repaint1.Contains("43% 5h (resets 1h30m)")
                    && repaint1.Contains("24% weekly")
                    && repaint1.Contains("\x1b[26;5H");
            bool t12 = (repaint2.Length == 0);

            DateTime after5hReset = new DateTime(2026, 11, 25, 15, 31, 0, DateTimeKind.Utc);
            string repaintExpired = eng.TryBuildStatusQuotaRepaint(parsedPools, after5hReset);
            bool t13 = repaintExpired.Contains("0% 5h") && !repaintExpired.Contains("43% 5h");

            // 9. Compact bordered ask_question box (<=8 rows) must NOT be mistaken for typing box -> gets EMERALD GREEN!
            VtShadowPopEngine eng2 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 30);
            string compactQ =
                "\x1b[22;1H" + new string('\u2500', 100) +
                "\x1b[23;1HWhich option?" +
                "\x1b[24;1H" +
                "\x1b[25;1H\x1b[94m> 1. (Recommended) Short choice\x1b[0m" +
                "\x1b[26;1H  2. Talk about \u2605 Recommended mid-sentence without badge" +
                "\x1b[27;1H" + new string('\u2500', 100);
            string outCompact = eng2.ProcessChars(compactQ.ToCharArray(), compactQ.Length);
            bool t14 = (eng2.GetAppliedStyleForTest(23) == VtShadowPopEngine.CardStyle.QuestionHeader)
                    && (eng2.GetAppliedStyleForTest(25) == VtShadowPopEngine.CardStyle.QuestionSelected)
                    && (eng2.GetAppliedStyleForTest(26) == VtShadowPopEngine.CardStyle.QuestionOption)
                    && outCompact.Contains("\x1b[48;2;22;58;44m")
                    && outCompact.Contains("1. Short choice\x1b[1;38;2;255;210;90m  \u2605 Recommended");
            // Mid-sentence mention in option 2 must NOT get a trailing gold star badge!
            bool t15 = !outCompact.Contains("mid-sentence without badge\x1b[1;38;2;255;210;90m  \u2605 Recommended");

            // 10. Long single-line "(Recommended)" option (> maxWidth - 15) keeps gold "★ Recommended" at front!
            VtShadowPopEngine eng3 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 50, 20);
            string longQ =
                "\x1b[5;1HLong question?" +
                "\x1b[6;1H\x1b[94m> 1. (Recommended) A very long option text line!!!\x1b[0m" +
                "\x1b[7;1H  2. Short second option";
            string outLong = eng3.ProcessChars(longQ.ToCharArray(), longQ.Length);
            bool t16 = (eng3.GetAppliedStyleForTest(6) == VtShadowPopEngine.CardStyle.QuestionSelected)
                    && outLong.Contains("1. \x1b[1;38;2;255;210;90m\u2605 Recommended ");

            // 11. Multi-question Q1 + Q2 stacked with blank spacer lines: BOTH get emerald green styling, neither turns purple!
            VtShadowPopEngine eng4 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 30);
            string multiQ =
                "\x1b[5;1HFirst question?" +
                "\x1b[6;1H\x1b[94m> 1. (Recommended) Alpha\x1b[0m" +
                "\x1b[7;1H  2. Beta" +
                "\x1b[9;1HSecond question?" +
                "\x1b[10;1H  1. (Recommended \u2014 uncertain) Gamma" +
                "\x1b[11;1H  2. Delta";
            string outMulti = eng4.ProcessChars(multiQ.ToCharArray(), multiQ.Length);
            bool t17 = (eng4.GetAppliedStyleForTest(5) == VtShadowPopEngine.CardStyle.QuestionHeader)
                    && (eng4.GetAppliedStyleForTest(6) == VtShadowPopEngine.CardStyle.QuestionSelected)
                    && (eng4.GetAppliedStyleForTest(9) == VtShadowPopEngine.CardStyle.QuestionHeader)
                    && (eng4.GetAppliedStyleForTest(10) == VtShadowPopEngine.CardStyle.QuestionOption)
                    && (eng4.GetAppliedStyleForTest(11) == VtShadowPopEngine.CardStyle.QuestionOption)
                    && outMulti.Contains("1. Gamma\x1b[1;38;2;255;210;90m  \u2605 Recommended \u2014 uncertain");

            // 12. Numbered choice with blank spacer below must NEVER turn purple UserMessage!
            VtShadowPopEngine eng5 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 30);
            string spacedQ =
                "\x1b[10;1H\x1b[94m> 1. (Recommended) First choice\x1b[0m" +
                "\x1b[12;1H  2. Second choice";
            eng5.ProcessChars(spacedQ.ToCharArray(), spacedQ.Length);
            bool t18 = (eng5.GetAppliedStyleForTest(10) == VtShadowPopEngine.CardStyle.QuestionSelected)
                    && (eng5.GetAppliedStyleForTest(12) == VtShadowPopEngine.CardStyle.QuestionOption);

            // 13. Wrapped 2-line option keeps gold "★ Recommended" cleanly at front even with spare space on line 1!
            VtShadowPopEngine eng6 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 80, 20);
            string wrappedQ =
                "\x1b[5;1HWrapped question?" +
                "\x1b[6;1H\x1b[94m> 1. (Recommended) Fix all four bugs in the ConPTY\x1b[0m" +
                "\x1b[7;1H     wrapper and publish the new binary" +
                "\x1b[8;1H  2. Skip it for now";
            string outWrapped = eng6.ProcessChars(wrappedQ.ToCharArray(), wrappedQ.Length);
            bool t19 = (eng6.GetAppliedStyleForTest(6) == VtShadowPopEngine.CardStyle.QuestionSelected)
                    && (eng6.GetAppliedStyleForTest(7) == VtShadowPopEngine.CardStyle.QuestionSelected)
                    && outWrapped.Contains("1. \x1b[1;38;2;255;210;90m\u2605 Recommended ")
                    && !outWrapped.Contains("ConPTY\x1b[1;38;2;255;210;90m  \u2605 Recommended");

            // 14. Compact bordered Q box with a horizontal divider right above it must NOT set liveInputTopBorderRow above Q!
            VtShadowPopEngine eng7 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 30);
            string dividerAboveQ =
                "\x1b[18;1H" + new string('\u2500', 100) +
                "\x1b[20;1HPrevious turn note" +
                "\x1b[22;1H" + new string('\u2500', 100) +
                "\x1b[23;1HSecond question?" +
                "\x1b[24;1H\x1b[94m> 1. (Recommended) Green even with divider above\x1b[0m" +
                "\x1b[25;1H  2. Other choice" +
                "\x1b[26;1H" + new string('\u2500', 100);
            eng7.ProcessChars(dividerAboveQ.ToCharArray(), dividerAboveQ.Length);
            bool t20 = (eng7.GetAppliedStyleForTest(23) == VtShadowPopEngine.CardStyle.QuestionHeader)
                    && (eng7.GetAppliedStyleForTest(24) == VtShadowPopEngine.CardStyle.QuestionSelected)
                    && (eng7.GetAppliedStyleForTest(25) == VtShadowPopEngine.CardStyle.QuestionOption);

            // 15. Sent purple answer moves leading "(Recommended)" to gold "★ Recommended" at end; normal chat ending in "(Recommended)" stays untouched!
            VtShadowPopEngine eng8 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 30);
            string sentAnswers =
                "\x1b[5;1H\x1b[90m" + new string('\u2500', 45) +
                "\x1b[6;1H\x1b[90m> \x1b[94m(Recommended) Emerald green for questionnaires\x1b[0m" +
                "\x1b[9;1H\x1b[90m" + new string('\u2500', 45) +
                "\x1b[10;1H\x1b[90m> \x1b[94mwhy did you say (Recommended)\x1b[0m";
            string outSent = eng8.ProcessChars(sentAnswers.ToCharArray(), sentAnswers.Length);
            bool t21 = (eng8.GetAppliedStyleForTest(6) == VtShadowPopEngine.CardStyle.UserMessage)
                    && (eng8.GetAppliedStyleForTest(10) == VtShadowPopEngine.CardStyle.UserMessage)
                    && outSent.Contains("Emerald green for questionnaires\x1b[1;38;2;255;210;90m  \u2605 Recommended")
                    && !outSent.Contains("why did you say\x1b[1;38;2;255;210;90m  \u2605 Recommended");

            // 16. Multi-select checkbox questionnaire gets emerald green Question* style + gold star!
            VtShadowPopEngine eng9 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 30);
            string multiSelQ =
                "\x1b[8;1HPick extras?" +
                "\x1b[9;1H\x1b[94m> [ ] (Recommended) Publish binary\x1b[0m" +
                "\x1b[10;1H  [x] Update README";
            string outMultiSel = eng9.ProcessChars(multiSelQ.ToCharArray(), multiSelQ.Length);
            bool t22 = (eng9.GetAppliedStyleForTest(8) == VtShadowPopEngine.CardStyle.QuestionHeader)
                    && (eng9.GetAppliedStyleForTest(9) == VtShadowPopEngine.CardStyle.QuestionSelected)
                    && (eng9.GetAppliedStyleForTest(10) == VtShadowPopEngine.CardStyle.QuestionOption)
                    && outMultiSel.Contains("[ ] Publish binary\x1b[1;38;2;255;210;90m  \u2605 Recommended");

            // 17. Pasted multi-line user message (col-0 lines + extra indent + blank line + short line) stays full purple with zero clipped chars!
            VtShadowPopEngine eng10 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 30);
            string pastedMsg =
                "\x1b[4;1H\x1b[90m" + new string('\u2500', 45) +
                "\x1b[5;1H\x1b[90m> \x1b[94mFirst pasted line\x1b[0m" +
                "\x1b[6;1H\x1b[94mSecond line at col 0\x1b[0m" +
                "\x1b[7;1H\x1b[94m    - indented bullet\x1b[0m" +
                "\x1b[8;1H" +
                "\x1b[9;1H\x1b[94mok\x1b[0m" +
                "\x1b[11;1HNormal AI reply";
            string outPasted = eng10.ProcessChars(pastedMsg.ToCharArray(), pastedMsg.Length);
            bool t23 = (eng10.GetAppliedStyleForTest(4) == VtShadowPopEngine.CardStyle.UserPadTop)
                    && (eng10.GetAppliedStyleForTest(5) == VtShadowPopEngine.CardStyle.UserMessage)
                    && (eng10.GetAppliedStyleForTest(6) == VtShadowPopEngine.CardStyle.UserMessage)
                    && (eng10.GetAppliedStyleForTest(7) == VtShadowPopEngine.CardStyle.UserMessage)
                    && (eng10.GetAppliedStyleForTest(8) == VtShadowPopEngine.CardStyle.UserMessage)
                    && (eng10.GetAppliedStyleForTest(9) == VtShadowPopEngine.CardStyle.UserMessage)
                    && (eng10.GetAppliedStyleForTest(10) == VtShadowPopEngine.CardStyle.UserPadBottom)
                    && (eng10.GetAppliedStyleForTest(11) == VtShadowPopEngine.CardStyle.None)
                    && outPasted.Contains("Second line at col 0")
                    && outPasted.Contains("  - indented bullet");

            // 18. When AI activity later appears on a UserPadBottom row, it cleanly replaces the pad with ActivityRow!
            string aiWritesOnPad = "\x1b[10;1H\u25B8 Thought for 2s";
            string outAiRestore = eng10.ProcessChars(aiWritesOnPad.ToCharArray(), aiWritesOnPad.Length);
            bool t24 = (eng10.GetAppliedStyleForTest(10) == VtShadowPopEngine.CardStyle.ActivityRow)
                    && outAiRestore.Contains("Thought for 2s");

            // 19. Bulk `--conversation` replay burst paints old user messages purple BEFORE they scroll off row 1 into scrollback!
            VtShadowPopEngine eng11 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 12);
            StringBuilder replayBurst = new StringBuilder();
            replayBurst.Append("\x1b[2;1H\x1b[90m").Append('\u2500', 45).Append("\x1b[0m\r\n");
            replayBurst.Append("\x1b[90m> \x1b[94mOld replayed user prompt\x1b[0m\r\n\r\n");
            for (int line = 1; line <= 20; line++)
                replayBurst.Append("Replayed AI line ").Append(line).Append("\r\n");
            string replayStr = replayBurst.ToString();
            string outReplay = eng11.ProcessChars(replayStr.ToCharArray(), replayStr.Length);
            bool t25 = outReplay.Contains("\x1b[48;2;41;29;71m\x1b[38;2;187;154;247m\u258E \x1b[38;2;243;238;255mOld replayed user prompt")
                    && outReplay.Contains("\x1b[38;2;41;29;71m\u2584");

            // 20. Multi-turn `[C]` replay WITHOUT brightBlue (94m) and WITHOUT bottom input box yet:
            //     indented line 2+ AND full-width soft-wrapped line 2 across 3 turns all paint purple before scrollback!
            VtShadowPopEngine eng12 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 40, 10);
            StringBuilder multiReplay = new StringBuilder();
            multiReplay.Append("\x1b[1;1H> Turn one first line\r\n  turn one second line\r\n\r\n");
            for (int line = 1; line <= 8; line++) multiReplay.Append("AI reply one line ").Append(line).Append("\r\n");
            multiReplay.Append("\r\n> Turn two exact width wrap 1234567890\r\nwrapped col-zero continuation\r\n\r\n");
            for (int line = 1; line <= 8; line++) multiReplay.Append("AI reply two line ").Append(line).Append("\r\n");
            multiReplay.Append("\r\n> Turn three final replayed message\r\n  turn three line two\r\n\r\n");
            string mrStr = multiReplay.ToString();
            string outMr = eng12.ProcessChars(mrStr.ToCharArray(), mrStr.Length);
            bool t26 = outMr.Contains("\u258E \x1b[38;2;243;238;255mTurn one first line")
                    && outMr.Contains("\u258E \x1b[38;2;243;238;255mturn one second line")
                    && outMr.Contains("\u258E \x1b[38;2;243;238;255mTurn two exact width wrap 1234567890")
                    && outMr.Contains("\u258E \x1b[38;2;243;238;255mwrapped col-zero continuation")
                    && outMr.Contains("\u258E \x1b[38;2;243;238;255mTurn three final replayed message")
                    && outMr.Contains("\u258E \x1b[38;2;243;238;255mturn three line two");

            // 21. Chunk split at exact _cols boundary (_pendingWrap=true) must NOT emit premature CUP repaint mid-wrap!
            VtShadowPopEngine eng13 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 40, 10);
            string exactChunk1 = "\x1b[2;1H> " + new string('A', 38); // exactly 40 cols -> _pendingWrap = true!
            string outChunk1 = eng13.ProcessChars(exactChunk1.ToCharArray(), exactChunk1.Length);
            string exactChunk2 = "BB\r\n\r\nAI answer";
            string outChunk2 = eng13.ProcessChars(exactChunk2.ToCharArray(), exactChunk2.Length);
            bool t27 = !outChunk1.Contains("\x1b[2;40H")
                    && (eng13.GetAppliedStyleForTest(2) == VtShadowPopEngine.CardStyle.UserMessage)
                    && (eng13.GetAppliedStyleForTest(3) == VtShadowPopEngine.CardStyle.UserMessage)
                    && (eng13.GetAppliedStyleForTest(4) == VtShadowPopEngine.CardStyle.UserPadBottom)
                    && (eng13.GetAppliedStyleForTest(5) == VtShadowPopEngine.CardStyle.None)
                    && outChunk2.Contains("\u258E \x1b[38;2;243;238;255mBB");

            // 22. Auto-wrap scroll on bottom row flushes row 1 purple BEFORE scrolling off AND emits \r\n to stay synced!
            VtShadowPopEngine eng14 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 40, 10);
            StringBuilder wrapScroll = new StringBuilder();
            wrapScroll.Append("\x1b[1;1H> Top turn before wrap scroll\r\n");
            for (int r = 2; r <= 9; r++) wrapScroll.Append("Spacer row ").Append(r).Append("\r\n");
            wrapScroll.Append(new string('X', 40)).Append("Y"); // 40th col sets pendingWrap, 'Y' triggers bottom-row wrap-scroll!
            string wsStr = wrapScroll.ToString();
            string outWs = eng14.ProcessChars(wsStr.ToCharArray(), wsStr.Length);
            bool t28 = outWs.Contains("\u258E \x1b[38;2;243;238;255mTop turn before wrap scroll")
                    && outWs.Contains("\r\nY");

            // 23. CSI Scroll-Up (\x1b[1S) flushes row 1 purple BEFORE scrolling it into scrollback!
            VtShadowPopEngine eng15 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 40, 10);
            string csiScroll = "\x1b[1;1H> CSI scroll turn\x1b[10;1H\x1b[1S";
            string outCsiScroll = eng15.ProcessChars(csiScroll.ToCharArray(), csiScroll.Length);
            int idxPaint = outCsiScroll.IndexOf("\u258E \x1b[38;2;243;238;255mCSI scroll turn", StringComparison.Ordinal);
            int idxSu = outCsiScroll.IndexOf("\x1b[1S", StringComparison.Ordinal);
            bool t29 = idxPaint >= 0 && idxSu > idxPaint;

            // 24. A 2-space-indented plain AI reply directly after a blank line below a user prompt (with NO Thought line)
            //     MUST NOT be swallowed into the purple user card!
            VtShadowPopEngine eng16 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 14);
            string indentedAiReply =
                "\x1b[2;1H> topx is used alot\r\n" +
                "\r\n" +
                "  Right \u2014 topx/SKILL.md is already workspace-wide.\r\n" +
                "\r\n" +
                "  Nothing to change there!\r\n";
            eng16.ProcessChars(indentedAiReply.ToCharArray(), indentedAiReply.Length);
            bool t30 = (eng16.GetAppliedStyleForTest(1) == VtShadowPopEngine.CardStyle.UserPadTop)
                    && (eng16.GetAppliedStyleForTest(2) == VtShadowPopEngine.CardStyle.UserMessage)
                    && (eng16.GetAppliedStyleForTest(3) == VtShadowPopEngine.CardStyle.UserPadBottom)
                    && (eng16.GetAppliedStyleForTest(4) == VtShadowPopEngine.CardStyle.None)
                    && (eng16.GetAppliedStyleForTest(6) == VtShadowPopEngine.CardStyle.None);

            // 25. Unified Q+A card: "? Question" directly above purple answer gets darker-plum header + top half-pad above it!
            VtShadowPopEngine eng17 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 14);
            string qaCard =
                "\x1b[3;1H? How do you want to tackle these upgrades?\r\n" +
                "> (Recommended) Upgrade all 3 now (workin.md + process-chat + end-of-chat-prompt.md)\r\n" +
                "  root cleanup after\r\n" +
                "\r\n" +
                "\u25B8 Thought for 6s\r\n";
            string outQa = eng17.ProcessChars(qaCard.ToCharArray(), qaCard.Length);
            bool t31 = (eng17.GetAppliedStyleForTest(2) == VtShadowPopEngine.CardStyle.UserQuestionPadTop)
                    && (eng17.GetAppliedStyleForTest(3) == VtShadowPopEngine.CardStyle.UserQuestionHeader)
                    && (eng17.GetAppliedStyleForTest(4) == VtShadowPopEngine.CardStyle.UserMessage)
                    && (eng17.GetAppliedStyleForTest(5) == VtShadowPopEngine.CardStyle.UserMessage)
                    && (eng17.GetAppliedStyleForTest(6) == VtShadowPopEngine.CardStyle.UserPadBottom)
                    && (eng17.GetAppliedStyleForTest(7) == VtShadowPopEngine.CardStyle.ActivityRow)
                    && outQa.Contains("\x1b[38;2;16;38;31m\u2584")
                    && outQa.Contains("\x1b[48;2;16;38;31m\x1b[38;2;52;211;153m\u258E \x1b[1;38;2;255;196;92m?\x1b[22m\x1b[38;2;184;238;214m How do you want to tackle these upgrades?");

            // 26. Numbered list inside an AI reply ABOVE a bordered questionnaire box MUST NOT turn emerald green!
            VtShadowPopEngine eng18 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 20);
            string aiListAboveQ =
                "\x1b[2;1H  Why NOT now?" +
                "\x1b[3;1H  1. Fragile surface = support drag" +
                "\x1b[4;1H  2. Sprint discipline (0 new builds)" +
                "\x1b[6;1H  Want me to log this cleanly?" +
                "\x1b[8;1H" + new string('\u2500', 100) +
                "\x1b[9;1HShould I record this parked idea?" +
                "\x1b[10;1H\x1b[94m> 1. (Recommended) Yes, log it\x1b[0m" +
                "\x1b[11;1H  2. No need yet" +
                "\x1b[12;1H" + new string('\u2500', 100);
            eng18.ProcessChars(aiListAboveQ.ToCharArray(), aiListAboveQ.Length);
            bool t32 = (eng18.GetAppliedStyleForTest(2) == VtShadowPopEngine.CardStyle.None)
                    && (eng18.GetAppliedStyleForTest(3) == VtShadowPopEngine.CardStyle.None)
                    && (eng18.GetAppliedStyleForTest(4) == VtShadowPopEngine.CardStyle.None)
                    && (eng18.GetAppliedStyleForTest(9) == VtShadowPopEngine.CardStyle.QuestionHeader)
                    && (eng18.GetAppliedStyleForTest(10) == VtShadowPopEngine.CardStyle.QuestionSelected)
                    && (eng18.GetAppliedStyleForTest(11) == VtShadowPopEngine.CardStyle.QuestionOption);

            // 27. White AI bullet directly below user prompt containing ONE inline brightBlue code word MUST NOT turn purple!
            VtShadowPopEngine eng19 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 14);
            string aiBulletWithCode =
                "\x1b[2;1H> why did it happen\r\n" +
                "  \u2022 Blank lines now ONLY bridge when \x1b[94mbrightBlue\x1b[0m is set\r\n";
            eng19.ProcessChars(aiBulletWithCode.ToCharArray(), aiBulletWithCode.Length);
            bool t33 = (eng19.GetAppliedStyleForTest(2) == VtShadowPopEngine.CardStyle.UserMessage)
                    && (eng19.GetAppliedStyleForTest(3) == VtShadowPopEngine.CardStyle.None);

            // 28. Synchronized Output (\x1b[?2026h ... \x1b[?2026l) defers overlay repaint until the frame ends!
            VtShadowPopEngine eng20 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 14);
            string syncPart1 = "\x1b[?2026h\x1b[3;1H> mid sync frame";
            string outSync1 = eng20.ProcessChars(syncPart1.ToCharArray(), syncPart1.Length);
            string syncPart2 = "\x1b[?2026l";
            string outSync2 = eng20.ProcessChars(syncPart2.ToCharArray(), syncPart2.Length);
            bool t34 = !outSync1.Contains("\x1b[48;2;41;29;71m")
                    && outSync2.Contains("\x1b[48;2;41;29;71m")
                    && (eng20.GetAppliedStyleForTest(3) == VtShadowPopEngine.CardStyle.UserMessage);

            // 29. Thought / tool-activity rows get subtle cool-grey background while preserving green/amber dot SGR!
            VtShadowPopEngine eng21 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 100, 16);
            string actSample =
                "\x1b[2;1H\x1b[2m\u25CB Thought for 16.9s (Evaluation against the release criteria shows exact alignment)\x1b[0m\r\n" +
                " \x1b[32m\u25CF\x1b[0m Messaged 1 subagent\r\n" +
                " \x1b[33m\u25CF\x1b[0m Edited 1 file (substack-post-production-CHANGELOG.txt) \x1b[2m(ctrl+o to expand)\x1b[0m\r\n" +
                " \x1b[2m\u25B8 Thought for 13s, 272 tokens\x1b[0m\r\n" +
                "\r\n" +
                "  Normal AI answer paragraph stays plain.\r\n" +
                "  \u2022 Normal AI bullet stays plain.\r\n";
            string outAct = eng21.ProcessChars(actSample.ToCharArray(), actSample.Length);
            bool t35 = (eng21.GetAppliedStyleForTest(2) == VtShadowPopEngine.CardStyle.ActivityRow)
                    && (eng21.GetAppliedStyleForTest(3) == VtShadowPopEngine.CardStyle.ActivityRow)
                    && (eng21.GetAppliedStyleForTest(4) == VtShadowPopEngine.CardStyle.ActivityRow)
                    && (eng21.GetAppliedStyleForTest(5) == VtShadowPopEngine.CardStyle.ActivityRow)
                    && (eng21.GetAppliedStyleForTest(7) == VtShadowPopEngine.CardStyle.None)
                    && (eng21.GetAppliedStyleForTest(8) == VtShadowPopEngine.CardStyle.None)
                    && outAct.Contains("\x1b[48;2;38;41;50m")
                    && outAct.Contains("\x1b[32m\x1b[48;2;38;41;50m\u25CF")
                    && outAct.Contains("\x1b[33m\x1b[48;2;38;41;50m\u25CF");

            // 30. Soft-wrapped tool line + tree sub-line ("  └ ...") join ActivityRow; standalone notice banner stays None!
            VtShadowPopEngine eng22 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 60, 14);
            string actWrap =
                "\x1b[2;1H \u25CF Ran (python very-long-command-name-that-fills-almost-ok)\r\n" +
                "   continued-arg-on-line-two\r\n" +
                "  \u2514 exited 0\r\n" +
                "\r\n" +
                " \u280B Thinking...\r\n" +
                "\r\n" +
                " \u2502 Gemini 4 Carbon now available!\r\n";
            eng22.ProcessChars(actWrap.ToCharArray(), actWrap.Length);
            bool t36 = (eng22.GetAppliedStyleForTest(2) == VtShadowPopEngine.CardStyle.ActivityRow)
                    && (eng22.GetAppliedStyleForTest(3) == VtShadowPopEngine.CardStyle.ActivityRow)
                    && (eng22.GetAppliedStyleForTest(4) == VtShadowPopEngine.CardStyle.ActivityRow)
                    && (eng22.GetAppliedStyleForTest(6) == VtShadowPopEngine.CardStyle.ActivityRow)
                    && (eng22.GetAppliedStyleForTest(8) == VtShadowPopEngine.CardStyle.None);

            // 31. Bare "Thought for 16.9s (...)" without icon also matches, while live input box stays clean
            VtShadowPopEngine eng23 = new VtShadowPopEngine("41;29;71", "243;238;255", "187;154;247", 80, 12);
            string actBare =
                "\x1b[2;1HThought for 16.9s (Checking calendar dates...)\r\n" +
                "\x1b[9;1H" + new string('\u2500', 80) +
                "\x1b[10;1H> \u25CF typing inside input box" +
                "\x1b[11;1H" + new string('\u2500', 80);
            eng23.ProcessChars(actBare.ToCharArray(), actBare.Length);
            bool t37 = (eng23.GetAppliedStyleForTest(2) == VtShadowPopEngine.CardStyle.ActivityRow)
                    && (eng23.GetAppliedStyleForTest(10) == VtShadowPopEngine.CardStyle.None);

            Console.WriteLine("t1  (live input box untouched):       " + t1);
            Console.WriteLine("t2  (0.0s instant pop before 94m):    " + t2);
            Console.WriteLine("t3  (partial col-3 + half-pad top/b): " + t3);
            Console.WriteLine("t4  (zero stair-step on row shift):   " + t4);
            Console.WriteLine("t5  (Yes/No permission = gold card):  " + t5);
            Console.WriteLine("t6  (Yes/No arrow-down selection):    " + t6);
            Console.WriteLine("t7  (Yes/No clean wipe on dismiss):   " + t7);
            Console.WriteLine("t8  (/settings menu untouched):       " + t8);
            Console.WriteLine("t9  (\u2605 Recommended moved to end):     " + t9);
            Console.WriteLine("t10 (parse agy /usage TSV pools):     " + t10);
            Console.WriteLine("t11 (idle 5h/weekly status repaint):  " + t11);
            Console.WriteLine("t12 (idempotent zero-flicker check):  " + t12);
            Console.WriteLine("t13 (expired reset -> 0% 5h flip):    " + t13);
            Console.WriteLine("t14 (compact bordered Q = green):     " + t14);
            Console.WriteLine("t15 (mid-sentence mention ignored):   " + t15);
            Console.WriteLine("t16 (long option keeps gold front):   " + t16);
            Console.WriteLine("t17 (multi-Q Q1+Q2 green + uncert):   " + t17);
            Console.WriteLine("t18 (blank-spaced Q never purple):    " + t18);
            Console.WriteLine("t19 (wrapped 2-line Q gold front):    " + t19);
            Console.WriteLine("t20 (divider above Q stays green):    " + t20);
            Console.WriteLine("t21 (sent purple moves Rec to end):   " + t21);
            Console.WriteLine("t22 (multi-select checkbox = green):  " + t22);
            Console.WriteLine("t23 (pasted multi-line + half-pads):  " + t23);
            Console.WriteLine("t24 (AI text cleanly clears pad row): " + t24);
            Console.WriteLine("t25 (bulk replay paints before scrl): " + t25);
            Console.WriteLine("t26 (multi-turn [C] replay no-94m):   " + t26);
            Console.WriteLine("t27 (exact-col chunk split no desync):" + t27);
            Console.WriteLine("t28 (bottom wrap-scroll flushes r1):  " + t28);
            Console.WriteLine("t29 (CSI 1S scroll flushes before S): " + t29);
            Console.WriteLine("t30 (2-space AI reply never purple):  " + t30);
            Console.WriteLine("t31 (unified Q+A green header + pad): " + t31);
            Console.WriteLine("t32 (AI numbered list above Q clean): " + t32);
            Console.WriteLine("t33 (AI bullet w/ 1 code word clean): " + t33);
            Console.WriteLine("t34 (DEC 2026 sync update deferred):  " + t34);
            Console.WriteLine("t35 (thought/tool grey band + dots):  " + t35);
            Console.WriteLine("t36 (wrap + tree + spinner, banner ok):" + t36);
            Console.WriteLine("t37 (bare Thought + input box safe):  " + t37);

            return (t1 && t2 && t3 && t4 && t5 && t6 && t7 && t8 && t9 && t10 && t11 && t12 && t13 && t14 && t15 && t16 && t17 && t18 && t19 && t20 && t21 && t22 && t23 && t24 && t25 && t26 && t27 && t28 && t29 && t30 && t31 && t32 && t33 && t34 && t35 && t36 && t37) ? 0 : 2;
        }

        public static int Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--self-test")
            {
                return RunSelfTest();
            }

            if (args.Length >= 1 && args[0] == "--sync-quota")
            {
                string hintExe = args.Length >= 2 ? args[1] : null;
                string exe = QuotaSync.ResolveAgyExecutable(hintExe);
                if (string.IsNullOrEmpty(exe)) return 1;
                string raw = QuotaSync.RunSilentAgyUsage(exe);
                Dictionary<string, QuotaPool> pools = QuotaSync.ParseAgyUsageOutput(raw);
                if (pools.Count == 0) return 2;
                string cachePath = QuotaSync.GetCachePath();
                DateTime prevUpdated;
                string prevSig;
                QuotaSync.LoadCacheFile(cachePath, out prevUpdated, out prevSig);
                QuotaSync.SaveCacheFile(cachePath, DateTime.UtcNow, prevSig, pools);
                Console.WriteLine("SYNCED_POOLS=" + pools.Count + " PATH=" + cachePath);
                return 0;
            }

            if (args.Length == 0)
            {
                Console.Error.WriteLine("Usage: agy-conpty-pop.exe <executable> [args...]");
                return 1;
            }

            NativeMethods.SetConsoleCP(65001);
            NativeMethods.SetConsoleOutputCP(65001);
            try { Console.TreatControlCAsInput = true; } catch { }

            IntPtr hStdin = NativeMethods.GetStdHandle(NativeMethods.STD_INPUT_HANDLE);
            IntPtr hStdout = NativeMethods.GetStdHandle(NativeMethods.STD_OUTPUT_HANDLE);

            uint origInMode = 0, origOutMode = 0;
            bool hasInMode = NativeMethods.GetConsoleMode(hStdin, out origInMode);
            bool hasOutMode = NativeMethods.GetConsoleMode(hStdout, out origOutMode);

            if (hasInMode)
            {
                uint rawIn = NativeMethods.ENABLE_VIRTUAL_TERMINAL_INPUT | NativeMethods.ENABLE_EXTENDED_FLAGS;
                NativeMethods.SetConsoleMode(hStdin, rawIn);
            }
            if (hasOutMode)
            {
                uint vtOut = origOutMode | NativeMethods.ENABLE_PROCESSED_OUTPUT | NativeMethods.ENABLE_VIRTUAL_TERMINAL_PROCESSING;
                NativeMethods.SetConsoleMode(hStdout, vtOut);
            }

            short cols = 120, rows = 36;
            NativeMethods.CONSOLE_SCREEN_BUFFER_INFO csbi;
            if (NativeMethods.GetConsoleScreenBufferInfo(hStdout, out csbi))
            {
                cols = (short)Math.Max(20, csbi.srWindow.Right - csbi.srWindow.Left + 1);
                rows = (short)Math.Max(10, csbi.srWindow.Bottom - infoHeight(csbi));
            }

            string bgRgb = Environment.GetEnvironmentVariable("AGY_POP_BG");
            if (string.IsNullOrEmpty(bgRgb)) bgRgb = "41;29;71";
            string fgRgb = Environment.GetEnvironmentVariable("AGY_POP_FG");
            if (string.IsNullOrEmpty(fgRgb)) fgRgb = "243;238;255";
            string barRgb = Environment.GetEnvironmentVariable("AGY_POP_BAR");
            if (string.IsNullOrEmpty(barRgb)) barRgb = "187;154;247";

            VtShadowPopEngine engine = new VtShadowPopEngine(bgRgb, fgRgb, barRgb, cols, rows);

            NativeMethods.SECURITY_ATTRIBUTES sa = new NativeMethods.SECURITY_ATTRIBUTES();
            sa.nLength = Marshal.SizeOf(typeof(NativeMethods.SECURITY_ATTRIBUTES));
            sa.bInheritHandle = true;

            IntPtr inRead, inWrite, outRead, outWrite;
            if (!NativeMethods.CreatePipe(out inRead, out inWrite, ref sa, 0) ||
                !NativeMethods.CreatePipe(out outRead, out outWrite, ref sa, 0))
            {
                Console.Error.WriteLine("Failed to create ConPTY pipes.");
                return 1;
            }

            IntPtr hPC;
            int hr = NativeMethods.CreatePseudoConsole(new NativeMethods.COORD(cols, rows), inRead, outWrite, 0, out hPC);
            NativeMethods.CloseHandle(inRead);
            NativeMethods.CloseHandle(outWrite);
            if (hr != 0)
            {
                Console.Error.WriteLine("CreatePseudoConsole failed: 0x" + hr.ToString("X8"));
                return 1;
            }

            IntPtr attrSize = IntPtr.Zero;
            NativeMethods.InitializeProcThreadAttributeList(IntPtr.Zero, 1, 0, ref attrSize);
            IntPtr attrList = Marshal.AllocHGlobal(attrSize);

            NativeMethods.PROCESS_INFORMATION pi = new NativeMethods.PROCESS_INFORMATION();
            bool childStarted = false;
            uint exitCode = 0;

            try
            {
                if (!NativeMethods.InitializeProcThreadAttributeList(attrList, 1, 0, ref attrSize) ||
                    !NativeMethods.UpdateProcThreadAttribute(
                        attrList, 0, NativeMethods.PROC_THREAD_ATTRIBUTE_PSEUDOCONSOLE,
                        hPC, new IntPtr(IntPtr.Size), IntPtr.Zero, IntPtr.Zero))
                {
                    Console.Error.WriteLine("Failed to initialize ConPTY startup attributes.");
                    return 1;
                }

                StringBuilder cmdLine = new StringBuilder();
                for (int i = 0; i < args.Length; i++)
                {
                    if (i > 0) cmdLine.Append(' ');
                    cmdLine.Append(QuoteArg(args[i]));
                }

                NativeMethods.STARTUPINFOEX si = new NativeMethods.STARTUPINFOEX();
                si.StartupInfo.cb = Marshal.SizeOf(typeof(NativeMethods.STARTUPINFOEX));
                si.StartupInfo.dwFlags = NativeMethods.STARTF_USESTDHANDLES;
                si.lpAttributeList = attrList;

                childStarted = NativeMethods.CreateProcessW(
                    null, cmdLine, IntPtr.Zero, IntPtr.Zero, false,
                    NativeMethods.EXTENDED_STARTUPINFO_PRESENT,
                    IntPtr.Zero, null, ref si, out pi);

                if (!childStarted)
                {
                    Console.Error.WriteLine("Failed to launch agy: error " + Marshal.GetLastWin32Error());
                    return 1;
                }

                volatile_running = true;
                object stdoutLock = new object();
                long lastIoTicks = DateTime.UtcNow.Ticks;

                Thread outThread = new Thread(delegate ()
                {
                    byte[] readBuf = new byte[16384];
                    char[] charBuf = new char[16384];
                    Decoder utf8Decoder = Encoding.UTF8.GetDecoder();
                    uint bytesRead;
                    while (NativeMethods.ReadFile(outRead, readBuf, (uint)readBuf.Length, out bytesRead, IntPtr.Zero) && bytesRead > 0)
                    {
                        Interlocked.Exchange(ref lastIoTicks, DateTime.UtcNow.Ticks);
                        int charCount = utf8Decoder.GetChars(readBuf, 0, (int)bytesRead, charBuf, 0, false);
                        if (charCount > 0)
                        {
                            lock (stdoutLock)
                            {
                                string transformed = engine.ProcessChars(charBuf, charCount);
                                if (transformed.Length > 0)
                                {
                                    byte[] outBytes = Encoding.UTF8.GetBytes(transformed);
                                    uint written;
                                    NativeMethods.WriteFile(hStdout, outBytes, (uint)outBytes.Length, out written, IntPtr.Zero);
                                }
                            }
                        }
                    }
                });
                outThread.IsBackground = true;
                outThread.Start();

                Thread inThread = new Thread(delegate ()
                {
                    byte[] inBuf = new byte[4096];
                    uint bytesRead;
                    while (volatile_running && NativeMethods.ReadFile(hStdin, inBuf, (uint)inBuf.Length, out bytesRead, IntPtr.Zero) && bytesRead > 0)
                    {
                        Interlocked.Exchange(ref lastIoTicks, DateTime.UtcNow.Ticks);
                        uint written;
                        if (!NativeMethods.WriteFile(inWrite, inBuf, bytesRead, out written, IntPtr.Zero))
                            break;
                    }
                });
                inThread.IsBackground = true;
                inThread.Start();

                string agyExeForQuota = QuotaSync.ResolveAgyExecutable(args[0]);
                Thread quotaThread = new Thread(delegate ()
                {
                    int pollIntervalSecs = 900; // Default: every 15 minutes while idle
                    string envPoll = Environment.GetEnvironmentVariable("AGY_QUOTA_POLL_SECS");
                    int parsedPoll;
                    if (!string.IsNullOrEmpty(envPoll) && int.TryParse(envPoll, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedPoll) && parsedPoll >= 30)
                    {
                        pollIntervalSecs = parsedPoll;
                    }

                    string cachePath = QuotaSync.GetCachePath();
                    string lockPath = QuotaSync.GetPollLockPath();
                    DateTime lastDiskMtimeUtc = DateTime.MinValue;
                    DateTime cachedUpdatedUtc = DateTime.MinValue;
                    string cachedAgySig = "";
                    Dictionary<string, QuotaPool> cachedPools = new Dictionary<string, QuotaPool>(StringComparer.OrdinalIgnoreCase);
                    DateTime lastLocalAttemptUtc = DateTime.MinValue;
                    DateTime sessionStartedUtc = DateTime.UtcNow;

                    while (volatile_running)
                    {
                        Thread.Sleep(5000);
                        if (!volatile_running) break;

                        DateTime nowUtc = DateTime.UtcNow;
                        DateTime lastIoUtc = new DateTime(Interlocked.Read(ref lastIoTicks), DateTimeKind.Utc);
                        if ((nowUtc - lastIoUtc).TotalSeconds < 2.5)
                            continue;

                        try
                        {
                            if (File.Exists(cachePath))
                            {
                                DateTime mtime = File.GetLastWriteTimeUtc(cachePath);
                                if (mtime != lastDiskMtimeUtc)
                                {
                                    lastDiskMtimeUtc = mtime;
                                    cachedPools = QuotaSync.LoadCacheFile(cachePath, out cachedUpdatedUtc, out cachedAgySig);
                                }
                            }
                        }
                        catch { }

                        bool emptyAfterStartup = (cachedPools.Count == 0 && (nowUtc - sessionStartedUtc).TotalSeconds >= 8.0);
                        bool staleByAge = (cachedUpdatedUtc == DateTime.MinValue || (nowUtc - cachedUpdatedUtc).TotalSeconds >= pollIntervalSecs);
                        bool resetJustExpired = QuotaSync.HasUnpolledResetExpiry(cachedPools, cachedUpdatedUtc, nowUtc);
                        double minAttemptGap = resetJustExpired ? 15.0 : 60.0;

                        if (!string.IsNullOrEmpty(agyExeForQuota) &&
                            (emptyAfterStartup || staleByAge || resetJustExpired) &&
                            (nowUtc - lastLocalAttemptUtc).TotalSeconds >= minAttemptGap)
                        {
                            lastLocalAttemptUtc = nowUtc;
                            if (QuotaSync.TryAcquirePollClaim(lockPath, nowUtc))
                            {
                                string rawUsage = QuotaSync.RunSilentAgyUsage(agyExeForQuota);
                                Dictionary<string, QuotaPool> freshPools = QuotaSync.ParseAgyUsageOutput(rawUsage);
                                if (freshPools.Count > 0)
                                {
                                    DateTime freshNow = DateTime.UtcNow;
                                    // Re-read agySig in case statusline.py wrote while /usage ran
                                    DateTime latestDiskUpdated;
                                    string latestSig;
                                    QuotaSync.LoadCacheFile(cachePath, out latestDiskUpdated, out latestSig);
                                    if (!string.IsNullOrEmpty(latestSig)) cachedAgySig = latestSig;

                                    QuotaSync.SaveCacheFile(cachePath, freshNow, cachedAgySig, freshPools);
                                    cachedPools = freshPools;
                                    cachedUpdatedUtc = freshNow;
                                    try { if (File.Exists(cachePath)) lastDiskMtimeUtc = File.GetLastWriteTimeUtc(cachePath); } catch { }
                                }
                            }
                        }

                        if (!volatile_running || cachedPools.Count == 0) continue;

                        DateTime postPollNow = DateTime.UtcNow;
                        DateTime postPollIo = new DateTime(Interlocked.Read(ref lastIoTicks), DateTimeKind.Utc);
                        if ((postPollNow - postPollIo).TotalSeconds < 2.5)
                            continue;

                        lock (stdoutLock)
                        {
                            string repaint = engine.TryBuildStatusQuotaRepaint(cachedPools, postPollNow);
                            if (repaint.Length > 0)
                            {
                                byte[] outBytes = Encoding.UTF8.GetBytes(repaint);
                                uint written;
                                NativeMethods.WriteFile(hStdout, outBytes, (uint)outBytes.Length, out written, IntPtr.Zero);
                            }
                        }
                    }
                });
                quotaThread.IsBackground = true;
                quotaThread.Start();

                Thread resizeThread = new Thread(delegate ()
                {
                    short lastCols = cols, lastRows = rows;
                    while (volatile_running)
                    {
                        Thread.Sleep(80);
                        NativeMethods.CONSOLE_SCREEN_BUFFER_INFO info;
                        if (NativeMethods.GetConsoleScreenBufferInfo(hStdout, out info))
                        {
                            short newCols = (short)Math.Max(20, info.srWindow.Right - info.srWindow.Left + 1);
                            short newRows = (short)Math.Max(10, info.srWindow.Bottom - info.srWindow.Top + 1);
                            if (newCols != lastCols || newRows != lastRows)
                            {
                                lastCols = newCols;
                                lastRows = newRows;
                                engine.Resize(newCols, newRows);
                                NativeMethods.ResizePseudoConsole(hPC, new NativeMethods.COORD(newCols, newRows));
                            }
                        }
                    }
                });
                resizeThread.IsBackground = true;
                resizeThread.Start();

                NativeMethods.WaitForSingleObject(pi.hProcess, NativeMethods.INFINITE);
                volatile_running = false;
                NativeMethods.GetExitCodeProcess(pi.hProcess, out exitCode);

                NativeMethods.ClosePseudoConsole(hPC);
                hPC = IntPtr.Zero;
                outThread.Join(300);
            }
            finally
            {
                volatile_running = false;
                if (hPC != IntPtr.Zero) NativeMethods.ClosePseudoConsole(hPC);
                NativeMethods.CloseHandle(inWrite);
                NativeMethods.CloseHandle(outRead);
                if (childStarted)
                {
                    NativeMethods.CloseHandle(pi.hProcess);
                    NativeMethods.CloseHandle(pi.hThread);
                }
                NativeMethods.DeleteProcThreadAttributeList(attrList);
                Marshal.FreeHGlobal(attrList);

                if (hasInMode) NativeMethods.SetConsoleMode(hStdin, origInMode);
                if (hasOutMode) NativeMethods.SetConsoleMode(hStdout, origOutMode);
            }

            return (int)exitCode;
        }

        private static int infoHeight(NativeMethods.CONSOLE_SCREEN_BUFFER_INFO csbi)
        {
            return csbi.srWindow.Top - 1;
        }

        private static volatile bool volatile_running = false;
    }
}
