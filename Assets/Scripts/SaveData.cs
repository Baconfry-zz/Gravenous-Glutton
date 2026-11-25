using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public float stomachContents;
    public float intestineContents;
    public float coomContents;
    public float gasContents;
    public float coomStorage;
    public float chubVolume;
    public int chubDays;
    public float liquidContents;
    public float intestineLiquidContents;
    public int digestionTimer;
    public int hungerTimer;
    public float trainingModifier;
    public float intestineMultiplier;
    public int munchiesConsumed;
    public int foodStock;
    public int sodaStock;
    public int weedStock;
    public int enzymeStock;
    public float activeSodaContents;
    public int money;
    public int cumulativeEarnings;
    public int daysEatingPreyOnly;
    public bool ateNormalFood;
    public float flowRate;
    public int disposalTimer;
    public float dailyCalories;
    public int bankedCalories;
    public int lactationHours;
    public float wombContents;
    public int fetusCount;
    public int fertilityBonus;
    public float coomulativeTotal;
    public int pregnancyDays;
    public int overdueDays;
    public int actualDays;
    //public int lastSeenEmptyBelly;
    public int currentTime;
    public bool sodaMode;
    public bool reachedMaxIntestine;
    public bool foodMinigameAvailable;
    public bool tookCaffeine;
    public bool isNauseous;
    public bool isStreaming;
    //public bool jiggledDuringStream;
    public bool tookLaxative;
    public bool usedViagra;
    public int daysUntilNextStream;

    public int sleepCountdown;
    public bool isAsleep;
    public bool[] achievements;
    public bool[] toggledStates = new bool[8];
    //0: BGM
    //1: SFX
    //2: voice
    //3: stomach xray
    //4: womb xray
    //5: sideview enabled
    //6: womb tattoo
    public int[] preyHealth;
    public bool alwaysUseEatingAnimation;
    public bool skipFoodMinigame;
    //public bool tattooToggledOn;
    //public bool xRayToggledOn;
    public bool ampmMode;
    public bool nakedMode;
    public bool transparentSideview;
    public int glassesIndex;
    public int backgroundIndex;
    public int breastOverride;
    public int version;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
