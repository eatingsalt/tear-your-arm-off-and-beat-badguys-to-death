using UnityEngine;

public class AnimationEvents : MonoBehaviour
{

    [SerializeField] attack atkScript;
    public Weapon weapon;

    


    public void canAttack()
    {
        atkScript.canAttack = true;
        atkScript.setCanAttack();
    }

    public void cannotAttack()
    {

        atkScript.canAttack = false;
        atkScript.setCanAttack();

    }

    public void openAtkBox()
    {
        weapon.attacking = true;
    }
    public void closeAtkBox ()
    {
        weapon.attacking = false;
    }
}
