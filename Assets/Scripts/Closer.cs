using UnityEngine;

public class Closer : MonoBehaviour
{
    [Header("Объекты, которые нужно закрыть (скрыть)")]
    [SerializeField] private GameObject[] objectsToClose;

    public void Close()
    {
        if (objectsToClose == null) return;

        foreach (var obj in objectsToClose)
        {
            if (obj != null)
                obj.SetActive(false);
        }
    }
}
