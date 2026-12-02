using System;
using UnityEngine;

public class LineEffect : MonoBehaviour
{

    public GameObject Line;

    internal Vector2 StartLocation;
    internal Vector2 EndLocation;
    internal float totalTime;
    internal float currentTime;

    internal float extraTime;
    internal float travelTime;
    internal float timemult;
    internal float distance;
    internal bool stretch;
    internal GameObject head;

    Action PlayHitSound;
    Action CreateHitEffect;

    // Remember to set Sprites pivot point to bottom center in sprite editor.
    public void Setup(Vec2i startLocation, Vec2i endLocation, Actor_Unit target, Action hitSound, Action hitEffect, float traveltime = 0f, float timemultiplier = 1f, bool shouldstretch = false, GameObject headPrefab = null)
    {
        travelTime = traveltime;
        timemult = timemultiplier;

        GeneralSetup(startLocation, endLocation);

        stretch = shouldstretch;

        head = headPrefab;

        PlayHitSound = hitSound;
        CreateHitEffect = hitEffect;
    }

    private void GeneralSetup(Vec2i startLocation, Vec2i endLocation)
    {
        StartLocation = startLocation;
        EndLocation = endLocation;
        Line.transform.position = StartLocation;
        distance = startLocation.GetDistance(endLocation);
        //Debug.Log(distance);
        currentTime = 0;
        totalTime = 0.25f * timemult;

        float angle = 90 + (float)(Math.Atan2(startLocation.y - endLocation.y, startLocation.x - endLocation.x) * 180 / Math.PI);
        Line.transform.localRotation = Quaternion.Euler(0, 0, angle);

        if (head != null)
            head.transform.localRotation = Quaternion.Euler(0, 0, angle);

    }



    private void Update()
    {
        if (State.GameManager.TacticalMode.PausedText.activeSelf)
            return;
        if (State.GameManager.CurrentScene != State.GameManager.TacticalMode)
        {
            Destroy(gameObject);
            return;
        }
        currentTime += Time.deltaTime;
        if (stretch)
        {
            if (0 <= travelTime)
            {
                Line.transform.localScale = new Vector3(Line.transform.localScale.x, distance, Line.transform.localScale.z);
            }
            else
            {
                Line.transform.localScale = new Vector3(Line.transform.localScale.x, Mathf.Lerp(0, distance, currentTime / travelTime), Line.transform.localScale.z);
            }
        }
        else // Adjust size
        {
            if (0 <= travelTime)
            {
                Line.GetComponent<SpriteRenderer>().size = new Vector2(1, distance);
            }
            else
            {
                Line.GetComponent<SpriteRenderer>().size = new Vector2(1, Mathf.Lerp(0, distance, currentTime / travelTime));
            }
        }
        if (head != null)
        {
            head.transform.localPosition = new Vector3(EndLocation.x, EndLocation.y, Line.transform.localPosition.z);
        }
        //Line.transform.localPosition = new Vector2(StartLocation.x, StartLocation.y + (Mathf.Lerp(0, distance, currentTime / totalTime) - 1)/2);
        if (currentTime > totalTime)
        {
            PlayHitSound?.Invoke();
            CreateHitEffect?.Invoke();
        }
        if (currentTime > totalTime + extraTime)
        {
            Destroy(gameObject);
        }
    }

}

