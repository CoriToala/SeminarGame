using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class TabController : MonoBehaviour
{
    [SerializeField] private List<Image> tabImages = new List<Image>();
    [SerializeField] private GameObject tabImagePrefab;
    [SerializeField] private Transform pagesParent;
    public List<GameObject> pages = new List<GameObject>();
    int character;
    
    public void updateTabs()
    {
        int pageCount = pagesParent.childCount;
        //print("Called Update Tabs");
        for(int i = 0; i < pageCount; i++){
            //print(i.ToString());
            Transform child = pagesParent.GetChild(i);
            GameObject page = child.gameObject;

            GameObject tabObj = Instantiate(tabImagePrefab, transform);

            TextMeshProUGUI invName = tabObj.GetComponentInChildren<TextMeshProUGUI>();
            invName.text = page.name;

            Image tabImage = tabObj.GetComponent<Image>();
            tabImages.Add(tabImage);
        }

        if(pages.Count == pageCount)
            {
                //print(pages.Count.ToString() + " " + pageCount.ToString());
                //print("Only first tab set active");
                ActivateTab(0);
            }
    }

    public void ActivateTab(int tabNo)
    {
        //print("Recieved number " + tabNo.ToString());
        for(int i = 0; i < pages.Count; i++)
        {
            pages[i].SetActive(false);
            tabImages[i].color = Color.grey;
        }

        pages[tabNo].SetActive(true);
        tabImages[tabNo].color = Color.white;

        character = tabNo;
    }

    public int GetPage()
    {
        return character;
    }
}
