using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSkill : MonoBehaviour
{
    [SerializeField] private GameObject SkillV1Prefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private PlayerMove playerMove;


    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            GameObject skill = Instantiate(SkillV1Prefab, firePoint.position, firePoint.rotation);

            Prefabsskill s = skill.GetComponent<Prefabsskill>();



            s.Init(playerMove.isright ? Vector2.right : Vector2.left);


        }
    }

}