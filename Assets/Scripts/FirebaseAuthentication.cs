/*
* Author: Zhi hng
* Date: 7 December 2026
* Description: Handles authentication then calls the database to read/write user data
*/

using UnityEngine;
using Firebase.Auth;
using Firebase.Extensions;
using TMPro;
using Firebase;

public class FirebaseAuthentication : MonoBehaviour
{
    public TMP_InputField emailInputField;
    public TMP_InputField passwordInputField;
    public TMP_InputField usernameInputField;
    [SerializeField] FirebaseGameDatabase gameDatabase;

    public void SignUp()
    {
        if (usernameInputField.text.Length == 0)
        {
            UIManager.instance.ShowMessage(0, "Please enter a username.", new Vector2(250, 820), 2f, 2f, 40);
            UIManager.instance.PlayAudioClip(10);
            return;
        }
        var createTask = FirebaseAuth.DefaultInstance.CreateUserWithEmailAndPasswordAsync(emailInputField.text, passwordInputField.text);
        createTask.ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("SignUp was canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                FirebaseException firebaseException = task.Exception.GetBaseException() as FirebaseException;

                if (firebaseException != null)
                {
                    AuthError errorCode = (AuthError)firebaseException.ErrorCode;

                    switch (errorCode)
                    {
                        case AuthError.InvalidEmail:
                            UIManager.instance.ShowMessage(0, "Invalid email format.", new Vector2(250, 1290), 2f, 2f, 40);
                            break;

                        case AuthError.EmailAlreadyInUse:
                            UIManager.instance.ShowMessage(0, "Email already registered.", new Vector2(250, 1290), 2f, 2f, 40);
                            break;

                        case AuthError.WeakPassword:
                            UIManager.instance.ShowMessage(0, "Password is too weak.", new Vector2(250, 1050), 2f, 2f, 40);
                            break;

                        case AuthError.MissingEmail:
                            UIManager.instance.ShowMessage(0, "Email is required.", new Vector2(250, 1290), 2f, 2f, 40);
                            break;

                        case AuthError.MissingPassword:
                            UIManager.instance.ShowMessage(0, "Password is required.", new Vector2(250, 1050), 2f, 2f, 40);
                            break;

                        case AuthError.NetworkRequestFailed:
                            UIManager.instance.ShowMessage(0, "Network error. Please check your connection.", new Vector2(100, 1700), 2f, 2f, 40);
                            break;

                        case AuthError.TooManyRequests:
                            UIManager.instance.ShowMessage(0, "Too many requests. Please try again later.", new Vector2(100, 1700), 2f, 2f, 40);
                            break;

                        default:
                            UIManager.instance.ShowMessage(0, "Registration failed.", new Vector2(100, 1700), 2f, 2f, 40);
                            break;
                    }
                }
                UIManager.instance.PlayAudioClip(10);
                
                return;
            }
            else if (task.IsCompleted)
            {
                gameDatabase.WriteNewUser(task.Result.User.UserId, usernameInputField.text);
                UIManager.instance.ShowMessage(2, "SignUp completed successfully. Please Sign in.", new Vector2(100, 100), 2f, 2f, 50);
                Debug.Log("SignUp completed successfully. Please Sign in.");
            }
        });
    }

    public void SignIn()
    {
        var signInTask = FirebaseAuth.DefaultInstance.SignInWithEmailAndPasswordAsync(emailInputField.text, passwordInputField.text);
        signInTask.ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("SignIn was canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                FirebaseException firebaseException = task.Exception.GetBaseException() as FirebaseException;

                if (firebaseException != null)
                {
                    AuthError errorCode = (AuthError)firebaseException.ErrorCode;

                    switch (errorCode)
                    {
                        case AuthError.MissingEmail:
                            UIManager.instance.ShowMessage(0, "Email is required.", new Vector2(250, 1290), 2f, 2f, 50);
                            break;

                        case AuthError.MissingPassword:
                            UIManager.instance.ShowMessage(0, "Password is required.", new Vector2(250, 1050), 2f, 2f, 50);
                            break;

                        case AuthError.NetworkRequestFailed:
                            UIManager.instance.ShowMessage(0, "Network error. Please check your connection.", new Vector2(100, 1700), 2f, 2f, 50);
                            break;

                        case AuthError.TooManyRequests:
                            UIManager.instance.ShowMessage(0, "Too many requests. Please try again later.", new Vector2(100, 1700), 2f, 2f, 50);
                            break;

                        case AuthError.Failure:
                            UIManager.instance.ShowMessage(0, "Incorrect email or password.", new Vector2(100, 1700), 2f, 2f, 50);
                            break;

                        default:
                            UIManager.instance.ShowMessage(0, "SignIn failed.", new Vector2(100, 1700), 2f, 2f, 50);
                            break;
                    }
                }
                UIManager.instance.PlayAudioClip(10);

                return;
            }
            else if (task.IsCompleted)
            {
                Debug.Log("SignIn completed successfully.");
                var uid = task.Result.User.UserId;
                
                Debug.Log("User ID: " + uid);
                gameDatabase.ReadUserData(uid);
            }
        });
    }
}
