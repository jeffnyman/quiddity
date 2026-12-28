using System.Collections.Concurrent;
using System.IO.Pipes;
using System.Text;
using System.Text.Json.Nodes;
using Quiddity.LanguageServer;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Quiddity's language server, <c>quiddity-lsp</c> (see <c>CHANGES-FROM-UPSTREAM.md</c>), driven
/// as an editor drives it, over a pair of pipes. Its diagnostics are the problems which
/// <see cref="CompilationContext"/> reports, checked against the reference elsewhere.
/// </summary>
public sealed class LanguageServerTests : IDisposable
{
    private const string Broken = "\"Lab\" by \"Tester\"\n\nPart 1 - Rooms\n\nThe Lab is a room.\nThe Lab is a door.\n";
    private const string Fixed = "\"Lab\" by \"Tester\"\n\nPart 1 - Rooms\n\nThe Lab is a room.\n";

    private readonly string directory = Directory.CreateTempSubdirectory("quiddity-lsp-").FullName;

    public void Dispose()
    {
        try
        {
            Directory.Delete(directory, true);
        }
        catch (IOException)
        {
        }
    }

    [Fact]
    public void InitializesAndShutsDown()
    {
        using var client = new Client();
        var result = client.Request("initialize", new JsonObject { ["capabilities"] = new JsonObject() });
        Assert.Equal(1, (int)result!["capabilities"]!["textDocumentSync"]!["change"]!);
        Assert.True((bool)result["capabilities"]!["documentSymbolProvider"]!);
        Assert.True((bool)result["capabilities"]!["definitionProvider"]!);
        Assert.True((bool)result["capabilities"]!["hoverProvider"]!);
        Assert.Equal("quiddity-lsp", (string?)result["serverInfo"]!["name"]);
        client.Notify("initialized", new JsonObject());

        Assert.NotNull(result["capabilities"]!["completionProvider"]);
        var error = client.RequestError("textDocument/signatureHelp", new JsonObject());
        Assert.Equal(-32601, (int)error["code"]!);

        Assert.Null(client.Request("shutdown", null));
        client.Notify("exit", null);
        Assert.Equal(0, client.ExitCode());
    }

    [Fact]
    public void RefusesRequestsBeforeInitializing()
    {
        using var client = new Client();
        var error = client.RequestError("textDocument/documentSymbol", new JsonObject());
        Assert.Equal(-32002, (int)error["code"]!);
        client.Notify("exit", null);
        Assert.Equal(1, client.ExitCode());
    }

    [Fact]
    public void ReportsTheProblemsOfAStoryByItselfAsItIsTyped()
    {
        var path = Path.Combine(directory, "lab.ni");
        File.WriteAllText(path, Broken);
        var uri = new Uri(path).AbsoluteUri;
        Shared(() =>
        {
            using var client = Client.Initialized();
            client.Open(uri, Broken);
            var diagnostic = Assert.Single(client.DiagnosticsFor(uri))!;
            var expected = Assert.Single(Context().Compile(Story.FromSource(Broken)).Problems);
            Assert.Equal(expected.Code, (string?)diagnostic["code"]);
            Assert.Equal(expected.Message, (string?)diagnostic["message"]);
            Assert.Equal(1, (int)diagnostic["severity"]!);
            Assert.Equal(Range(5, 0, 5, 18), diagnostic["range"]!.ToJsonString());

            // Unsaved text is compiled, after a pause in the typing
            client.Change(uri, Fixed, 2);
            Assert.Empty(client.DiagnosticsFor(uri));
            client.Change(uri, Broken, 3);
            Assert.Single(client.DiagnosticsFor(uri));

            // Closing it clears its problems
            client.Notify("textDocument/didClose", Document(uri));
            Assert.Empty(client.DiagnosticsFor(uri));
            client.ShutDown();
        });
    }

    [Fact]
    public void ReportsTheErrorsOfAnInform6ProgramAndTheFilesItIncludes()
    {
        var program = Path.Combine(directory, "story.inf");
        var included = Path.Combine(directory, "extra.h");
        const string source = "Include \"extra\";\n\n[ Main unused;\n    print \"Hello.^\";\n    Extra();\n];\n";
        File.WriteAllText(program, source);
        File.WriteAllText(included, "! Extra\n[ Extra;\n    print 1 +;\n];\n");
        var programUri = new Uri(program).AbsoluteUri;
        var includedUri = new Uri(included).AbsoluteUri;

        using (var client = Client.Initialized())
        {
            client.Open(programUri, source);
            var warning = Assert.Single(client.DiagnosticsFor(programUri))!;
            Assert.Equal("Local variable \"unused\" declared but not used", (string?)warning["message"]);
            Assert.Equal(2, (int)warning["severity"]!);
            Assert.Equal("Inform 6", (string?)warning["source"]);
            Assert.Equal(Range(2, 0, 2, 14), warning["range"]!.ToJsonString());
            // The error in the file it includes, shown in that file
            var error = Assert.Single(client.DiagnosticsFor(includedUri))!;
            Assert.Equal("Missing operand for \"+\"", (string?)error["message"]);
            Assert.Equal(1, (int)error["severity"]!);
            Assert.Equal(Range(2, 4, 2, 14), error["range"]!.ToJsonString());
            // Inform 6 has no headings for the outline
            Assert.Empty(client.Request("textDocument/documentSymbol", Document(programUri))!.AsArray());

            // An included file's unsaved text compiles the program again
            client.Open(includedUri, File.ReadAllText(included));
            client.Change(includedUri, "! Extra\n[ Extra;\n    print 1 + 2;\n];\n", 2);
            Assert.Single(client.DiagnosticsFor(programUri));
            Assert.Empty(client.DiagnosticsFor(includedUri));

            // Closing the program clears what it found
            client.Notify("textDocument/didClose", Document(programUri));
            Assert.Empty(client.DiagnosticsFor(programUri));
            client.ShutDown();
        }

        // The editor's switches for Inform 6: -w, no warnings
        File.WriteAllText(included, "[ Extra; ];\n");
        using (var client = Client.Initialized(new JsonObject { ["inform6Arguments"] = new JsonArray("-w") }))
        {
            client.Open(programUri, source);
            Assert.Empty(client.DiagnosticsFor(programUri));
            client.ShutDown();
        }
    }

    [Fact]
    public void FindsWhereAnInform6ProgramDefinesItsNames()
    {
        var program = Path.Combine(directory, "story.inf");
        var included = Path.Combine(directory, "extra.h");
        const string source = "Constant LIMIT = 10;\nInclude \"extra\";\n\n[ Main;\n    print Extra(), \"^\";\n    Ex\n];\n";
        const string inclusion = "! Extra\n[ Extra; return LIMIT; ];\n";
        File.WriteAllText(program, source);
        File.WriteAllText(included, inclusion);
        var programUri = new Uri(program).AbsoluteUri;
        var includedUri = new Uri(included).AbsoluteUri;
        JsonObject Position(string uri, int line, int character) => new()
        {
            ["textDocument"] = new JsonObject { ["uri"] = uri },
            ["position"] = new JsonObject { ["line"] = line, ["character"] = character },
        };

        using var client = Client.Initialized();
        client.Open(programUri, source);
        // An error ("Ex" is no statement), but the names are known as far as it read
        Assert.NotEmpty(client.DiagnosticsFor(programUri));

        // The routine called goes to the file it is in
        var location = Assert.Single(client.Request("textDocument/definition", Position(programUri, 4, 12))!.AsArray())!;
        Assert.Equal(includedUri, (string?)location["uri"], StringComparer.OrdinalIgnoreCase);
        Assert.Equal(Range(1, 0, 1, 0), location["range"]!.ToJsonString());
        var hover = client.Request("textDocument/hover", Position(programUri, 4, 12))!;
        Assert.Equal("**Extra**: a routine\n\nDefined in extra.h, line 2.\n\n```inform6\n[ Extra; return LIMIT; ];\n```",
            (string?)hover["contents"]!["value"]);
        Assert.Equal(Range(4, 10, 4, 15), hover["range"]!.ToJsonString());
        // Nothing in a string
        Assert.Null(client.Request("textDocument/hover", Position(programUri, 4, 22)));

        // Completion of what is typed
        var completions = client.Request("textDocument/completion", Position(programUri, 5, 6))!["items"]!.AsArray();
        var extra = Assert.Single(completions)!;
        Assert.Equal("Extra", (string?)extra["label"]);
        Assert.Equal("a routine", (string?)extra["detail"]);
        Assert.Equal(Range(5, 4, 5, 6), extra["textEdit"]!["range"]!.ToJsonString());

        // In the file it includes, the names of the program which read it
        client.Open(includedUri, inclusion);
        location = Assert.Single(client.Request("textDocument/definition", Position(includedUri, 1, 18))!.AsArray())!;
        Assert.Equal(programUri, (string?)location["uri"], StringComparer.OrdinalIgnoreCase);
        Assert.Equal(Range(0, 0, 0, 0), location["range"]!.ToJsonString());
        hover = client.Request("textDocument/hover", Position(includedUri, 1, 18))!;
        Assert.StartsWith("**LIMIT**: a constant, 10\n\nDefined in story.inf, line 1.", (string?)hover["contents"]!["value"], StringComparison.Ordinal);
        client.ShutDown();
    }

    /// <summary>A project <c>Lab.inform</c> with the given source and, if given, the Inform apps' settings.</summary>
    private string MakeProject(string source, string? settings = null)
    {
        var project = Path.Combine(directory, "Lab.inform");
        Directory.CreateDirectory(Path.Combine(project, "Source"));
        File.WriteAllText(Path.Combine(project, "Source", "story.ni"), source);
        File.WriteAllText(Path.Combine(project, "uuid.txt"), "12345678-1234-1234-1234-123456789ABC\n");
        if (settings is not null) File.WriteAllText(Path.Combine(project, "Settings.plist"), settings);
        return project;
    }

    private const string ZMachineSettings = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<plist version=\"1.0\">\n<dict>\n" +
        "\t<key>IFOutputSettings</key>\n\t<dict>\n\t\t<key>IFSettingCreateBlorb</key>\n\t\t<false/>\n" +
        "\t\t<key>IFSettingZCodeVersion</key>\n\t\t<integer>8</integer>\n\t</dict>\n" +
        "\t<key>IFTestingSettings</key>\n\t<dict>\n\t\t<key>IFSettingNobbleRng</key>\n\t\t<true/>\n\t</dict>\n</dict>\n</plist>\n";

    [Fact]
    public void ReadsFileUrisAsEditorsWriteThem()
    {
        var project = Path.GetFullPath(MakeProject(Fixed));
        var story = Path.Combine(project, "Source", "story.ni");
        var plain = new Uri(story).AbsoluteUri;
        Assert.Equal(story, Places.PathOf(plain));
        Assert.Equal(project, Places.ProjectOf(Places.PathOf(plain)!));
        if (OperatingSystem.IsWindows())
        {
            // VS Code's form: the drive in lower case, its colon escaped
            var escaped = "file:///" + char.ToLowerInvariant(story[0]) + "%3A" + plain[("file:///".Length + 2)..];
            Assert.Equal(story, Places.PathOf(escaped), StringComparer.OrdinalIgnoreCase);
            Assert.Equal(project, Places.ProjectOf(Places.PathOf(escaped)!), StringComparer.OrdinalIgnoreCase);
        }
        Assert.Null(Places.PathOf("untitled:Untitled-1"));
    }

    [Fact]
    public void ReadsTheSettingsOfAProject()
    {
        Assert.Equal(new ProjectSettings(StoryFormat.ZMachine, false, true), ProjectSettings.Of(MakeProject(Fixed, ZMachineSettings)));
        File.Delete(Path.Combine(directory, "Lab.inform", "Settings.plist"));
        Assert.Equal(new ProjectSettings(null, true, false), ProjectSettings.Of(Path.Combine(directory, "Lab.inform")));

        // Built as the apps build them: in the project's format, with -rng when asked or for testing, once
        var given = new CompilationOptions { Format = StoryFormat.Glulx, AdditionalArguments = ["-x"] };
        var z = new ProjectSettings(StoryFormat.ZMachine, true, true).Options(given);
        Assert.Equal(StoryFormat.ZMachine, z.Format);
        Assert.Equal(["-x", "-rng"], z.AdditionalArguments);
        var plain = new ProjectSettings(null, true, false);
        Assert.Equal(["-x"], plain.Options(given).AdditionalArguments);
        Assert.Equal(StoryFormat.Glulx, plain.Options(given).Format);
        Assert.Equal(["-x", "-rng"], plain.Options(given, forTesting: true).AdditionalArguments);
        Assert.Equal(["-rng"], plain.Options(new CompilationOptions { AdditionalArguments = ["-rng"] }, forTesting: true).AdditionalArguments);
    }

    [Fact]
    public void WritesTheSettingsOfAProject()
    {
        // A project with none is given a file, which reads back as written
        var project = MakeProject(Fixed, ZMachineSettings);
        var file = Path.Combine(project, "Settings.plist");
        File.Delete(file);
        new ProjectSettings(StoryFormat.ZMachine, false, true).Save(project);
        Assert.Equal(new ProjectSettings(StoryFormat.ZMachine, false, true), ProjectSettings.Of(project));
        Assert.Equal(
            "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
            "<!DOCTYPE plist PUBLIC \"-//Apple//DTD PLIST 1.0//EN\" \"http://www.apple.com/DTDs/PropertyList-1.0.dtd\">\n" +
            "<plist version=\"1.0\">\n<dict>\n\t<key>IFOutputSettings</key>\n\t<dict>\n" +
            "\t\t<key>IFSettingCreateBlorb</key>\n\t\t<false/>\n" +
            "\t\t<key>IFSettingNobbleRng</key>\n\t\t<true/>\n" +
            "\t\t<key>IFSettingZCodeVersion</key>\n\t\t<integer>8</integer>\n" +
            "\t</dict>\n</dict>\n</plist>\n", File.ReadAllText(file));

        // Settings already there are changed where they are, and the rest of the file is kept
        var kept = ZMachineSettings.Replace("<dict>\n\t<key>IFOutputSettings</key>",
            "<dict>\n\t<key>IFCompilerSettings</key>\n\t<dict>\n\t\t<key>IFSettingNaturalInform</key>\n\t\t<true/>\n\t</dict>\n\t<key>IFOutputSettings</key>",
            StringComparison.Ordinal);
        Assert.NotEqual(ZMachineSettings, kept);
        File.WriteAllText(file, kept);
        new ProjectSettings(StoryFormat.Glulx, true, false).Save(project);
        Assert.Equal(new ProjectSettings(StoryFormat.Glulx, true, false), ProjectSettings.Of(project));
        Assert.Equal(kept.Replace("<integer>8</integer>", "<integer>256</integer>", StringComparison.Ordinal)
            .Replace("<false/>", "<true/>", StringComparison.Ordinal)
            .Replace("IFSettingNobbleRng</key>\n\t\t<true/>", "IFSettingNobbleRng</key>\n\t\t<false/>", StringComparison.Ordinal),
            File.ReadAllText(file));

        // A format not given is left as the file has it, or out of it
        new ProjectSettings(null, true, true).Save(project);
        Assert.Equal(StoryFormat.Glulx, ProjectSettings.Of(project).Format);
    }

    [Fact]
    public void BuildsAProjectInTheFormatOfItsSettings()
    {
        var project = MakeProject(Fixed, ZMachineSettings);
        var uri = new Uri(Path.Combine(project, "Source", "story.ni")).AbsoluteUri;
        Shared(() =>
        {
            using var client = Client.Initialized();
            var result = client.Request("quiddity/build", new JsonObject { ["uri"] = uri, ["release"] = false })!;
            Assert.True((bool)result["succeeded"]!, (string?)result["output"]);
            Assert.Equal(0, (int)result["problems"]!);
            var storyFile = (string?)result["storyFile"];
            Assert.Equal(Path.Combine(Path.GetFullPath(project), "Build", "output.z8"), storyFile);
            Assert.True(File.Exists(storyFile));
            Assert.Null((string?)result["blorb"]);
            Assert.True(File.Exists(Path.Combine(project, "Index", "Welcome.html")));
            Assert.Contains(client.Received, m => (string?)m["method"] == "quiddity/progress"
                && (string?)m["params"]!["stage"] == "Translating the source text");

            // A build with problems publishes them, and makes no story file
            File.WriteAllText(Path.Combine(project, "Source", "story.ni"), Broken);
            result = client.Request("quiddity/build", new JsonObject { ["uri"] = new Uri(project).AbsoluteUri })!;
            Assert.False((bool)result["succeeded"]!);
            Assert.Equal(1, (int)result["problems"]!);
            Assert.Null((string?)result["storyFile"]);
            Assert.Single(client.Received.Last(m => (string?)m["method"] == "textDocument/publishDiagnostics"
                && (string?)m["params"]!["uri"] == uri)["params"]!["diagnostics"]!.AsArray());

            Assert.Equal(-32600, (int)client.RequestError("quiddity/build",
                new JsonObject { ["uri"] = new Uri(Path.Combine(directory, "lab.ni")).AbsoluteUri })["code"]!);
            client.ShutDown();
        });
    }

    [Fact]
    public void RunsTestsAndPlaysStories()
    {
        var project = Path.GetFullPath(MakeProject(Fixed + "The ball is in the Lab.\n\nTest me with \"take ball / i\".\n"));
        var uri = new Uri(project).AbsoluteUri;
        Shared(() =>
        {
            using var client = Client.Initialized();
            var tested = client.Request("quiddity/test", new JsonObject { ["uri"] = uri, ["tests"] = new JsonArray("me") })!;
            Assert.True((bool)tested["succeeded"]!, (string?)tested["output"]);
            var test = tested["tests"]!.AsArray().Single()!;
            Assert.Equal("me", (string?)test["name"]);
            var transcript = (string)test["transcript"]!;
            Assert.Contains("(Testing.)", transcript, StringComparison.Ordinal);
            Assert.Contains("Taken.", transcript, StringComparison.Ordinal);
            Assert.Contains("You are carrying:", transcript, StringComparison.Ordinal);

            // Played, one turn at a time
            var storyFile = (string)tested["storyFile"]!;
            var opened = client.Request("quiddity/play/open", new JsonObject { ["storyFile"] = storyFile, ["seed"] = 1 })!;
            Assert.Equal("glulx", (string?)opened["format"]);
            var session = (int)opened["session"]!;
            var pause = opened["pause"]!;
            Assert.Equal("AwaitingInput", (string?)pause["reason"]);
            Assert.Contains(pause["events"]!.AsArray(), e => (string?)e!["event"] == "textPrinted"
                && ((string?)e["text"])!.Contains("Lab", StringComparison.Ordinal));
            var line = pause["requests"]!.AsArray().Single(r => (string?)r!["request"] == "line")!;

            pause = client.Request("quiddity/play/send", new JsonObject
            {
                ["session"] = session,
                ["input"] = new JsonObject { ["kind"] = "line", ["text"] = "take ball", ["window"] = (int)line["window"]! },
            })!["pause"]!;
            Assert.Contains(pause["events"]!.AsArray(), e => (string?)e!["event"] == "textPrinted"
                && ((string?)e["text"])!.Contains("Taken.", StringComparison.Ordinal));

            client.Request("quiddity/play/close", new JsonObject { ["session"] = session });

            // A thread replayed, by itself and before play goes on
            var turns = client.Request("quiddity/replay", new JsonObject
            {
                ["storyFile"] = storyFile,
                ["commands"] = new JsonArray("take ball", "i"),
            })!["turns"]!.AsArray();
            Assert.Equal(3, turns.Count);
            Assert.Null((string?)turns[0]!["command"]);
            Assert.StartsWith("take ball\nTaken.", (string?)turns[1]!["transcript"], StringComparison.Ordinal);
            var replayed = client.Request("quiddity/play/open", new JsonObject
            {
                ["storyFile"] = storyFile,
                ["fixed"] = true,
                ["commands"] = new JsonArray("take ball", "i"),
            })!;
            Assert.Equal((string?)turns[2]!["transcript"], (string?)replayed["turns"]![2]!["transcript"]);
            Assert.Equal("AwaitingInput", (string?)replayed["pause"]!["reason"]);
            client.Request("quiddity/play/close", new JsonObject { ["session"] = (int)replayed["session"]! });
            Assert.Equal(-32603, (int)client.RequestError("quiddity/play/send", new JsonObject
            {
                ["session"] = session,
                ["input"] = new JsonObject { ["kind"] = "line", ["text"] = "i" },
            })["code"]!);
            client.ShutDown();
        });
    }

    [Fact]
    public void GivesThePicturesOfAStoryAndResizesIt()
    {
        var project = Path.GetFullPath(MakeProject(Fixed + "\nFigure of Logo is the file \"logo.png\".\n\n" +
            "When play begins: display the Figure of Logo.\n"));
        var picture = File.ReadAllBytes(Path.Combine(Staging.RepositoryRoot, "assets", "quiddity-icon.png"));
        var figures = Path.Combine(Path.ChangeExtension(project, ".materials"), "Figures");
        Directory.CreateDirectory(figures);
        File.WriteAllBytes(Path.Combine(figures, "logo.png"), picture);
        Shared(() =>
        {
            using var client = Client.Initialized();
            var built = client.Request("quiddity/build", new JsonObject { ["uri"] = new Uri(project).AbsoluteUri })!;
            Assert.True((bool)built["succeeded"]!, (string?)built["output"]);

            // Built but not released, the story is played with the pictures its manifest lists
            var opened = client.Request("quiddity/play/open", new JsonObject
            {
                ["storyFile"] = (string)built["storyFile"]!,
                ["width"] = 60,
                ["height"] = 20,
                ["cellWidth"] = 8,
                ["cellHeight"] = 16,
            })!;
            var session = (int)opened["session"]!;
            var drawn = opened["pause"]!["events"]!.AsArray().Single(e => (string?)e!["event"] == "imageDrawn")!;
            var resource = client.Request("quiddity/play/resource", new JsonObject
            {
                ["session"] = session,
                ["kind"] = "picture",
                ["number"] = (int)drawn["image"]!,
            })!;
            Assert.Equal("image/png", (string?)resource["mediaType"]);
            Assert.Equal(picture, Convert.FromBase64String((string)resource["data"]!));
            Assert.Null(client.Request("quiddity/play/resource", new JsonObject
            {
                ["session"] = session,
                ["kind"] = "sound",
                ["number"] = 1,
            }));

            // Resized while it waits, the story arranges its windows anew and waits again
            var pause = client.Request("quiddity/play/send", new JsonObject
            {
                ["session"] = session,
                ["input"] = new JsonObject { ["kind"] = "resize", ["width"] = 100, ["height"] = 30 },
            })!["pause"]!;
            Assert.Equal("AwaitingInput", (string?)pause["reason"]);
            var root = pause["events"]!.AsArray().Last(e => (string?)e!["event"] == "windowsArranged")!["root"]!;
            Assert.Equal(100, (int)root["width"]!);
            Assert.Equal(30, (int)root["height"]!);
            client.Request("quiddity/play/close", new JsonObject { ["session"] = session });
            client.ShutDown();
        });
    }

    [Fact]
    public void InstallsAndUninstallsExtensions()
    {
        var project = Path.GetFullPath(MakeProject(Fixed));
        var uri = new Uri(project).AbsoluteUri;
        var locksmith = Path.Combine(Staging.RepositoryRoot, "tests", "GoldenMaster", "inform7", "Extensions", "Emily Short",
            "Locksmith.i7x");
        var installed = Path.Combine(Path.ChangeExtension(project, ".materials"), "Extensions", "Emily Short", "Locksmith-v14.i7x");
        Shared(() =>
        {
            using var client = Client.Initialized();
            JsonNode Change(string action, string extension, bool confirmed) => client.Request("quiddity/extension",
                new JsonObject { ["uri"] = uri, ["action"] = action, ["extension"] = extension, ["confirmed"] = confirmed })!;

            // Asked first, which changes nothing, and then confirmed
            var asked = Change("install", locksmith, false);
            Assert.True((bool)asked["succeeded"]!, (string?)asked["output"]);
            Assert.Contains("confirmAction()", (string?)asked["report"], StringComparison.Ordinal);
            Assert.False(File.Exists(installed));
            var done = Change("install", locksmith, true);
            Assert.True((bool)done["succeeded"]!, (string?)done["output"]);
            Assert.True(File.Exists(installed));
            Assert.True(File.Exists(Path.Combine(Path.ChangeExtension(project, ".materials"), "Extensions", "Reserved",
                "Documentation", "Extensions.html")));

            var removed = Change("uninstall", installed, true);
            Assert.True((bool)removed["succeeded"]!, (string?)removed["output"]);
            Assert.False(File.Exists(installed));

            Assert.Equal(-32603, (int)client.RequestError("quiddity/extension",
                new JsonObject { ["uri"] = uri, ["action"] = "polish", ["extension"] = locksmith })["code"]!);
            client.ShutDown();
        });
    }

    [Fact]
    public void WritesTheIndexForABrowser()
    {
        Server.ResourcesDirectory = Path.Combine(Staging.RepositoryRoot, "upstream", "resources");
        var manuals = Quiddity.InbuildTool.BrowserIndex.ManualsFolder;
        Quiddity.InbuildTool.BrowserIndex.ManualsFolder = Path.Combine(directory, "Browser Manuals");
        var project = Path.GetFullPath(MakeProject(Fixed));
        var uri = new Uri(project).AbsoluteUri;
        try
        {
            Shared(() =>
            {
                using var client = Client.Initialized();
                // Not yet built, so there is no Index to copy
                Assert.Equal(-32603, (int)client.RequestError("quiddity/browserIndex", new JsonObject { ["uri"] = uri })["code"]!);

                var built = client.Request("quiddity/build", new JsonObject { ["uri"] = uri })!;
                Assert.True((bool)built["succeeded"]!, (string?)built["output"]);
                var result = client.Request("quiddity/browserIndex", new JsonObject { ["uri"] = uri })!;
                var copy = Path.Combine(Path.ChangeExtension(project, ".materials"), "Browser Index");
                Assert.Equal(Path.Combine(copy, "index.html"), (string?)result["page"]);
                var kinds = File.ReadAllText(Path.Combine(copy, "Kinds.html"));
                Assert.DoesNotContain("inform:/", kinds, StringComparison.Ordinal);
                Assert.Contains("Source/story.ni.html#line", kinds, StringComparison.Ordinal);
                Assert.Contains(new Uri(Path.Combine(directory, "Browser Manuals")).AbsoluteUri + "/", kinds, StringComparison.Ordinal);
                client.ShutDown();
            });
        }
        finally
        {
            Quiddity.InbuildTool.BrowserIndex.ManualsFolder = manuals;
        }
    }

    [Fact]
    public void MakesTheManualsOnce()
    {
        Server.ResourcesDirectory = Path.Combine(Staging.RepositoryRoot, "upstream", "resources");
        var destination = Path.Combine(directory, "Documentation");
        Shared(() =>
        {
            using var client = Client.Initialized();
            var result = client.Request("quiddity/documentation", new JsonObject { ["destination"] = destination })!;
            Assert.Equal(destination, (string?)result["root"]);
            Assert.True(File.Exists(Path.Combine(destination, "index.html")));
            Assert.Contains("inform:/doc_images/", File.ReadAllText(Path.Combine(destination, "WI_1_1.html")), StringComparison.Ordinal);
            Assert.True(Directory.Exists(Path.Combine((string)result["imagery"]!, "doc_images")));

            // Made already, so not made again
            var made = File.GetLastWriteTimeUtc(Path.Combine(destination, "WI_1_1.html"));
            client.Request("quiddity/documentation", new JsonObject { ["destination"] = destination });
            Assert.Equal(made, File.GetLastWriteTimeUtc(Path.Combine(destination, "WI_1_1.html")));
            client.ShutDown();
        });
    }

    [Fact]
    public void CompilesAProjectWhenItIsSaved()
    {
        var project = Path.Combine(directory, "Lab.inform");
        Directory.CreateDirectory(Path.Combine(project, "Source"));
        var path = Path.Combine(project, "Source", "story.ni");
        File.WriteAllText(path, Broken);
        File.WriteAllText(Path.Combine(project, "uuid.txt"), "12345678-1234-1234-1234-123456789ABC\n");
        var uri = new Uri(path).AbsoluteUri;
        Shared(() =>
        {
            using var client = Client.Initialized();

            // Compiled when opened, in the project, as the Inform apps compile it
            client.Open(uri, Broken);
            var diagnostic = Assert.Single(client.DiagnosticsFor(uri))!;
            Assert.Equal(Range(5, 0, 5, 18), diagnostic["range"]!.ToJsonString());
            Assert.True(File.Exists(Path.Combine(project, "Build", "Problems.html")));

            // A change is not compiled until it is saved
            client.Change(uri, Fixed, 2);
            File.WriteAllText(path, Fixed);
            client.Notify("textDocument/didSave", Document(uri));
            Assert.Empty(client.DiagnosticsFor(uri));
            Assert.Contains("Global story_tense", File.ReadAllText(Path.Combine(project, "Build", "auto.inf")), StringComparison.Ordinal);
            Assert.DoesNotContain(client.Received, m => (string?)m["method"] == "textDocument/publishDiagnostics"
                && (string?)m["params"]!["uri"] != uri);
            client.ShutDown();
        });
    }

    [Fact]
    public void ReportsProblemsInAFileAHeadingNames()
    {
        var project = MakeProject("\"Lab\" by \"Tester\"\n\nChapter 1 - Rooms\n\nThe Lab is a room.\n\nChapter 2 - Woods (see \"woods.i7\")\n");
        var materials = Path.Combine(directory, "Lab.materials", "Source");
        Directory.CreateDirectory(materials);
        var path = Path.Combine(materials, "woods.i7");
        const string broken = "Chapter 2 - Woods\n\nThe Glade is a room.\nThe Glade is a door.\n";
        const string fixedText = "Chapter 2 - Woods\n\nThe Glade is a room.\nThe Glade is east of the Lab.\n";
        File.WriteAllText(path, broken);
        var uri = new Uri(path).AbsoluteUri;
        Shared(() =>
        {
            using var client = Client.Initialized();

            // Opening the file compiles the project it belongs to, and its problem is reported in it
            client.Open(uri, broken);
            var diagnostic = Assert.Single(client.DiagnosticsFor(uri))!;
            Assert.Equal(Range(3, 0, 3, 20), diagnostic["range"]!.ToJsonString());

            // Saving the file compiles the project again
            client.Change(uri, fixedText, 2);
            File.WriteAllText(path, fixedText);
            client.Notify("textDocument/didSave", Document(uri));
            Assert.Empty(client.DiagnosticsFor(uri));
            Assert.Contains("glade", File.ReadAllText(Path.Combine(project, "Build", "auto.inf")), StringComparison.OrdinalIgnoreCase);
            client.ShutDown();
        });
    }

    [Fact]
    public void LinksHeadingsToTheFilesTheyName()
    {
        var project = MakeProject("\"Lab\" by \"Tester\"\n\nChapter 1 - Rooms (see \"rooms.i7\")\n\n" +
            "Chapter 2 - Woods (not for release) (see \"woods/deep.i7\")\n");
        var materials = Path.Combine(directory, "Lab.materials", "Source");
        Directory.CreateDirectory(materials);
        File.WriteAllText(Path.Combine(materials, "rooms.i7"), "Chapter 1 - Rooms\n\nThe Lab is a room.\n");
        var story = Path.Combine(project, "Source", "story.ni");
        var uri = new Uri(story).AbsoluteUri;
        Shared(() =>
        {
            using var client = Client.Initialized();
            client.Open(uri, File.ReadAllText(story));
            var links = client.Request("textDocument/documentLink", Document(uri))!.AsArray();
            Assert.Equal(2, links.Count);
            Assert.Equal(Range(2, 24, 2, 32), links[0]!["range"]!.ToJsonString());
            Assert.Equal(new Uri(Path.Combine(materials, "rooms.i7")).AbsoluteUri, (string?)links[0]!["target"]);
            Assert.True((bool)links[0]!["data"]!["exists"]!);
            Assert.Equal(Range(4, 42, 4, 55), links[1]!["range"]!.ToJsonString());
            Assert.Equal(new Uri(Path.Combine(materials, "woods", "deep.i7")).AbsoluteUri, (string?)links[1]!["target"]);
            Assert.False((bool)links[1]!["data"]!["exists"]!);
            Assert.Equal("Chapter 2 - Woods\n\n", (string?)links[1]!["data"]!["beginning"]);

            // The same, as a definition
            JsonObject At(int line, int character) => new()
            {
                ["textDocument"] = new JsonObject { ["uri"] = uri },
                ["position"] = new JsonObject { ["line"] = line, ["character"] = character },
            };
            var location = Assert.Single(client.Request("textDocument/definition", At(2, 27))!.AsArray())!;
            Assert.Equal(new Uri(Path.Combine(materials, "rooms.i7")).AbsoluteUri, (string?)location["uri"]);
            client.ShutDown();
        });
    }

    [Fact]
    public void OutlinesTheHeadings()
    {
        const string source = "\"Lab\" by \"Tester\"\n\nVolume 1 - The World\n\nBook 1 - Places\n\n" +
            "Chapter 1 - Rooms\n\nThe Lab is a room.\n\n[A comment:\n\nSection 9 - Not a heading, in a comment\n\n]\n\n" +
            "Section 1 - Things\n\nA beaker is in the Lab.\nChapter 2 - Not a heading, as it continues a paragraph\n\n" +
            "Book 2 - Times\n\nPart 1 - Scenes\n";
        using var client = Client.Initialized();
        // An extension, which is not compiled by itself
        var uri = new Uri(Path.Combine(directory, "Outline.i7x")).AbsoluteUri;
        client.Open(uri, source);
        var symbols = client.Request("textDocument/documentSymbol", Document(uri))!.AsArray();

        static string Tree(JsonArray symbols) => string.Join(", ", symbols.Select(s =>
            (string?)s!["name"] + (s["children"]!.AsArray().Count > 0 ? " (" + Tree(s["children"]!.AsArray()) + ")" : "")));
        Assert.Equal("Volume 1 - The World (Book 1 - Places (Chapter 1 - Rooms (Section 1 - Things)), " +
            "Book 2 - Times (Part 1 - Scenes))", Tree(symbols));

        var book = symbols[0]!["children"]![0]!;
        Assert.Equal(Range(4, 0, 19, 54), book["range"]!.ToJsonString());
        Assert.Equal(Range(4, 0, 4, 15), book["selectionRange"]!.ToJsonString());
        client.ShutDown();
    }

    [Fact]
    public void OutlinesAnExtensionUpToItsDocumentation()
    {
        const string source = "Version 1 of Lamps by Tester begins here.\n\nPart 1 - Lamps\n\nA lamp is a kind of thing.\n\n" +
            "Lamps ends here.\n\n---- Documentation ----\n\nChapter 1 - Using lamps\n";
        var headings = Outline.Of(source);
        Assert.Equal("Part 1 - Lamps", Assert.Single(headings).Text);
    }

    [Fact]
    public void OutlinesTablesPhrasesAndRules()
    {
        const string source = "\"Lab\" by \"Tester\"\n\nChapter 1 - Rules\n\n" +
            "Instead of taking the beaker:\n\tsay \"It is hot.\";\n\n\tsay \"Still hot.\"\n\n" +
            "To flash the screen: (- FlashScreen(); -).\n\n" +
            "To decide whether the beaker is hot:\n\tdecide yes.\n\n" +
            "Table of Experiments\nname\tresult\n\"first\"\t\"fizz\"\n\n" +
            "The Lab is a room. [Every turn: not a rule, in a comment]\n" +
            "Every turn when the player is in the Lab:\n\tsay \"Bubbles.\"\n";
        var chapter = Assert.Single(Outline.Of(source));
        Assert.Equal(
            [
                (OutlineKind.Rule, "Instead of taking the beaker", 4, 7),
                (OutlineKind.Phrase, "To flash the screen", 9, 9),
                (OutlineKind.Phrase, "To decide whether the beaker is hot", 11, 12),
                (OutlineKind.Table, "Table of Experiments", 14, 16),
                (OutlineKind.Rule, "Every turn when the player is in the Lab", 19, 20),
            ],
            chapter.Children.Select(c => (c.Kind, c.Text, c.Line, c.LastLine)));
        Assert.Equal(20, chapter.LastLine);

        using var client = Client.Initialized();
        var uri = new Uri(Path.Combine(directory, "Rules.i7x")).AbsoluteUri;
        client.Open(uri, source);
        var symbols = client.Request("textDocument/documentSymbol", Document(uri))!.AsArray();
        Assert.Equal([24, 12, 12, 23, 24], symbols[0]!["children"]!.AsArray().Select(s => (int)s!["kind"]!));
        client.ShutDown();
    }

#pragma warning disable QUIDDITY001 // the Index as data is experimental
    [Fact]
    public void GoesToDefinitionsAndDescribesThemOnHover()
    {
        const string source = "\"Lab\" by \"Tester\"\n\nThe Lab is a room.\nA beaker is a kind of container.\n" +
            "The red beaker is a beaker in the Lab.\n\nTo polish (item - a thing):\n\tsay \"Polished.\"\n\n" +
            "Instead of taking the red beaker:\n\tpolish the red beaker.\n";
        var project = MakeProject(source);
        var uri = new Uri(Places.SourceOf(project)).AbsoluteUri;
        Shared(() =>
        {
            using var client = Client.Initialized();
            client.Open(uri, source);
            Assert.Empty(client.DiagnosticsFor(uri));

            JsonObject Position(int line, int character) => new()
            {
                ["textDocument"] = new JsonObject { ["uri"] = uri },
                ["position"] = new JsonObject { ["line"] = line, ["character"] = character },
            };
            // "red beaker" in the rule's preamble goes to where it was made
            var location = Assert.Single(client.Request("textDocument/definition", Position(9, 25))!.AsArray())!;
            Assert.Equal(uri, (string?)location["uri"]);
            Assert.Equal(Range(4, 0, 4, 0), location["range"]!.ToJsonString());
            // and the phrase used in the rule to the phrase
            location = Assert.Single(client.Request("textDocument/definition", Position(10, 2))!.AsArray())!;
            Assert.Equal(Range(6, 0, 6, 0), location["range"]!.ToJsonString());

            var hover = client.Request("textDocument/hover", Position(9, 25))!;
            Assert.Equal("**red beaker**: a beaker, in Lab\n\nMade in story.ni, line 5.", (string?)hover["contents"]!["value"]);
            Assert.Equal(Range(9, 22, 9, 32), hover["range"]!.ToJsonString());
            // Completion, from the words typed before the position: "the r" in the rule's preamble
            var completions = client.Request("textDocument/completion", Position(9, 23))!["items"]!.AsArray();
            var red = Assert.Single(completions, c => (string?)c!["label"] == "red beaker")!;
            Assert.Equal("a beaker, in Lab", (string?)red["detail"]);
            Assert.Equal(Range(9, 22, 9, 23), red["textEdit"]!["range"]!.ToJsonString());
            completions = client.Request("textDocument/completion", Position(10, 3))!["items"]!.AsArray();
            var polish = Assert.Single(completions, c => (string?)c!["label"] == "polish (thing)")!;
            Assert.Equal("polish ${1:thing}", (string?)polish["textEdit"]!["newText"]);
            Assert.Equal(2, (int)polish["insertTextFormat"]!);

            hover = client.Request("textDocument/hover", Position(9, 11))!;
            Assert.Equal("**taking**: an action\n\nMade by Inform's own extensions.", (string?)hover["contents"]!["value"]);
            // Nowhere to go for what Inform's own extensions made, and nothing named in a quotation
            Assert.Null(client.Request("textDocument/definition", Position(9, 11)));
            Assert.Null(client.Request("textDocument/hover", Position(7, 7)));
            client.ShutDown();

            // A new server reads the index.json the last compilation wrote before it compiles again
            using var later = Client.Initialized();
            Assert.NotNull(later.Request("textDocument/definition", Position(9, 25)));
            later.ShutDown();
        });

        // A story by itself, compiled in a project of its own, goes to its own document
        var loose = new Uri(Path.Combine(directory, "Loose.ni")).AbsoluteUri;
        Shared(() =>
        {
            using var client = Client.Initialized();
            client.Open(loose, source);
            Assert.Empty(client.DiagnosticsFor(loose));
            var location = Assert.Single(client.Request("textDocument/definition", new JsonObject
            {
                ["textDocument"] = new JsonObject { ["uri"] = loose },
                ["position"] = new JsonObject { ["line"] = 9, ["character"] = 25 },
            })!.AsArray())!;
            Assert.Equal(loose, (string?)location["uri"]);
            Assert.Equal(Range(4, 0, 4, 0), location["range"]!.ToJsonString());
            client.ShutDown();
        });
    }
#pragma warning restore QUIDDITY001

    private static string Range(int startLine, int startCharacter, int endLine, int endCharacter) =>
        $"{{\"start\":{{\"line\":{startLine},\"character\":{startCharacter}}},\"end\":{{\"line\":{endLine},\"character\":{endCharacter}}}}}";

    private static JsonObject Document(string uri) => new() { ["textDocument"] = new JsonObject { ["uri"] = uri } };

    private static CompilationOptions Options() => new()
    {
        InternalDirectory = Staging.Slashed(Path.Combine(Staging.Root, "inform7", "Internal")),
    };

    private static CompilationContext Context() => new(Options());

    private static void Shared(Action run)
    {
        Staging.TestKitsLock.EnterReadLock();
        try
        {
            run();
        }
        finally
        {
            Staging.TestKitsLock.ExitReadLock();
        }
    }

    /// <summary>An editor, as far as the tests need one: it runs a server and talks to it over pipes.</summary>
    private sealed class Client : IDisposable
    {
        private static readonly TimeSpan Patience = TimeSpan.FromMinutes(3);

        private readonly AnonymousPipeServerStream toServer = new(PipeDirection.Out);
        private readonly AnonymousPipeServerStream fromServer = new(PipeDirection.In);
        private readonly AnonymousPipeClientStream serverInput;
        private readonly AnonymousPipeClientStream serverOutput;
        private readonly Task<int> server;
        private readonly Task reading;
        private readonly BlockingCollection<JsonObject> incoming = [];
        private int nextId;

        public Client()
        {
            serverInput = new AnonymousPipeClientStream(PipeDirection.In, toServer.ClientSafePipeHandle);
            serverOutput = new AnonymousPipeClientStream(PipeDirection.Out, fromServer.ClientSafePipeHandle);
            Server.TypingPause = TimeSpan.FromMilliseconds(50);
            server = Task.Run(() =>
            {
                try
                {
                    return new Server(serverInput, serverOutput, Options()).Run();
                }
                finally
                {
                    serverOutput.Dispose();
                }
            });
            reading = Task.Run(Read);
        }

        public static Client Initialized(JsonObject? initializationOptions = null)
        {
            var client = new Client();
            client.Request("initialize", new JsonObject { ["capabilities"] = new JsonObject(), ["initializationOptions"] = initializationOptions });
            client.Notify("initialized", new JsonObject());
            return client;
        }

        /// <summary>Every message received, in order.</summary>
        public List<JsonObject> Received { get; } = [];

        private void Read()
        {
            var connection = new Connection(fromServer, Stream.Null);
            try
            {
                while (connection.Read() is { } message) incoming.Add(message);
            }
            catch (IOException)
            {
            }
            finally
            {
                incoming.CompleteAdding();
            }
        }

        private void Send(JsonObject message)
        {
            var body = Encoding.UTF8.GetBytes(message.ToJsonString());
            toServer.Write(Encoding.ASCII.GetBytes($"Content-Length: {body.Length}\r\n\r\n"));
            toServer.Write(body);
            toServer.Flush();
        }

        public void Notify(string method, JsonNode? parameters) =>
            Send(new JsonObject { ["jsonrpc"] = "2.0", ["method"] = method, ["params"] = parameters });

        private JsonObject Answer(string method, JsonNode? parameters)
        {
            var id = ++nextId;
            Send(new JsonObject { ["jsonrpc"] = "2.0", ["id"] = id, ["method"] = method, ["params"] = parameters });
            return Next(m => m["id"] is { } i && (int)i == id && !m.ContainsKey("method"));
        }

        public JsonNode? Request(string method, JsonNode? parameters)
        {
            var answer = Answer(method, parameters);
            Assert.False(answer.ContainsKey("error"), answer.ToJsonString());
            return answer["result"];
        }

        public JsonObject RequestError(string method, JsonNode? parameters) =>
            Assert.IsType<JsonObject>(Answer(method, parameters)["error"]);

        public void Open(string uri, string text) =>
            Notify("textDocument/didOpen", new JsonObject
            {
                ["textDocument"] = new JsonObject { ["uri"] = uri, ["languageId"] = "inform7", ["version"] = 1, ["text"] = text },
            });

        public void Change(string uri, string text, int version) =>
            Notify("textDocument/didChange", new JsonObject
            {
                ["textDocument"] = new JsonObject { ["uri"] = uri, ["version"] = version },
                ["contentChanges"] = new JsonArray(new JsonObject { ["text"] = text }),
            });

        /// <summary>The next diagnostics published for a file.</summary>
        public JsonArray DiagnosticsFor(string uri) =>
            Next(m => (string?)m["method"] == "textDocument/publishDiagnostics" && (string?)m["params"]!["uri"] == uri)
                ["params"]!["diagnostics"]!.AsArray();

        /// <summary>The next message which passes a test, skipping others.</summary>
        private JsonObject Next(Func<JsonObject, bool> wanted)
        {
            var deadline = DateTime.UtcNow + Patience;
            while (true)
            {
                var left = deadline - DateTime.UtcNow;
                if (left <= TimeSpan.Zero || !incoming.TryTake(out var message, left))
                    throw new TimeoutException("The server did not send what was expected; it sent: " +
                        string.Join("\n", Received.Select(m => m.ToJsonString())));
                Received.Add(message);
                if (wanted(message)) return message;
            }
        }

        public void ShutDown()
        {
            Request("shutdown", null);
            Notify("exit", null);
            Assert.Equal(0, ExitCode());
        }

        public int ExitCode() => server.Wait(Patience) ? server.Result : throw new TimeoutException("The server did not exit.");

        public void Dispose()
        {
            toServer.Dispose();
            server.Wait(Patience);
            reading.Wait(Patience);
            serverInput.Dispose();
            fromServer.Dispose();
            incoming.Dispose();
        }
    }
}
