using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class kabel : MonoBehaviour
{
    public enum CableType
    {
        Straight,
        Cross
    }

    public CableType cableType =
        CableType.Straight;

    [Header("Perangkat yang Terhubung")]
    public List<Transform> connectedDevices =
        new List<Transform>();

    private LineRenderer line;

    private bool dragging = false;

    void Awake()
    {
        line = GetComponent<LineRenderer>();

        if (line == null)
        {
            line =
                gameObject.AddComponent<LineRenderer>();
        }

        // Material kabel
        line.material =
            new Material(
                Shader.Find("Sprites/Default"));

        // Ketebalan kabel
        line.startWidth = 0.5f;
        line.endWidth = 0.5f;

        // UI Canvas
        line.useWorldSpace = false;

        // Ujung kabel halus
        line.numCapVertices = 10;

        // Tampil di atas UI
        line.sortingOrder = 100;

        // Awal line mati
        line.positionCount = 0;

        line.enabled = false;

        // Warna kabel
        UpdateColor();
    }

    public void MulaiDrag()
    {
        if (connectedDevices.Count <= 0)
            return;

        dragging = true;

        line.enabled = true;

        RectTransform rect =
            connectedDevices[0]
            .GetComponent<RectTransform>();

        Vector3 startPos =
            rect.anchoredPosition;

        // Membuat 2 titik
        line.positionCount = 2;

        // Titik awal
        line.SetPosition(0, startPos);

        // Titik akhir sementara
        line.SetPosition(1, startPos);

        Debug.Log("Mulai drag kabel");
    }

    public void UpdateDrag(Vector3 mousePos)
    {
        if (dragging)
        {
            line.SetPosition(
                line.positionCount - 1,
                mousePos
            );
        }
    }

    public void TambahDevice(Transform target)
    {
        if (!connectedDevices.Contains(target))
        {
            connectedDevices.Add(target);

            target
                .GetComponent<DevicePort>()
                ?.TambahKabel(this);

            UpdateLinePositions();

            Debug.Log(
                "Tambah device : "
                + target.name
            );
        }
    }

    public bool IsTerkoneksi()
    {
        return connectedDevices.Count >= 2;
    }

    public void Sambungkan()
    {
        dragging = false;

        line.positionCount =
            connectedDevices.Count;

        UpdateLinePositions();

        Debug.Log("Kabel tersambung");
    }

    void Update()
    {
        // Saat drag
        if (dragging)
        {
            UpdateDrag(GetMousePos());
        }

        // Saat device dipindah
        else if (IsTerkoneksi())
        {
            UpdateLinePositions();
        }
    }

    void UpdateLinePositions()
    {
        int count =
            connectedDevices.Count;

        line.positionCount =
            dragging
            ? count + 1
            : count;

        for (int i = 0; i < count; i++)
        {
            RectTransform rect =
                connectedDevices[i]
                .GetComponent<RectTransform>();

            if (rect != null)
            {
                line.SetPosition(
                    i,
                    rect.anchoredPosition
                );
            }
        }

        // Titik terakhir mengikuti mouse
        if (dragging)
        {
            line.SetPosition(
                count,
                GetMousePos()
            );
        }
    }

    void UpdateColor()
    {
        Color warna =
            cableType ==
            CableType.Straight
            ? Color.green
            : Color.black;

        line.startColor = warna;
        line.endColor = warna;

        // Kabel cross putus-putus
        if (cableType == CableType.Cross)
        {
            line.textureMode =
                LineTextureMode.Tile;
        }
    }

    Vector3 GetMousePos()
    {
        if (Mouse.current == null)
            return Vector3.zero;

        Vector2 mouseScreenPos =
            Mouse.current.position.ReadValue();

        Vector2 pos;

        RectTransform canvasRect =
            transform.parent
            .GetComponent<RectTransform>();

        RectTransformUtility
            .ScreenPointToLocalPointInRectangle(
                canvasRect,
                mouseScreenPos,
                Camera.main,
                out pos
            );

        return pos;
    }
}