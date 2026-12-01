using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private GameObject _startGameUI;
    [SerializeField] private GameObject _gameOverUI;

    // Add member variables to store references to all of the UI text.

    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _pointsText;  
    [SerializeField] private TMP_Text _finalScoreText;
    [SerializeField] private TMP_Text _finalCommonText;
    [SerializeField] private TMP_Text _finalUncommonText;
    [SerializeField] private TMP_Text _finalRareText;

    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;

    private float _timeRemaining;
    private bool _runGame;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        SetGameEnabled(false);
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        if (_runGame) {
            _timeRemaining -= Time.deltaTime;
            
            // Update the game timer text.
            _timerText.text = Mathf.CeilToInt(_timeRemaining).ToString();

            if (_timeRemaining <= 0) {
                _timeRemaining = 0;
                _timerText.text = "0";
                EndGame();
            }
        }
    }

    // ------------------------------------------------------------------------
    public void StartGame()
    {
        _startGameUI.SetActive(false);
        _gameOverUI.SetActive(false);
        
        SetGameEnabled(true);

        _timeRemaining = _maxTimeSeconds;
        
        // Update the game timer text.
       _timerText.text = Mathf.CeilToInt(_timeRemaining).ToString();
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    // ------------------------------------------------------------------------
    private void EndGame()
    {
        Debug.Log($"EndGame: common={_commonPoints}, uncommon={_uncommonPoints}, rare={_rarePoints}");
        SetGameEnabled(false);
        _gameOverUI.SetActive(true);

        // Update the final score text in the game over UI.
        
        _finalCommonText.text = "common: " + _commonPoints;
        _finalUncommonText.text = "uncommon: " + _uncommonPoints;
        _finalRareText.text = "rare: " + _rarePoints;

        int finalScore = _commonPoints + (_uncommonPoints * 2) + (_rarePoints * 3);
        _finalScoreText.text = "Final Score: " + finalScore;
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void SetGameEnabled(bool enabled)
    {
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        _player.enabled = enabled;
        _runGame = enabled;
    }

    // ------------------------------------------------------------------------
    // Add a paramter to this method to represent the item's rarity.
    public void CollectItem (Rarity rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch (rarity) {
            case Rarity.Common:
            _commonPoints++;
            break;

            case Rarity.Uncommon:
            _uncommonPoints++;
            break;

            case Rarity.Rare:
            _rarePoints++;
            break;
        }
        
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    public void RemoveItem (Rarity rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.

        switch(rarity) {
            case Rarity.Common:
            _commonPoints--;
            break;

            case Rarity.Uncommon:
            _uncommonPoints--;
            break;

            case Rarity.Rare:
            _rarePoints--;
            break;
        }
        
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void UpdatePointsText()
    {
        // Update your points text.
        _pointsText.text = "Common: " + _commonPoints + "\nUncommon: " + _uncommonPoints + "\nRare: " + _rarePoints;
    }
}
