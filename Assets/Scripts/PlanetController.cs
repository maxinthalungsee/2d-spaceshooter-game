using UnityEngine;
using System.Collections.Generic;

public class PlanetComtroller : MonoBehaviour
{
    public GameObject[] Planets;
    Queue<GameObject> availablePlanets = new Queue<GameObject>();
    void Start()
    {
        //add the planets to the Queue (Enqueue them)
        availablePlanets.Enqueue(Planets[0]);
        availablePlanets.Enqueue(Planets[1]);
        availablePlanets.Enqueue(Planets[2]);
        InvokeRepeating("MovePlanetDown", 0, 20f);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    //so that the planet starts scrolling down the screen
    void MovePlanetDown()
    {
        EnqueuePlanets();

        //if the Queue is empty, then return
        if (availablePlanets.Count == 0)
            return;

        //get a planet from the queue
        GameObject aPlanet = availablePlanets.Dequeue();

        //set the planet isMoving flag to true
        aPlanet.GetComponent<Planet>().isMoving = true;
    }
    void EnqueuePlanets()
    {
        foreach (GameObject aPlanet in Planets)
        {
            //if the planet is below the screen, and the planet is not moving
            if ((aPlanet.transform.position.y < 0) && (!aPlanet.GetComponent<Planet>().isMoving))
            {
                //reset the planet position
                aPlanet.GetComponent<Planet>().ResetPosition();

                //Enqueue the planet
                availablePlanets.Enqueue(aPlanet);
            }
        }
    }
}
