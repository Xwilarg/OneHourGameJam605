using TMPro;
using UnityEngine;

namespace OneHourJam.Reward
{
    public class TimerManager : MonoBehaviour
    {
        public static TimerManager Instance { private set; get; }

        private void Awake()
        {
            Instance = this;

            _time = _maxTime;
        }

        [SerializeField]
        private float _maxTime;

        public bool CanPlay => _time > 0f;

        [SerializeField]
        private TMP_Text _timeDisplay;

        private float _time;

        private void Update()
        {
            _time -= Time.deltaTime;

            _timeDisplay.text = $"{Mathf.FloorToInt(_time / 60f):00}:{Mathf.FloorToInt(_time % 60f):00}";
        }
    }
}
