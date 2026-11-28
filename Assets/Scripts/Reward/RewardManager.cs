using TMPro;
using UnityEngine;

namespace OneHourJam.Reward
{
    public class RewardManager : MonoBehaviour
    {
        public static RewardManager Instance { private set; get; }

        [SerializeField]
        private TMP_Text _moneyText;

        [SerializeField]
        private GameObject[] _possibleMoneys;

        [SerializeField]
        private SpriteRenderer _dragon;

        [SerializeField]
        private Sprite[] _dragonImages;

        [SerializeField]
        private GameObject _fat;

        [SerializeField]
        private int _moneyPerPhases;

        public bool DidWin;

        private int _moneyLayer;

        private void Awake()
        {
            Instance = this;

            _moneyLayer = LayerMask.GetMask("Money");

            UpdateDisplay();

            SpawnAround(Vector2.zero, 100, 400);
        }

        private int _money;
        public int Money
        {
            set
            {
                _money = value;
                UpdateDisplay();
            }
            get
            {
                return _money;
            }
        }

        private void UpdateDisplay()
        {
            _moneyText.text = $"Money: {Money}";

            int phase = Mathf.Clamp(_money / _moneyPerPhases, 0, _dragonImages.Length - 1);
            DidWin = phase == _dragonImages.Length - 1;
            _dragon.sprite = _dragonImages[phase];
            _fat.SetActive(DidWin);
        }

        public void SpawnAround(Vector2 refPoint, int range, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var p = new Vector2(Random.Range(-range, range), Random.Range(-range, range));
                if (Physics2D.OverlapCircle(refPoint + p, 2f, _moneyLayer) == null)
                {
                    SpawnSingle(refPoint + p);
                }
            }
        }

        private void SpawnSingle(Vector2 p)
        {
            Instantiate(_possibleMoneys[Random.Range(0, _possibleMoneys.Length)], p, Quaternion.identity);
        }
    }
}
