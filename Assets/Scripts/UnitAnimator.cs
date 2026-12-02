using UnityEngine;

// Puente entre la lógica de batalla y el Animator del modelo.
// Parámetros esperados en el Animator Controller:
//   Bool:    IsMoving, IsDefending
//   Trigger: Attack, Cast, Special, Hit, Die
// BattleBootstrap lo agrega solo al instanciar un modelo; no hace falta ponerlo en el prefab.
public class UnitAnimator : MonoBehaviour
{
    static readonly int IsMovingId = Animator.StringToHash("IsMoving");
    static readonly int IsDefendingId = Animator.StringToHash("IsDefending");
    static readonly int AttackId = Animator.StringToHash("Attack");
    static readonly int CastId = Animator.StringToHash("Cast");
    static readonly int SpecialId = Animator.StringToHash("Special");
    static readonly int HitId = Animator.StringToHash("Hit");
    static readonly int DieId = Animator.StringToHash("Die");

    Animator anim;

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        if (anim == null) Debug.LogWarning($"[UnitAnimator] '{name}' no tiene Animator en el modelo.");
    }

    public void SetMoving(bool moving) { if (anim) anim.SetBool(IsMovingId, moving); }
    public void SetDefending(bool defending) { if (anim) anim.SetBool(IsDefendingId, defending); }
    public void PlayHit() { if (anim) anim.SetTrigger(HitId); }
    public void PlayDie() { if (anim) anim.SetTrigger(DieId); }

    public void PlayAbility(AbilityAnim type)
    {
        if (!anim) return;
        switch (type)
        {
            case AbilityAnim.Attack: anim.SetTrigger(AttackId); break;
            case AbilityAnim.Cast: anim.SetTrigger(CastId); break;
            case AbilityAnim.Special: anim.SetTrigger(SpecialId); break;
        }
    }
}
