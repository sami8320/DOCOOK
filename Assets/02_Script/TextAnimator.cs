using UnityEngine;
using TMPro;
using System.Collections;

[RequireComponent(typeof(TMP_Text))]
public class TextAnimator : MonoBehaviour
{
    [SerializeField] private TMP_Text textTarget;

    [SerializeField] private float characterDelay = 0.04f;

    private Coroutine typingCoroutine;

    private void Awke()
    {
        textTarget = GetComponent<TMP_Text>();
    }

    public void Play(string message)
    {
        textTarget = GetComponent<TMP_Text>();
    }
}
