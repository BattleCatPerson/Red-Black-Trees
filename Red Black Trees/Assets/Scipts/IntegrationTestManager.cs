using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IntegrationTestManager : MonoBehaviour
{
    // this script runs a test suite for integration
    [SerializeField] List<int> initialTree;
    [SerializeField] RedBlackTree redBlackTree;
    [SerializeField] bool working;
    [SerializeField] int selectedIndex;
    [SerializeField] List<string> descriptions;
    [Range(0.5f, 10f), SerializeField] float timeBetweenAction;
    [SerializeField] GameObject beginButton;
    [SerializeField] GameObject resetButton;
    [SerializeField] TextMeshProUGUI testCaseDescription;
    [SerializeField] Slider speedSlider;
    [SerializeField] TextMeshProUGUI speedText;
    [SerializeField] TextMeshProUGUI traversalResultText;
    void Start()
    {
        beginButton.SetActive(false);
        resetButton.SetActive(false);
        testCaseDescription.gameObject.SetActive(false);
        traversalResultText.gameObject.SetActive(false);
    }

    void Update()
    {
        // adjusts the speed between actions with a slider
        timeBetweenAction = Mathf.Lerp(0.5f, 10f, speedSlider.value);
        speedText.text = timeBetweenAction.ToString();
    }
    public void RunTest(int index)
    {
        // method is called by a button in the scene to show a preview of the test case
        if (!working)
        {
            redBlackTree.ClearTree();
            beginButton.SetActive(true);
            testCaseDescription.gameObject.SetActive(true);
            selectedIndex = index;
            testCaseDescription.text = descriptions[index];
        }
    }
    public void Begin()
    {
        // method is called by a button in the scene to begin the test case after the preview
        if (!working)
        {
            working = true;
            traversalResultText.gameObject.SetActive(true);
            if (selectedIndex == 0)
            {
                StartCoroutine(TestCase1());
            }
            else if (selectedIndex == 1)
            {
                StartCoroutine(TestCase2());
            }
            else if (selectedIndex == 2)
            {
                StartCoroutine(TestCase3());
            }
            beginButton.SetActive(false);
        }
    }
    // Test case 1: performs a sequence of tree operations with delays between
    public IEnumerator TestCase1()
    {
        List<int> keys = new List<int>() { 1, 2, 3, 4, 5 };
        foreach (int key in keys)
        {
            redBlackTree.CreateNodeKey(key);
            yield return new WaitForSeconds(timeBetweenAction);
        }
        redBlackTree.SearchKey(4);
        yield return new WaitForSeconds(timeBetweenAction * 2);
        redBlackTree.InOrder();
        while (redBlackTree.Traversing)
        {
            yield return null;
        }
        redBlackTree.DeleteKey(3);
        yield return new WaitForSeconds(timeBetweenAction);
        redBlackTree.DeleteKey(4);
        yield return new WaitForSeconds(timeBetweenAction);
        redBlackTree.SearchKey(4);
        yield return new WaitForSeconds(timeBetweenAction * 2);
        redBlackTree.InOrder();
        while (redBlackTree.Traversing)
        {
            yield return null;
        }
        redBlackTree.CreateNodeKey(4);
        yield return new WaitForSeconds(timeBetweenAction);
        redBlackTree.SearchKey(4);
        yield return new WaitForSeconds(timeBetweenAction);
        resetButton.SetActive(true);
    }
    // Test case 2: performs a sequence of tree operations with delays between
    public IEnumerator TestCase2()
    {
        List<int> keys = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10};
        foreach (int key in keys)
        {
            redBlackTree.CreateNodeKey(key);
            yield return new WaitForSeconds(timeBetweenAction);
        }
        redBlackTree.InOrder();
        while (redBlackTree.Traversing)
        {
            yield return null;
        }
        for (int i = 0; i < 5; i++)
        {
            redBlackTree.DeleteKey(keys[i]);
            yield return new WaitForSeconds(timeBetweenAction);
        }
        redBlackTree.SearchKey(10);
        yield return new WaitForSeconds(timeBetweenAction * 2);
        redBlackTree.InOrder();
        while (redBlackTree.Traversing)
        {
            yield return null;
        }
        for (int i = 0; i < 5; i++)
        {
            redBlackTree.CreateNodeKey(keys[i]);
            yield return new WaitForSeconds(timeBetweenAction);
        }
        redBlackTree.SearchKey(1);
        yield return new WaitForSeconds(timeBetweenAction);
        resetButton.SetActive(true);
    }
    // Test case 3: performs a sequence of tree operations with delays between
    public IEnumerator TestCase3()
    {
        List<int> keys = new List<int>() { 41, 38, 31, 12, 19, 8};
        foreach (int key in keys)
        {
            redBlackTree.CreateNodeKey(key);
            yield return new WaitForSeconds(timeBetweenAction);
        }
        redBlackTree.InOrder();
        while (redBlackTree.Traversing)
        {
            yield return null;
        }
        redBlackTree.SearchKey(38);
        yield return new WaitForSeconds(timeBetweenAction);
        redBlackTree.DeleteKey(38);
        yield return new WaitForSeconds(timeBetweenAction);
        redBlackTree.SearchKey(38);
        yield return new WaitForSeconds(timeBetweenAction * 2);
        redBlackTree.InOrder();
        while (redBlackTree.Traversing)
        {
            yield return null;
        }
        resetButton.SetActive(true);
    }
    public void ResetTree()
    {
        // this method is called by a button in the scene to reset the tree
        working = false;
        redBlackTree.ClearTree();
        resetButton.SetActive(false);
        testCaseDescription.gameObject.SetActive(false);
        traversalResultText.gameObject.SetActive(false);
        traversalResultText.text = "";
    }
}
