namespace Radish.CodeGen;

public interface IDataBlock
{
    Task WriteTo(TextWriter dest);
}