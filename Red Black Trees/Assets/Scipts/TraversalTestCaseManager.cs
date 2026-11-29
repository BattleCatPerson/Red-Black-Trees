using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TraversalTestCaseManager : MonoBehaviour
{
    [Serializable]
    public class TraversalTestCase
    {
        public List<int> initialKeys;
        public string description;
    }

    [SerializeField] RedBlackTree redBlackTree;
    [SerializeField] List<TraversalTestCase> testCases;
    [SerializeField] TraversalTestCase selectedTestCase;
    [SerializeField] bool traversing;
    [SerializeField] GameObject beginTraverseButton;
    [SerializeField] GameObject resetButton;
    [SerializeField] GameObject traversalResultText;
    [SerializeField] TextMeshProUGUI testCaseDescription;
    void Start()
    {
        beginTraverseButton.SetActive(false);
        resetButton.SetActive(false);
        testCaseDescription.gameObject.SetActive(false);
        traversalResultText.SetActive(false);
    }
    public void RunTest(int index)
    {
        if (!traversing)
        {
            selectedTestCase = testCases[index];
            redBlackTree.ClearTree();
            foreach (int key in selectedTestCase.initialKeys)
            {
                redBlackTree.CreateNodeKey(key);
            }
            beginTraverseButton.SetActive(true);
            testCaseDescription.gameObject.SetActive(true);
            testCaseDescription.text = selectedTestCase.description;
        }
    }
    public IEnumerator TraversalTest()
    {
        redBlackTree.InOrder();
        traversalResultText.SetActive(true);
        while (redBlackTree.Traversing)
        {
            yield return null;
        }
        resetButton.SetActive(true);
    }
    public void StartTraversal()
    {
        if (!traversing)
        {
            traversing = true;
            StartCoroutine(TraversalTest());
            beginTraverseButton.SetActive(false);
        }
    }
    public void ResetTree()
    {
        traversing = false;
        redBlackTree.ClearTree();
        resetButton.SetActive(false);
        traversalResultText.SetActive(false);
        testCaseDescription.gameObject.SetActive(false);
    }
}
