using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DocumentationManager : MonoBehaviour
{
    // this script scross between multiple text objects
    [SerializeField] Button nextButton;
    [SerializeField] Button previousButton;
    [SerializeField] int index = 0;
    [SerializeField] List<GameObject> texts;
    void Start()
    {
        // sets the first text as active and the rest as inactive
        texts[0].SetActive(true);
        for (int i = 1; i < texts.Count; i++)
        {
            texts[i].SetActive(false);
        }
    }

    void Update()
    {
        // enables the next and previous buttons based on whether you should be able to press them
        if (index == 0)
        {
            previousButton.interactable = false;
        }
        else if (index == texts.Count - 1)
        {
            nextButton.interactable = false;
        }
        else
        {
            previousButton.interactable = true;
            nextButton.interactable = true;
        }
    }

    public void Next()
    {
        // enables next text, disables current text
        texts[index].SetActive(false);
        index++;
        texts[index].SetActive(true);
    }

    public void Previous()
    {
        // enables previous text, disables current text
        texts[index].SetActive(false);
        index--;
        texts[index].SetActive(true);
    }
}
