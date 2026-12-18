using UnityEngine;

public interface IFactory<out T>
{
    T create(Vector3 position);
}
