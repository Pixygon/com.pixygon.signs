using Pixygon.ID;
using UnityEngine;

namespace Pixygon.Signs {
    /// <summary>
    /// Unity-authoring wrapper for a sign — mostly the <b>icon</b> and a Codex link; the canonical data
    /// is the engine-portable <see cref="SignTable"/>. Set the asset's <c>id</c> to <c>(int)_sign</c> so
    /// the wiki/Codex can key the page to the same number as Dreadwager's covenant.
    /// </summary>
    [CreateAssetMenu(menuName = "Pixygon/Signs/Sign Definition", fileName = "Sign")]
    public class SignDefinition : IdObject {
        public Sign _sign;
        public Sprite _icon;

        [Tooltip("Optional in-game description override; otherwise the canonical SignTable blurb is used.")]
        [TextArea] public string _descriptionOverride;

        public SignInfo Info => SignTable.Get(_sign);
        public string Name => Info?.Name;
        public SignElement Element => Info?.Element ?? SignElement.Aether;
        public string Description =>
            string.IsNullOrEmpty(_descriptionOverride) ? Info?.Blurb : _descriptionOverride;
    }
}
