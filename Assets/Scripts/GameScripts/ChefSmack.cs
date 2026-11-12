using UnityEngine;

public class ChefSmack : MonoBehaviour
{
    [SerializeField] private InputReader input;
    [SerializeField] private Animator animator; // can leave this empty

    private static readonly int SmackTrigger = Animator.StringToHash("Smack");

    private void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        if (input != null) input.LanePressed += Smack;
    }

    private void OnDisable()
    {
        if (input != null) input.LanePressed -= Smack;
    }

    private void Smack(int lane)
    {
        if (animator != null) animator.SetTrigger(SmackTrigger);
    }
}
