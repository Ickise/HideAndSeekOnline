using UnityEngine;

public class SeekerAttackCollider : MonoBehaviour
{
    private PlayerNetworkInputController attacker;
    private float attackDamage;
    private float selfDamage;

    public void Initialize(PlayerNetworkInputController attacker, float attackDamage, float selfDamage)
    {
        this.attacker = attacker;
        this.attackDamage = attackDamage;
        this.selfDamage = selfDamage;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerNetwork target))
        {
            if (target.GetRole() == PlayerRole.Hider)
            {
                target.GetComponent<PlayerHealth>().TakeDamage(attackDamage);
            }
        }
        else
        {
            attacker.GetComponent<PlayerHealth>().TakeDamage(selfDamage);
        }
    }
}