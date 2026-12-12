using UnityEngine;

public class CharacterRunController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private string runParameterName = "IsRunning";

    private int runParamHash;
    private bool isRunning;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        runParamHash = Animator.StringToHash(runParameterName);
    }

    public void StartRun()
    {
        isRunning = true;
        animator.SetBool(runParamHash, true);
    }

    public void EndRun()
    {
        isRunning = false;
        animator.SetBool(runParamHash, false);
    }

    public void ToggleRun()
    {
        isRunning = !isRunning;
        animator.SetBool(runParamHash, isRunning);
    }
}