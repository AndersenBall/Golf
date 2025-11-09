using System;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.UI;

public class ConnectUiScript : MonoBehaviour
{
    [SerializeField] string address = "127.0.0.1";
    [SerializeField] ushort port = 7777;

    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;

    private void Start()
    {
        hostButton.onClick.AddListener(HostButtonOnClick);
        clientButton.onClick.AddListener(ClientButtonOnClick);

        var nm = NetworkManager.Singleton;
        nm.OnServerStarted += () => Debug.Log("[Net] SERVER started.");
        nm.OnClientConnectedCallback += id => Debug.Log($"[Net] Client connected: {id}");
        nm.OnClientDisconnectCallback += id => Debug.Log($"[Net] Client disconnected: {id}");
    }

    private void HostButtonOnClick()
    {
        if (StartHost())
            gameObject.SetActive(false);
    }

    private void ClientButtonOnClick()
    {
        if (StartClient())
            gameObject.SetActive(false);
    }

    public bool StartServer()
    {
        var utp = (UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport;
        utp.SetConnectionData(address, port);
        bool started = NetworkManager.Singleton.StartServer();

        if (started)
            Debug.Log($"[Net] SERVER listening on {utp.ConnectionData.Address}:{utp.ConnectionData.Port}");
        else
            Debug.LogError("[Net] Failed to start dedicated server");

        return started;
    }

    public bool StartHost()
    {
        var utp = (UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport;
        utp.SetConnectionData(address, port);
        bool started = NetworkManager.Singleton.StartHost();

        if (started)
            Debug.Log($"[Net] HOST listening on {utp.ConnectionData.Address}:{utp.ConnectionData.Port}");
        else
            Debug.LogError("[Net] Failed to start host");

        return started;
    }

    public bool StartClient()
    {
        var utp = (UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport;
        utp.SetConnectionData(address, port);
        bool started = NetworkManager.Singleton.StartClient();

        if (started)
            Debug.Log($"[Net] CLIENT connecting to {address}:{port}");
        else
            Debug.LogError("[Net] Failed to start client");

        return started;
    }
}
