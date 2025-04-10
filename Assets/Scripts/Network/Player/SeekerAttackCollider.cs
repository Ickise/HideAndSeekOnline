using UnityEngine;

public class SeekerAttackCollider : MonoBehaviour
{
    private PlayerNetworkInputController attackerController;

    private float selfInflictedDamage;
    private float attackDamage;

    public void Initialize(PlayerNetworkInputController attackerController, float attackDamage,
        float selfInflictedDamage)
    {
        this.attackerController = attackerController;
        this.attackDamage = attackDamage;
        this.selfInflictedDamage = selfInflictedDamage;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerNetwork targetPlayer))
        {
            HandleTargetCollision(targetPlayer);
        }
        else
        {
            ApplySelfDamage();
        }
    }

    private void HandleTargetCollision(PlayerNetwork targetPlayer)
    {
        if (targetPlayer.GetRole() != PlayerRole.Hider) return;
        
        AudioManagerNetwork.instance.PlaySoundForAll(1);
        
        if (targetPlayer.TryGetComponent(out PlayerHealth targetHealth))
        {
            targetHealth.TakeDamage(attackDamage);
        }
    }

    private void ApplySelfDamage()
    {
        if (attackerController.TryGetComponent(out PlayerHealth attackerHealth))
        {
            attackerHealth.TakeDamage(selfInflictedDamage);
        }
    }
}