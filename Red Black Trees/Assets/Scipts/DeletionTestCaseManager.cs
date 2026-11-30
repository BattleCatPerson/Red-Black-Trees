using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeletionTestCaseManager : MonoBehaviour
{
    [Serializable]
    public class DeletionTestCase // this test case has an initial tree and the keys to remove
    {
        public List<int> treeKeys;
        public List<int> keysToRemove;
        public string description;
    }

    [SerializeField] List<int> initialTree;
    [SerializeField] List<DeletionTestCase> testCases;
    [SerializeField] DeletionTestCase selectedTestCase;
    [SerializeField] RedBlackTree redBlackTree;
    [SerializeField] bool removing;
    [Range(0.5f, 10f), SerializeField] float timeBetweenDeletion;
    [SerializeField] GameObject beginDeletionButton;
    [SerializeField] GameObject resetButton;
    [SerializeField] TextMeshProUGUI testCaseDescription;
    [SerializeField] Slider speedSlider;
    [SerializeField] TextMeshProUGUI speedText;
    void Start()
    {
        beginDeletionButton.SetActive(false);
        resetButton.SetActive(false);
        testCaseDescription.gameObject.SetActive(false);
    }

    void Update()
    {
        // speed set based off slider
        timeBetweenDeletion = Mathf.Lerp(0.5f, 10f, speedSlider.value);
        speedText.text = timeBetweenDeletion.ToString();
    }
    public void RunTest(int index)
    {
        // begins preview of test case, called by button in scene
        if (!removing)
        {
            selectedTestCase = testCases[index];
            redBlackTree.ClearTree();
            foreach (int key in selectedTestCase.treeKeys)
            {
                redBlackTree.CreateNodeKey(key);
            }
            beginDeletionButton.SetActive(true);
            testCaseDescription.gameObject.SetActive(true);
            testCaseDescription.text = selectedTestCase.description;
        }
    }
    public void BeginDeletion()
    {
        // starts test case after preview, called by button in scene
        if (!removing)
        {
            removing = true;
            StartCoroutine(Delete());
            beginDeletionButton.SetActive(false);
        }
    }
    public IEnumerator Delete()
    {
        // deletes each key from the tree with a delay in between each deletion
        foreach (int key in selectedTestCase.keysToRemove)
        {
            redBlackTree.DeleteKey(key);
            yield return new WaitForSeconds(timeBetweenDeletion);
        }
        resetButton.SetActive(true);
    }
    public void ResetTree()
    {
        // resets the tree
        removing = false;
        redBlackTree.ClearTree();
        resetButton.SetActive(false);
        testCaseDescription.gameObject.SetActive(false);
    }
}
