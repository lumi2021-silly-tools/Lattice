using System.Runtime.CompilerServices;
using System.Text;
using LogLevel = Lattice.Core.ILoggerServer.LogLevel;

namespace Lattice.Core.Servers;

public class LoggerServer : ILoggerServer
{
    public const bool SHOW_LOGGING_SOURCE = true;
    
    private LoggerWriter _outLogger;
    private LoggerWriter _errorLogger;
    private StringBuilder _consoleBuffer = new();

    private TextWriter _stdout;
    
    public LoggerServer()
    {
        _stdout = Console.Out;
        
        _outLogger   = new LoggerWriter(this, LogLevel.Info);
        _errorLogger = new LoggerWriter(this, LogLevel.Error);
        
        Console.SetOut(_outLogger);
        Console.SetError(_errorLogger);
    }

    public void Initialize()
    {
        Debug("Log server initialized");
    }
        
    public void Info(
        string message,
        [CallerFilePath] string file = null!,
        [CallerMemberName] string member = null!,
        [CallerLineNumber] int line = 0)
        => Log(LogLevel.Info, message, true, file, member, line);
        
    public void Error(
        string message,
        [CallerFilePath] string file = null!,
        [CallerMemberName] string member = null!,
        [CallerLineNumber] int line = 0)
        => Log(LogLevel.Error, message, true, file, member, line);
    
    public void Debug(
        string message,
        [CallerFilePath] string file = null!,
        [CallerMemberName] string member = null!,
        [CallerLineNumber] int line = 0) 
        => Log(LogLevel.Debug, message, true, file, member, line);
    
    public void Warn(
        string message,
        [CallerFilePath] string file = null!,
        [CallerMemberName] string member = null!,
        [CallerLineNumber] int line = 0)
        => Log(LogLevel.Warning, message, true, file, member, line);

    private void Log(LogLevel level, string message, bool newLine, string? file, string? member, int line)
    {
        _consoleBuffer.Clear();
        
        _consoleBuffer.Append(
            level switch
            {
                LogLevel.Raw    => "",
                LogLevel.Info    => "[INFO",
                LogLevel.Debug   => "[DBG",
                LogLevel.Warning => "[WARN",
                LogLevel.Error   => "[ERR ",
                _                => "[UNK ",
            }
        );
        if (SHOW_LOGGING_SOURCE && file != null && member != null)
        {
            _consoleBuffer
                .Append(' ')
                .Append(Path.GetFileName(file))
                .Append(':')
                .Append(line);
        }
        _consoleBuffer.Append("] ");
        
        if (member != null) _consoleBuffer.Append(member).Append(": ");
        
        _consoleBuffer.Append(message);
        if (newLine) _consoleBuffer.AppendLine();

        _stdout.Write(_consoleBuffer.ToString());
        _stdout.Flush();
    }
    
    public sealed class LoggerWriter(LoggerServer server, LogLevel level) : TextWriter
    {
        private LoggerServer _server = server;
        public override Encoding Encoding => Encoding.UTF8;
        
        public override void WriteLine(string? value) => _server.Log(level, value, true, null, null, 0);
        public override void Write(char value) => _server.Log(level, "" + value, false, null, null, 0);
    }
}
