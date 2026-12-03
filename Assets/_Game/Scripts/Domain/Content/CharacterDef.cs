using System;

namespace TrabajoSocial.Domain
{
    [Serializable]
    public sealed class CharacterDef
    {
        public string id = string.Empty;
        public string name = string.Empty;
        public int initialTrust;
        public string role = string.Empty;
    }
}
