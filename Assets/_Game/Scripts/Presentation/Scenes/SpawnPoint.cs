using UnityEngine;

namespace TrabajoSocial.Presentation.Scenes
{
    public sealed class SpawnPoint : MonoBehaviour
    {
        [SerializeField] string id;
        public string Id => id;
    }
}
