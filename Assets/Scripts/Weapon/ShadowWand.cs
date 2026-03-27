using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShadowWand : Wand
{
    public GameObject BulletPfb;
    public GameObject Shield;
    public Transform HeadWand;
    public Transform ListBullets; //Chứa

    public Character character;
    public CharacterMana cmana;
    //Temp
    GameObject bulletTemp;

    private void Start()
    {
        character = CharacterController.instance.CurrentCharacter;
        cmana = character.GetComponent<CharacterMana>();
    }

    public override void AttackNomal()
    {
        GameObject bulletobj = Instantiate(BulletPfb);
        bulletobj.transform.SetParent(HeadWand);
        bulletobj.transform.localPosition = Vector3.zero;
        bulletTemp = bulletobj;

        Bullet bullet = bulletobj.GetComponent<Bullet>();
        bullet.ClearEvent();
        bullet.speed = 0;
        bullet.OnCollisionEnter += LogicCollision;
    }


    public void LogicCollision(GameObject enemy)
    {
        EnemyHealth eh = enemy.GetComponent<EnemyHealth>();
        if (eh != null)
        {
            eh.TakeDamage(data.damage);
        }
    }

    public override void SkillA()
    {
        StartCoroutine(OpenShield());
    }

    public override void SkillB()
    {
        throw new System.NotImplementedException();
    }

    public override void ExecuteAttackNomal()
    {
        if (cmana.UseMana(data.manaN))
        {
            if (bulletTemp)
            {
                SoundManager.Instance.PlaySFX("normal_attack");
                bulletTemp.SetActive(true);
                bulletTemp.transform.SetParent(ListBullets);
                Transform character = CharacterController.instance.GetTransformCharacter();

                Bullet bl = bulletTemp.GetComponent<Bullet>();
                if (bl)
                {
                    bl.typeBullet = TypeBullet.Character;
                    bl.MoveF(10, character.rotation.y == 0 ? 1 : -1);
                }
            }
        }
    }

    public override void ExecuteSkillA()
    {
        throw new System.NotImplementedException();
    }

    public override void ExecuteSkillB()
    {
        throw new System.NotImplementedException();
    }

    private IEnumerator OpenShield()
    {
        Shield.SetActive(true);
        yield return new WaitForSeconds(3);
        Shield.SetActive(false);
    }
}