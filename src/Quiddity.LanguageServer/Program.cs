// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Quiddity.LanguageServer;

if (args is ["--version"])
{
    Console.WriteLine("quiddity-lsp " + Server.Version);
    return 0;
}
if (args.Length > 0 && args is not ["--stdio"])
{
    Console.Error.WriteLine("quiddity-lsp: Quiddity's language server for Inform 7, which an editor runs, speaking the");
    Console.Error.WriteLine("Language Server Protocol over its standard input and output.");
    Console.Error.WriteLine("usage: quiddity-lsp [--stdio | --version]");
    return 2;
}
return new Server(Console.OpenStandardInput(), Console.OpenStandardOutput()).Run();
