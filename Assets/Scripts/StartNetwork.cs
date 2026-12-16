using Unity.Netcode;
using UnityEditor;
using UnityEngine;

public class StartNetwork : MonoBehaviour
{
    public GameObject menu;
    public void StartHost() 
    {
        NetworkManager.Singleton.StartHost();
        menu.SetActive(false);
    }
    public void StartServer() 
    { 
        NetworkManager.Singleton.StartServer();
        menu.SetActive(false);
    }
    public void StartClient() 
    { 
        NetworkManager.Singleton.StartClient();
        menu.SetActive(false);
    }
}