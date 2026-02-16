namespace Radish.CodeGen;

public sealed class PragmaOnceStatement : IStatement
{
    public async Task WriteTo(TextWriter dest)
    {
        await dest.WriteLineAsync("#pragma once");
    }
}