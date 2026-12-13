using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public abstract class DOTweenValueAnimSO<T> : DOTweenAnimSO where T : struct
    {
        [SerializeField] private T value;
        public T Value => value;

        [SerializeField] private bool useAsOffset;
        public bool UseAsOffset => useAsOffset;
    }
}
