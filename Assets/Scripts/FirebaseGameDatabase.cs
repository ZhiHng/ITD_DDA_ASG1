/*
* Author: Zhi hng
* Date: 7 December 2026
* Description: CRUD operations for user data in Firebase Realtime Database
*/

using UnityEngine;
using Firebase.Database;
using Firebase.Extensions;
using TMPro;
using System;

public class FirebaseGameDatabase : MonoBehaviour
{
    DatabaseReference databaseReference;
    [SerializeField] TMP_InputField usernameInputField;
    void Start()
    {
        databaseReference = FirebaseDatabase.GetInstance("https://speedy-sushi-ar-default-rtdb.asia-southeast1.firebasedatabase.app").RootReference;
        print("User data written to Firebase Realtime Database.");
        //FirebaseDatabase.DefaultInstance.GetReference("users").ValueChanged += HandleDataChanged;
    }
    public void WriteNewUser(string userId, string username)
    {
        User user = new User(username);
        string json = JsonUtility.ToJson(user);

        databaseReference.Child("users").Child(userId).SetRawJsonValueAsync(json);
        databaseReference.Child("users").Child(userId).Child("accountCreationDate").SetValueAsync(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
    }
    public void ChangeUsername(string currentUserId, string newUsername)
    {
        databaseReference.Child("users").Child(currentUserId).Child("username").SetValueAsync(newUsername);
    }
    public void DeleteUser(string currentUserId)
    {
        databaseReference.Child("users").Child(currentUserId).RemoveValueAsync();
    }
    public void ReadUserData(string currentUserId)
    {
        databaseReference.Child("users").Child(currentUserId).GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError("Error retrieving data from Firebase: " + task.Exception);
                UIManager.instance.ShowMessage(0, "Error logging in, please try again later.", new Vector2(100, 100), 2f, 2f, 50);
                UIManager.instance.PlayAudioClip(10);
            }
            else if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                if (snapshot.Exists)
                {
                    string username = snapshot.Child("username").Value.ToString();
                    int level = int.Parse(snapshot.Child("level").Value.ToString());
                    int experience = int.Parse(snapshot.Child("experience").Value.ToString());
                    int gameLevel = int.Parse(snapshot.Child("gameLevel").Value.ToString());
                    Debug.Log($"User ID: {currentUserId}, Username: {username}, Level: {level}, Experience: {experience}, Game Level: {gameLevel}");
                    GameManager.instance.userId = currentUserId;
                    GameManager.instance.username = username;
                    GameManager.instance.level = level;
                    GameManager.instance.experience = experience;
                    GameManager.instance.gameLevel = gameLevel;
                    UIManager.instance.SwitchMenu(1);
                }
                else
                {
                    Debug.Log($"User ID: {currentUserId} does not exist in the database.");
                }
            }
        });
    }

    public void ContinueAsGuest()
    {
        GameManager.instance.userId = "Guest";
        GameManager.instance.username = "Guest";
        GameManager.instance.level = 1;
        GameManager.instance.experience = 0;
        GameManager.instance.gameLevel = 0;
        UIManager.instance.SwitchMenu(1);
    }
    void HandleDataChanged(object sender, ValueChangedEventArgs e)
    {
        if (e.DatabaseError != null)
        {
            Debug.LogError("Error retrieving username data from Firebase: " + e.DatabaseError.Message);
            return;
        }

        if (e.Snapshot.Exists)
        {
            string username = e.Snapshot.Value.ToString();
            Debug.Log("Username changed: " + username);
        }
    }

    public void UpdateDatabase(string currentUserId, int level, int experience, int gameLevel, bool isNewHighScore, float baseHealth, int totalSpawnedUnits, int merges, int totalMoneyEarned, int totalMoneySpent, bool isWin)
    {
        if (currentUserId == "" || currentUserId == "Guest")
            return;

        databaseReference.Child("users").Child(currentUserId).Child("level").SetValueAsync(level);
        databaseReference.Child("users").Child(currentUserId).Child("experience").SetValueAsync(experience);
        databaseReference.Child("users").Child(currentUserId).Child("gameLevel").SetValueAsync(gameLevel);
        databaseReference.Child("users").Child(currentUserId).Child("lastCompletedGame").SetValueAsync(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        databaseReference.Child("users").Child(currentUserId).Child("gamesPlayed").RunTransaction(mutableData =>
        {
            int currentGamesPlayed = 0;
            if (mutableData.Value != null)
            {
                currentGamesPlayed = Convert.ToInt32(mutableData.Value);
            }
            mutableData.Value = currentGamesPlayed + 1;
            return TransactionResult.Success(mutableData);
        });
        if (isNewHighScore)
        {
            databaseReference.Child("users").Child(currentUserId).Child("healthRemaining").RunTransaction(mutableData =>
            {
                int currentHighScore = 0;
                if (mutableData.Value != null)
                {
                    currentHighScore = Convert.ToInt32(mutableData.Value);
                }
                if (baseHealth > currentHighScore)
                {
                    mutableData.Value = baseHealth;
                }
                return TransactionResult.Success(mutableData);
            });
        }
        databaseReference.Child("users").Child(currentUserId).Child("totalSpawnedUnits").RunTransaction(mutableData =>
        {
            int currentTotalSpawnedUnits = 0;
            if (mutableData.Value != null)
            {
                currentTotalSpawnedUnits = Convert.ToInt32(mutableData.Value);
            }
            mutableData.Value = currentTotalSpawnedUnits + totalSpawnedUnits;
            return TransactionResult.Success(mutableData);
        });
        databaseReference.Child("users").Child(currentUserId).Child("totalMerges").RunTransaction(mutableData =>
        {
            int currentTotalMerges = 0;
            if (mutableData.Value != null)
            {
                currentTotalMerges = Convert.ToInt32(mutableData.Value);
            }
            mutableData.Value = currentTotalMerges + merges;
            return TransactionResult.Success(mutableData);
        });
        databaseReference.Child("users").Child(currentUserId).Child("totalMoneyEarned").RunTransaction(mutableData =>
        {
            int currentTotalMoneyEarned = 0;
            if (mutableData.Value != null)
            {
                currentTotalMoneyEarned = Convert.ToInt32(mutableData.Value);
            }
            mutableData.Value = currentTotalMoneyEarned + totalMoneyEarned;
            return TransactionResult.Success(mutableData);
        });
        databaseReference.Child("users").Child(currentUserId).Child("totalMoneySpent").RunTransaction(mutableData =>
        {
            int currentTotalMoneySpent = 0;
            if (mutableData.Value != null)
            {
                currentTotalMoneySpent = Convert.ToInt32(mutableData.Value);
            }
            mutableData.Value = currentTotalMoneySpent + totalMoneySpent;
            return TransactionResult.Success(mutableData);
        });
        if (isWin)
        {
            databaseReference.Child("users").Child(currentUserId).Child("gamesWon").RunTransaction(mutableData =>
            {
                int currentGamesWon = 0;
                if (mutableData.Value != null)
                {
                    currentGamesWon = Convert.ToInt32(mutableData.Value);
                }
                mutableData.Value = currentGamesWon + 1;
                return TransactionResult.Success(mutableData);
            });
        }
        else
        {
            databaseReference.Child("users").Child(currentUserId).Child("gamesLost").RunTransaction(mutableData =>
            {
                int currentGamesLost = 0;
                if (mutableData.Value != null)
                {
                    currentGamesLost = Convert.ToInt32(mutableData.Value);
                }
                mutableData.Value = currentGamesLost + 1;
                return TransactionResult.Success(mutableData);
            });
        }
    }
}