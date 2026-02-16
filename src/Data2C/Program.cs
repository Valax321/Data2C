using Radish.Gfx;
using Radish.Model;
using Radish.Texture;

var stage = args[0];
var inFile = args[1];
var outSrc = args[2];
var outHdr = args[3];
var sym = args[4];

switch (stage)
{
    case GfxCompiler.StageName:
        var gfx = new GfxCompiler(inFile, outSrc, outHdr, sym);
        Environment.ExitCode = await gfx.Compile();
        break;
    case TextureCompiler.StageName:
        var tex = new TextureCompiler(inFile, outSrc, outHdr, sym);
        Environment.ExitCode = await tex.Compile();
        break;
    case ModelCompiler.StageName:
        var model = new ModelCompiler(inFile, outSrc, outHdr, sym);
        Environment.ExitCode = await model.Compile();
        break;
    default:
        Console.Error.WriteLine($"Unknown stage \"{stage}\"");
        Environment.Exit(1);
        break;
}
