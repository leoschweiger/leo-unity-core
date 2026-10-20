using DG.Tweening;
using UnityEngine;

namespace leoschweiger.Core.Tweening
{
    public class SetMaxTweens : MonoBehaviour
    {
        [SerializeField]
        private int tweenersCapacity = 200,
            sequenceCapacity = 50;

        void Awake()
        {
            DOTween.SetTweensCapacity(tweenersCapacity, sequenceCapacity);
        }
    }
}
