using UnityEngine;
using UnityEngine.UI;

public class TabButtonInt : MonoBehaviour
{

    Button btn;
    TabController tabHandler; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //btn = GetComponent<Button>();
        //tabHandler = GetComponentInParent<TabController>();
        //btn.onClick.AddListener(OnPushed);
    }

    public void OnPushed()
    {
        tabHandler = GetComponentInParent<TabController>();
        int index = transform.GetSiblingIndex();
        //print("Btns sent number " + index.ToString());
        tabHandler.ActivateTab(index);

    }
}
