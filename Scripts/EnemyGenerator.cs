using UnityEngine;
using UnityEngine.Rendering;

public class EnemyGenerator : MonoBehaviour
{
    struct Enemy
    {
        int hp;
        int atk;
        int moveSpeed;
    };

    public GameObject Knight;
    public GameObject Wizard;
    public GameObject Sword;

    const int h = 6; //ìGÇÃçsêî
    int[,] EnemyData =
        {
            {0,2,3,1,2,3,0 },
            {0,0,0,0,1,0,0 },
            {0,0,0,0,1,0,0 },
            {0,0,3,0,1,0,0 },
            {0,2,0,0,1,0,3 },
            {1,0,0,0,1,0,0 },
        };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int y = 0; y < h; ++y)
        {
            for(int x = 0; x < 7; ++x)
            {
                Vector3 pos = new Vector3(x - 3, 1.5f * h - y, 0);
                GameObject go;
                switch (EnemyData[y,x])
                {
                    case 0: go = null; break;
                    case 1: go = Instantiate(Knight, pos, Quaternion.identity); break;
                    case 2: go = Instantiate (Wizard, pos, Quaternion.identity);break;
                    case 3: go = Instantiate (Sword, pos, Quaternion.identity);break;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
