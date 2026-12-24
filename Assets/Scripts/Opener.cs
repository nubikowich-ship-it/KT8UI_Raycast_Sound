using UnityEngine;

public class Opener : MonoBehaviour
{
    [Header("Объекты, которые нужно открыть (показать)")]
    [SerializeField] private GameObject[] objectsToOpen;

    [Header("Скрыть объекты при старте сцены?")]
    [SerializeField] private bool hideOnStart = true;

    private void Awake()
    {
        if (hideOnStart && objectsToOpen != null)
        {
            foreach (var obj in objectsToOpen)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }
    }

    public void Open()
    {
        if (objectsToOpen == null) return;

        foreach (var obj in objectsToOpen)
        {
            if (obj != null)
                obj.SetActive(true);
        }
    }
}