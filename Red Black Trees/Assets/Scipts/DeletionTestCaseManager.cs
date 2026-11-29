using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeletionTestCaseManager : MonoBehaviour
{
    [Serializable]
    public class DeletionTestCase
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
        timeBetweenDeletion = Mathf.Lerp(0.5f, 10f, speedSlider.value);
        speedText.text = timeBetweenDeletion.ToString();
    }
    public void RunTest(int index)
    {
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
        if (!removing)
        {
            removing = true;
            StartCoroutine(Delete());
            beginDeletionButton.SetActive(false);
        }
    }
    public IEnumerator Delete()
    {
        foreach (int key in selectedTestCase.keysToRemove)
        {
            redBlackTree.DeleteKey(key);
            yield return new WaitForSeconds(timeBetweenDeletion);
        }
        resetButton.SetActive(true);
    }
    public void ResetTree()
    {
        removing = false;
        redBlackTree.ClearTree();
        resetButton.SetActive(false);
        testCaseDescription.gameObject.SetActive(false);
    }
}
