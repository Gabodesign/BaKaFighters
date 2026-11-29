using Spine.Unity;
using UnityEngine;

public class BossController : MonoBehaviour
{
    public enum BossState{Idle, Faint, Attacking, Dead}
    [Header("Dati Boss")]
    [SerializeField] private SkeletonAnimation spine;
    [SerializeField] private BossData bossData;
    [SerializeField] private HitEffect hitEffect;

    [SerializeField] private BossUI bossUI;
}
