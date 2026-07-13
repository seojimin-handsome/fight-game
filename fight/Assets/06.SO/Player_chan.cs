using UnityEditor;
using UnityEngine;

public class Player_chan : MonoBehaviour
{
    [SerializeField] private Player1 p1;
    [SerializeField] private Player2 p2;
    public void A1()
    {
        p1.code = 1;
#if UNITY_EDITOR
        EditorUtility.SetDirty(p1);
#endif
    }
    public void A2()
    {
        p2.code = 1;
#if UNITY_EDITOR
        EditorUtility.SetDirty(p2);
#endif
    }
    public void B1()
    {
        p1.code = 2;
#if UNITY_EDITOR
        EditorUtility.SetDirty(p1);
#endif
    }
    public void B2()
    {
        p2.code =2;
#if UNITY_EDITOR
        EditorUtility.SetDirty(p2);
#endif
    }
    public void C1()
    {
        p1.code = 3;
#if UNITY_EDITOR
        EditorUtility.SetDirty(p1);
#endif
    }
    public void C2()
    {
        p2.code = 3;
#if UNITY_EDITOR
        EditorUtility.SetDirty(p2);
#endif
    }
    public void D1()
    {
        p1.code = 4;
#if UNITY_EDITOR
        EditorUtility.SetDirty(p1);
#endif
    }
    public void D2()
    {
        
        p2.code = 4;
#if UNITY_EDITOR
        EditorUtility.SetDirty(p2);
#endif
    }

}
