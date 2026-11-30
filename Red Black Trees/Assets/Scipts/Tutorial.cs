using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tutorial : MonoBehaviour
{
    // this code controls the tutorial in the free play scene
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] float timeBetweenCharacters;
    [SerializeField] string initialLine;
    [SerializeField] List<string> tutorialLines;
    [SerializeField] int tutorialIndex;
    [SerializeField] Animator animator;
    [SerializeField] GameObject hideButton;
    [SerializeField] GameObject showButton;
    void Start()
    {
        // makes character say starting line
        StartCoroutine(PlayLine(initialLine));
        showButton.SetActive(false);
    }

    public IEnumerator PlayLine(string line)
    {
        // adds characters to text box until the end of the string is reached
        animator.SetBool("Talking", true);
        text.text = "";
        int index = 0;
        while (index < line.Length)
        {
            text.text += line[index];
            index++;
            yield return new WaitForSeconds(timeBetweenCharacters);
        }
        animator.SetBool("Talking", false);
    }
    public void PlayTutorial()
    {
        // this method is called with a button in the scene and plays the next tutorial line
        StopAllCoroutines();
        if (tutorialIndex < tutorialLines.Count)
        {
            StartCoroutine(PlayLine(tutorialLines[tutorialIndex]));
            tutorialIndex++;
        }
        else
        {
            tutorialIndex = 0;
            StartCoroutine(PlayLine(initialLine));
        }

    }
    public void Hide()
    {
        // hides the tutorial (called by a button in the scene)
        tutorialIndex = 0;
        text.text = initialLine;
        gameObject.SetActive(false);
        showButton.SetActive(true);
        hideButton.SetActive(false);
    }
    public void Show()
    {
        // shows the tutorial (called by a button in the scene)
        gameObject.SetActive(true);
        showButton.SetActive(false);
        hideButton.SetActive(true);
    }
}
