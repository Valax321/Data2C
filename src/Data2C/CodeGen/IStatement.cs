namespace Radish.CodeGen;

public interface IStatement
{
    Task WriteTo(TextWriter dest);
}