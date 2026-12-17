using UnityEngine;

namespace GreenFactory.Application
{
    public interface ITrashSpriteProvider
    {
        Sprite GetSprite(string trashId);
    }
}
