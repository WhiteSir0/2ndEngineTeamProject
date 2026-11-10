using UnityEngine;

public sealed class WaveEnemy : MonoBehaviour
{
    private WaveManager owner;

    internal void Initialize(WaveManager manager)
    {
        owner = manager;
    }

    internal void Release()
    {
        owner = null;
    }

    public void Defeat()
    {
        if (owner == null)
            return;
        owner.Remove(this);
        owner = null;
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (owner != null)
            owner.Remove(this);
    }
}
