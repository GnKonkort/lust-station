using System.Collections.Frozen;

namespace Content.Server._CitadelStation.ModularChemistry;

public sealed class ChemicalRegistry : EntitySystem
{
    private FrozenDictionary<String, EntityUid> reagentRegistry = FrozenDictionary<string, EntityUid>.Empty;
    private FrozenDictionary<String, EntityUid> reactionsRegistry = FrozenDictionary<string, EntityUid>.Empty;

    public override void Initialize()
    {

    }
}
