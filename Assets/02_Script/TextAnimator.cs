using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class TextAnimator : MonoBehaviour
{
    public static TextAnimator Instance;

    private void Awake()
    {
        Instance = this;
    }
}
