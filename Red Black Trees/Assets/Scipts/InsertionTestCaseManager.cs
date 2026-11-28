using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InsertionTestCaseManager : MonoBehaviour
{
    [Serializable]
    public class InsertTestCase
    {
        public List<int> keysToInsert;
    }
    [SerializeField] List<InsertTestCase> testCases;
    [SerializeField] RedBlackTree redBlackTree;
    [SerializeField] float timeBetweenInsertions;
    public void RunTestCase(int index)
    {
        redBlackTree.ClearTree();
        List<int> testCase = testCases[index].keysToInsert;
        StartCoroutine(InsertKeys(testCase));
    }
    public IEnumerator InsertKeys(List<int> keys)
    {
        foreach (int k in keys)
        {
            redBlackTree.CreateNodeKey(k);
            yield return new WaitForSeconds(timeBetweenInsertions);
        }
    }
}
