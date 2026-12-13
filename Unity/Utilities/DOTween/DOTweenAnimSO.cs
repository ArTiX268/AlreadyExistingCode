using DG.Tweening;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    [CreateAssetMenu(fileName = "DOTweenAnim", menuName = "Scriptable Objects/DOTweenAnimSO")]
    public class DOTweenAnimSO : ScriptableObject
    {
        [SerializeField, Min(0)] private float duration;
        [SerializeField, Min(0)] private float delay;
        [SerializeField] private Ease easing;

        public float Duration => duration;
        public float Delay => delay;
        public Ease Easing => easing;
    }
}
