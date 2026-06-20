using System.Collections;
using UnityEngine;

public class StackController : MonoBehaviour
{
    [SerializeField] private StackPartController[] stackPartControllers = null;
    public void ShatterAllParts()
    {
        if(transform.position != null)
        {
            transform.parent = null;
            FindAnyObjectByType<Ball>().IncreaseBrokenStacks();
        }
        foreach (StackPartController stackPartController in stackPartControllers)
        {
            stackPartController.Shatter();
        }
        StartCoroutine(RemoveParts());
    }
    private IEnumerator RemoveParts()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
