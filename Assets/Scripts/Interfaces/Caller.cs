using UnityEngine;

public class Caller : MonoBehaviour
{
    [SerializeField] private GameObject[] callableObjects;
    private ICallable[] callables;

    protected virtual void Awake()
    {
        if (callableObjects == null || callableObjects.Length == 0)
        {
            Debug.LogError($"{name}: callableObjects array is empty!");
            return;
        }

        callables = new ICallable[callableObjects.Length];

        for (int i = 0; i < callableObjects.Length; i++)
        {
            GameObject obj = callableObjects[i];

            if (obj == null)
            {
                Debug.LogError($"{name}: callableObjects[{i}] is null.");
                continue;
            }

            var callable = obj.GetComponent<ICallable>();
            if (callable == null)
            {
                Debug.LogError($"{obj.name} does not contain an ICallable component.");
            }

            callables[i] = callable;
        }
    }

    public void Call(string state)
    {
        if (callables == null || callables.Length == 0)
        {
            Debug.LogWarning($"{name}: No ICallable instances available to call.");
            return;
        }

        foreach (var c in callables)
        {
            if (c != null)
            {
                c.OnCalled(state);
            }
        }
    }
}
