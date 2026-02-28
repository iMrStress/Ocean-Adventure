using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
public class TimeManager : MonoBehaviour
{
    public Text timeText;
    private float time;

    // Update is called once per frame
    void Update()
    {
        if(GameObject.FindGameObjectsWithTag("Player") != null) 
        {
            time += 1 * Time.deltaTime;
            timeText.text = ((int)time).ToString();

        }
    }
}
