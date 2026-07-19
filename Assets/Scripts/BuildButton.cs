using UnityEngine;

public class BuildButton : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private int cost = 100;

    public void SelectBuild()
    {
        if (BuildManager.Instance == null)
        {
            return;
        }

        BuildManager.Instance.SelectBuild(prefab, cost);
    }
}