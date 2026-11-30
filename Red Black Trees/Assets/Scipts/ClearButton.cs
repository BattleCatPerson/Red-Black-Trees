using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearButton : MonoBehaviour
{
    // this script plays a curtain falling animation in the free play scene
    [SerializeField] Animator animator;
    [SerializeField] bool clearing;
    [SerializeField] RedBlackTree tree;
    public void BeginClear()
    {
        if (!clearing)
        {
            animator.SetTrigger("Curtain");
        }
    }
    public void Clear()
    {
        tree.ClearTree();
    }
}
