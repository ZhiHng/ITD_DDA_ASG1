/*
* Author: Zhi hng
* Date: 9 December 2026
* Description: Script for image tracking
*/

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageTracker : MonoBehaviour
{
    [SerializeField] ARTrackedImageManager trackedImageManager;

    [SerializeField] GameObject arenaPrefab;
    [SerializeField] GameObject cardInfoPrefab;
    [SerializeField] GameObject informationModelPrefab;

    public static GameObject ArenaInstance;
    BoxCollider deployZone;
    HashSet<string> deployedCards = new();
    Dictionary<string, GameObject[]> activeInfos = new Dictionary<string, GameObject[]>();
    bool arenaSpawned = false;
    [Tooltip("0: Game Scene, 1: Info Scene")]
    [SerializeField] int sceneType;
    public bool isInGame = false;

    void OnEnable()
    {
        trackedImageManager.trackablesChanged.AddListener(OnImageChanged);
    }

    void OnDisable()
    {
        trackedImageManager.trackablesChanged.RemoveListener(OnImageChanged);
    }

    void OnImageChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (ARTrackedImage image in args.added)
        {
            HandleTrackedImage(image);
        }

        foreach (ARTrackedImage image in args.updated)
        {
            HandleTrackedImage(image);
        }
    }

    void HandleTrackedImage(ARTrackedImage image)
    {
        string imageName = image.referenceImage.name;

        // Arena Marker

        if (sceneType == 0 && imageName == "Arena" && !arenaSpawned)
        {
            if (image.trackingState == TrackingState.Tracking)
            {
                ArenaInstance = Instantiate(arenaPrefab, image.transform.position, image.transform.rotation);

                arenaSpawned = true;
                GameManager.instance.GameStart(GameManager.instance.playingLevel);
                Debug.Log("Arena Spawned");
            }
            deployZone = ArenaInstance.transform.Find("AllySpawn").GetComponent<BoxCollider>();

            return;
        }

        if (image.trackingState != TrackingState.Tracking)
        {
            deployedCards.Remove(imageName);
            if (activeInfos.TryGetValue(imageName, out GameObject[] info))
            {
                foreach (GameObject obj in info)
                {
                    Destroy(obj);
                }
                activeInfos.Remove(imageName);
            }
            return;
        }

        if ((sceneType == 0 && deployZone == null) || (sceneType == 0 && !isInGame))
        {
            return;
        }

        if (!deployedCards.Contains(imageName))
        {
            if (sceneType == 0)
            {
                Vector3 localPos = deployZone.transform.InverseTransformPoint(image.transform.position);

                bool inDeployZone = Mathf.Abs(localPos.x) <= deployZone.size.x * 0.7f && Mathf.Abs(localPos.z) <= deployZone.size.z * 0.7f;
                if (inDeployZone)
                {
                    if (!SpawnCardUnit(imageName, image.transform.position))
                    {
                        print("Not enough money or spawn limit reached!");
                        return;
                    }
                        
                    deployedCards.Add(imageName);
                }
            }
            else if (sceneType == 1 && imageName != "Arena")
            {
                if (!activeInfos.ContainsKey(imageName))
                {
                    Debug.Log("SPAWNED " + imageName);
                    GameObject info = Instantiate(cardInfoPrefab, image.transform);
                    info.transform.localRotation = Quaternion.Euler(90, 0, 0);
                    info.transform.localPosition = new Vector3(0, 0, -0.2f);
                    info.GetComponent<CardInformationScript>().UpdateCardInfo(imageName);
                    GameObject description = Instantiate(informationModelPrefab, image.transform);
                    Instantiate(CardManager.instance.GetPrefab(imageName, true), description.transform);
                    InformationModelScript infoScript = description.GetComponent<InformationModelScript>();
                    infoScript.cardId = imageName;
                    infoScript.EditDescription();
                    activeInfos.Add(imageName, new GameObject[] { info, description });
                    deployedCards.Add(imageName);
                }
            }
        }
    }

    bool SpawnCardUnit(string imageName, Vector3 cardPosition)
    {
        int cardCost = CardDatabase.cards[imageName].cost;
        if (cardCost <= GameManager.instance.money && GameManager.instance.currentSpawnedUnits < GameManager.instance.maxSpawnedUnits)
        {
            GameManager.instance.money -= cardCost;
            GameManager.instance.totalMoneySpent += cardCost;
            UIManager.instance.UpdateGameUI(true);
        }
        else
        {
            return false;
        }
        
        Vector3 spawnPosition = new Vector3(cardPosition.x, deployZone.bounds.center.y, cardPosition.z);
        Instantiate(GameManager.instance.spawnEffect[0], spawnPosition, Quaternion.identity);
        switch (imageName)
        {
            case "B1":
                CardManager.instance.SpawnUnit(
                    "B1",
                    spawnPosition,
                    true
                );
                break;
            case "B2":
                CardManager.instance.SpawnUnit(
                    "B2",
                    spawnPosition,
                    true
                );
                break;
            case "I1":
                CardManager.instance.SpawnUnit(
                    "I1",
                    spawnPosition,
                    true
                );
                break;

            case "I2":
                CardManager.instance.SpawnUnit(
                    "I2",
                    spawnPosition,
                    true
                );
                break;

            case "I3":
                CardManager.instance.SpawnUnit(
                    "I3",
                    spawnPosition,
                    true
                );
                break;

            case "S1":
                CardManager.instance.SpawnUnit(
                    "S1",
                    spawnPosition,
                    true
                );
                break;

            case "S2":
                CardManager.instance.SpawnUnit(
                    "S2",
                    spawnPosition,
                    true
                );
                break;
        }
        return true;
    }

    void OnDestroy()
    {
        ArenaInstance = null;
    }
}