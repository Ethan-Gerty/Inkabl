using UnityEngine;

public class TestPlayer : MonoBehaviour
{
    private FSAnimator animator;
    [SerializeField] private PlayerAnimations animations;

    private void Awake()
    {
        animator = gameObject.GetComponent<FSAnimator>();
    }

    private void Start()
    {
        animator.Play(animations.idle);
    }

    private void Update()
    {

    }
}

[System.Serializable]
public class PlayerAnimations
{
    [SerializeField] public FSAnimation idle, move, jump, fall;
    [SerializeField] public FSAnimation fallTransition;
}