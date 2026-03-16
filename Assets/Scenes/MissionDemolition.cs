using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum GameMode
{
    idle,
    playing,
    levelEnd,
    gameOver
}

public class MissionDemolition : MonoBehaviour
{
    static private MissionDemolition S; // a private Singleton

    [Header("Inscribed")]
    public Text         uitLevel;       // The UIText_Level Text
    public Text         uitShots;       // The UIText_Shots Text
    public Vector3      castlePos;      // The place to put castles
    public GameObject[] castles;        // An array of the castles
    public GameObject   gameOverCanvas; // The Game Over UI canvas
    public int          shotsPerLevel = 5; // Max shots before level resets

    [Header("Dynamic")]
    public int        level;         // The current level
    public int        levelMax;      // The number of levels
    public int        shotsTaken;
    public GameObject castle;        // The current castle
    public GameMode   mode = GameMode.idle;
    public string     showing = "Show Slingshot";

    void Start()
    {
        S          = this;
        level      = 0;
        shotsTaken = 0;
        levelMax   = castles.Length;
        if (gameOverCanvas != null) gameOverCanvas.SetActive(false);
        StartLevel();
    }

    void StartLevel()
    {
        // Get rid of the old castle if one exists
        if (castle != null)
        {
            Destroy(castle);
        }

        // Destroy old projectiles if they exist
        Projectile.DESTROY_PROJECTILES();

        // Instantiate the new castle
        castle = Instantiate<GameObject>(castles[level]);
        castle.transform.position = castlePos;

        // Reset the goal
        Goal.goalMet = false;

        UpdateGUI();

        mode = GameMode.playing;

        // Zoom out to show both
        FollowCam.SWITCH_VIEW(FollowCam.eView.both);               // a
    }

    void UpdateGUI()
    {
        uitLevel.text = "Level: " + (level + 1) + " of " + levelMax;
        uitShots.text = "Shots: " + shotsTaken + " of " + shotsPerLevel;
    }

    void Update()
    {
        UpdateGUI();

        if ((mode == GameMode.playing) && Goal.goalMet)
        {
            // Change mode to stop checking for level end
            mode = GameMode.levelEnd;
            // Zoom out to show both
            FollowCam.SWITCH_VIEW(FollowCam.eView.both);           // b
            // Start the next level in 2 seconds
            Invoke("NextLevel", 2f);
        }
    }

    void NextLevel()
    {
        level++;
        if (level == levelMax)
        {
            // All levels complete — show Game Over screen
            mode = GameMode.gameOver;
            if (gameOverCanvas != null) gameOverCanvas.SetActive(true);
            return;
        }
        StartLevel();
    }

    public void PlayAgain()
    {
        level      = 0;
        shotsTaken = 0;
        if (gameOverCanvas != null) gameOverCanvas.SetActive(false);
        StartLevel();
    }

    static public void SHOT_FIRED()
    {
        S.shotsTaken++;
        if (S.shotsTaken >= S.shotsPerLevel && S.mode == GameMode.playing)
        {
            S.mode = GameMode.levelEnd;
            S.Invoke("ResetLevel", 2f);
        }
    }

    void ResetLevel()
    {
        shotsTaken = 0;
        StartLevel();
    }

    static public GameObject GET_CASTLE()
    {
        return S.castle;
    }
}