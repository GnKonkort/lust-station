using System.Collections.Frozen;

namespace Content.Server._CitadelStation.ModularChemistry;

public sealed class ChemicalRegistry : EntitySystem
{
    private FrozenDictionary<String, EntityUid> reagentRegistry;
    private FrozenDictionary<String, EntityUid> reactionsRegistry;

    public override void Initialize()
    {
        reagentRegistry = FrozenDictionary<string, EntityUid>.Empty;
        reactionsRegistry = FrozenDictionary<string, EntityUid>.Empty;
    }
}
