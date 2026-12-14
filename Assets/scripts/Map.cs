using System.ComponentModel;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Map : MonoBehaviour

    
{
    public Tilemap mojeTilemapa;
    public Tilemap trávaTilemapa;
    [Header("Moje silnice")]
    public TileBase krizovatkaPlus;
    public TileBase rovinka;
    public TileBase zatacka;
    public TileBase krizovatkaT;
    public TileBase konec;
    public TileBase grass;

    [Header("Vykreslování Mapy")]
    [SerializeField] Vector3Int start = new Vector3Int(0, 0, 1);
    [SerializeField] Vector3Int next = new Vector3Int(1, 0, 1);
    [SerializeField] int velikostMapy = 10;


    public Vector3Int background = new Vector3Int(0, 0, 1);
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int mapa = 1;
        polozDlazdicy(krizovatkaPlus, start, 0f);

     
        
        background.x = velikostMapy / 2;
        background.y = velikostMapy / 2;
        for (int i = 0; i < ((velikostMapy) * (velikostMapy)); i++)
        {
            trávaTilemapa.SetTile(background, grass);
            background.x -= 1;
            mapa += 1;
            if (mapa == velikostMapy + 1)
            {
                background.y -= 1;
                background.x = velikostMapy / 2;
                mapa = 1;
            }
        }
        
        
        for (int i = 0; i < velikostMapy; i++)
        {
            polozDlazdicy(rovinka, next, 0f);
            next.x += 1;
        }
        
    }

    public void polozDlazdicy(TileBase dlazdice, Vector3Int pozice, float uhelOtoceni)
    {
        
        mojeTilemapa.SetTile(pozice, dlazdice);
        if (uhelOtoceni > 0f)
        {
            // 2. Odemkneme dlaždici, aby jí Unity dovolilo měnit rotaci
            mojeTilemapa.SetTileFlags(pozice, TileFlags.None);

            // 3. Vytvoříme transformační matici s rotací kolem osy Z (pro 2D top-down)
            Matrix4x4 matice = Matrix4x4.TRS(
                Vector3.zero,                           // Posun (necháváme 0)
                Quaternion.Euler(0f, 0f, uhelOtoceni),  // Rotace kolem osy Z
                Vector3.one                             // Měřítko (necháváme 1)
            );

            // 4. Aplikujeme rotaci na konkrétní buňku v Tilemapě
            mojeTilemapa.SetTransformMatrix(pozice, matice);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
