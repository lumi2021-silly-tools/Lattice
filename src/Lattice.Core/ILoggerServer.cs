using System.Runtime.CompilerServices;
using System.Text;

namespace Lattice.Core;

public interface ILoggerServer
{
    public void Initialize();
    
    public void Info(
        string message,
        [CallerFilePath] string file = null!,
        [CallerMemberName] string member = null!,
        [CallerLineNumber] int line = 0
    );

    public void Error(
        string message,
        [CallerFilePath] string file = null!,
        [CallerMemberName] string member = null!,
        [CallerLineNumber] int line = 0
    );

    public void Debug(
        string message,
        [CallerFilePath] string file = null!,
        [CallerMemberName] string member = null!,
        [CallerLineNumber] int line = 0
    );

    public void Warn(
        string message,
        [CallerFilePath] string file = null!,
        [CallerMemberName] string member = null!,
        [CallerLineNumber] int line = 0
    );
    
    public enum LogLevel
    {
        Raw,
        Info,
        Debug,
        Warning,
        Error,
        Trace,
    }
}