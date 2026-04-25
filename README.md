# ConPtySharp

Managed C# wrapper around Windows ConPTY (Pseudo Console) API.

Create and manage interactive pseudo terminal sessions in .NET using a simple API for:

- Spawning shell processes (`cmd`, PowerShell, bash, etc.)
- Sending commands programmatically
- Reading live terminal output
- Managing multiple terminal sessions

Built on top of native Windows ConPTY via WinAPI.

---

## Features

✔ ConPTY session creation  
✔ Interactive stdin/stdout bridging  
✔ Multi-session manager  
✔ Live output callbacks  
✔ Session output buffering  
✔ SafeHandle support

---

## Installation

```bash
dotnet add package ConPtySharp
```

---

## Quick Start

```csharp
using ConPtySharp.Sessions;

var manager = new ConPtySessionManager();

var session = manager.Create("mysession", "cmd.exe");

session.OnOutput = output =>
{
    Console.Write(output);
};

session.SendLine("dir");
session.SendLine("echo Hello from ConPtySharp");
```

---

## Interactive Example

```csharp
using ConPtySharp.Sessions;

var id = Console.ReadLine();

var manager = new ConPtySessionManager();

var session = manager.Create(id, "cmd.exe");

session.OnOutput = output =>
{
    Console.Write(output);
};

while (true)
{
    var input = Console.ReadLine();

    if (input == "stop")
    {
        session.Stop();
        return;
    }

    session.SendLine(input);

    await Task.Delay(1000);
}
```

---

## API

## Create Session

```csharp
var session = manager.Create(
    id: "shell1",
    cmd: "cmd.exe",
    x: 120,
    y: 30
);
```

---

## Send Input

```csharp
session.Send("help");
session.SendLine("dir");
```

---

## Receive Output

```csharp
session.OnOutput = output =>
{
    Console.Write(output);
};
```

Or pull buffered output:

```csharp
string output = session.GetOutput();
```

Clear after reading:

```csharp
string output = session.GetOutputAndClear();
```

---

## Session Manager

Create:

```csharp
manager.Create("one");
```

Get:

```csharp
var session = manager.Get("one");
```

Remove:

```csharp
manager.Remove("one");
```

List all:

```csharp
var sessions = manager.GetAll();
```

---

## Example Use Cases

- Remote shell brokers  
- Automation tools  
- Terminal emulators  
- Bot command execution  
- Sandboxed shell sessions  
- CI/CD command orchestration

---

## Requirements

- Windows 10 1809+ (ConPTY support)
- .NET 8+ recommended

---

## Example Output

```powershell
C:\> dir

 Volume in drive C is OS

 Directory of C:\

file.txt
folder1

C:\>
```

---

## Roadmap

Planned:

- Async command execution
- Resize support
- Expect-style prompt matching
- PowerShell helpers
- Session pooling
- SafeHandle wrapper for HPCON

---

## License

MIT

---

## Contributing

PRs and issues welcome.

If you find a bug or have ideas for improving ConPTY support, open an issue.