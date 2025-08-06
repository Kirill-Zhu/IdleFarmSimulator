using UnityEngine;

public class GameManager : MonoBehaviour
{
   
    void Start()
    {
#if PLATFORM_STANDALONE_WIN
        Cursor.visible = false;
#endif
    }

   
}
