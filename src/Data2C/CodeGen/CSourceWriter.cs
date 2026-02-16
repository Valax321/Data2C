using System.Text;
using JetBrains.Annotations;

namespace Radish.CodeGen;

[PublicAPI]
public class CSourceWriter
{
    public IReadOnlyList<IStatement> Statements => _statements;
    private readonly List<IStatement> _statements = [];

    public void AppendStatement(IStatement statement) => _statements.Add(statement);
    
    public async Task WriteTo(Stream stream)
    {
        await using var sw = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true);
        foreach (var s in _statements)
        {
            await s.WriteTo(sw);
            await sw.WriteLineAsync();
        }
    }
}