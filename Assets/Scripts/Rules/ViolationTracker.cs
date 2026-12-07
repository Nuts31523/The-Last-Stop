using System;
using UnityEngine;

namespace TheLastStop
{
    public class ViolationTracker : MonoBehaviour
    {
        public static ViolationTracker Instance { get; private set; }

        [SerializeField] private int violationCount = 0;
        [SerializeField] private float instability = 0f;

        public int ViolationCount => violationCount;
        public float Instability => instability;

        public event Action<int, float> OnViolationChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void RecordViolation(float instabilityGain = 15f)
        {
            violationCount++;
            instability = Mathf.Max(0f, instability + instabilityGain);
            OnViolationChanged?.Invoke(violationCount, instability);
        }

        public void ResetStats()
        {
            violationCount = 0;
            instability = 0f;
            OnViolationChanged?.Invoke(violationCount, instability);
        }
    }
}