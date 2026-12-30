using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class Stone : MonoBehaviour
{
    //高さと幅
    const int Height = 5;
    const int Width = 7;

    public StoneType[] stones = new StoneType[4];
    StoneType[,] board = new StoneType[Height, Width];

    public GameObject[] phoenix = new GameObject[4];
    public GameObject[] Wolves = new GameObject[4];
    public GameObject[] dragons4 = new GameObject[4];
    public GameObject[] dragons5 = new GameObject[4];

    public GameObject Guard;


    //開始座標
    private int startX, startY;

    private bool isDragging = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ランダムの魔法石を配置
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                //0炎、1氷、2雷、3風
                int random = Random.Range(0, stones.Length);
                //左上の座標が(-3,-0.5)、右下が(3,-4.5)
                Vector3 pos = new Vector3(x - 3,-(y + 0.5f),0);
                board[y,x] = Instantiate(stones[random], pos, Quaternion.identity);
            }
        }

        for(int x = 0; x < Width; ++x)
        {
            //壁を配置
            Instantiate(Guard, new Vector3(x - 3, 0.5f, 0), Quaternion.identity);
        }
        Check2x2();
        CheckHorizontal();
        CheckVertical();
    }

    // Update is called once per frame
    void Update()
    {
        //座標を左上から0,0、右下4,6,に変換
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            startX = Mathf.FloorToInt(mouse.x + 3.5f);//切り下げ整数　
            startY = Mathf.FloorToInt(-mouse.y);
            if (startX < 0 || Width <= startX || startY < 0 || Height <= startY)
            {
                isDragging = false;
                return;
            }
            Debug.Log($"{startY},{startX}");
            isDragging = true;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && isDragging)
        {
            isDragging = false;
            int endX = Mathf.FloorToInt(mouse.x + 3.5f);//切り下げ整数
            int endY = Mathf.FloorToInt(-mouse.y);
            if (endX < 0 || Width <= endX || endY < 0 || Height <= endY) return;

            //隣り合っているか
            if (Mathf.Abs(startX - endX) + Mathf.Abs(startY - endY) == 1)
            {
                Debug.Log($"開始({startY},{startX}) 終了({endY},{endX})");
                Swap(startX, startY, endX, endY);
            }
        }
    }

    void Swap(int startX,int startY,int endX,int endY)
    {
        if (board[startY, startX].type == -1 || board[endY, endX].type == -1) return;
        
        //本体の交換
        (board[startY, startX], board[endY,endX]) = (board[endY, endX],board[startY, startX]);

        //座標の交換
        (board[startY, startX].transform.position, board[endY, endX].transform.position) =
            (board[endY, endX].transform.position, board[startY, startX].transform.position);

        Check2x2();
        CheckHorizontal();
        CheckVertical();
    }

    //横に4個以上そろっているか
    void CheckHorizontal()
    {
        for(int y = 0; y < Height; ++y)
        {
            int count = 1;
            for(int x = 1; x < Width; ++x)
            {
                if (board[y, x].type == board[y, x - 1].type)
                {
                    count++;
                }
                else
                {
                    count = 1;
                }

                if(count >= 4 && board[y, x].type != -1)
                {
                    Debug.Log("横4個以上");
                    //右隣にあるなら数え続ける
                    if (x < 6 && board[y, x].type == board[y, x + 1].type)
                    {
                        continue;
                    }

                    //属性を保存
                    int tmp = board[y, x].type;

                    //開始位置 = 終了位置 + 個数 + 1
                    int start = x - count + 1;

                    for (int i = start; i <= x; ++i)
                    {
                        //それぞれの位置情報を取得
                        Vector3 pos = board[y, i].transform.position;

                        //召喚済みにする
                        board[y, i].gameObject.SetActive(false);
                        board[y, i].type = -1;

                        Instantiate(Wolves[tmp], pos, Quaternion.identity);
                    }
                }
            }
        }
    }

    //縦に4個以上そろっているか
    void CheckVertical()
    {
        for (int x = 0; x < Width; ++x)
        {
            int count = 1;

            for (int y = 1; y < Height; ++y)
            {
                if (board[y, x].type == board[y - 1, x].type)
                {
                    count++;
                }
                else
                {
                    count = 1;
                }

                if (count >= 4 && board[y, x].type != -1)
                {
                    Debug.Log("縦に4個以上");
                    //下も同じなら数え続ける
                    if (y < 4 && board[y + 1, x].type == board[y, x].type)
                    {
                        continue;
                    }

                    int tmp = board[y, x].type;
                    int start = y - count + 1;

                    //中央座標を取得
                    Vector3 pos = (board[start, x].transform.position + board[y, x].transform.position) / 2;

                    //召喚済みにする
                    for (int i = start; i <= y; ++i)
                    {
                        board[i, x].gameObject.SetActive(false);
                        board[i, x].type = -1;
                    }

                    if (count == 4)
                    {
                        Instantiate(dragons4[tmp], pos, Quaternion.identity);
                    }
                    else if (count == 5)
                    {
                        Instantiate(dragons5[tmp], pos, Quaternion.identity);
                    }
                }
            }
        }
    }

    //2x2はそろっているか
    void Check2x2()
    {
        //一番下段をのぞく
        for(int y = 0; y < Height - 1; ++y)
        {
            //一番右端をのぞく
            for(int x = 0; x < Width - 1; ++x)
            {
                int t = board[y, x].type;

                if (t == -1) continue;

                //右隣、真下、右斜め下が同じ属性だったら
                if (t == board[y, x + 1].type && t == board[y + 1, x].type && t == board[y + 1, x + 1].type)
                {
                    Debug.Log("正方形完成");
                    //中央座標を取得
                    Vector3 pos = (board[y, x].transform.position + board[y + 1, x + 1].transform.position) / 2;

                    for (int i = y; i < y + 2; ++i)
                    {
                        for(int j = x; j < x + 2; ++j)
                        {
                            //召喚済みにする
                            board[i, j].gameObject.SetActive(false);
                            board[i, j].type = -1;
                        }
                    }
                    Instantiate(phoenix[t],pos, Quaternion.identity);
                }
            }
        }
    }
}
    
