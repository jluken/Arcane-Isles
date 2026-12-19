using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Waterfall : MonoBehaviour
{
    public GameObject waterfall;

    public List<Character> insideWater;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        insideWater = new List<Character>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<PartyMember>() != null && !insideWater.Contains(other.gameObject.GetComponent<PartyMember>()))
        {
            insideWater.Add(other.gameObject.GetComponent<PartyMember>());
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.GetComponent<PartyMember>() != null && insideWater.Contains(other.gameObject.GetComponent<PartyMember>()))
        {
            insideWater.Remove(other.gameObject.GetComponent<PartyMember>());
        }
    }

    void Update()
    {
       if(insideWater.Contains(PartyController.Instance.activePartyMember)) waterfall.SetActive(false);
       else if (!waterfall.activeSelf) waterfall.SetActive(true);
    }
}
