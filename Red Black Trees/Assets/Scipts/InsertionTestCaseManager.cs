using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InsertionTestCaseManager : MonoBehaviour
{
    [Serializable]
    public class InsertTestCase // this test case contains keys to insert
    {
        public List<int> keysToInsert;
        public string description;
    }
    [SerializeField] List<InsertTestCase> testCases;
    [SerializeField] InsertTestCase selectedTestCase;
    [SerializeField] RedBlackTree redBlackTree;
    [Range(0.5f, 10f), SerializeField] float timeBetweenInsertions;
    [SerializeField] Slider speedSlider;
    [SerializeField] TextMeshProUGUI speedText;
    [SerializeField] bool inserting;
    [SerializeField] GameObject beginInsertionButton;
    [SerializeField] GameObject resetButton;
    [SerializeField] TextMeshProUGUI testCaseDescription;
    private void Start()
    {
        beginInsertionButton.SetActive(false);
        resetButton.SetActive(false);
        testCaseDescription.gameObject.SetActive(false);
    }
    void Update()
    {
        // speed is set based on a slider
        timeBetweenInsertions = Mathf.Lerp(0.5f, 10f, speedSlider.value);
        speedText.text = timeBetweenInsertions.ToString();
    }
    public void RunTestCase(int index)
    {
        // begins preview of test case, called by button in scene
        if (!inserting)
        {
            selectedTestCase = testCases[index];
            testCaseDescription.gameObject.SetActive(true);
            testCaseDescription.text = selectedTestCase.description;
            beginInsertionButton.gameObject.SetActive(true);
        }
    }
    public IEnumerator InsertKeys(List<int> keys)
    {
        // inserts keys in test case with a delay between each
        foreach (int k in keys)
        {
            redBlackTree.CreateNodeKey(k);
            yield return new WaitForSeconds(timeBetweenInsertions);
        }
        resetButton.SetActive(true);
    }
    public void StartInsertion()
    {
        // begins test case after preview
        if (!inserting)
        {
            StartCoroutine(InsertKeys(selectedTestCase.keysToInsert));
            beginInsertionButton.gameObject.SetActive(false);
            inserting = true;
        }
    }
    public void Reset()
    {
        // resets tree
        inserting = false;
        resetButton.SetActive(false);
        redBlackTree.ClearTree();
        testCaseDescription.gameObject.SetActive(false);
    }
}
