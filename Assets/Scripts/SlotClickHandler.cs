
using System.Diagnostics;
using UnityEngine;

public class SlotClickHandler : MonoBehaviour
{
    public int column;

    private void OnMouseDown()
    {
        UnityEngine.Debug.Log("Clicked column: " + column);

        GameManager.Instance.DropDisc(column);
    }
}
