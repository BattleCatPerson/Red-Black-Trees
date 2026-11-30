using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DocumentationManager : MonoBehaviour
{
    [SerializeField] Button nextButton;
    [SerializeField] Button previousButton;
    [SerializeField] int index = 0;
    [SerializeField] List<GameObject> texts;
    void Start()
    {
        texts[0].SetActive(true);
        for (int i = 1; i < texts.Count; i++)
        {
            texts[i].SetActive(false);
        }
    }

    void Update()
    {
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
        texts[index].SetActive(false);
        index++;
        texts[index].SetActive(true);
    }

    public void Previous()
    {
        texts[index].SetActive(false);
        index--;
        texts[index].SetActive(true);
    }
}
