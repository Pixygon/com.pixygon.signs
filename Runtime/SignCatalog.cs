using System.Collections.Generic;
using UnityEngine;

namespace Pixygon.Signs {
    /// <summary>
    /// A game's authored <see cref="SignDefinition"/> assets (for icons + per-game presentation),
    /// looked up by <see cref="Sign"/>. The data itself is always available from <see cref="SignTable"/>;
    /// this is just the art/asset layer.
    /// </summary>
    [CreateAssetMenu(menuName = "Pixygon/Signs/Sign Catalog", fileName = "SignCatalog")]
    public class SignCatalog : ScriptableObject {
        [SerializeField] private List<SignDefinition> _definitions = new();

        public IReadOnlyList<SignDefinition> Definitions => _definitions;

        public SignDefinition Get(Sign sign) {
            foreach (var d in _definitions)
                if (d != null && d._sign == sign) return d;
            return null;
        }
    }
}
