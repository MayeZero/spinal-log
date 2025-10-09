using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuButtons : MonoBehaviour
{
    [SerializeField] GameObject connectButton;
    [SerializeField] GameObject disconnectButton;
    [SerializeField] public Button practiceButton;
    [SerializeField] public Button recordButton;
    [SerializeField] public Button historyButton;
    BluetoothManager bluetoothManager;
    private void Awake()
    {
        bluetoothManager = FindObjectOfType<BluetoothManager>();
    }
    private void Start()
    {
        UpdateConnectionButtons();
    }

    public void UpdateConnectionButtons()
    {
        if (bluetoothManager != null && bluetoothManager.IsConnected())
        {
            connectButton.SetActive(false);
            disconnectButton.SetActive(true);
            SetButtons(true);
            Debug.Log("Device is connected.");
        }
        else
        {
            connectButton.SetActive(true);
            disconnectButton.SetActive(false);
            SetButtons(false);
            Debug.Log("Device is disconnected.");
        }

    }

    public void SetButtons(bool interactable)
    {
        if (interactable == false)
        {
            connectButton.SetActive(true);
            disconnectButton.SetActive(false);
        }
        practiceButton.interactable = interactable;
        recordButton.interactable = interactable;
        historyButton.interactable = !interactable;
        // Adjust button transparency based on interactable state

        Image img = practiceButton.GetComponent<Image>();
        Color color = img.color;
        color.a = interactable ? 1f : 0.5f;
        img.color = color;

        img = recordButton.GetComponent<Image>();
        color = img.color;
        color.a = interactable ? 1f : 0.5f;
        img.color = color;

        img = historyButton.GetComponent<Image>();
        color = img.color;
        color.a = !interactable ? 1f : 0.5f;
        img.color = color;
    }

    public void LoadShortTrail()
    {
        SceneManager.LoadScene("Assets/Scenes/PracticeMode.unity");
        //SceneManager.LoadScene(1);
    }

    public void LoadCustomTrail()
    {
        SceneManager.LoadScene("Assets/Scenes/CustomTrial.unity");
    }

    public void LoadBTConnection()
    {
        SceneManager.LoadScene("Assets/Scenes/BTConnection.unity");
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("Assets/Scenes/MainMenu.unity");
    }

    public void Load3DModel()
    {
        SceneManager.LoadScene("Assets/Scenes/3DModel.unity");
    }

    public void LoadFileMenu()
    {
        SceneManager.LoadScene("Assets/Scenes/Manage.unity");
    }

    public void LoadStiffMode()
    {
        SceneManager.LoadScene("Assets/Scenes/StiffMode.unity");
    }
}
