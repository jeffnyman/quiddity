// Ported from Inform 7, arch module: Chapter 1/Arch Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Arch;

/// <summary>
/// The state of the arch module for one run (upstream's globals in the arch
/// module), created after the <see cref="FoundationModule"/> it uses. Constructing
/// it does what upstream's <c>ArchModule::start</c> does: it creates the standard
/// architectures and then the standard target VMs, in upstream's order.
/// </summary>
public sealed class ArchModule
{
    public ArchModule(FoundationModule foundation)
    {
        Foundation = foundation;
        Architectures = new Architectures(this);
        TargetVMs = new TargetVMs(this);
        Compatibility = new Compatibility(this);
        Features = new Features(this);

        Architectures.Create();
        TargetVMs.Create();
    }

    public FoundationModule Foundation { get; }

    public Architectures Architectures { get; }

    public TargetVMs TargetVMs { get; }

    public Compatibility Compatibility { get; }

    public Features Features { get; }
}
