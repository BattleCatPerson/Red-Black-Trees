using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SearchTestCaseManager : MonoBehaviour
{
    [Serializable]
    public class SearchTestCase
    {
        public List<int> initialKeys;
        public int keySearchBefore;
        public int keyToInsert = -1;
        public int keyToDelete = -1;
        public string description;
    }

    [SerializeField] RedBlackTree redBlackTree;
    [Range(0.5f, 10f), SerializeField] float timeBetweenActions;
    [SerializeField] List<SearchTestCase> testCases;
    [SerializeField] SearchTestCase selectedTestCase;
    [SerializeField] bool searching;
    [SerializeField] GameObject beginSearchButton;
    [SerializeField] GameObject resetButton;
    [SerializeField] TextMeshProUGUI testCaseDescription;
    [SerializeField] Slider speedSlider;
    [SerializeField] TextMeshProUGUI speedText;
    void Start()
    {
        beginSearchButton.SetActive(false);
        resetButton.SetActive(false);
        testCaseDescription.gameObject.SetActive(false);
    }

    void Update()
    {
        timeBetweenActions = Mathf.Lerp(0.5f, 10f, speedSlider.value);
        speedText.text = timeBetweenActions.ToString();
    }
    public void RunTest(int index)
    {
        if (!searching)
        {
            selectedTestCase = testCases[index];
            redBlackTree.ClearTree();
            foreach (int key in selectedTestCase.initialKeys)
            {
                redBlackTree.CreateNodeKey(key);
            }
            beginSearchButton.SetActive(true);
            testCaseDescription.gameObject.SetActive(true);
            testCaseDescription.text = selectedTestCase.description;
        }
    }
    public IEnumerator SearchTest()
    {
        redBlackTree.SearchKey(selectedTestCase.keySearchBefore);
        yield return new WaitForSeconds(timeBetweenActions);
        if (selectedTestCase.keyToDelete != -1)
        {
            redBlackTree.DeleteKey(selectedTestCase.keyToDelete);
            yield return new WaitForSeconds(timeBetweenActions);
            redBlackTree.SearchKey(selectedTestCase.keySearchBefore);
            yield return new WaitForSeconds(timeBetweenActions);
        }
        else if (selectedTestCase.keyToInsert != -1)
        {
            redBlackTree.CreateNodeKey(selectedTestCase.keyToInsert);
            yield return new WaitForSeconds(timeBetweenActions);
            redBlackTree.SearchKey(selectedTestCase.keySearchBefore);
            yield return new WaitForSeconds(timeBetweenActions);
        }
        resetButton.SetActive(true);
    }
    public void StartSearch()
    {
        if (!searching)
        {
            searching = true;
            StartCoroutine(SearchTest());
            beginSearchButton.SetActive(false);
        }
    }
    public void ResetTree()
    {
        searching = false;
        redBlackTree.ClearTree();
        resetButton.SetActive(false);
        testCaseDescription.gameObject.SetActive(false);
    }
}
