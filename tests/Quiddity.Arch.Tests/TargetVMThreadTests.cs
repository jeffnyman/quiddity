using Quiddity.Arch;
using Quiddity.Foundation;

namespace Quiddity.Arch.Tests;

/// <summary>
/// intest runs its cases in threads that share one module, so one thread may read the
/// target VMs (in a compatibility specification) while another makes a VM (finding a
/// format with options).
/// </summary>
public sealed class TargetVMThreadTests
{
    [Fact]
    public async Task VMsCanBeReadWhileAnotherThreadAddsThem()
    {
        var o = Streams.NewInMemory();
        var f = new FoundationModule(o, o, new ToolIdentity("inter", "inter", "", "", ""));
        var a = new ArchModule(f);
        var before = a.TargetVMs.All.Count;
        const int Added = 2000;

        var adding = Task.Run(() =>
        {
            for (var i = 0; i < Added; i++)
                a.TargetVMs.FindWithHint(Str.Literal("Inform6/32d/option" + i), null);
        });
        var reading = Enumerable.Range(0, 4).Select(_ => Task.Run(() =>
        {
            while (!adding.IsCompleted)
                Assert.False(Compatibility.TestUniversal(a.Compatibility.FromText(Str.Literal("for glulx"))));
        })).ToArray();
        await Task.WhenAll([adding, .. reading]);

        var all = a.TargetVMs.All;
        Assert.Equal(before + Added, all.Count);
        for (var i = 0; i < all.Count; i++) Assert.Equal(i, all[i].AllocationId);
    }
}
