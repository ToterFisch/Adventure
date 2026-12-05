using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using System.Data;
public class spelluiinvscript : MonoBehaviour , IPointerEnterHandler, IPointerExitHandler
{
    public MainMagicUIScript.Spell das;
    public TMP_Text name;
    public TMP_Text description;
    public TMP_Text cooldown;
    public Image bild;
    public playermovement uiman;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uiman = GameObject.Find("Player").GetComponent<playermovement>();
    }

    // Update is called once per frame
    void Update()
    {
        name.text = das.name;
        description.text = das.description;
        cooldown.text = "cooldown: "+das.cooldown.ToString();
        bild.sprite = das.bild;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        uiman.currentspell = das;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        uiman.currentspell = null;
    }
}
