using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using System;
using System.Linq;
public class effectanimationsscript : MonoBehaviour
{
    public Animator anna;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anna = this.gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
