using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class MainLoop : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public bool censorXRay;
    [SerializeField] private Text foodText;
    [SerializeField] private Text foodStockText;
    [SerializeField] private Text altStockText;
    [SerializeField] private Text bellyText;
    [SerializeField] private Text timeText;
    [SerializeField] private Text caloriesText;
    [SerializeField] private Text hungerText;
    [SerializeField] private Text achievementText;
    [SerializeField] private Text medicineText;
    [SerializeField] private Text moneyText;
    [SerializeField] private Text donationsText;
    [SerializeField] private Text[] contentsText;
    [SerializeField] private Text[] overlayText;
    [SerializeField] private Text deleteSaveText;
    [SerializeField] private Text breastOverrideText;
    [SerializeField] private Text multiplesPreviewText;

    [SerializeField] private Text achievementBoard;
    [SerializeField] private Text achievementRewards;

    [SerializeField] private AudioPlayer musicPlayer;
    [SerializeField] private AudioPlayer stuffedMoansPlayer;
    [SerializeField] private AudioPlayer gulpPlayer;
    [SerializeField] private AudioPlayer gurglePlayer;
    [SerializeField] private AudioPlayer plapsPlayer;
    [SerializeField] private AudioPlayer stretchPlayer;
    [SerializeField] private AudioClip hungrySound;
    [SerializeField] private AudioClip gurgleSound;
    [SerializeField] private AudioClip lastBirthSound;
    [SerializeField] private AudioClip hiccupSound;
    [SerializeField] private AudioClip[] burpSounds;
    [SerializeField] private AudioPlayer hungryDigestionSounds;
    [SerializeField] private AudioPlayer stuffedDigestionSounds;
    [SerializeField] private AudioPlayer stuffedDigestionSoundsCopy;

    [SerializeField] private AudioPlayer smokePlayer;
    [SerializeField] private AudioPlayer achievementPlayer;
    [SerializeField] private AudioPlayer gaspPlayer;

    [SerializeField] private SpriteRenderer overrideFace;
    [SerializeField] private SpriteRenderer sexFace;
    [SerializeField] private SpriteRenderer roomBG;
    [SerializeField] private SpriteRenderer streamFoodIcon;
    [SerializeField] private SpriteRenderer mouthSprite;
    [SerializeField] private SpriteRenderer hiccupMouth;
    [SerializeField] private SpriteRenderer pregnancyPreview;

    [SerializeField] private GameObject minigameUI;
    [SerializeField] private GameObject statsView;
    [SerializeField] private TimedSlider sexMinigame;
    [SerializeField] private BurgerMinigame burgerMinigame;
    [SerializeField] private CommentGenerator commentGenerator;
    [SerializeField] private Cursor cursor;
    [SerializeField] private Sprite[] draggableFood;

    public int[] preyHealth = new int[] {0, 0, 0, 0, 0}; //save
    [SerializeField] private Transform[] preyMaxHealthBars = new Transform[5];
    [SerializeField] private Transform[] preyHealthBars = new Transform[5];
    [SerializeField] private PreySpawner preySpawner;
    private int preyOutside;
    private int preyInside;

    [SerializeField] private Transform stomachCapacityBar;
    [SerializeField] private Transform stomachContentsBar;
    [SerializeField] private Transform stomachChubBar;
    [SerializeField] private Transform intestineChubBar;
    [SerializeField] private Transform gasContentsBar;
    [SerializeField] private Transform intestineCapacityBar;
    [SerializeField] private Transform intestineContentsBar;
    [SerializeField] private Transform chubOffset;
    [SerializeField] private Transform wombContentsBar;
    [SerializeField] private Transform coomContentsBar;
    [SerializeField] private Transform wombCapacityBar;
    [SerializeField] private Transform coomStorageBar;
    [SerializeField] private Transform xRayWomb;
    [SerializeField] private Transform coomWomb;
    [SerializeField] private Transform sideview;
    [SerializeField] private DigitCounter wombSprites;
    [SerializeField] private DigitCounter stomachSprites;
    [SerializeField] private DigitCounter preyXraySprites;
    [SerializeField] private GameObject coomWombSprite;
    private Vector3 xRayStartPosition;

    [SerializeField] private GameObject weedButton;
    [SerializeField] private GameObject foodButton;
    [SerializeField] private GameObject foodSwapButton;
    [SerializeField] private GameObject preyButton;
    [SerializeField] private GameObject sexButton;
    [SerializeField] private GameObject chatButton;
    [SerializeField] private GameObject updownButton;
    [SerializeField] private GameObject tattooToggle;
    [SerializeField] private GameObject nakedToggle;
    [SerializeField] private GameObject micToggle;
    [SerializeField] private GameObject xRayToggle;
    [SerializeField] private GameObject sideviewToggle;
    [SerializeField] private GameObject deleteSaveButton;
    [SerializeField] private GameObject autoSexButton;
    [SerializeField] private ToggleButton alwaysEatButton;
    [SerializeField] private ToggleButton skipFoodButton;
    [SerializeField] private ToggleButton achievementButton;
    [SerializeField] private ToggleButton pillButton;
    [SerializeField] private ToggleButton recordButton;
    [SerializeField] private GameObject[] touchColliders;
    [SerializeField] private DigitCounter faces;
    [SerializeField] private DigitCounter weedStockCounter;
    [SerializeField] private DigitCounter wombTattoo;
    [SerializeField] private DigitCounter nopan;
    [SerializeField] private DigitCounter skipTime;
    [SerializeField] private DigitCounter sideviewTop;
    [SerializeField] private DigitCounter sideviewBottom;
    [SerializeField] private DigitCounter glasses;
    [SerializeField] private DigitCounter background;
    [SerializeField] SpriteRenderer sideviewBase;

    [SerializeField] private string[] messageList;
    private bool[] eligibleMessages;
    private bool[] sentMessages;
    private bool doingSpecialMessage = false;
    private bool givingBirth = false;
    public bool[] achievements = new bool[15];
    [SerializeField] private ToggleButton[] toggleButtons;
    public bool[] toggledStates = new bool[7];
    //0: BGM
    //1: SFX
    //2: voice
    //3: stomach xray
    //4: womb xray
    //5: sideview enabled
    //6: womb tattoo
    [SerializeField] private GameObject[] medicineButtons = new GameObject[7];
    [SerializeField] private GameObject[] plates = new GameObject[50];
    [SerializeField] private int[] medicinePrices = new int[7];
    [SerializeField] private Text medicinePricesText;

    public string clickedButtonName = "よㅛ油";

    /*
     * 0.59, 1.07 |22: 0.59, 1.14| 23: 0.59, 1.20 | 24: 0.59, 1.38 | 25: 0.62, 1.50 | 26: 0.65, 1.57 | 27: 0.74, 1.64
     * 0.42, 0.70 | 21: 0.42, 0.83 | 22: 0.42, 1.01 | 23: 0.42, 1.17 | 24: 0.42, 1.24 | 25: 0.58, 1.27 | 26: 0.67, 1.32 | 27: 0.73, 1.37
     * 
     * size 1.09 softness 0.8 nipThickness 0.96 areoSize 0.66 nipColor F38E8E74
     * 0-10: 
     * 11: softness 0.7 | v.angle 1.07
     * 12: 0.65
     * 13: 0.6
     * 14: 0.55
     * 15: 0.5
     * 16: 0.45
     * 17: 0.4
     * 18: 0.35
     * 19: 0.3
     * 20: softness 0.25 | cl. offset 0.78
     * 21: softness 0.20 | cl. offset 0.30
     * 22: softness 0.15 | cl. offset 0.83
     * 23: softness 0.10 | v.angle 1.11 | cl. offset 1.55
     * 24: softness 0.05 | v.angle 1.19 | cl. offset 1.78
     * 25: v.angle 1.26 | cl. offset 1.86
     * 26: v.angle 1.36 | cl. offset 1.90
     * 27: v.angle 1.53 | cl. offset 2.01
     * 
     * -1/0, 0/1 : -2/0, -1/1
     * forearm thickness 0.35
     * step: right 0.7832 left 0.4806
     * 
     * sex camera: pos (0.04, 0.46, 0.05) ret (-17.3, 212.5, 0) dis: 1.53 fov: 23
     * shades up: 0/6/3, 323/0/0
     * shades down: 0/0.5/-0.1, 356/0/0
     * 
     * */    
    public float stomachContents = 0f; //save
    public float intestineContents = 0f; //save
    public float wombContents = 0f; //save
    public float gasContents = 0f; //SAVE
    public float liquidContents = 0f;
    public float activeSodaContents = 0f; //save
    public float intestineLiquidContents = 0f; //save
    public float coomContents = 0f; //save
    public float chubVolume = 0f; //save
    public int chubDays = 0;

    float holdFaceDuration = 0f;
    public float barRatio = 0.42f;
    public bool isPlayingJiggleAnim = false;
    public int breastIndex = 0;
    public bool nakedMode = false;
    bool maintainEmptyBellyMessage = false;
    bool canSwallowFinalPrey;
    bool cheatMode = false;
    bool berserkMode = false;

    float stomachCapacity = 1.0f;

    public int digestionTimer = 0; //save
    public int hungerTimer = 0; //save

    public float coomStorage = 2f; //save

    public float trainingModifier = 1.0f; //save
    public float hungerModifier = 1.0f;
    public float intestineMultiplier = 2f; //save

    public int foodStock = 5;
    public int sodaStock = 0;
    int displayedFoodStock = 0;
    int displayedAltStock = 0;
    public int munchiesConsumed = 0; //save
    public int weedStock = 0; //save
    public int enzymeStock = 20;

    public int money = 0;
    public int cumulativeEarnings = 0;
    public int daysEatingPreyOnly = 0;
    public bool ateNormalFood = false;

    bool flowEnabled = false;
    public float flowRate = 0.3f; //save
    float intestineCapacity = 1.0f;

    public int disposalTimer = 0; //save
    int disposalReq = 4; //save

    public float dailyCalories = 1000f; //save
    public int bankedCalories = 0;
    public int lactationHours = 0; //save

    public int fetusCount; //save
    public int fertilityBonus; //save
    public float coomulativeTotal; //save
    int maxFertilityBonus = 3;
    public int pregnancyDays = 0; //save
    public int overdueDays = 0; //save
    public int actualDays = 0; //save
    private int lastSeenEmptyBelly = 0; //save
    string foodDescription = "";

    public int currentTime = 8; //save
    public int sleepCountdown = 0; //save
    public bool isAsleep = false; //save
    bool isBouncing = false;
    public bool babiesKicking = false;
    bool sawNauseaMessage = false;
    bool didElbows = false;
    bool viewingFullscreenSideview = false;
    public bool sodaMode = false;
    public bool reachedMaxIntestine = false;
    public bool foodMinigameAvailable = true;
    public bool tookCaffeine = false; //save
    public bool isNauseous = false; //save
    public bool isStreaming = false; //save
    public bool alwaysUseEatingAnimation = false; //save
    public bool skipFoodMinigame = false;
    //public bool tattooToggledOn = false; //save
    //public bool xRayToggledOn = false;
    public bool tookLaxative = false; //save
    public bool usedViagra = false; //save
    public int daysUntilNextStream = 0; //save
    public bool playingDigestionSounds = false;
    public bool ampmMode = false;
    public bool transparentSideview = true;
    public int glassesIndex = 0;
    public int backgroundIndex = 0;
    public int breastOverride = 2;
    public int version;
    int currentVersion = 1;
    Color oldColor = new Color(1f, 1f, 1f, 0.1019608f);

    float lastHourTransition;
    float hiccupDelay = 0f;

    float displayedStomachContents;
    float displayedIntestineContents;
    float displayedGasContents;
    float displayedWombContents;
    float displayedCoomContents;
    int displayedCalories;
    int streamEarnings;
    int displayedEarnings;

    int imageIndex = 0;
    int trueImageIndex = 0;
    int startingSize = 0;
    int lastJiggledSize = 5;
    [SerializeField] Sprite[] characterSpritesBtm = new Sprite[84];
    [SerializeField] Sprite[] characterSpritesTop = new Sprite[84];
    [SerializeField] Sprite[] altSpritesBtm = new Sprite[84];
    [SerializeField] Sprite[] altSpritesTop = new Sprite[84];
    [SerializeField] Sprite[] nudeSpritesBtm = new Sprite[84];
    [SerializeField] Sprite[] nudeSpritesTop = new Sprite[84];

    [SerializeField] private GameObject leftSquirt;
    [SerializeField] private GameObject rightSquirt;
    private Transform leftNipple;
    private Transform rightNipple;
    private Vector3 leftNipStartPos = new Vector3(-0.901f, 0.882f, 0f);
    private Vector3 rightNipStartPos = new Vector3(0.19f, 0.875f, 0f);

    public void SaveGame()
    {
        SaveData saveData = new SaveData();

        saveData.stomachContents = stomachContents;
        saveData.coomContents = coomContents;
        saveData.coomStorage = coomStorage;
        saveData.chubVolume = chubVolume;
        saveData.chubDays = chubDays;
        saveData.liquidContents = liquidContents;
        saveData.activeSodaContents = activeSodaContents;
        saveData.intestineLiquidContents = intestineLiquidContents;
        saveData.intestineContents = intestineContents;
        saveData.gasContents = gasContents;
        saveData.digestionTimer = digestionTimer;
        saveData.hungerTimer = hungerTimer;
        saveData.trainingModifier = trainingModifier;
        saveData.intestineMultiplier = intestineMultiplier;
        saveData.munchiesConsumed = munchiesConsumed;
        saveData.foodStock = foodStock;
        saveData.sodaStock = sodaStock;
        saveData.weedStock = weedStock;
        saveData.enzymeStock = enzymeStock;
        saveData.money = money;
        saveData.cumulativeEarnings = cumulativeEarnings;
        saveData.daysEatingPreyOnly = daysEatingPreyOnly;
        saveData.ateNormalFood = ateNormalFood;
        saveData.flowRate = flowRate;
        saveData.disposalTimer = disposalTimer;
        saveData.dailyCalories = dailyCalories;
        saveData.bankedCalories = bankedCalories;
        saveData.lactationHours = lactationHours;
        saveData.wombContents = wombContents;
        saveData.fetusCount = fetusCount;
        saveData.fertilityBonus = fertilityBonus;
        saveData.coomulativeTotal = coomulativeTotal;
        saveData.pregnancyDays = pregnancyDays;
        saveData.overdueDays = overdueDays;
        saveData.actualDays = actualDays;
        //saveData.lastSeenEmptyBelly = lastSeenEmptyBelly;
        saveData.currentTime = currentTime;
        saveData.sodaMode = sodaMode;
        saveData.reachedMaxIntestine = reachedMaxIntestine;
        saveData.foodMinigameAvailable = foodMinigameAvailable;
        saveData.tookCaffeine = tookCaffeine;
        saveData.isNauseous = isNauseous;
        saveData.isStreaming = isStreaming;
        saveData.tookLaxative = tookLaxative;
        saveData.usedViagra = usedViagra;
        saveData.daysUntilNextStream = daysUntilNextStream;
        saveData.sleepCountdown = sleepCountdown;
        saveData.isAsleep = isAsleep;
        saveData.achievements = achievements;
        saveData.preyHealth = preyHealth;
        saveData.alwaysUseEatingAnimation = alwaysUseEatingAnimation;
        saveData.skipFoodMinigame = skipFoodMinigame;
        for (int i = 0; i < toggleButtons.Length; i++)
        {
            saveData.toggledStates[i] = toggleButtons[i].isActive;
        }
        saveData.toggledStates[7] = playingDigestionSounds;
        //saveData.xRayToggledOn = xRayToggle.GetComponent<ToggleButton>().isActive;
        saveData.ampmMode = ampmMode;
        saveData.nakedMode = nakedMode;
        saveData.transparentSideview = transparentSideview;
        saveData.glassesIndex = glassesIndex;
        saveData.backgroundIndex = backgroundIndex;
        saveData.breastOverride = breastOverride;
        saveData.version = currentVersion;

        string json = JsonUtility.ToJson(saveData);
        File.WriteAllText(Application.persistentDataPath + "/savedGame.json", json);
        //Debug.Log(Application.persistentDataPath);
        //Debug.Log(json);
    }

    public void SaveOnlySettings()
    {
        SaveData oldSaveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(Application.persistentDataPath + "/savedGame.json"));
        oldSaveData.alwaysUseEatingAnimation = alwaysUseEatingAnimation;
        oldSaveData.skipFoodMinigame = skipFoodMinigame;
        for (int i = 0; i < 3; i++)
        {
            oldSaveData.toggledStates[i] = toggleButtons[i].isActive;
        }
        oldSaveData.ampmMode = ampmMode;
        oldSaveData.transparentSideview = transparentSideview;
        oldSaveData.glassesIndex = glassesIndex;
        oldSaveData.backgroundIndex = backgroundIndex;
        oldSaveData.breastOverride = breastOverride;
        oldSaveData.sodaMode = sodaMode;
        oldSaveData.version = currentVersion;
        if (Settings.SaveEnabled)
        {
            for (int i = 3; i < toggleButtons.Length; i++)
            {
                oldSaveData.toggledStates[i] = toggleButtons[i].isActive;
            }
            oldSaveData.nakedMode = nakedMode;
        }
        oldSaveData.toggledStates[7] = playingDigestionSounds;
        //Debug.Log(clickedButtonName);
        string json = JsonUtility.ToJson(oldSaveData);
        File.WriteAllText(Application.persistentDataPath + "/savedGame.json", json);
    }

    public void LoadBlankSaveData()
    {
        stomachContents = 0f;
        intestineContents = 0f;
        coomContents = 0f;
        chubVolume = 0f;
        chubDays = 0;
        gasContents = 0f;
        coomStorage = 2f;
        liquidContents = 0f;
        activeSodaContents = 0f;
        intestineLiquidContents = 0f;
        digestionTimer = 0;
        hungerTimer = 0;
        trainingModifier = 1f;
        intestineMultiplier = 2f;
        munchiesConsumed = 0;
        foodStock = 5;
        sodaStock = 0;
        weedStock = 0;
        enzymeStock = 20;
        money = 0;
        cumulativeEarnings = 0;
        daysEatingPreyOnly = 0;
        ateNormalFood = false;
        flowRate = 0.3f;
        disposalTimer = 0;
        dailyCalories = 1000f;
        bankedCalories = 0;
        lactationHours = 0;
        wombContents = 0f;
        fetusCount = 0;
        fertilityBonus = 0;
        coomulativeTotal = 0f;
        pregnancyDays = 0;
        overdueDays = 0;
        actualDays = 0;
        //lastSeenEmptyBelly = 0;
        currentTime = 8;
        sodaMode = false;
        reachedMaxIntestine = false;
        foodMinigameAvailable = true;
        tookCaffeine = false;
        isNauseous = false;
        isStreaming = false;
        tookLaxative = false;
        usedViagra = false;
        daysUntilNextStream = 0;
        sleepCountdown = 0;
        isAsleep = false;
        achievements = new bool[15];
        preyHealth = new int[] {0, 0, 0, 0, 0};
        //alwaysUseEatingAnimation = false;
        //toggledStates[0] = true;
        //toggledStates[1] = true;
        //toggledStates[2] = true;
        toggledStates[3] = false;
        toggledStates[4] = false;
        //toggledStates[5] = false;
        toggledStates[6] = false;
        toggledStates[7] = true;
        //ampmMode = false;
        nakedMode = false;
        //transparentSideview = true;
        breastOverride = 2;
    }

    public void WipeSaveData()
    {
        SaveData saveData = new SaveData();

        saveData.stomachContents = 0f;
        saveData.intestineContents = 0f;
        saveData.coomContents = 0f;
        saveData.chubVolume = 0f;
        saveData.chubDays = 0;
        saveData.coomStorage = 2f;
        saveData.liquidContents = 0f;
        saveData.activeSodaContents = 0f;
        saveData.intestineLiquidContents = 0f;
        saveData.gasContents = 0f;
        saveData.digestionTimer = 0;
        saveData.hungerTimer = 0;
        saveData.trainingModifier = 1f;
        saveData.intestineMultiplier = 2f;
        saveData.munchiesConsumed = 0;
        saveData.foodStock = 5;
        saveData.sodaStock = 0;
        saveData.weedStock = 0;
        saveData.enzymeStock = 20;
        saveData.money = 0;
        saveData.cumulativeEarnings = 0;
        saveData.daysEatingPreyOnly = 0;
        saveData.ateNormalFood = false;
        saveData.flowRate = 0.3f;
        saveData.disposalTimer = 0;
        saveData.dailyCalories = 1000f;
        saveData.bankedCalories = 0;
        saveData.lactationHours = 0;
        saveData.wombContents = 0f;
        saveData.fetusCount = 0;
        saveData.fertilityBonus = 0;
        saveData.coomulativeTotal = 0f;
        saveData.pregnancyDays = 0;
        saveData.overdueDays = 0;
        saveData.actualDays = 0;
        //saveData.lastSeenEmptyBelly = 0;
        saveData.currentTime = 8;
        saveData.sodaMode = false;
        saveData.reachedMaxIntestine = false;
        saveData.foodMinigameAvailable = true;
        saveData.tookCaffeine = false;
        saveData.isNauseous = false;
        saveData.isStreaming = false;
        saveData.tookLaxative = false;
        saveData.usedViagra = false;
        saveData.daysUntilNextStream = 0;
        saveData.sleepCountdown = 0;
        saveData.isAsleep = false;
        saveData.achievements = new bool[15];
        saveData.preyHealth = new int[] {0, 0, 0, 0, 0};
        saveData.alwaysUseEatingAnimation = false;
        saveData.skipFoodMinigame = false;
        saveData.toggledStates[0] = true;
        saveData.toggledStates[1] = true;
        saveData.toggledStates[2] = true;
        saveData.toggledStates[3] = false;
        saveData.toggledStates[4] = false;
        saveData.toggledStates[5] = false;
        saveData.toggledStates[6] = false;
        saveData.toggledStates[7] = true;
        saveData.ampmMode = false;
        saveData.nakedMode = false;
        saveData.transparentSideview = true;
        saveData.glassesIndex = 0;
        saveData.backgroundIndex = 0;
        saveData.breastOverride = 2;

        string json = JsonUtility.ToJson(saveData);
        File.WriteAllText(Application.persistentDataPath + "/savedGame.json", json);
    }

    IEnumerator Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        leftNipple = transform.Find("leftNipple");
        rightNipple = transform.Find("rightNipple");
        //weedStockCounter = weedButton.transform.Find("counter").GetComponent<DigitCounter>();
        //fetusCount = 0;
        //if (Random.Range(0, 10) > 7) fetusCount++;

        if (File.Exists(Application.persistentDataPath + "/savedGame.json") && Settings.SaveEnabled)
        {
            try
            {
                JsonUtility.FromJsonOverwrite(File.ReadAllText(Application.persistentDataPath + "/savedGame.json"), this);
            }
            catch { }
            if (version < currentVersion)
            {
                Debug.Log("old version found");
                if (version == 0)//4.17.26
                {
                    intestineMultiplier = Mathf.Round(intestineMultiplier * trainingModifier * 10) / 10;
                    if (intestineMultiplier > 8f) intestineMultiplier = 8f;
                }
            }
        }
        else
        {
            try
            {
                JsonUtility.FromJsonOverwrite(File.ReadAllText(Application.persistentDataPath + "/savedGame.json"), this);
            }
            catch { }
            LoadBlankSaveData();
        }
        //deleteSaveButton.SetActive(Settings.SaveEnabled);
        if (achievements.Length < 15)
        {
            bool[] updatedAchievements = new bool[15];
            for (int i = 0; i < achievements.Length; i++)
            {
                updatedAchievements[i] = achievements[i];
            }
            achievements = updatedAchievements;
            nakedMode = false;
        }
        if (preyHealth.Length < 5)
        {
            int[] updatedPreyHealth = new int[5];
            for (int i = 0; i < preyHealth.Length; i++)
            {
                updatedPreyHealth[i] = preyHealth[i];
            }
            preyHealth = updatedPreyHealth;
        }
        if (toggledStates.Length < 8)
        {
            bool[] updatedToggledStates = new bool[8];
            for (int i = 0; i < toggledStates.Length; i++)
            {
                updatedToggledStates[i] = toggledStates[i];
            }
            toggledStates = updatedToggledStates;
        }
        UpdatePreyHealthbars();
        UpdatePreyXray();
        for (int i = 0; i < preyHealth.Length; i++)
        {
            if (preyHealth[i] > 0) preyInside++;
        }
        eligibleMessages = new bool[messageList.Length];
        sentMessages = new bool[messageList.Length];
        xRayStartPosition = xRayWomb.localPosition;
        yield return null;
        alwaysEatButton.ForceState(alwaysUseEatingAnimation);
        skipFoodButton.ForceState(skipFoodMinigame);
        autoSexButton.SetActive(achievements[4]);
        if (!achievements[8]) nakedMode = false;
        sideviewToggle.SetActive(achievements[14]);
        playingDigestionSounds = toggledStates[7];
        micToggle.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, ((playingDigestionSounds && toggleButtons[1].isActive) ? 1f : 0.2f));
        nakedToggle.SetActive(achievements[8]);
        nakedToggle.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, (nakedMode ? 1f : 0.2f));
        toggleButtons[0].ForceState(toggledStates[0]);
        toggleButtons[1].ForceState(toggledStates[1]);
        UpdateDigestionSounds();
        toggleButtons[2].ForceState(toggledStates[2]);
        toggleButtons[3].ForceState(achievements[7] && toggledStates[3]);
        toggleButtons[3].gameObject.SetActive(achievements[7]);
        toggleButtons[4].ForceState(achievements[5] && toggledStates[4]);
        toggleButtons[4].gameObject.SetActive(achievements[5]);
        toggleButtons[5].ForceState(toggledStates[5]);
        toggleButtons[6].ForceState(achievements[4] && toggledStates[6]);
        toggleButtons[6].gameObject.SetActive(achievements[4]);
        micToggle.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, ((toggledStates[7] && toggledStates[1]) ? 1f : 0.2f));
        sideviewTop.GetComponent<SpriteRenderer>().color = transparentSideview ? oldColor : Color.white;
        sideviewBottom.GetComponent<SpriteRenderer>().color = transparentSideview ? oldColor : Color.white;
        nopan.GetComponent<SpriteRenderer>().enabled = false;//nopanMode && !nakedMode;
        glasses.SetCounterTo(glassesIndex);
        background.SetCounterTo(backgroundIndex);
        PrintAchievementBoard();
        //lastHourTransition = Time.time;
        StartCoroutine(HandleOtherToggles());
        StartCoroutine(MainRoutine());
    }



    void UpdateDigestionSounds()
    {
        hungryDigestionSounds.Mute(!(toggleButtons[1].isActive && playingDigestionSounds && stomachContents + intestineContents == 0f && hungerModifier > 1.7f));
        hungryDigestionSounds.volumeMultiplier = (hungerModifier - 1.6f) / 4;
        hungryDigestionSounds.maximumDelay = Mathf.Max(1f, 20f - (hungerModifier * 5));
        stuffedDigestionSounds.Mute(!(toggleButtons[1].isActive && playingDigestionSounds && stomachContents + intestineContents >= stomachCapacity * trainingModifier));
        stuffedDigestionSounds.volumeMultiplier = Mathf.Clamp((stomachContents + intestineContents - (stomachCapacity * trainingModifier)) / 15f, 0f, 1f);
        stuffedDigestionSounds.maximumDelay = Mathf.Max(2f, 16f - (stomachContents + intestineContents));
        stuffedDigestionSoundsCopy.Mute(!(toggleButtons[1].isActive && playingDigestionSounds && stomachContents + intestineContents >= stomachCapacity * trainingModifier * 2));
        stuffedDigestionSoundsCopy.volumeMultiplier = Mathf.Clamp((stomachContents + intestineContents - (stomachCapacity * trainingModifier)) / 15f, 0f, 1f);
        stuffedDigestionSoundsCopy.maximumDelay = Mathf.Max(4f, 20f - (stomachContents + intestineContents));
    }

    void UpdateEligibleMessages(int foodEaten, bool[] seenInteractions)
    {
        foodEaten += preyInside * 10;
        eligibleMessages[0] = imageIndex < 7;
        eligibleMessages[1] = imageIndex < 7;
        eligibleMessages[2] = true;
        eligibleMessages[3] = imageIndex < 7;
        eligibleMessages[4] = true;
        eligibleMessages[5] = true;
        eligibleMessages[6] = true;
        eligibleMessages[7] = true;
        eligibleMessages[8] = imageIndex > 4 && imageIndex < 10;
        eligibleMessages[9] = imageIndex > 4 && foodEaten > 3;
        eligibleMessages[10] = foodEaten > 10;
        eligibleMessages[11] = imageIndex > 8;
        eligibleMessages[12] = true;
        eligibleMessages[13] = foodEaten > 1 && !sodaMode;
        eligibleMessages[14] = imageIndex > 5 && foodEaten > 3;
        eligibleMessages[15] = true;
        eligibleMessages[16] = imageIndex > 5;
        eligibleMessages[17] = foodEaten > 6;
        eligibleMessages[18] = true;
        eligibleMessages[19] = imageIndex > 5;
        eligibleMessages[20] = foodEaten > 6;
        eligibleMessages[21] = foodEaten > 15;
        eligibleMessages[22] = foodEaten > 3;
        eligibleMessages[23] = imageIndex > 4 && foodEaten > 0;
        eligibleMessages[24] = foodEaten > 3;
        eligibleMessages[25] = foodEaten > 6;
        eligibleMessages[26] = foodEaten > 3;
        eligibleMessages[27] = imageIndex > 8;
        eligibleMessages[28] = foodEaten > 9;
        eligibleMessages[29] = imageIndex > 4 && imageIndex < 13;
        eligibleMessages[30] = foodEaten > 15;
        eligibleMessages[31] = imageIndex > 10;
        eligibleMessages[32] = imageIndex > 4 && foodEaten > 0;
        eligibleMessages[33] = imageIndex > 4 && foodEaten > 0;
        eligibleMessages[34] = imageIndex > 20 && foodEaten > 3;
        eligibleMessages[35] = imageIndex > 18;
        eligibleMessages[36] = true;
        eligibleMessages[37] = foodEaten > 15;
        eligibleMessages[38] = true;
        eligibleMessages[39] = imageIndex > 5 && foodEaten > 3;
        eligibleMessages[40] = foodEaten > 9;
        eligibleMessages[41] = imageIndex > 5;
        eligibleMessages[42] = imageIndex > 5 && foodEaten > 3;
        eligibleMessages[43] = foodEaten > 15;
        eligibleMessages[44] = foodEaten > 9;
        eligibleMessages[45] = imageIndex > 5;
        eligibleMessages[46] = imageIndex > 4 && foodEaten > 3;
        eligibleMessages[47] = fetusCount > 2 && seenInteractions[4];
        eligibleMessages[48] = startingSize > 7 && foodEaten > 9;
        eligibleMessages[49] = seenInteractions[4] && foodEaten >= (fetusCount + 1) * 5 && fetusCount > 0;
        messageList[49] = "Olviden comer para " + (fetusCount + 1) + ", esta comiendo para " + ((fetusCount + 1) * 10);
        eligibleMessages[50] = foodEaten > 6 && foodEaten < 10;
        eligibleMessages[51] = imageIndex > 12;
        eligibleMessages[52] = foodEaten > 15;
        eligibleMessages[53] = fetusCount > 1 && seenInteractions[4] && foodEaten > 15;
        eligibleMessages[54] = wombContents > 4f && cumulativeEarnings > 0;
        eligibleMessages[55] = foodEaten > 9;
        eligibleMessages[56] = foodEaten > 6;
        eligibleMessages[57] = imageIndex > 8 && foodEaten > 3;
        eligibleMessages[58] = true;
        eligibleMessages[59] = true;
        eligibleMessages[60] = foodEaten < 6;
        eligibleMessages[61] = foodEaten > 3 && imageIndex > 11;
        eligibleMessages[62] = foodEaten > 9;
        eligibleMessages[63] = foodEaten > 5;
        eligibleMessages[64] = true;
        eligibleMessages[65] = imageIndex > 20;
        eligibleMessages[66] = true;
        eligibleMessages[67] = fetusCount > 3 && pregnancyDays >= 20 && seenInteractions[4];
        eligibleMessages[68] = foodEaten > 3;
        eligibleMessages[69] = imageIndex > 16 && foodEaten > 9;
        eligibleMessages[70] = foodEaten > 9;
        eligibleMessages[71] = foodEaten < 6;
        eligibleMessages[72] = imageIndex > 10;
        eligibleMessages[73] = currentTime < 4;
        eligibleMessages[74] = currentTime > 7 && currentTime < 12 && foodEaten < 15;
        eligibleMessages[75] = foodEaten > 9;
        eligibleMessages[76] = true;
        eligibleMessages[77] = false;
        eligibleMessages[78] = imageIndex > 4;
        eligibleMessages[79] = foodEaten > 30;
        eligibleMessages[80] = imageIndex > 20;
        eligibleMessages[81] = imageIndex > 16;
        eligibleMessages[82] = imageIndex > 20;
        eligibleMessages[83] = pregnancyDays >= 20;
        eligibleMessages[84] = imageIndex > 10;
        eligibleMessages[85] = imageIndex > 16;
        eligibleMessages[86] = tattooToggle.GetComponent<ToggleButton>().isActive && imageIndex > 20;
        eligibleMessages[87] = foodEaten > 5;
        eligibleMessages[88] = imageIndex > 4;
        eligibleMessages[89] = imageIndex > 4 && imageIndex < 10;
        eligibleMessages[90] = foodEaten > 20;
        eligibleMessages[91] = foodEaten > 9 && imageIndex > 6 && imageIndex < 16;
        eligibleMessages[92] = foodEaten > 5;
        eligibleMessages[93] = pregnancyDays >= 20 && (seenInteractions[4] || seenInteractions[5]);
        eligibleMessages[94] = imageIndex > 12;
        eligibleMessages[95] = foodEaten > 20;
        eligibleMessages[96] = pregnancyDays >= 20;
        eligibleMessages[97] = true;
        eligibleMessages[98] = (seenInteractions[4] || seenInteractions[5]) && fetusCount > 0;
        eligibleMessages[99] = foodEaten > 9;
        eligibleMessages[100] = foodEaten > 20;
        eligibleMessages[101] = foodEaten > 5;
        eligibleMessages[102] = imageIndex > 19;
        eligibleMessages[103] = imageIndex > 7 && pregnancyDays >= 20;
        eligibleMessages[104] = imageIndex > 9 && imageIndex < 15;
        eligibleMessages[105] = imageIndex > 5 && imageIndex < 15;
        eligibleMessages[106] = foodEaten > 20;
        eligibleMessages[107] = foodEaten > 20;
        eligibleMessages[108] = fetusCount > 1 && foodEaten > 15;
        eligibleMessages[109] = fetusCount == 1 && foodEaten > 15;
        eligibleMessages[110] = false;
        eligibleMessages[111] = false;
        eligibleMessages[112] = Mathf.Min(breastOverride, breastIndex) > 0;
        eligibleMessages[113] = imageIndex > 11;
        eligibleMessages[114] = false;
        eligibleMessages[115] = doingSpecialMessage && preyInside < 3;
        eligibleMessages[116] = doingSpecialMessage && preyInside < 3;
        eligibleMessages[117] = doingSpecialMessage && preyInside < 3;
        eligibleMessages[118] = doingSpecialMessage && preyInside == 1;
        eligibleMessages[119] = doingSpecialMessage && preyInside > 1;
        eligibleMessages[120] = doingSpecialMessage && preyInside > 2;
        eligibleMessages[121] = doingSpecialMessage && preyInside > 1 && fetusCount > 1 && pregnancyDays >= 20 && seenInteractions[4];
        eligibleMessages[122] = doingSpecialMessage && preyInside > 1 && fetusCount > 1 && pregnancyDays >= 20 && seenInteractions[4];
        eligibleMessages[123] = doingSpecialMessage && preyInside == 1;
        eligibleMessages[124] = doingSpecialMessage && preyInside == 2;
        eligibleMessages[125] = doingSpecialMessage && preyInside > 3;
        eligibleMessages[126] = doingSpecialMessage && preyInside > 3;
        eligibleMessages[127] = doingSpecialMessage && preyInside == 5;
    }

    string GetBellyDescriptor()
    {
        string bellyDescriptor = "round";
        if (imageIndex > 7) bellyDescriptor = "huge";
        if (imageIndex > 13) bellyDescriptor = "enormous";
        if (imageIndex > 18) bellyDescriptor = "gigantic";
        return bellyDescriptor;
    }

    int BellyToFaceIndex(bool isJiggling)
    {
        int reactionFaceIndex;
        float foodContents = Mathf.Round((stomachContents + intestineContents + gasContents) * 1000) / 1000;
        switch (Mathf.Floor(foodContents))
        {
            case 0:
            case 1:
                reactionFaceIndex = isJiggling ? 0 : (imageIndex < 6 ? 7 : 2);
                break;
            case 2:
            case 3:
            case 4:
                reactionFaceIndex = isJiggling ? (imageIndex < 6 ? 2 : 11) : (imageIndex < 6 ? 7 : 2);
                break;
            case 5:
            case 6:
            case 7:
            case 8:
                reactionFaceIndex = isJiggling ? 3 : 8;
                break;
            case 9:
            case 10:
            case 11:
            case 12:
                reactionFaceIndex = isJiggling ? 9 : 3;
                break;
            default:
                reactionFaceIndex = 9;
                break;
        }

        if (Mathf.Floor(foodContents) > 22) reactionFaceIndex = isJiggling ? 9 : 19;
        
        if (!isJiggling)
        {
            if (babiesKicking) reactionFaceIndex = 11;
            if (preyInside > 0) reactionFaceIndex = (foodContents >= 9 ? 17 : 8);
        }
        if (isAsleep) reactionFaceIndex = 0;
        return reactionFaceIndex;
    }

    public IEnumerator SuckItIn()
    {
        if (imageIndex < 2) yield break;
        bool initialButtonState = achievementButton.GetComponent<Collider2D>().enabled;
        achievementButton.GetComponent<Collider2D>().enabled = false;
        recordButton.GetComponent<Collider2D>().enabled = false;
        float frameDelay = 0.03f;
        bool isTopHeavy = stomachContents + gasContents > intestineContents + wombContents + coomContents;
        int trueIndex;
        if (imageIndex <= 22)
        {
            trueIndex = imageIndex;
        }
        else
        {
            trueIndex = (int)(22 + (stomachContents + intestineContents + gasContents + wombContents + coomContents + chubVolume + 0.001f - 22) / 2);
        }//(int)(stomachContents + gasContents + intestineContents + wombContents + coomContents);
        frameDelay *= 1 + (trueIndex / 50f);
        int amountToDecrement = (int)Mathf.Clamp((int)(stomachContents + gasContents) - imageIndex, -2, 0) + 2;
        if (stomachContents + gasContents > 16f && amountToDecrement == 0) amountToDecrement = 1;
        faces.SetCounterTo(10);
        float startingXpos = stomachSprites.transform.localPosition.x;
        float startingYpos = stomachSprites.transform.localPosition.y;
        if (!isTopHeavy)
        {
            SetBellySprites(true, imageIndex);
            UpdateWombTattoo(true);
            yield return new WaitForSeconds(frameDelay);
        }
        Vector3 startPosForSuck = xRayWomb.localPosition;
        SetBellySprites(true, (int)Mathf.Min(characterSpritesTop.Length/3 - 1, trueIndex - 1));
        wombTattoo.SetCounterTo((int)(Mathf.Min(characterSpritesTop.Length/3 - 1, trueIndex - 1)) + (nakedMode ? 56 : (backgroundIndex == 0 ? 0 : 112)));
        stomachSprites.transform.localScale = new Vector3(1 - 0.025f * amountToDecrement, 1f, 1f);
        stomachSprites.transform.localPosition = new Vector3(startingXpos + 0.0015f * (stomachContents + gasContents - amountToDecrement), startingYpos + 0.0035f * (stomachContents + gasContents - amountToDecrement), 0f);
        nopan.SetCounterTo((int)Mathf.Min(characterSpritesTop.Length/3 - 1, trueIndex - 1));
        xRayWomb.localPosition = startPosForSuck + new Vector3(0.05f * (int)(Mathf.Max(4f, wombContents) + coomContents) / 19, 0.1f * (int)(Mathf.Max(4f, wombContents) + coomContents) / 19, 0f) + new Vector3(0.04f, 0f, 0f);
        coomWomb.localPosition = xRayWomb.localPosition;
        yield return new WaitForSeconds(frameDelay);
        SetBellySprites(true, (int)Mathf.Min(characterSpritesTop.Length/3 - 1, trueIndex - 2));
        wombTattoo.SetCounterTo((int)Mathf.Min(characterSpritesTop.Length/3 - 1, trueIndex - 2) + (nakedMode ? 56 : (backgroundIndex == 0 ? 0 : 112)));
        stomachSprites.transform.localScale = new Vector3(1 - 0.05f * amountToDecrement, 1f, 1f);
        stomachSprites.transform.localPosition = new Vector3(startingXpos + 0.003f * (stomachContents + gasContents - amountToDecrement), startingYpos + 0.007f * (stomachContents + gasContents - amountToDecrement), 0f);
        nopan.SetCounterTo((int)Mathf.Min(characterSpritesTop.Length/3 - 1, trueIndex - 2));
        xRayWomb.localPosition = startPosForSuck + new Vector3(0.1f * (int)(Mathf.Max(4f, wombContents) + coomContents) / 19, 0.1f * (int)(Mathf.Max(4f, wombContents) + coomContents) / 19, 0f) + new Vector3(0.08f, 0f, 0f);
        coomWomb.localPosition = xRayWomb.localPosition;
        yield return new WaitForSeconds(frameDelay);
        while (Input.GetMouseButton(0))
        {
            yield return null;
        }
        faces.SetCounterTo(gasContents > 0f ? 10 : BellyToFaceIndex(true));
        if (stomachContents + intestineContents > 3f)
        {
            if (stomachContents + intestineContents > 10f) { gurglePlayer.PlayRandom(); } else { gurglePlayer.PlayCustom(gurgleSound); }
        }
        if ((int)(stomachContents + intestineContents) >= 5 && gasContents == 0f) stuffedMoansPlayer.PlayRandom();
        SetBellySprites(true, (int)Mathf.Min(characterSpritesTop.Length/3 - 1, trueIndex - 1));
        stomachSprites.transform.localScale = new Vector3(1 - 0.025f * amountToDecrement, 1f, 1f);
        stomachSprites.transform.localPosition = new Vector3(startingXpos + 0.0015f * (stomachContents + gasContents - amountToDecrement), startingYpos + 0.0035f * (stomachContents + gasContents - amountToDecrement), 0f);
        wombTattoo.SetCounterTo((int)Mathf.Min(characterSpritesTop.Length/3 - 1, trueIndex - 1) + (nakedMode ? 56 : (backgroundIndex == 0 ? 0 : 112)));
        nopan.SetCounterTo((int)Mathf.Min(characterSpritesTop.Length/3 - 1, trueIndex - 1));
        xRayWomb.localPosition = startPosForSuck + new Vector3(0.05f * (int)(Mathf.Max(4f, wombContents) + coomContents) / 19, 0.1f * (int)(Mathf.Max(4f, wombContents) + coomContents) / 19, 0f) + new Vector3(0.04f, 0f, 0f);
        coomWomb.localPosition = xRayWomb.localPosition;
        yield return new WaitForSeconds(frameDelay);
        SetBellySprites(true, imageIndex);
        wombTattoo.SetCounterTo(imageIndex + (nakedMode ? 56 : (backgroundIndex == 0 ? 0 : 112)));
        stomachSprites.transform.localScale = new Vector3(1f, 1f, 1f);
        stomachSprites.transform.localPosition = new Vector3(startingXpos, startingYpos, 0f);
        nopan.SetCounterTo(imageIndex);
        xRayWomb.localPosition = startPosForSuck + new Vector3(0f, 0.1f * (int)(Mathf.Max(4f, wombContents) + coomContents) / 19, 0f);// + new Vector3(-0.04f * (imageIndex - (int)(Mathf.Max(4f, wombContents) + coomContents)), -0.04f * (imageIndex - (int)(Mathf.Max(4f, wombContents) + coomContents)), 0f);
        coomWomb.localPosition = xRayWomb.localPosition;
        yield return new WaitForSeconds(frameDelay * 3);
        SetBellySprites(false, imageIndex);
        UpdateWombTattoo(false);
        yield return new WaitForSeconds(frameDelay * 8);
        SetBellySprites(true, imageIndex);
        UpdateWombTattoo(true);
        yield return new WaitForSeconds(frameDelay * 8);
        if (!isTopHeavy)
        {
            //spriteRenderer.sprite = characterSpritesBtm[imageIndex];
            SetBellySprites(false, imageIndex);
            UpdateWombTattoo(false);           
        }
        yield return new WaitForSeconds(frameDelay * 8);
        if (gasContents > 0f)
        {
            StartCoroutine(plapsPlayer.PlayCustomWaitFor(burpSounds[gasContents > 0.5f ? 1 : 0], stuffedMoansPlayer.GetComponent<AudioSource>()));
            StartCoroutine(ChangeFaceDuringClip(stuffedMoansPlayer, burpSounds[gasContents > 0.5f ? 1 : 0].length, 0.08f));
            while (gasContents >= 1f)
            {
                gasContents -= 1f;
                PrintStats();
                yield return new WaitForSeconds(0.1f);
            }
            gasContents = 0f;
            PrintStats();
        }
        faces.SetCounterTo(BellyToFaceIndex(false));
        achievementButton.GetComponent<Collider2D>().enabled = initialButtonState;
        recordButton.GetComponent<Collider2D>().enabled = !isStreaming && !isAsleep && daysUntilNextStream <= 0;

    }

    public IEnumerator CreateMilkStream(int sprayCount, float sprayDelay, float startDelay)
    {
        if (sprayCount == 0) yield break;
        yield return new WaitForSeconds(startDelay);
        plapsPlayer.PlayAtIndex(Random.Range(0, 3));
        for (int i = 0; i < sprayCount; i++)
        {
            SprayMilk();
            yield return new WaitForSeconds(sprayDelay);
        }
    }

    public void SprayMilk()
    {
        Vector3 leftOffset = Vector3.zero;
        Vector3 rightOffset = Vector3.zero;

        if (Mathf.Min(breastOverride, breastIndex) == 1)
        {
            switch (imageIndex)
            {
                case 22:
                    leftOffset = new Vector3(0.011f, 0.029f, 0f);
                    rightOffset = new Vector3(0f, 0.033f, 0f);
                    break;
                case 23:
                    leftOffset = new Vector3(0.015f, 0.058f, 0f);
                    rightOffset = new Vector3(0.011f, 0.055f, 0f);
                    break;
                case 24:
                    leftOffset = new Vector3(0.033f, 0.131f, 0f);
                    rightOffset = new Vector3(0.04f, 0.128f, 0f);
                    break;
                case 25:
                    leftOffset = new Vector3(0.037f, 0.172f, 0f);
                    rightOffset = new Vector3(0.072f, 0.178f, 0f);
                    break;
                case 26:
                    leftOffset = new Vector3(0.042f, 0.205f, 0f);
                    rightOffset = new Vector3(0.096f, 0.206f, 0f);
                    break;
                case 27:
                    leftOffset = new Vector3(0.028f, 0.224f, 0f);
                    rightOffset = new Vector3(0.139f, 0.23f, 0f);
                    break;
                default:
                    break;
            }
        }
        else if (Mathf.Min(breastOverride, breastIndex) == 2)
        {
            switch (imageIndex)
            {
                case 11:
                    leftOffset = new Vector3(-0.355f, -0.094f, 0f);
                    rightOffset = new Vector3(-0.177f, -0.106f, 0f);
                    break;
                case 12:
                    leftOffset = new Vector3(-0.342f, -0.06f, 0f);
                    rightOffset = new Vector3(-0.181f, -0.064f, 0f);
                    break;
                case 13:
                    leftOffset = new Vector3(-0.338f, -0.033f, 0f);
                    rightOffset = new Vector3(-0.173f, -0.026f, 0f);
                    break;
                case 14:
                    leftOffset = new Vector3(-0.342f, -0.003f, 0f);
                    rightOffset = new Vector3(-0.181f, 0.008f, 0f);
                    break;
                case 15:
                    leftOffset = new Vector3(-0.338f, 0.02f, 0f);
                    rightOffset = new Vector3(-0.185f, 0.027f, 0f);
                    break;
                case 16:
                    leftOffset = new Vector3(-0.342f, 0.035f, 0f);
                    rightOffset = new Vector3(-0.185f, 0.05f, 0f);
                    break;
                case 17:
                    leftOffset = new Vector3(-0.342f, 0.058f, 0f);
                    rightOffset = new Vector3(-0.181f, 0.069f, 0f);
                    break;
                case 18:
                    leftOffset = new Vector3(-0.342f, 0.069f, 0f);
                    rightOffset = new Vector3(-0.189f, 0.077f, 0f);
                    break;
                case 19:
                    leftOffset = new Vector3(-0.342f, 0.084f, 0f);
                    rightOffset = new Vector3(-0.193f, 0.085f, 0f);
                    break;
                case 20:
                    leftOffset = new Vector3(-0.346f, 0.088f, 0f);
                    rightOffset = new Vector3(-0.185f, 0.1f, 0f);
                    break;
                case 21:
                    leftOffset = new Vector3(-0.346f, 0.096f, 0f);
                    rightOffset = new Vector3(-0.185f, 0.111f, 0f);
                    break;
                case 22:
                    leftOffset = new Vector3(-0.342f, 0.107f, 0f);
                    rightOffset = new Vector3(-0.185f, 0.119f, 0f);
                    break;
                case 23:
                    leftOffset = new Vector3(-0.338f, 0.13f, 0f);
                    rightOffset = new Vector3(-0.177f, 0.149f, 0f);
                    break;
                case 24:
                    leftOffset = new Vector3(-0.33f, 0.175f, 0f);
                    rightOffset = new Vector3(-0.17f, 0.213f, 0f);
                    break;
                case 25:
                    leftOffset = new Vector3(-0.345f, 0.251f, 0f);
                    rightOffset = new Vector3(-0.161f, 0.279f, 0f);
                    break;
                case 26:
                    leftOffset = new Vector3(-0.307f, 0.269f, 0f);
                    rightOffset = new Vector3(-0.147f, 0.303f, 0f);
                    break;
                case 27:
                    leftOffset = new Vector3(-0.288f, 0.355f, 0f);
                    rightOffset = new Vector3(-0.128f, 0.404f, 0f);
                    break;
                default:
                    leftOffset = new Vector3(-0.326f, -0.194f, 0f);
                    rightOffset = new Vector3(-0.171f, -0.208f, 0f);
                    break;
            }
        }
        //leftNipple.localRotation = Quaternion.Euler(0f, 0f, 0f);
        //rightNipple.localRotation = Quaternion.Euler(0f, 0f, 0f);
        //leftNipple.localPosition = leftNipStartPos + leftOffset;
        //rightNipple.localPosition = rightNipStartPos + rightOffset;

        GameObject newLeftSquirt = Instantiate(leftSquirt, transform.position + leftOffset, Quaternion.identity);
        newLeftSquirt.transform.parent = this.transform;
        newLeftSquirt.transform.localPosition = leftOffset;
        newLeftSquirt.transform.parent = leftNipple;
        GameObject newRightSquirt = Instantiate(rightSquirt, transform.position + rightOffset, Quaternion.identity);
        newRightSquirt.transform.parent = this.transform;
        newRightSquirt.transform.localPosition = rightOffset;
        newRightSquirt.transform.parent = rightNipple;
        leftNipple.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-15f, 15f));
        rightNipple.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-15f, 15f));
        newLeftSquirt.transform.parent = null;//this.transform;
        newRightSquirt.transform.parent = null;//this.transform;
    }

    public IEnumerator BellyJiggle(bool useDefaultBehavior)
    {
        if (isPlayingJiggleAnim) yield break;
        isPlayingJiggleAnim = true;
        //bool initialState = overrideFace.enabled;
        bool initialButtonState = achievementButton.GetComponent<Collider2D>().enabled;

        achievementButton.GetComponent<Collider2D>().enabled = false;
        recordButton.GetComponent<Collider2D>().enabled = false;

        if (!minigameUI.activeInHierarchy)
        {
            if (useDefaultBehavior)
            {
                //overrideFace.enabled = true;

                if (Mathf.Floor(Mathf.Round((stomachContents + intestineContents + gasContents) * 1000) / 1000) >= 5)
                {
                    if (!isAsleep && gasContents == 0f) stuffedMoansPlayer.PlayRandom();
                    if (stomachContents + intestineContents > 1.5f && Random.Range(0, Mathf.Max(0, 8 - imageIndex)) == 0)
                    {
                        if (stomachContents + intestineContents > 10f) { gurglePlayer.PlayRandom(); } else { gurglePlayer.PlayCustom(gurgleSound); }
                    }
                }
                faces.SetCounterTo(gasContents > 0f ? 10 : BellyToFaceIndex(true));
            }
            if (doingSpecialMessage) faces.SetCounterTo(12);
        }



        float baseJiggleRate = 0.1f;
        baseJiggleRate *= 1 + ((float)imageIndex / 20);
        //if (largeBreastMode && nakedMode && Random.Range(0, 150000) < bankedCalories - 50000) StartCoroutine(CreateMilkStream(1 + (bankedCalories - 50000) / 15000, 0.05f, Random.Range(0f, baseJiggleRate * 4)));
        bool topHeavy = stomachContents + gasContents > intestineContents + wombContents + coomContents;
        SetBellySprites(!topHeavy, imageIndex);
        UpdateWombTattoo(!topHeavy);
        yield return new WaitForSeconds(baseJiggleRate * 1);
        SetBellySprites(topHeavy, imageIndex);
        UpdateWombTattoo(topHeavy);
        yield return new WaitForSeconds(baseJiggleRate * 2);
        if (imageIndex >= 6)
        {
            if (isStreaming && lastJiggledSize < imageIndex && useDefaultBehavior)
            {
                streamEarnings += 5 * (imageIndex - lastJiggledSize);
                lastJiggledSize = imageIndex;
                foodDescription = "A few extra donations roll in as your " + GetBellyDescriptor() + " belly jiggles in front of the camera.";
                if (!sentMessages[77])
                {
                    commentGenerator.GenerateComment(messageList[77]);
                    sentMessages[77] = true;
                }
            }
            SetBellySprites(!topHeavy, imageIndex);
            UpdateWombTattoo(!topHeavy);
            yield return new WaitForSeconds(baseJiggleRate * 1);
            SetBellySprites(topHeavy, imageIndex);
            UpdateWombTattoo(topHeavy);
        }
        recordButton.GetComponent<Collider2D>().enabled = !isStreaming && !isAsleep && daysUntilNextStream <= 0;

        if (!minigameUI.activeInHierarchy && !isAsleep && useDefaultBehavior)
        {
            if (gasContents > 0f)
            {
                yield return new WaitForSeconds(0.2f);
                StartCoroutine(plapsPlayer.PlayCustomWaitFor(burpSounds[gasContents > 0.5f ? 1 : 0], stuffedMoansPlayer.GetComponent<AudioSource>()));
                StartCoroutine(ChangeFaceDuringClip(stuffedMoansPlayer, burpSounds[gasContents > 0.5f ? 1 : 0].length + 0.1f, 0.08f));
                while (gasContents >= 1f)
                {
                    gasContents -= 1f;
                    PrintStats();
                    yield return new WaitForSeconds(0.1f);
                }
                gasContents = 0f;
                PrintStats();
            }
            else if (stomachContents + intestineContents > 2f && Random.Range(0, Mathf.Max(3, 10 - imageIndex)) == 0)
            {
                StartCoroutine(plapsPlayer.PlayCustomWaitFor(hiccupSound, stuffedMoansPlayer.GetComponent<AudioSource>()));
                StartCoroutine(ChangeFaceDuringClip(stuffedMoansPlayer, 0.2f, 0.08f));
            }
        }
        achievementButton.GetComponent<Collider2D>().enabled = initialButtonState;

        if (useDefaultBehavior)
        {
            holdFaceDuration = (gasContents > 0f ? 0.9f : 0.6f);
        }
        isPlayingJiggleAnim = false;
        if ((babiesKicking || preyInside > 0) && !givingBirth)
        {
            if (useDefaultBehavior) yield return new WaitForSeconds(holdFaceDuration);
            if (holdFaceDuration <= 0f) faces.SetCounterTo(doingSpecialMessage ? 12 : BellyToFaceIndex(false));
        }
    }

    public IEnumerator BellyJiggle(bool useDefaultBehavior, float speedMultiplier)
    {
        while (isPlayingJiggleAnim) yield return null;
        isPlayingJiggleAnim = true;
        //bool initialState = overrideFace.enabled;
        bool initialButtonState = achievementButton.GetComponent<Collider2D>().enabled;

        achievementButton.GetComponent<Collider2D>().enabled = false;
        recordButton.GetComponent<Collider2D>().enabled = false;

        if (!minigameUI.activeInHierarchy)
        {
            if (useDefaultBehavior)
            {
                //overrideFace.enabled = true;

                if (Mathf.Floor(Mathf.Round((stomachContents + intestineContents + gasContents) * 1000) / 1000) >= 5)
                {
                    if (!isAsleep && gasContents == 0f) stuffedMoansPlayer.PlayRandom();
                    if (stomachContents + intestineContents > 1.5f && Random.Range(0, Mathf.Max(0, 8 - imageIndex)) == 0)
                    {
                        if (stomachContents + intestineContents > 10f) { gurglePlayer.PlayRandom(); } else { gurglePlayer.PlayCustom(gurgleSound); }
                    }
                }
                faces.SetCounterTo(gasContents > 0f ? 10 : BellyToFaceIndex(true));
            }
            else 
            if (doingSpecialMessage) faces.SetCounterTo(12);
        }


        float baseJiggleRate = 0.1f;
        baseJiggleRate *= 1 + ((float)imageIndex / 20);
        //if (largeBreastMode && nakedMode && Random.Range(0, 150000) < bankedCalories - 50000) StartCoroutine(CreateMilkStream(1 + (bankedCalories - 50000) / 15000, 0.05f, Random.Range(0f, baseJiggleRate * 4)));
        bool topHeavy = stomachContents + gasContents > intestineContents + wombContents + coomContents;
        SetBellySprites(!topHeavy, imageIndex);
        UpdateWombTattoo(!topHeavy);
        yield return new WaitForSeconds(baseJiggleRate * speedMultiplier);
        SetBellySprites(topHeavy, imageIndex);
        UpdateWombTattoo(topHeavy);
        yield return new WaitForSeconds(baseJiggleRate * 2 * speedMultiplier);
        if (imageIndex >= 6)
        {
            if (isStreaming && lastJiggledSize < imageIndex && useDefaultBehavior)
            {
                streamEarnings += 5 * (imageIndex - lastJiggledSize);
                lastJiggledSize = imageIndex;
                foodDescription = "A few extra donations roll in as your " + GetBellyDescriptor() + " belly jiggles in front of the camera.";
                if (!sentMessages[77])
                {
                    commentGenerator.GenerateComment(messageList[77]);
                    sentMessages[77] = true;
                }
            }
            SetBellySprites(!topHeavy, imageIndex);
            UpdateWombTattoo(!topHeavy);
            yield return new WaitForSeconds(baseJiggleRate * speedMultiplier);
            SetBellySprites(topHeavy, imageIndex);
            UpdateWombTattoo(topHeavy);
        }
        recordButton.GetComponent<Collider2D>().enabled = !isStreaming && !isAsleep && daysUntilNextStream <= 0;

        if (!minigameUI.activeInHierarchy && !isAsleep && useDefaultBehavior)
        {
            if (gasContents > 0f)
            {
                yield return new WaitForSeconds(0.2f);
                StartCoroutine(plapsPlayer.PlayCustomWaitFor(burpSounds[gasContents > 0.5f ? 1 : 0], stuffedMoansPlayer.GetComponent<AudioSource>()));
                StartCoroutine(ChangeFaceDuringClip(stuffedMoansPlayer, burpSounds[gasContents > 0.5f ? 1 : 0].length + 0.1f, 0.08f));
                while (gasContents >= 1f)
                {
                    gasContents -= 1f;
                    PrintStats();
                    yield return new WaitForSeconds(0.1f);
                }
                gasContents = 0f;
                PrintStats();
            }
            else if (stomachContents + intestineContents > 2f && Random.Range(0, Mathf.Max(3, 10 - imageIndex)) == 0)
            {
                StartCoroutine(gaspPlayer.PlayCustomWaitFor(hiccupSound, stuffedMoansPlayer.GetComponent<AudioSource>()));
                StartCoroutine(ChangeFaceDuringClip(stuffedMoansPlayer, 0.2f, 0.08f));
            }
        }
        achievementButton.GetComponent<Collider2D>().enabled = initialButtonState;

        if (useDefaultBehavior)
        {
            holdFaceDuration = (gasContents > 0f ? 0.9f : 0.6f);
        }
        isPlayingJiggleAnim = false;
        if ((babiesKicking || preyInside > 0) && !givingBirth)
        {
            if (useDefaultBehavior) yield return new WaitForSeconds(holdFaceDuration);
            if (holdFaceDuration <= 0f) faces.SetCounterTo(doingSpecialMessage ? 12 : BellyToFaceIndex(false));
        }
    }

    IEnumerator SodaBloat()
    {
        bool initialButtonState = achievementButton.GetComponent<Collider2D>().enabled;
        achievementButton.GetComponent<Collider2D>().enabled = false;
        recordButton.GetComponent<Collider2D>().enabled = false;
        medicineButtons[7].SetActive(false);
        float nonWombContents = stomachContents + intestineContents + gasContents;
        if (activeSodaContents > 0.1999f)// && stomachContents + gasContents < 14f)
        {
            faces.SetCounterTo(10);
            gulpPlayer.PlayRandomSelf();
            yield return new WaitForSeconds(1.2f);
            gurglePlayer.PlayCustom(gurgleSound);
            if (nonWombContents < 4f)
            {
                faces.SetCounterTo(11);
            }
            else if (nonWombContents < 8f)
            {
                faces.SetCounterTo(3);
                stuffedMoansPlayer.PlayRandom();
            }
            else
            {
                faces.SetCounterTo(9);
                stuffedMoansPlayer.PlayRandom();
            }
        }
        int inflationRounds = 0;
        int earningsFromBloat = 0;
        while (activeSodaContents > 0.1999f)
        {
            activeSodaContents -= 0.2f;
            inflationRounds++;
            earningsFromBloat += inflationRounds * 2;
            if (activeSodaContents < 0f) activeSodaContents = 0f;
            //if ((int)Mathf.Min(characterSpritesBtm.Length - 1, Mathf.Floor(stomachContents + intestineContents + gasContents + wombContents + coomContents)) > imageIndex) gurglePlayer.PlayRandom();
            nonWombContents = stomachContents + intestineContents + gasContents;
            if (nonWombContents < 4f && nonWombContents + 0.2f > 4f)
            {
                faces.SetCounterTo(3);
                stuffedMoansPlayer.PlayRandom();
                gurglePlayer.PlayCustom(gurgleSound);
            }
            if (nonWombContents < 6f && nonWombContents + 0.2f > 6f)
            {
                gurglePlayer.PlayRandom();
            }
            if (nonWombContents < 8f && nonWombContents + 0.2f > 8f)
            {
                faces.SetCounterTo(9);
                stuffedMoansPlayer.PlayRandom();
                gurglePlayer.PlayRandom();
            }
            if (nonWombContents < 10f && nonWombContents + 0.2f > 10f)
            {
                gurglePlayer.PlayRandom();
            }
            if (nonWombContents < 12f && nonWombContents + 0.2f > 12f)
            {
                stuffedMoansPlayer.PlayRandom();
                gurglePlayer.PlayRandom();
            }
            gasContents += 0.2f;
            PrintStats();
            yield return new WaitForSeconds(0.1f);
            /*if (stomachContents + gasContents >= 24f)
            {
                activeSodaContents = 0f;
                StartCoroutine(plapsPlayer.PlayCustomWaitFor(burpSounds[gasContents > 0.5f ? 1 : 0], stuffedMoansPlayer.GetComponent<AudioSource>()));
                StartCoroutine(ChangeFaceDuringClip(stuffedMoansPlayer, burpSounds[gasContents > 0.5f ? 1 : 0].length + 0.1f, 0.08f));
                PrintStats();
            }*/
        }
        if (activeSodaContents > 0f)
        {
            gasContents += activeSodaContents;
            PrintStats();
            yield return new WaitForSeconds(0.1f);
            activeSodaContents = 0f;
        }
        if (inflationRounds > 5)
        {
            List<int> indexes = new List<int>();
            if (!sentMessages[110]) indexes.Add(110);
            if (!sentMessages[111]) indexes.Add(111);

            if (indexes.Count > 0)
            {
                int selectedIndex = indexes[Random.Range(0, indexes.Count)];
                commentGenerator.GenerateComment(messageList[selectedIndex]);
                sentMessages[selectedIndex] = true;
            }
        }
        streamEarnings += earningsFromBloat;
        yield return null;
        achievementButton.GetComponent<Collider2D>().enabled = initialButtonState;
        recordButton.GetComponent<Collider2D>().enabled = !isStreaming && !isAsleep && daysUntilNextStream <= 0;
    }

    IEnumerator ChangeFaceDuringClip(AudioPlayer player, float duration, float delay)
    {
        while (player.GetComponent<AudioSource>().isPlaying)
        {
            yield return null;
        }
        yield return new WaitForSeconds(delay);
        hiccupMouth.enabled = true;
        //overrideFace.enabled = true;
        //holdFaceDuration += duration;
        yield return new WaitForSeconds(duration);
        hiccupMouth.enabled = false;
    }

    public void UpdateMedicineText()
    {
        int numberOfAchievements = 0;
        for (int i = 0; i < achievements.Length; i++)
        {
            if (achievements[i]) numberOfAchievements++;
        }
        maxFertilityBonus = numberOfAchievements / 3;
        string updatedText = "";
        if (cheatMode)
        {
            medicineButtons[0].SetActive(trainingModifier + intestineMultiplier < 11f || bankedCalories < 100000);
            medicineButtons[1].SetActive(true);
            medicineButtons[2].SetActive(money < 88888888);
            medicineButtons[3].SetActive(true);
            medicineButtons[4].SetActive(preyInside + preyOutside < preyHealth.Length);
            medicineButtons[5].SetActive(true);
            medicineButtons[6].SetActive(numberOfAchievements < achievements.Length);
            medicineButtons[7].SetActive(fetusCount > 0 && pregnancyDays < 40 + overdueDays);// && stomachContents + gasContents < 24f);

            medicinePrices[3] = ((achievements[10] && fetusCount == 0) ? (2000 + 2000 * Mathf.Min(fertilityBonus, 4)) : 1000);


            updatedText += "Max capacity + breast size\n\n";
            updatedText += "Max resources\n\n";
            updatedText += "Max money\n\n";
            updatedText += ((chubVolume < 6f) ? ("Add belly fat\n\n") : "Remove all belly fat\n\n");
            updatedText += "Spawn more prey\n\n";
            updatedText += (berserkMode ? "Disable" : "Enable") + " berserk mode\n\n";
            updatedText += "Unlock all achievements\n\n";
            updatedText += "Skip 1 pregnancy day";
        }
        else
        {
            medicineButtons[0].SetActive(isNauseous);
            medicineButtons[1].SetActive(((stomachContents > 0f && intestineContents < (intestineCapacity * intestineMultiplier)) || preyInside > 0) && enzymeStock > 0);
            medicineButtons[2].SetActive(intestineContents > 0f && !tookLaxative && !isStreaming);
            medicineButtons[3].SetActive(fetusCount > 0 ? (Mathf.Round(wombContents * 10000) / 10000 < Mathf.Round(pregnancyDays * (0.15f + 0.05f * fetusCount) * 10000) / 10000) : (achievements[10] ? (fertilityBonus < maxFertilityBonus) : false));
            medicineButtons[4].SetActive(hungerTimer < 10);
            medicineButtons[5].SetActive(!tookCaffeine);
            medicineButtons[6].SetActive(!usedViagra);
            medicineButtons[7].SetActive(activeSodaContents > 0f);// && stomachContents + gasContents < 24f);

            medicinePrices[3] = ((achievements[10] && fetusCount == 0) ? (2000 + 2000 * Mathf.Min(fertilityBonus, 4)) : 1000);

            
            updatedText += "Antiemetic: cures nausea\n\n";
            updatedText += "Enzyme: digest some food in stomach (" + enzymeStock + ")\n\n";
            updatedText += "Laxative: " + (tookLaxative ? "already taken today\n\n" : (isStreaming ? "can't take while streaming\n\n" : "digest all food in intestines\n\n"));
            updatedText += ((achievements[10] && fetusCount == 0) ? ("Ovulatex: raises multiples chance (" + fertilityBonus + "/" + maxFertilityBonus + ")\n\n") : "Folate: restore 1 day of missed growth\n\n");
            updatedText += "Ghrelin: +1 hr of natural hunger\n\n";
            updatedText += "Caffeine: sleep at " + (ampmMode ? "3 AM" : "03:00") + "\n\n";
            updatedText += "Sildenafil: " + (usedViagra ? "already used today\n\n" : "refill semen, 5x regen until " + (ampmMode ? "8 AM" : "08:00") + "\n\n");
            updatedText += "Mentos: reacts on contact with soda";
        }
        medicineText.text = updatedText;
        updatedText = "";

        for (int i = 0; i < medicinePrices.Length; i++)
        {
            updatedText += "$" + (cheatMode ? 0 : medicinePrices[i]) + "\n\n";
        }
        medicinePricesText.text = updatedText;

        for (int i = 0; i < medicinePrices.Length; i++)
        {
            medicineButtons[i].GetComponent<Collider2D>().enabled = (cheatMode ? true : (money >= medicinePrices[i]));
            medicineButtons[i].GetComponent<SpriteRenderer>().color = (money >= medicinePrices[i] || cheatMode) ? new Color(0f, 1f, 0.07058835f) : new Color(0.5f, 0.5f, 0.5f);
        }
        //string newMedicineText = "";
        moneyText.text = "$" + money;
    }

    public void UpdateAchievements(int index)
    {
        achievements[index] = true;
        string achievementMessage = "";
        string rewardMessage = "";
        switch (index)
        {
            case 0:
                achievementMessage = "Eater of Worlds: Reach a hunger multiplier of 4x.";
                rewardMessage = "Reward: earn 2 leaves per day";
                break;
            case 1:
                achievementMessage = "No Lunch Break: Spend every waking hour of the day with an overfilled stomach.";
                rewardMessage = "Reward: eat twice if near limit";
                break;
            case 2:
                achievementMessage = "Miss Piggy: Digest 10000 calories in one day.";
                rewardMessage = "Reward: digestion starts 1 hour sooner";
                break;
            case 3:
                achievementMessage = "Mucho Texto: Have a total of 20L or more in your stomach and intestines.";
                rewardMessage = "Reward: intestines fill 33% faster";
                flowRate = 0.4f;
                break;
            case 4:
                achievementMessage = "Take That, Triple Finish: Get filled with the maximum amount of baby batter.";
                rewardMessage = "Reward: womb tattoo + auto sex";
                wombTattoo.GetComponent<SpriteRenderer>().enabled = true;
                toggleButtons[6].gameObject.SetActive(true);
                toggleButtons[6].ForceState(true);
                autoSexButton.SetActive(true);
                break;
            case 5:
                achievementMessage = "Opening Kickoff: Experience your first fetal movement.";
                rewardMessage = "Reward: womb X-ray";
                toggleButtons[4].gameObject.SetActive(true);
                //xRayToggle.GetComponent<ToggleButton>().ForceState(true);
                break;
            case 6:
                achievementMessage = "The Morning After: Wake up with your stomach still overfilled from last night.";
                rewardMessage = "Reward: internal stat display";
                statsView.SetActive(true);
                break;
            case 7:
                achievementMessage = "Elastigirl: Reach the highest stomach stretching multiplier.";
                rewardMessage = "Reward: delayed fasting penalty + stomach X-ray";
                toggleButtons[3].gameObject.SetActive(true);
                break;
            case 8:
                achievementMessage = "That's No Moon: Reach the largest possible belly size.";
                rewardMessage = "Reward: naked mode unlocked\n+ auto food restock";
                nakedToggle.SetActive(true);
                break;
            case 9:
                achievementMessage = "Queen of Kebabs: Earn a total of $10000 through streaming.";
                rewardMessage = "Reward: stream every day \n+ berserk mode";
                break;
            case 10:
                achievementMessage = "Seed of Destiny: Deliver a perfectly healthy baby.";
                rewardMessage = "Reward: fertility drug unlocked";
                break;
            case 11:
                achievementMessage = "Full Term: Reach the end of the last day of pregnancy.";
                rewardMessage = "Reward: achievement conditions revealed";
                break;
            case 12:
                achievementMessage = "Inner Tube: Reach the maximum possible intestine capacity.";
                rewardMessage = "Reward: +20 daily enzyme uses";
                enzymeStock += 20;
                break;
            case 13:
                achievementMessage = "Carnivore: Fulfill your calorie requirements using only prey for 3 days.";
                rewardMessage = "Reward: always swallow prey";
                daysEatingPreyOnly = 0;
                //preySpawner.UpdateValues(preyInside, (stomachCapacity * trainingModifier * hungerModifier) / 4)
                break;
            case 14:
                achievementMessage = "Mega Milk: Store enough extra calories for a larger breast size.";
                rewardMessage = "Reward: side view unlocked";
                sideviewToggle.SetActive(true);
                break;
            default:
                achievementMessage = "Naughty Boy: Cause an array index out of bounds exception.";
                break;
        }

        achievementPlayer.PlayRandom();
        achievementText.text = "ACHIEVEMENT\n" + achievementMessage + "\n\n" + rewardMessage;

        //Debug.Log(achievementMessage);
        //Debug.Log(rewardMessage);
    }

    public void PrintAchievementBoard()
    {
        string achievementName = "";
        string achievementDescription = "";
        string rewardMessage = "";

        string finalString = "";
        string rewardString = "";

        for (int i = 0; i < achievements.Length; i++)
        {
            rewardMessage = "";
            switch (i)
            {
                case 0:
                    achievementName = "Eater of Worlds";
                    achievementDescription = "Reach a hunger multiplier of 4x.";
                    rewardMessage = "2 leaves / day";
                    break;
                case 1:
                    achievementName = "No Lunch Break";
                    achievementDescription = "Spend every waking hour of the day with an overfilled stomach.";
                    rewardMessage = "eat twice when near limit";
                    break;
                case 2:
                    achievementName = "Miss Piggy";
                    achievementDescription = "Digest 10000 calories in one day.";
                    rewardMessage = "-1 digestion delay";
                    break;
                case 3:
                    achievementName = "Mucho Texto";
                    achievementDescription = "Have a total of 20L or more in your stomach and intestines.";
                    rewardMessage = "+33% flow rate";
                    break;
                case 4:
                    achievementName = "Take That, Triple Finish";
                    achievementDescription = "Get filled with the maximum amount of baby batter.";
                    rewardMessage = "auto mode sex +      womb tattoo";
                    break;
                case 5:
                    achievementName = "Opening Kickoff";
                    achievementDescription = "Experience your first fetal movement.";
                    rewardMessage = "womb x-ray";
                    break;
                case 6:
                    achievementName = "The Morning After";
                    achievementDescription = "Wake up with your stomach still overfilled from last night.";
                    rewardMessage = "internal stat display";
                    break;
                case 7:
                    achievementName = "Elastigirl";
                    achievementDescription = "Reach the highest stomach stretching multiplier.";
                    rewardMessage = "delayed fasting penalty + stomach x-ray";
                    break;
                case 8:
                    achievementName = "That's No Moon";
                    achievementDescription = "Reach the largest possible belly size.";
                    rewardMessage = "naked mode + auto food restock up to 30";
                    break;
                case 9:
                    achievementName = "Queen of Kebabs";
                    achievementDescription = "Earn a total of $10000 through streaming.";
                    rewardMessage = "stream every day + berserk mode";
                    break;
                case 10:
                    achievementName = "Seed of Destiny";
                    achievementDescription = "Give birth to a perfectly healthy baby.";
                    rewardMessage = "fertility drug, +1 max / 3 achievements";
                    break;
                case 11:
                    achievementName = "Full Term";
                    achievementDescription = "Reach the end of the last day of pregnancy.";
                    rewardMessage = "achievement conditions revealed";
                    break;
                case 12:
                    achievementName = "Inner Tube";
                    achievementDescription = "Reach the maximum possible intestine capacity.";
                    rewardMessage = "+20 daily enzyme uses";
                    break;
                case 13:
                    achievementName = "Carnivore";
                    achievementDescription = "Fulfill your calorie requirements using only prey for 3 days.";
                    rewardMessage = "always swallow prey";
                    break;
                case 14:
                    achievementName = "Mega Milk";
                    achievementDescription = "Store enough extra calories for a larger breast size.";
                    rewardMessage = "side view unlocked";
                    break;
                default:
                    achievementName = "Unhandled Exception Guy";
                    achievementDescription = "Attempt to access an array index that is out of bounds.";
                    rewardMessage = "--";
                    Debug.Log(i);
                    break;
            }
            finalString += achievementName + ": " + ((achievements[i] || achievements[11]) ? achievementDescription : "??????") + "\n\n";
            rewardString += "\n" + (achievements[i] ? rewardMessage : "") + "\n";
        }
        achievementBoard.text = finalString;
        achievementRewards.text = rewardString;  
    }

    /*void UpdateWombTattoo()
    {
        wombTattoo.SetCounterTo(imageIndex + (stomachContents > intestineContents + wombContents + coomContents ? 0 : 27));
        //xRayWomb.
    }*/

    void UpdateWombTattoo(bool isTopHeavy)
    {
        wombTattoo.SetCounterTo(imageIndex + (isTopHeavy ? 0 : 28) + (nakedMode ? 56 : (backgroundIndex == 0 ? 0 : 112)));
        /*if (nakedMode)
        {
            nopan.GetComponent<SpriteRenderer>().enabled = false;
        }
        else
        {
            nopan.GetComponent<SpriteRenderer>().enabled = nopanMode;
        }*/
        nopan.SetCounterTo(imageIndex + (isTopHeavy ? 0 : 28));
        if (nakedMode) nopan.GetComponent<SpriteRenderer>().enabled = false;
        xRayWomb.localPosition = xRayStartPosition + (isTopHeavy ? new Vector3(0f, 0.1f * (int)(Mathf.Max(4f, wombContents) + coomContents) / 19, 0f) : Vector3.zero) + new Vector3(-0.06f * (imageIndex - (int)(Mathf.Max(4f, wombContents) + coomContents)), -0.05f * (imageIndex - (int)(Mathf.Max(4f, wombContents) + coomContents)), 0f);
        coomWomb.localPosition = xRayWomb.localPosition;
    }

    public IEnumerator Bounce(float bounceDuration)
    {
        //yield return null;
        if (!isBouncing)
        {
            isBouncing = true;
            float initialYPos = transform.localPosition.y;
            float timer = 0;

            while (timer < bounceDuration)
            {
                transform.localPosition = new Vector3(transform.localPosition.x, initialYPos + 0.1f * Mathf.Sin(timer * Mathf.PI / bounceDuration), transform.localPosition.z);
                timer += Time.deltaTime;
                yield return null;
            }
            transform.localPosition = new Vector3(transform.localPosition.x, initialYPos, transform.localPosition.z);
            isBouncing = false;
        }
        else
        {
            yield return null;
        }
    }

    string ConvertToAMPM(int time)
    {
        string convertedTime = "";
        if (time == 0)
        {
            convertedTime = "12:00 AM";
        }
        else if (time < 12)
        {
            convertedTime = time + ":00 AM";
        }
        else if (time == 12)
        {
            convertedTime = "12:00 PM";
        }
        else
        {
            convertedTime = (time - 12) + ":00 PM";
        }
        return convertedTime;
    }

    IEnumerator AnimateBirth()
    {
        if (fetusCount == 0) yield break;
        givingBirth = true;
        foodText.text = "You feel your contractions starting.";
        timeText.text = (ampmMode ? (ConvertToAMPM(currentTime)) : ((currentTime < 10 ? "0" : "") + currentTime + ":00")) + " | Day " + (fetusCount > 0 ? actualDays : "--");
        UpdateOverlayText();
        bellyText.text = "(click anywhere to continue)";
        faces.SetCounterTo(5);
        float babyVolume = (wombContents - 6) / fetusCount;

        string babyDescriptor = "";

        if (babyVolume >= 1.92f) babyDescriptor = "healthy ";
        if (babyVolume >= 2.0f) babyDescriptor = "perfectly healthy ";

        gaspPlayer.PlayRandom();
        if (Mathf.Min(breastOverride, breastIndex) > 0 && nakedMode) StartCoroutine(CreateMilkStream(1, 0.05f, 0f));
        StartCoroutine(Bounce(0.1f));
        StartCoroutine(BellyJiggle(false));
        faces.SetCounterTo(4);
        yield return new WaitForSeconds(1f);
        faces.SetCounterTo(5);
        yield return new WaitForSeconds(1f);
        nopan.GetComponent<SpriteRenderer>().enabled = !nakedMode && backgroundIndex == 0;

        float amountToDecrement = (wombContents - (0.15f * (pregnancyDays - 1))) / fetusCount;//2 * wombContents / (6f + 2 * fetusCount);
        amountToDecrement = Mathf.Round(amountToDecrement * 10000) / 10000;

        while (fetusCount > 0)
        {
            bellyText.text = "(click anywhere to continue)";
            while (!Input.GetMouseButtonDown(0) && !Input.GetKey(KeyCode.Space)) yield return null;
            if (!achievements[10] && babyVolume >= 2.0f) UpdateAchievements(10);
            if (fetusCount > 1)
            {
                gaspPlayer.PlayRandom();
                if (Mathf.Min(breastOverride, breastIndex) > 0 && nakedMode) StartCoroutine(CreateMilkStream(Random.Range(1, 3), 0.05f, 0f));
            }
            else
            {
                gaspPlayer.PlayCustom(lastBirthSound);
                if (Mathf.Min(breastOverride, breastIndex) > 0 && nakedMode)
                {
                    StartCoroutine(CreateMilkStream(1, 0.05f, 0f));
                    StartCoroutine(CreateMilkStream(2, 0.05f, 0.6f));
                    StartCoroutine(CreateMilkStream(1, 0.05f, 1f));
                }
            }

            StartCoroutine(Bounce(0.1f));
            StartCoroutine(BellyJiggle(false));
            faces.SetCounterTo(4);
            yield return new WaitForSeconds(1f);
            faces.SetCounterTo(5);

            fetusCount--;
            wombContents -= amountToDecrement;
            if (wombContents < 0) wombContents = 0;
            foodText.text = "You give birth to a " + babyDescriptor + "baby.";
            PrintStats();
            wombSprites.SetCounterTo(censorXRay ? 0 : Mathf.Min(8, fetusCount));
        }
        wombContents = Mathf.Floor(wombContents);
        while (wombContents > 0f)
        {
            yield return new WaitForSeconds(0.1f);
            wombContents -= 1f;
            wombContents = Mathf.Round(wombContents * 10000) / 10000;
            if (wombContents < 0f) wombContents = 0f;
            PrintStats();
        }
        wombContents = 0f;
        coomContents = 0f;
        PrintStats();
        //wombContentsBar.localScale = new Vector3(wombContents / 2, wombContentsBar.localScale.y, 1);
        yield return new WaitForSeconds(1f);
        faces.SetCounterTo(0);
        givingBirth = false;
        nopan.GetComponent<SpriteRenderer>().enabled = false;
    }

    string IntToWord(int number)
    {
        string word = "";
        switch (number)
        {
            case 0:
                word = "zero";
                break;
            case 1:
                word = "one";
                break;
            case 2:
                word = "two";
                break;
            case 3:
                word = "three";
                break;
            case 4:
                word = "four";
                break;
            case 5:
                word = "five";
                break;
            case 6:
                word = "six";
                break;
            case 7:
                word = "seven";
                break;
            case 8:
                word = "eight";
                break;
            case 9:
                word = "nine";
                break;
            default:
                word = number.ToString();
                break;
        }
        return word;
    }

    string IntToNumberofBabies(int babyCount)
    {
        string uplets = "";
        switch (babyCount)
        {
            case 0:
                uplets = "nothing";
                break;
            case 1:
                uplets = "baby";
                break;
            case 2:
                uplets = "twins";
                break;
            case 3:
                uplets = "triplets";
                break;
            case 4:
                uplets = "quadruplets";
                break;
            case 5:
                uplets = "quintuplets";
                break;
            default:
                uplets = IntToWord(babyCount) + " babies";
                break;
        }
        return uplets;
    }

    void CapCoomContents()
    {
        if (coomContents + wombContents > 9f + 2 * fetusCount)
        {
            coomContents = 9f + 2 * fetusCount - wombContents;
        }
        if (coomContents < 0) coomContents = 0f;
        coomContents = Mathf.Round(coomContents * 10000) / 10000;
    }

    IEnumerator DelayedHiccup()
    {
        while (hiccupDelay > 0f) yield return null;
        yield return new WaitForSeconds(holdFaceDuration);
        holdFaceDuration = 0.01f;
        mouthSprite.enabled = false;
        float delay = Random.Range(0.6f, 1f);
        hiccupDelay = delay + 0.2f;
        StartCoroutine(plapsPlayer.PlayCustomWaitFor(hiccupSound, stuffedMoansPlayer.GetComponent<AudioSource>(), delay));
        StartCoroutine(ChangeFaceDuringClip(stuffedMoansPlayer, 0.2f, delay));
    }

    IEnumerator SexMinigame(bool startPregnancy)
    {
        minigameUI.SetActive(true);
        StartCoroutine(musicPlayer.ChangeTrackTo(0, 3f));
        achievementButton.GetComponent<Collider2D>().enabled = false;
        //bool initialState = nopan.GetComponent<SpriteRenderer>().enabled;
        nopan.GetComponent<SpriteRenderer>().enabled = !nakedMode && backgroundIndex == 0;
        achievementButton.Brighten(false);
        //micToggle.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);
        //bool initialMicState = playingDigestionSounds;
        //playingDigestionSounds = false;
        //UpdateDigestionSounds();
        yield return StartCoroutine(sexMinigame.Oscillate(startPregnancy, coomStorage));
        minigameUI.SetActive(false);
        //playingDigestionSounds = initialMicState;
        //UpdateDigestionSounds();
        //micToggle.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, ((playingDigestionSounds && toggleButtons[1].isActive) ? 1f : 0.2f));
        nopan.GetComponent<SpriteRenderer>().enabled = false;
        achievementButton.Brighten(true);
        achievementButton.GetComponent<Collider2D>().enabled = true;
        StartCoroutine(musicPlayer.ChangeTrackTo(1, 3f));
        /*if (fetusCount == 0 && sexMinigame.amountReleased > 0)
        {
            fetusCount = 1 + fertilityBonus + Mathf.Min((int)sexMinigame.amountReleased, 200) / 100;
            if (currentTime < 8) actualDays = 1;
            //fertilityBonus = 0;
            if (Random.Range(0, 3) == 0)
            {
                UpdateMedicineText();
                for (int i = 0; i < maxFertilityBonus; i++)
                {
                    if (Random.Range(0, 10) < 7)
                    {
                        overdueDays++;
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }
        else if (fetusCount > 0 && pregnancyDays == 0 && fetusCount - fertilityBonus < 3)
        {
            fetusCount += 1 + Mathf.Min((int)sexMinigame.amountReleased, 200) / 100;
            if (fetusCount - fertilityBonus > 3) fetusCount = 3 + fertilityBonus;
        }*/
        if (fetusCount == 0) coomulativeTotal += sexMinigame.amountReleased / 100;
        UpdateMultiplesPreviewText();
        float amountToRelease = sexMinigame.amountReleased / 100;
        if (amountToRelease + coomContents > 9f + 2 * fetusCount) amountToRelease = 9f + 2 * fetusCount - coomContents;
        while (amountToRelease > 1f)
        {
            coomContents += 1f;
            amountToRelease -= 1f;
            PrintStats();
            yield return new WaitForSeconds(0.1f);
        }
        coomContents += amountToRelease;
        CapCoomContents();
        //Debug.Log(sexMinigame.amountReleased);
        //coomStorage -= sexMinigame.amountReleased / 100;
        //coomStorage = Mathf.Round(coomStorage * 10000) / 10000;
        if (sexMinigame.amountReleased > 0) coomStorage = 0f;
        sexMinigame.amountReleased = 0;
        wombCapacityBar.localScale = new Vector3((6f + 2 * fetusCount) * barRatio, wombCapacityBar.localScale.y, 1);

        //overrideFace.enabled = false;
        faces.SetCounterTo(BellyToFaceIndex(false));
        //sexButton.GetComponent<Collider2D>().enabled = (coomStorage >= 1f && !isAsleep);
        if (coomStorage >= 2f && !isAsleep && fetusCount == 0)
        {
            sexButton.GetComponent<AnimateSprite>().EnableAnimations(true);
        }
        else
        {
            sexButton.GetComponent<AnimateSprite>().EnableAnimations(false);
            sexButton.GetComponent<AnimateSprite>().SetAllColors((coomStorage >= 1f && !isAsleep) ? Color.white : new Color(1f, 1f, 1f, 0.2f));
        }
        //sexButton.GetComponent<AnimateSprite>().enabled = coomStorage >= 2f && !isAsleep && fetusCount == 0;
        //if (!sexButton.GetComponent<AnimateSprite>().enabled) sexButton.GetComponent<SpriteRenderer>().color = ((coomStorage >= 1f && !isAsleep) ? Color.white : new Color(1f, 1f, 1f, 0.2f));
        timeText.text = (ampmMode ? (ConvertToAMPM(currentTime)) : ((currentTime < 10 ? "0" : "") + currentTime + ":00")) + " | Day " + (fetusCount > 0 ? actualDays : "--");
        PrintStats();
        UpdateOverlayText();
        UpdatePreyXray();
    }

    IEnumerator Swallow(Prey prey)
    {
        //bool initialButtonState = achievementButton.GetComponent<Collider2D>().enabled;
        achievementButton.GetComponent<Collider2D>().enabled = false;
        recordButton.GetComponent<Collider2D>().enabled = false;
        foodDescription = prey.health > 20 ? "You manage to catch the struggling prey and start swallowing it." : "Your weakened prey is unable to resist as you start swallowing it.";
        foodText.text = foodDescription;
        prey.wasEaten = true;
        //prey.spriteRenderer.transform.localScale = new Vector3(0.7f, spriteRenderer.transform.localScale.y, spriteRenderer.transform.localScale.z);
        prey.spriteRenderer.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
        prey.transform.parent = transform.Find("mouth");
        prey.transform.localPosition = new Vector3(0f, -0.3f, 0f);
        prey.spriteRenderer.transform.localPosition = new Vector3(0f, 0.4f, 0f);
        //gulpPlayer.PlayRandom();
        faces.SetCounterTo(12);
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(1f + 0.04f * stomachContents);
            prey.IncrementSwallowingStage();
            gulpPlayer.PlayRandomSelf();
            StartCoroutine(Bounce(0.3f));
        }
        yield return new WaitForSeconds(0.5f);
        float startingTime = Time.time;
        faces.SetCounterTo(13);
        while (Time.time - startingTime < 0.5f)
        {
            prey.transform.Translate(new Vector3(0f, -2f * Time.deltaTime, 0f));
            yield return null;
        }
        faces.SetCounterTo(14);
        while (Time.time - startingTime < 1f)
        {
            prey.transform.Translate(new Vector3(0f, -1f * Time.deltaTime, 0f));
            yield return null;
        }
        prey.IncrementSwallowingStage();
        faces.SetCounterTo(BellyToFaceIndex(false));
        //stomachContents += 4f;

        for (int i = 0; i < preyHealth.Length; i++)
        {
            if (preyHealth[i] == 0)
            {
                preyHealth[i] = prey.health;
                break;
            }
        }
        preyOutside--;
        if (prey.health > 0) preyInside++;
        Destroy(prey.gameObject);
        System.Array.Sort(preyHealth);
        System.Array.Reverse(preyHealth);
        
        for (int i = 0; i < 4; i++)
        {
            stomachContents += 1f;
            PrintStats();
            yield return new WaitForSeconds(0.1f);
        }
        UpdatePreyXray();
        UpdatePreyHealthbars();
        UpdateMedicineText();
        //PrintStats();
        achievementButton.GetComponent<Collider2D>().enabled = true;
        recordButton.GetComponent<Collider2D>().enabled = !isStreaming && !isAsleep && daysUntilNextStream <= 0;
        faces.SetCounterTo(BellyToFaceIndex(false));
    }

    void DamageAllPrey()
    {
        int startingCount = preyInside;
        for (int i = 0; i < preyHealth.Length; i++)
        {
            if (preyHealth[i] > 0)
            {
                int damage = Random.Range(0, 2) + i + preyHealth.Length - startingCount;
                dailyCalories += 100 * Mathf.Min(damage, preyHealth[i]);
                preyHealth[i] -= damage;
                if (preyHealth[i] <= 0)
                { 
                    preyHealth[i] = 0;
                    preyInside--;
                }
            }
        }
        UpdatePreyHealthbars();
        UpdatePreyXray();
    }

    void UpdatePreyHealthbars()
    {
        for (int i = 0; i < preyHealth.Length; i++)
        {
            if (preyHealth[i] > 0)
            {
                preyMaxHealthBars[i].localPosition = new Vector3(preyMaxHealthBars[0].localPosition.x + 4 * barRatio * i, preyMaxHealthBars[i].localPosition.y, preyMaxHealthBars[i].localPosition.z);
                preyHealthBars[i].localPosition = new Vector3(preyHealthBars[0].localPosition.x + 4 * barRatio * i, preyHealthBars[i].localPosition.y, preyHealthBars[i].localPosition.z);
                preyMaxHealthBars[i].localScale = new Vector3(4 * barRatio, preyMaxHealthBars[i].localScale.y, preyMaxHealthBars[i].localScale.z);
                preyHealthBars[i].localScale = new Vector3(barRatio * preyHealth[i] / 10, preyMaxHealthBars[i].localScale.y, preyMaxHealthBars[i].localScale.z);
            }
            else
            {
                preyMaxHealthBars[i].localScale = new Vector3(0f, preyMaxHealthBars[i].localScale.y, preyMaxHealthBars[i].localScale.z);
                preyHealthBars[i].localScale = new Vector3(0f, preyMaxHealthBars[i].localScale.y, preyMaxHealthBars[i].localScale.z);
            }
        }
        preySpawner.UpdateValues(preyInside, (int)(stomachCapacity * trainingModifier * hungerModifier + 1) / 4);
        preyButton.GetComponent<Collider2D>().enabled = (stomachContents + 4 * preyOutside + 3) <= (stomachCapacity * trainingModifier * hungerModifier) && !isAsleep;
        foreach (SpriteRenderer spr in preyButton.GetComponentsInChildren<SpriteRenderer>())
        {
            spr.color = ((stomachContents + 4 * preyOutside + 3) <= (stomachCapacity * trainingModifier * hungerModifier) && !isAsleep) ? Color.white : new Color(1f, 1f, 1f, 0.2f);
        }
    }

    void UpdatePreyXray()
    {
        int preyCount = 0;
        for (int i = 0; i < preyHealth.Length; i++)
        {
            if (preyHealth[i] > 0) preyCount++;
        }
        preyCount = (int)Mathf.Min(preyCount, (stomachContents + gasContents) / 4);
        preyXraySprites.SetCounterTo(preyCount);
        preyXraySprites.transform.localPosition = new Vector3(-0.06f * ((int)Mathf.Min(stomachContents + gasContents, 20f) - 4 * preyCount), -0.05f * ((int)Mathf.Min(stomachContents + gasContents, 20f) - 4 * preyCount), 0f);
    }

    float GetPreyVolume()
    {
        float preyVolume = 0f;
        for (int i = 0; i < preyHealth.Length; i++)
        {
            if (preyHealth[i] > 0) preyVolume += 4f;
        }
        preyVolume = Mathf.Round(preyVolume);
        return preyVolume;
    }

    int GetPreyCount()
    {
        int preyCount = 0;
        for (int i = 0; i < preyHealth.Length; i++)
        {
            if (preyHealth[i] > 0) preyCount++;
        }
        return preyCount;
    }

    int GetTotalPreyHealth()
    {
        int totalPreyHealth = 0;
        for (int i = 0; i < preyHealth.Length; i++)
        {
            totalPreyHealth += preyHealth[i];
        }
        return totalPreyHealth;
    }

    int GetCalorieRequirement()
    {
        return ((int)(50 * fetusCount * Mathf.Clamp(pregnancyDays - 10, 0, 10) + 2000));
    }

    IEnumerator HandleOtherToggles()
    {
        while (true)
        {
            if (clickedButtonName == "toggle_naked" && !viewingFullscreenSideview && !achievementButton.isActive)
            {
                nakedMode = !nakedMode;
                nakedToggle.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, (nakedMode ? 1f : 0.2f));
                SetBellySprites(stomachContents + gasContents > intestineContents + wombContents + coomContents, imageIndex);
                UpdateWombTattoo(stomachContents + gasContents > intestineContents + wombContents + coomContents);
                SaveOnlySettings();
            }

            if (clickedButtonName == "toggle_glasses")
            {
                glasses.Increment();
                glassesIndex = glasses.index;
                SaveOnlySettings();
            }

            if (clickedButtonName == "toggle_mic")
            {
                if (toggleButtons[1].isActive)
                {
                    playingDigestionSounds = !playingDigestionSounds;
                    UpdateDigestionSounds();
                    //yield return null;
                    micToggle.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, ((playingDigestionSounds) ? 1f : 0.2f));
                    SaveOnlySettings();
                }
            }
            if (clickedButtonName == "toggle_time" && !viewingFullscreenSideview && !achievementButton.isActive)
            {
                ampmMode = !ampmMode;
                timeText.text = (ampmMode ? (ConvertToAMPM(currentTime)) : ((currentTime < 10 ? "0" : "") + currentTime + ":00")) + " | Day " + (fetusCount > 0 ? actualDays : "--");
                UpdateOverlayText();
                UpdateMedicineText();
                SaveOnlySettings();
            }

            if (clickedButtonName == "toggle_BGM" || clickedButtonName == "toggle_SFX" || clickedButtonName == "toggle_voice" || clickedButtonName == "toggle_stomach" || clickedButtonName == "toggle_xray" || clickedButtonName == "toggle_tattoo" || clickedButtonName == "toggle_sideview")
            {
                if (clickedButtonName == "toggle_SFX") micToggle.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, ((playingDigestionSounds && toggleButtons[1].isActive) ? 1f : 0.2f));
                yield return null;
                SaveOnlySettings();
            }
            if (cursor.GetColliderName(2) == "sideview_panel" && Input.GetMouseButtonDown(0) && !pillButton.isActive && !viewingFullscreenSideview && !achievementButton.isActive)
            {
                //sideviewBase.enabled = true;
                transparentSideview = !transparentSideview;
                sideviewTop.GetComponent<SpriteRenderer>().color = transparentSideview ? oldColor : Color.white;
                sideviewBottom.GetComponent<SpriteRenderer>().color = transparentSideview ? oldColor : Color.white;
                SaveOnlySettings();
            }
            yield return null;
        }
    }

    void UpdateOverlayText()
    {
        overlayText[0].text = timeText.text;
        overlayText[2].text = caloriesText.text;
        overlayText[2].color = caloriesText.color;
        overlayText[3].text = hungerText.text;
        overlayText[3].color = hungerText.color;
        foreach (Text t in overlayText)
        {
            t.color = new Color(t.color.r, t.color.g, t.color.b, 0.2f);
        }
    }

    void UpdateMultiplesPreviewText()
    {
        multiplesPreviewText.text = (coomulativeTotal > 0 ? (int)Mathf.Min(coomulativeTotal + 1, 3) : 0) + " (" + (coomulativeTotal > 0 ? (40 + (int)(Mathf.Min(coomulativeTotal, 3) * 20)) : 0) + "%)";
        if (fertilityBonus > 0) multiplesPreviewText.text += " + " + fertilityBonus + " (" + (coomulativeTotal > 0 ? (25 + 5 * fertilityBonus + (int)(Mathf.Min(coomulativeTotal, 5) * 10)) : 0) + "%)";
        if (fetusCount > 0) multiplesPreviewText.text = "";
    }

    IEnumerator MainRoutine()
    {
        float adjustedStomachCapacity;
        Vector3 updownStartPos = updownButton.transform.localPosition;
        bool ateThisTurn;
        faces.SetCounterTo(BellyToFaceIndex(false));

        trueImageIndex = (int)Mathf.Floor(stomachContents + intestineContents + wombContents + gasContents + chubVolume + coomContents + 0.001f);

        PrintStats();
        timeText.text = (ampmMode ? (ConvertToAMPM(currentTime)) : ((currentTime < 10 ? "0" : "") + currentTime + ":00")) + " | Day " + (fetusCount > 0 ? actualDays : "--");
        hungerModifier = 1f + (Mathf.Min(hungerTimer, 10) * 0.2f) + (0.2f * munchiesConsumed);
        hungerText.text = "Hunger multiplier: " + hungerModifier + "x";
        moneyText.text = "$" + money;
        UpdateOverlayText();
        UpdateMultiplesPreviewText();
        wombTattoo.GetComponent<SpriteRenderer>().enabled = achievements[4];
        statsView.SetActive(achievements[6]);

        RefreshTouchColliders();
        //sexFace.enabled = fetusCount == 0;
        //musicPlayer.PlayAtIndex(fetusCount == 0 ? 0 : 1);
        musicPlayer.PlayAtIndex(1);
        StartCoroutine(musicPlayer.GraduallyUnmute(2f));
        bool eligibleForNoLunchBreak = true;
        bool topHeavyAtStart = false;
        float kickTimer = Random.Range(2.5f, 5f);

        displayedStomachContents = stomachContents;
        displayedIntestineContents = intestineContents;
        displayedGasContents = gasContents;
        displayedWombContents = wombContents;
        displayedCoomContents = coomContents;
        displayedEarnings = 0;
        displayedCalories = (int) dailyCalories;
        if (sodaMode)
        {
            foodStockText.text = "x" + sodaStock;
            foodStockText.color = (sodaStock >= 20 ? Color.yellow : Color.white);
            altStockText.text = "x" + foodStock;
            altStockText.color = (foodStock >= 60 ? Color.yellow : Color.white);
        }
        else
        {
            foodStockText.text = "x" + foodStock;
            foodStockText.color = (foodStock >= 60 ? Color.yellow : Color.white);
            altStockText.text = "x" + sodaStock;
            altStockText.color = (sodaStock >= 20 ? Color.yellow : Color.white);
        }
        foodSwapButton.GetComponent<DigitCounter>().SetCounterTo(sodaMode ? 0 : 1);
        streamFoodIcon.GetComponent<DigitCounter>().SetCounterTo(sodaMode ? 1 : 0);
        displayedFoodStock = (sodaMode ? sodaStock : foodStock);
        displayedAltStock = (sodaMode ? foodStock : sodaStock);
        StartCoroutine(IncrementDisplayedValues());
        Vector3 mouthSpriteStartPos = mouthSprite.transform.localPosition;

        while (true)
        {
            if (!isAsleep && Settings.SaveEnabled) SaveGame();
            SetBellySprites(stomachContents + gasContents > intestineContents + wombContents + coomContents, imageIndex);
            adjustedStomachCapacity = stomachCapacity * hungerModifier * trainingModifier;
            ateThisTurn = false;
            if (stomachContents + gasContents > stomachCapacity * trainingModifier)
            {
                trainingModifier += Mathf.Round((stomachContents + gasContents - (stomachCapacity * trainingModifier)) * 10) / 1000;
                //if (imageIndex > 3) gurglePlayer.PlayRandom();
                if (trainingModifier >= 3f)
                {
                    trainingModifier = 3f;
                    if (!achievements[7]) UpdateAchievements(7);
                }
            }
            if (hungerTimer > (achievements[7] ? 10 : 5) && trainingModifier > 1f)
            {
                trainingModifier -= 0.05f;
                if (trainingModifier < 1f) trainingModifier = 1f;
                trainingModifier = Mathf.Round(trainingModifier * 1000) / 1000;
            }

            //stomachCapacityBar.localScale = new Vector3(stomachCapacity * trainingModifier, stomachCapacityBar.localScale.y, 1);
            //intestineCapacityBar.localScale = new Vector3(intestineCapacity * intestineMultiplier * trainingModifier, intestineCapacityBar.localScale.y, 1);

            if (!achievements[1] && currentTime == 8) eligibleForNoLunchBreak = true;//no lunch break
            if (currentTime == 8) ateNormalFood = false;// && daysEatingPreyOnly == 0) ateNormalFood = (!achievements[13] && dailyCalories == 0 && stomachContents == 0f && intestineContents == 0f);

            if (!isAsleep && currentTime > 8 && stomachContents <= stomachCapacity * trainingModifier) eligibleForNoLunchBreak = false;

            if (currentTime == 4)
            {
                munchiesConsumed = 0;
                hungerModifier = 1f + (Mathf.Min(hungerTimer, 10) * 0.2f) + (0.2f * munchiesConsumed);
            }
            if (currentTime == 8) usedViagra = false;

            Color skyColor = new Color(1f, 1f, 1f);
            switch (currentTime)
            {
                case 0:
                case 1:
                case 2:
                case 3:
                case 4:
                case 23:
                    skyColor = new Color(0.0754717f, 0.0754717f, 0.0754717f);
                    break;
                case 22:
                case 5:
                    skyColor = new Color(0.1132075f, 0.1132075f, 0.1132075f);
                    //dark
                    break;
                case 20:
                case 6:
                    skyColor = new Color(0.3113208f, 0.3113208f, 0.3113208f);
                    break;
                case 21:
                    skyColor = new Color(0.2113208f, 0.2113208f, 0.2113208f);
                    break;
                case 7:
                    skyColor = new Color(0.4150943f, 0.4150943f, 0.4150943f);
                    break;
                case 8:
                    skyColor = new Color(0.6509434f, 0.6509434f, 0.6509434f);
                    break;
                case 9:
                    skyColor = new Color(0.8396226f, 0.8396226f, 0.8396226f);
                    break;
                case 19:
                    skyColor = new Color(0.5f, 0.3848666f, 0.3608491f);
                    break;
                case 18:
                    skyColor = new Color(0.7907547f, 0.6703414f, 0.638795f);
                    break;
                case 10:
                case 11:
                case 12:
                case 13:
                case 14:
                case 15:
                case 16:
                    skyColor = Color.white;
                    break;
                case 17:
                    skyColor = new Color(0.8862745f, 0.8070158f, 0.7654859f);
                    break;
                default:
                    break;
            }
            roomBG.color = skyColor;

            if (fetusCount == 0 && !isAsleep)
            {
                //yield return StartCoroutine(SexMinigame(true));
            }
            if (holdFaceDuration <= 0f) faces.SetCounterTo(BellyToFaceIndex(false));
            PrintStats();
            UpdateMedicineText();

            skipTime.SetCounterTo(currentTime == (tookCaffeine ? 2 : 23) ? 2 : 0);

            achievementButton.GetComponent<Collider2D>().enabled = !isAsleep;
            pillButton.GetComponent<Collider2D>().enabled = !isAsleep;
            //sexButton.GetComponent<Collider2D>().enabled = (coomStorage >= 1f && !isAsleep && !isStreaming);     
            if (coomStorage >= 2f && !isAsleep && fetusCount == 0)
            {
                sexButton.GetComponent<AnimateSprite>().EnableAnimations(true);
            }
            else
            {
                sexButton.GetComponent<AnimateSprite>().EnableAnimations(false);
                sexButton.GetComponent<AnimateSprite>().SetAllColors((coomStorage >= 1f && !isAsleep) ? Color.white : new Color(1f, 1f, 1f, 0.2f));
            }
            if (currentTime == 0 || currentTime == 12) foodMinigameAvailable = true;
            foodButton.GetComponent<Collider2D>().enabled = foodStock < 60 && foodMinigameAvailable && !isAsleep;
            foodButton.GetComponent<SpriteRenderer>().color = ((foodStock < 60 && foodMinigameAvailable && !isAsleep) ? Color.white : new Color(1f, 1f, 1f, 0.2f));

            recordButton.GetComponent<Collider2D>().enabled = !isAsleep && daysUntilNextStream <= 0;
            recordButton.Brighten(daysUntilNextStream <= 0);
            streamEarnings = 0;
            displayedEarnings = 0;
            int foodEaten = 0;
            int sodaDrunkOnStream = 0;
            berserkMode = false;
            int plateIndex = 0;
            int maxSize = imageIndex;
            //lastJiggledSize = (imageIndex >= 6 ? (imageIndex - 1) : 5);
            bool[] alreadySeenInteractions = new bool[9] {false, false, false, false, false, false, false, false, false};
            bool[] eligibleInteractions = new bool[9] {true, true, true, true, true, true, true, true, true};
            bool[] alreadyMentionedStreamers = new bool[11] { false, false, false, false, false, false, false, false, false, false, false};
            babiesKicking = false;
            bool interactedWithChat = false;
            bool startedEmpty = stomachContents + intestineContents == 0f;
            canSwallowFinalPrey = false;

            int lastSeenInteraction = -1;
            float preyVolume = GetPreyVolume();
            //sodaMode = false;

            lastHourTransition = Time.time;
            while (!Input.GetKeyDown(KeyCode.Return) && clickedButtonName != "skip_time_button" && !isAsleep)
            {
                maxSize = Mathf.Max(imageIndex, maxSize);
                if (Input.GetMouseButtonDown(0) && Input.GetKey(KeyCode.Backspace))
                {
                    /*wombContents = pregnancyDays * (0.15f + 0.05f * fetusCount);
                    PrintStats();
                    faces.SetCounterTo(4);
                    stuffedMoansPlayer.PlayRandom();
                    gurglePlayer.PlayRandom();
                    StartCoroutine(BellyJiggle(false, 0.3f));
                    StartCoroutine(BellyJiggle(false, 0.2f));
                    faces.SetCounterTo(3);
                    StartCoroutine(BellyJiggle(false, 0.8f));
                   
                    faces.SetCounterTo(BellyToFaceIndex(false));*/
                    //SprayMilk();
                    //StartCoroutine(CreateMilkStream(3, 0.05f, 0f));
                    //Debug.Log("stomach liquid: " + liquidContents + " | stomach active soda: " + activeSodaContents + " | intestines liquid: " + intestineLiquidContents);
                }
                adjustedStomachCapacity = stomachCapacity * hungerModifier * trainingModifier;

                bool fedDuringStream = false;

                if (clickedButtonName == "food_swap_button")
                {
                    sodaMode = !sodaMode;
                    foodSwapButton.GetComponent<DigitCounter>().SetCounterTo(sodaMode ? 0 : 1);
                    streamFoodIcon.GetComponent<DigitCounter>().SetCounterTo(sodaMode ? 1 : 0);

                    displayedFoodStock = (sodaMode ? sodaStock : foodStock);
                    displayedAltStock = (sodaMode ? foodStock : sodaStock);
                    foodStockText.text = "x" + (sodaMode ? sodaStock : foodStock);
                    foodStockText.color = ((sodaMode ? sodaStock : foodStock) >= (sodaMode ? 20 : 60) ? Color.yellow : Color.white);
                    altStockText.text = "x" + (sodaMode ? foodStock : sodaStock);
                    altStockText.color = (sodaMode ? (foodStock >= 60) : (sodaStock >= 20)) ? Color.yellow : Color.white;
                    //foodButton.GetComponent<DigitCounter>().SetCounterTo(sodaMode ? 1 : 0);
                    SaveOnlySettings();
                }

                if (clickedButtonName == "food_button")
                {
                    if (skipFoodMinigame)
                    {
                        foodStock += 10;
                        if (foodStock > 60) foodStock = 60;
                        foodMinigameAvailable = false;
                        foodButton.GetComponent<Collider2D>().enabled = false;
                        foodButton.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);
                    }
                    else
                    {
                        pillButton.ForceState(false);
                        cheatMode = false;
                        burgerMinigame.transform.parent.gameObject.SetActive(true);
                        pillButton.GetComponent<Collider2D>().enabled = false;
                        recordButton.GetComponent<Collider2D>().enabled = false;
                        achievementButton.GetComponent<Collider2D>().enabled = false;
                        burgerMinigame.startingFoodStock = foodStock;
                        yield return StartCoroutine(burgerMinigame.ConstantlySpawnIngredients());
                        pillButton.GetComponent<Collider2D>().enabled = true;
                        recordButton.GetComponent<Collider2D>().enabled = !isStreaming && !isAsleep && daysUntilNextStream <= 0;
                        achievementButton.GetComponent<Collider2D>().enabled = true;
                        foodStock += burgerMinigame.totalReward;
                        if (foodStock > 60) foodStock = 60;
                        if (burgerMinigame.totalReward > 0)
                        {
                            foodMinigameAvailable = false;
                            foodButton.GetComponent<Collider2D>().enabled = false;
                            foodButton.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);
                        }
                    }
                }

                if (clickedButtonName == "mouth" && !isPlayingJiggleAnim) yield return StartCoroutine(SuckItIn());

                if (clickedButtonName == "leftNipple" || clickedButtonName == "rightNipple")
                {
                    if (Mathf.Min(breastOverride, breastIndex) > 0 && nakedMode && Random.Range(0, 50000) < bankedCalories - 45000)
                    {
                        StartCoroutine(CreateMilkStream(1 + Random.Range(0, (bankedCalories - 50000) / 15000), 0.05f, 0f));
                        if (Mathf.Floor(Mathf.Round((stomachContents + intestineContents + gasContents) * 1000) / 1000) > 8)
                        {
                            faces.SetCounterTo(9);
                            if (!stuffedMoansPlayer.GetComponent<AudioSource>().isPlaying) stuffedMoansPlayer.PlayRandomNoOverlap();
                        }
                        else
                        {
                            faces.SetCounterTo(0);
                        }
                        holdFaceDuration = 0.8f;
                    }
                }

                if ((isStreaming || alwaysUseEatingAnimation) && Input.GetMouseButtonDown(0) && cursor.GetAllColliderNames(5).Contains("streaming_food") && (sodaMode ? sodaStock : foodStock) > 0)
                {
                    cursor.GetComponent<SpriteRenderer>().sprite = draggableFood[sodaMode ? 1 : 0];
                    streamFoodIcon.enabled = false;
                    while (!Input.GetMouseButtonUp(0))
                    {
                        yield return null;
                    }
                    fedDuringStream = cursor.GetColliderName(5) == "mouth";
                    if (fedDuringStream && stomachContents + gasContents >= adjustedStomachCapacity && !berserkMode) cursor.DropFood();
                    streamFoodIcon.enabled = true;
                    cursor.GetComponent<SpriteRenderer>().sprite = null;
                }

                if ((isStreaming || alwaysUseEatingAnimation) && Input.GetKeyDown(KeyCode.Space) && (sodaMode ? sodaStock : foodStock) > 0)
                {
                    fedDuringStream = true;
                }

                if (fedDuringStream || (!isStreaming && (Input.GetKeyDown(KeyCode.Space) || (!alwaysUseEatingAnimation && Input.GetMouseButtonDown(0) && cursor.GetAllColliderNames(5).Contains("streaming_food") && !isStreaming))))
                {
                    achievementText.text = "";
                    if ((stomachContents + gasContents < adjustedStomachCapacity - 0.0001f || (berserkMode && stomachContents + gasContents < 23.6001f)) && !isNauseous && (sodaMode ? sodaStock : foodStock) > 0)
                    {
                        recordButton.GetComponent<Collider2D>().enabled = false;
                        babiesKicking = false;
                        //kickTimer = 0f;
                        //playingDigestionSounds = false;
                        //hungryDigestionSounds.Mute(true);
                        float slowdownMultiplier = 1f;
                        if (stomachContents + gasContents > stomachCapacity * trainingModifier) slowdownMultiplier += (stomachContents + gasContents - stomachCapacity * trainingModifier) / (stomachCapacity * trainingModifier * 3);
                        if (fedDuringStream || alwaysUseEatingAnimation)
                        {
                            achievementButton.GetComponent<Collider2D>().enabled = false;
                            recordButton.GetComponent<Collider2D>().enabled = false;
                            StartCoroutine(Bounce(0.2f));
                            //mouthSpriteStartPos = mouthSprite.transform.localPosition;
                            mouthSprite.GetComponent<DigitCounter>().SetCounterTo(sodaMode ? 1 : 0);
                            mouthSprite.transform.localPosition = mouthSpriteStartPos + new Vector3(0f, (sodaMode ? -0.1f : 0f), 0f);
                            mouthSprite.enabled = true;
                            //overrideFace.enabled = true;
                            faces.SetCounterTo(0);//imageIndex > 3 ? 3 : 0);
                            gulpPlayer.PlayRandomSelf();
                            yield return new WaitForSeconds(0.6f * slowdownMultiplier);
                            StartCoroutine(Bounce(0.2f));
                            yield return new WaitForSeconds(0.2f);
                            mouthSprite.enabled = false;
                            faces.SetCounterTo(BellyToFaceIndex(false));
                            //overrideFace.enabled = false;
                            if (!(achievements[1] && stomachContents + gasContents + 0.4f >= adjustedStomachCapacity)) yield return new WaitForSeconds(0.2f);
                            achievementButton.GetComponent<Collider2D>().enabled = true;
                        }
                        else
                        {
                            mouthSprite.enabled = true;
                            mouthSprite.GetComponent<DigitCounter>().SetCounterTo(sodaMode ? 1 : 0);
                            mouthSprite.transform.localPosition = mouthSpriteStartPos + new Vector3(0f, (sodaMode ? -0.1f : 0f), 0f);
                            faces.SetCounterTo(0);
                            StartCoroutine(Bounce(0.3f));
                            holdFaceDuration = 0.3f;
                        }
                        //faces.SetCounterTo(BellyToFaceIndex(false));
                        if ((displayedStomachContents < stomachContents || sodaMode) && stomachContents + intestineContents < 19.6f) gasContents += 0.2f;
                        if (sodaMode)
                        {
                            if (isStreaming) sodaDrunkOnStream++;
                            activeSodaContents += 0.4f;
                            liquidContents += 0.4f;
                            sodaStock--;
                            if (sodaStock < 0) sodaStock = 0;
                        }
                        else
                        {
                            foodStock--;
                            if (foodStock < 0) foodStock = 0;
                        }
                        stomachContents += 0.4f;

                        if (!isStreaming)
                        {
                            foodButton.GetComponent<Collider2D>().enabled = foodStock < 60 && foodMinigameAvailable;
                            foodButton.GetComponent<SpriteRenderer>().color = ((foodStock < 60 && foodMinigameAvailable) ? Color.white : new Color(1f, 1f, 1f, 0.2f));
                        }
                        else
                        {
                            if (plateIndex < plates.Length && !sodaMode) plates[plateIndex].SetActive(true);
                            foodEaten++;
                            if (!sodaMode) plateIndex++;
                            streamEarnings += (int)((1 + 2 * (stomachContents + intestineContents + wombContents + gasContents + coomContents + chubVolume)) * Mathf.Pow(1.013f, (foodEaten + preyInside * 10)));
                            chatButton.GetComponent<Collider2D>().enabled = true;
                            chatButton.GetComponent<SpriteRenderer>().color = Color.white;
                        }
                        if (fedDuringStream || alwaysUseEatingAnimation)
                        {
                            holdFaceDuration = 0f;
                            faces.SetCounterTo(BellyToFaceIndex(false));
                        }
                        gulpPlayer.PlayRandomSelf();
                        if (((achievements[1] && stomachContents + gasContents >= adjustedStomachCapacity - 0.0001f) || (berserkMode && stomachContents + gasContents < 23.6001f)) && (sodaMode ? sodaStock : foodStock) > 0)
                        {
                            bool initialButtonState = achievementButton.GetComponent<Collider2D>().enabled;
                            achievementButton.GetComponent<Collider2D>().enabled = false;
                            int initialFoodStock = (sodaMode ? sodaStock : foodStock);
                            for (int i = 0; i < (berserkMode ? initialFoodStock : 1); i++)
                            {
                                foodDescription = "You're not done yet...";
                                foodText.text = foodDescription;
                                PrintStats();
                                if (stomachContents + gasContents > stomachCapacity * trainingModifier) slowdownMultiplier = 1f + (stomachContents + gasContents - stomachCapacity * trainingModifier) / (stomachCapacity * trainingModifier * 3);
                                if (fedDuringStream || alwaysUseEatingAnimation)
                                {
                                    //achievementButton.GetComponent<Collider2D>().enabled = false;
                                    recordButton.GetComponent<Collider2D>().enabled = false;
                                    StartCoroutine(Bounce(0.2f));
                                    mouthSprite.enabled = true;
                                    //mouthSprite.transform.position = mouthSpriteStartPos + new Vector3(0f, (sodaMode ? -0.1f : 0f), 0f);
                                    //overrideFace.enabled = true;
                                    faces.SetCounterTo(0);//imageIndex > 4 ? 3 : 0);
                                    gulpPlayer.PlayRandomSelf();
                                    yield return new WaitForSeconds((berserkMode ? 0.4f : 0.6f) * slowdownMultiplier);
                                    StartCoroutine(Bounce(0.2f));
                                    yield return new WaitForSeconds(0.2f);
                                    mouthSprite.enabled = false;
                                    //overrideFace.enabled = false;
                                    faces.SetCounterTo(BellyToFaceIndex(false));
                                    //yield return new WaitForSeconds(0.2f);
                                    //achievementButton.GetComponent<Collider2D>().enabled = true;
                                }
                                else
                                {
                                    StartCoroutine(Bounce(0.3f));
                                    yield return new WaitForSeconds(0.3f);
                                }
                                if ((displayedStomachContents < stomachContents || sodaMode) && stomachContents + intestineContents < 19.6f) gasContents += 0.2f;
                                if (sodaMode)
                                {
                                    if (isStreaming) sodaDrunkOnStream++;
                                    activeSodaContents += 0.4f;
                                    liquidContents += 0.4f;
                                    sodaStock--;
                                    if (sodaStock < 0) sodaStock = 0;
                                }
                                else
                                {
                                    foodStock--;
                                    if (foodStock < 0) foodStock = 0;
                                }
                                stomachContents += 0.4f;

                                if (!isStreaming)
                                {
                                    foodButton.GetComponent<Collider2D>().enabled = foodStock < 60 && foodMinigameAvailable;
                                    foodButton.GetComponent<SpriteRenderer>().color = ((foodStock < 60 && foodMinigameAvailable) ? Color.white : new Color(1f, 1f, 1f, 0.2f));
                                }
                                else
                                {
                                    if (plateIndex < plates.Length) plates[plateIndex].SetActive(true);
                                    foodEaten++;
                                    if (!sodaMode) plateIndex++;
                                    streamEarnings += (int)((3 + 2 * (stomachContents + intestineContents + wombContents + gasContents + coomContents + chubVolume)) * Mathf.Pow(1.013f, foodEaten));
                                }
                                gulpPlayer.PlayRandomSelf();
                                if (stomachContents + gasContents >= 24f) break;
                            }
                            achievementButton.GetComponent<Collider2D>().enabled = initialButtonState;
                            recordButton.GetComponent<Collider2D>().enabled = !isStreaming && !isAsleep && daysUntilNextStream <= 0;
                        }
                        //mouthSprite.transform.localPosition = mouthSpriteStartPos;
                        recordButton.GetComponent<Collider2D>().enabled = !isStreaming && !isAsleep && daysUntilNextStream <= 0;
                        ateThisTurn = true;
                        ateNormalFood = true;
                        daysEatingPreyOnly = 0;
                        if (stomachContents + gasContents >= stomachCapacity * trainingModifier && hungerModifier > 1)
                        {
                            foodDescription = "You ignore the signals of fullness from your overstuffed belly and continue " + (sodaMode ? "chugging down soda." : "gorging yourself.");
                        }
                        else if (stomachContents + gasContents >= stomachCapacity * trainingModifier)
                        {
                            foodDescription = "You struggle to finish one last " + (sodaMode ? "can of soda." : "plate of food.");
                        }
                        else
                        {
                            foodDescription = (sodaMode ? "You chug a can of soda." : "You finish a plate of food.");                         
                        }
                        if (fedDuringStream)
                        {
                            float digestiveContents = stomachContents + intestineContents;
                            if (digestiveContents >= 14f)
                            {
                                foodDescription = "Fueled by your determination to stuff yourself to the absolute limit, you strain your tired " + (sodaMode ? "throat " : "jaw ") + "muscles to gulp down one more " + (sodaMode ? "can of soda" : "plate of food") + ", and your gigantic, overstretched belly expands just a bit more.";
                            }
                            else if (digestiveContents >= 11f)
                            {
                                foodDescription = "You struggle to " + (sodaMode ? "force even more soda " : "cram even more food ") + "into your massive, tightly stretched belly, panting heavily as your overfilled stomach pushes up against your lungs.";

                            }
                            else if (digestiveContents >= 8f)
                            {
                                string descriptor = "mountain of food ";
                                if ((liquidContents + intestineLiquidContents) / (stomachContents + intestineContents) > 0.2f) descriptor = "mountain of food and liquid ";
                                if ((liquidContents + intestineLiquidContents) / (stomachContents + intestineContents) > 0.8f) descriptor = "sea of liquid ";
                                foodDescription = "You manage to force down another " + (sodaMode ? "can" : "plate") + ", but you are starting to feel overwhelmed by the " + descriptor + "now sitting in your enormously stuffed belly.";

                            }
                            else if (digestiveContents >= 5f)
                            {
                                foodDescription = "Although you feel unimaginably full, you continue " + (sodaMode ? "drinking" : "eating") + ", motivated purely by the desire to make your belly as huge and round as possible.";

                            }
                            else if (digestiveContents >= 2f)
                            {
                                foodDescription = "Your full belly is starting to round out nicely, but you continue " + (sodaMode ? "drinking " : "eating ") + "at the same pace.";

                            }
                            else
                            {
                                foodDescription = "You greedily " + (sodaMode ? "chug down a can of soda " : "devour a plate of food ") + "in mere seconds.";
                            }
                            UpdateEligibleMessages(foodEaten, alreadySeenInteractions);
                            
                            List<int> indexes = new List<int>();

                            for (int i = 0; i < messageList.Length; i++)
                            {
                                if (eligibleMessages[i] && !sentMessages[i]) indexes.Add(i);
                            }

                            int messagesThisCycle = Random.Range(1, 3);
                            while (indexes.Count > messagesThisCycle)
                            {
                                indexes.RemoveAt(Random.Range(0, indexes.Count));
                            }

                            if (indexes.Count > 0)
                            {
                                foreach (int index in indexes)
                                {
                                    //Debug.Log(messageList[index]);
                                    commentGenerator.GenerateComment(messageList[index]);
                                    sentMessages[index] = true;
                                }
                            }                           
                        }
                        /*if (gasContents > 0f && stomachContents + intestineContents >= 20f)// && !gaspPlayer.GetComponent<AudioSource>().isPlaying)
                        {
                            while (gaspPlayer.GetComponent<AudioSource>().isPlaying) yield return null;
                            StartCoroutine(plapsPlayer.PlayCustomWaitFor(burpSounds[gasContents > 0.5f ? 1 : 0], stuffedMoansPlayer.GetComponent<AudioSource>()));
                            StartCoroutine(ChangeFaceDuringClip(stuffedMoansPlayer, burpSounds[gasContents > 0.5f ? 1 : 0].length + 0.1f, 0.08f));
                            gasContents = 0f;
                            //PrintStats();
                        }*/
                        //Debug.Log(hiccupDelay);
                        
                        if (stomachContents + intestineContents > 2f && Random.Range(0, Mathf.Max(3, 10 - imageIndex)) == 0)
                        {
                            if (hiccupDelay <= 0f)
                            {
                                hiccupDelay = 0.3f;
                                StartCoroutine(DelayedHiccup());
                            }
                            else
                            {
                                hiccupDelay = 1f;
                            }
                        }
                        UpdateMedicineText();

                        PrintStats();


                        //Debug.Log(messageList[Random.Range(0, messageList.Length)]);

                        //if (stomachContents > adjustedStomachCapacity && hungerModifier <= 1) stomachContents = adjustedStomachCapacity //restrict overstuffing if not unlocked
                    }
                    else if (isNauseous)
                    {
                        foodDescription = "You feel too nauseous to eat anything right now.";
                        sawNauseaMessage = true;
                        faces.SetCounterTo(6);
                        holdFaceDuration = 1.5f;
                    }
                    else if (foodStock <= 0 && !sodaMode)
                    {
                        foodDescription = "You've eaten all the food you have right now.";
                    }
                    else if (sodaStock <= 0 && sodaMode)
                    {
                        foodDescription = "You've run out of soda to drink.";
                    }
                    else
                    {                  
                        if (stomachContents < adjustedStomachCapacity - 0.0001f)
                        {
                            mouthSprite.enabled = false;
                            if (!isPlayingJiggleAnim)
                            {
                                StartCoroutine(Bounce(0.3f));
                                if (lactationHours > 0 && Mathf.Min(breastOverride, breastIndex) > 0 && nakedMode) StartCoroutine(CreateMilkStream(1 + Random.Range(0, (bankedCalories - 50000) / 15000), 0.05f, 0f));
                                if (chubVolume < stomachContents + intestineContents + gasContents + wombContents + coomContents)
                                {
                                    yield return StartCoroutine(BellyJiggle(true));
                                }
                                else
                                {
                                    yield return StartCoroutine(BellyJiggle(true, 0.5f));
                                    yield return StartCoroutine(BellyJiggle(false, 0.5f));
                                }
                                foodDescription = "You manage to make some room by burping.";
                            }
                        }
                        else
                        {
                            if (hungerModifier <= 1f)
                            {
                                foodDescription = "You feel too full to " + (sodaMode ? "drink any more." : "eat another bite.");
                            }
                            else if (stomachContents + gasContents < 12f)
                            {
                                foodDescription = "Despite your enhanced appetite, the sensation of fullness in your overstuffed belly is too intense and you are unable to " + (sodaMode ? "drink " : "eat ") + "any more.";
                            }
                            else
                            {
                                foodDescription = "You try to force down even more " + (sodaMode ? "soda" : "food") + ", but your overfilled stomach is unable to stretch any further, and swallowing has become physically impossible.";
                            }
                        }
                    }

                    //Debug.Log(foodDescription);



                }

                //vore
                if (Input.GetMouseButtonUp(0) && cursor.GetAllColliderNames(5).Contains("mouth") && cursor.heldPrey != null)
                {
                    if (stomachContents + gasContents + 3f <= adjustedStomachCapacity || (canSwallowFinalPrey && stomachContents + gasContents <= adjustedStomachCapacity) || berserkMode)//(achievements[13] ? 12f : 8f)))
                    {
                        if (Input.GetKey(KeyCode.LeftShift) || achievements[13] || Random.Range(0, 100) < 20 + (40 - cursor.heldPrey.health) * 4)
                        {
                            ateThisTurn = true;
                            babiesKicking = false;
                            //kickTimer = 0f;
                            //playingDigestionSounds = false;
                            //hungryDigestionSounds.Mute(true);
                            doingSpecialMessage = true;
                            yield return StartCoroutine(Swallow(cursor.heldPrey));
                            switch (preyInside)
                            {
                                case 0:
                                case 1:
                                    foodDescription = "You swallow your prey whole.";
                                    break;
                                case 2:
                                    foodDescription = "You swallow your second prey.";
                                    break;
                                case 3:
                                    foodDescription = "You manage to swallow your third prey.";
                                    break;
                                case 4:
                                    foodDescription = "With great effort, you manage to swallow a fourth prey.";
                                    break;
                                case 5:
                                    foodDescription = "With tremendous effort, you manage to finish swallowing your fifth prey.";
                                    break;
                                default:
                                    foodDescription = "You're not supposed to be able to swallow more than 5. What happened??";
                                    break;
                            }

                            //add more descriptions depending on stomach contents
                            if (isStreaming)
                            {
                                streamEarnings += 300 * GetPreyCount();
                                chatButton.GetComponent<Collider2D>().enabled = true;
                                chatButton.GetComponent<SpriteRenderer>().color = Color.white;
                                UpdateEligibleMessages(foodEaten, alreadySeenInteractions);
                                List<int> indexes = new List<int>();
                                for (int i = 115; i < 128; i++)
                                {
                                    if (!sentMessages[i] && eligibleMessages[i]) indexes.Add(i);
                                }

                                if (indexes.Count > 0)
                                {
                                    int selectedIndex = indexes[Random.Range(0, indexes.Count)];
                                    commentGenerator.GenerateComment(messageList[selectedIndex]);
                                    sentMessages[selectedIndex] = true;
                                }

                                UpdateEligibleMessages(foodEaten, alreadySeenInteractions);
                            }
                            doingSpecialMessage = false;
                            UpdatePreyHealthbars();
                        }
                        else
                        {
                            foodDescription = "Your prey manages to escape from you this time.";
                            cursor.heldPrey.TossInRandomDirection(0.1f);
                            faces.SetCounterTo(12);
                            holdFaceDuration = 0.6f;
                        }
                    }
                    else
                    {
                        foodDescription = "You don't have enough appetite to swallow another prey.";
                        cursor.heldPrey.TossInRandomDirection(0.1f);
                        faces.SetCounterTo(6);
                        holdFaceDuration = 0.6f;
                    }

                }

                if (clickedButtonName == "prey_button")// && preyInside + preyOutside < (int)(stomachCapacity * trainingModifier * hungerModifier) / 4)
                {
                    preyOutside++;
                    preySpawner.SpawnPrey();
                    UpdatePreyHealthbars();
                }

                foodText.text = foodDescription;

                if (clickedButtonName == "toggle_sideview_fullscreen")
                {
                    viewingFullscreenSideview = true;
                    pillButton.ForceState(false);
                    cheatMode = false;
                    sideviewToggle.GetComponent<Collider2D>().enabled = false;
                    pillButton.GetComponent<Collider2D>().enabled = false;
                    recordButton.GetComponent<Collider2D>().enabled = false;
                                      
                    sideviewTop.GetComponent<SpriteRenderer>().color = Color.white;
                    sideviewBottom.GetComponent<SpriteRenderer>().color = Color.white;
                    Vector3 originalPosition = sideview.position;
                    Vector3 originalScale = sideview.localScale;
                    sideview.position = new Vector3(0.2f, 0.25f, 0f);
                    sideview.localScale = originalScale * 1.9f;
                    while (!Input.GetMouseButtonUp(0)) yield return null;
                    while (!Input.GetMouseButtonDown(0) || (Input.GetMouseButtonDown(0) && (clickedButtonName == this.gameObject.name || cursor.GetColliderName(4) == "sideview_base") || clickedButtonName == "mouth"))
                    {
                        if (cursor.GetColliderName(4) == "sideview_base" && Input.GetMouseButton(0))// && !isPlayingJiggleAnim)
                        {
                            sideviewBase.enabled = true;                            
                        }
                        else
                        {
                            sideviewBase.enabled = false;
                        }
                        if (clickedButtonName == "mouth") yield return StartCoroutine(SuckItIn());
                        if (clickedButtonName == this.gameObject.name)
                        {
                            sideviewBase.enabled = false;
                            if (!isPlayingJiggleAnim)
                            {
                                StartCoroutine(Bounce(0.3f));
                                if (lactationHours > 0 && Mathf.Min(breastOverride, breastIndex) > 0 && nakedMode) StartCoroutine(CreateMilkStream(1 + Random.Range(0, (bankedCalories - 50000) / 15000), 0.05f, 0f));
                                if (chubVolume < stomachContents + intestineContents + gasContents + wombContents + coomContents)
                                {
                                    yield return StartCoroutine(BellyJiggle(true));
                                }
                                else
                                {
                                    yield return StartCoroutine(BellyJiggle(true, 0.5f));
                                    yield return StartCoroutine(BellyJiggle(false, 0.5f));
                                }
                            }
                        }
                        //if (Input.GetMouseButtonDown(0) && cursor.GetColliderName(4) == "sideview_base") StartCoroutine(BellyJiggle(true));
                        if ((babiesKicking || preyInside > 0) && kickTimer <= 0f && !isPlayingJiggleAnim)
                        {
                            mouthSprite.enabled = false;
                            if (lactationHours > 0 && Mathf.Min(breastOverride, breastIndex) > 0 && nakedMode) StartCoroutine(CreateMilkStream(1 + Random.Range(0, (bankedCalories - 50000) / 15000), 0.05f, 0f));
                            float multiplier = Random.Range(1f / (2 * preyInside + (babiesKicking ? Mathf.Max(1, fetusCount) : 1)), 1f);
                            StartCoroutine(BellyJiggle(false, multiplier));//Random.Range(1f / (2 * preyInside + fetusCount + 1), 1f)));
                            if (preyInside == 0)
                            {
                                if (!stuffedMoansPlayer.GetComponent<AudioSource>().isPlaying) faces.SetCounterTo(gasContents > 0f ? 10 : 11);
                                kickTimer = Random.Range(2.5f, 5f);
                            }
                            else
                            {
                                if (!stuffedMoansPlayer.GetComponent<AudioSource>().isPlaying)
                                {
                                    faces.SetCounterTo(stomachContents + intestineContents + gasContents < 9 ? 20 : 19);
                                    holdFaceDuration = (0.4f * (1 + multiplier)) * (1 + ((float)imageIndex / 20));
                                }
                                kickTimer = Random.Range(320f / (160f + GetTotalPreyHealth()), 1440f / (160f + GetTotalPreyHealth()));
                            }
                            if (multiplier < 0.25f) kickTimer = holdFaceDuration;
                        }
                        if ((babiesKicking || preyInside > 0) && kickTimer > 0f && !doingSpecialMessage) kickTimer -= Time.deltaTime;                       
                        if (holdFaceDuration > 0f)
                        {
                            holdFaceDuration -= Time.deltaTime;
                            if (holdFaceDuration <= 0f)
                            {
                                holdFaceDuration = 0;
                                mouthSprite.enabled = false;
                                //overrideFace.enabled = isAsleep;
                                //if (isAsleep) faces.SetCounterTo(0);
                                if (babiesKicking)
                                {
                                    faces.SetCounterTo(11);
                                }
                                else
                                {
                                    faces.SetCounterTo(BellyToFaceIndex(false));
                                }
                            }
                        }
                        yield return null;
                    }
                    sideviewBase.enabled = false;
                    sideview.position = originalPosition;
                    sideview.localScale = originalScale;
                    sideviewTop.GetComponent<SpriteRenderer>().color = transparentSideview ? oldColor : Color.white;
                    sideviewBottom.GetComponent<SpriteRenderer>().color = transparentSideview ? oldColor : Color.white;
                    pillButton.GetComponent<Collider2D>().enabled = !isAsleep;
                    recordButton.GetComponent<Collider2D>().enabled = !isStreaming && !isAsleep && daysUntilNextStream <= 0;
                    sideviewToggle.GetComponent<Collider2D>().enabled = true;
                    viewingFullscreenSideview = false;
                }
                /*if (cursor.GetColliderName(4) == "sideview_base" && Input.GetMouseButtonDown(0) && !pillButton.isActive)
                {
                    //sideviewBase.enabled = true;
                    transparentSideview = !transparentSideview;
                    sideviewTop.GetComponent<SpriteRenderer>().color = transparentSideview ? oldColor : Color.white;
                    sideviewBottom.GetComponent<SpriteRenderer>().color = transparentSideview ? oldColor : Color.white;
                    SaveOnlySettings();
                }*/

                if (clickedButtonName == "weed_button")
                {
                    achievementText.text = "";
                    weedStock--;
                    munchiesConsumed++;
                    if (stomachContents + intestineContents == 0f) PrintStats();
                    faces.SetCounterTo(10);
                    smokePlayer.PlayRandom();
                    mouthSprite.GetComponent<DigitCounter>().SetCounterTo(2);
                    mouthSprite.enabled = true;
                    holdFaceDuration = 1f;
                    //if (munchiesConsumed < 5) munchiesConsumed++;   
                    if (hungerModifier < 1f + (Mathf.Min(hungerTimer, 10) * 0.2f) + (0.2f * munchiesConsumed)) hungerModifier = 1f + (Mathf.Min(hungerTimer, 10) * 0.2f) + (0.2f * munchiesConsumed);

                    if (!achievements[0] && hungerModifier >= 4f) UpdateAchievements(0);
                    UpdateDigestionSounds();
                    UpdatePreyHealthbars();
                    //if (hungerModifier < 1f + 0.2f * munchiesConsumed) hungerModifier = 1f + 0.2f * munchiesConsumed;
                    weedStockCounter.SetCounterTo(weedStock);
                    weedStockCounter.SetAltColor(weedStock >= 5);
                }
                weedButton.SetActive(weedStock > 0);
                weedStockCounter.SetCounterTo(weedStock);
                weedStockCounter.SetAltColor(weedStock >= 5);
                hungerText.text = "Hunger multiplier: " + (berserkMode ? "???" : (hungerModifier + "x"));
                hungerText.color = (berserkMode ? Color.yellow : Color.white);
                UpdateOverlayText();

                if (clickedButtonName == this.gameObject.name)
                {
                    mouthSprite.enabled = false;
                    if (!isPlayingJiggleAnim)
                    {
                        StartCoroutine(Bounce(0.3f));
                        if (lactationHours > 0 && Mathf.Min(breastOverride, breastIndex) > 0 && nakedMode) StartCoroutine(CreateMilkStream(1 + Random.Range(0, (bankedCalories - 50000) / 15000), 0.05f, 0f));
                        if (chubVolume < stomachContents + intestineContents + gasContents + wombContents + coomContents)
                        {
                            yield return StartCoroutine(BellyJiggle(true));
                        }
                        else
                        {
                            yield return StartCoroutine(BellyJiggle(true, 0.5f));
                            yield return StartCoroutine(BellyJiggle(false, 0.5f));
                        }
                    }
                }
                if (clickedButtonName == "updown")
                {
                    Vector3 cursorStartPos = cursor.transform.position;
                    Vector3 bodyStartPos = transform.localPosition;
                    updownButton.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.6f);
                    while (Input.GetMouseButton(0))
                    {
                        transform.localPosition = new Vector3(transform.localPosition.x, Mathf.Clamp(bodyStartPos.y + 0.625f * (cursor.transform.position.y - cursorStartPos.y), 0f, 1.52f), transform.localPosition.z);
                        updownButton.transform.localPosition = new Vector3(updownStartPos.x, updownStartPos.y + 1.6f * transform.localPosition.y, updownStartPos.z);
                        yield return null;
                    }
                    updownButton.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);
                }
                if (holdFaceDuration > 0f)
                {
                    holdFaceDuration -= Time.deltaTime;
                    if (holdFaceDuration <= 0f)
                    {
                        holdFaceDuration = 0;
                        mouthSprite.enabled = false;
                        //overrideFace.enabled = isAsleep;
                        //if (isAsleep) faces.SetCounterTo(0);
                        if (babiesKicking)
                        {
                            faces.SetCounterTo(11);
                        }
                        else
                        {
                            faces.SetCounterTo(BellyToFaceIndex(false));
                        }
                    }
                }

                /*if (clickedButtonName == "toggle_naked")
                {
                    nakedMode = !nakedMode;
                    nakedToggle.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, (nakedMode ? 1f : 0.2f));
                    SetBellySprites(stomachContents + gasContents > intestineContents + wombContents + coomContents, imageIndex);
                    UpdateWombTattoo(stomachContents + gasContents > intestineContents + wombContents + coomContents);
                    SaveOnlySettings();
                }

                if (clickedButtonName == "toggle_mic")
                {
                    if (toggleButtons[1].isActive)
                    {
                        playingDigestionSounds = !playingDigestionSounds;
                        UpdateDigestionSounds();
                        //yield return null;
                        micToggle.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, ((playingDigestionSounds) ? 1f : 0.2f));
                        SaveOnlySettings();
                    }
                }*/

                if (clickedButtonName == "sex_button")
                {
                    pillButton.ForceState(false);
                    cheatMode = false;
                    mouthSprite.enabled = false;
                    //GameObject.Find("toggle_sideview").GetComponent<ToggleButton>().ForceState(false);
                    /*float mouseHeldDuration = 0f;
                    while (Input.GetMouseButton(0))
                    {
                        if (mouseHeldDuration < 1f && mouseHeldDuration + Time.deltaTime >= 1f)
                        {
                            /*nopan.GetComponent<SpriteRenderer>().enabled = !nopan.GetComponent<SpriteRenderer>().enabled;
                            nopanMode = nopan.GetComponent<SpriteRenderer>().enabled;
                            nakedMode = !nakedMode;
                            SetBellySprites(stomachContents + gasContents > intestineContents + wombContents + coomContents, imageIndex);
                            UpdateWombTattoo(stomachContents + gasContents > intestineContents + wombContents + coomContents);
                            //nopan.GetComponent<SpriteRenderer>().enabled = nopanMode && !nakedMode;
                            SaveOnlySettings();
                        }
                        mouseHeldDuration += Time.deltaTime;
                        yield return null;
                    }*/
                    if (coomStorage >= 1f && !isAsleep && !isStreaming) yield return StartCoroutine(SexMinigame(fetusCount == 0));
                }

                if (clickedButtonName == "chat_button")
                {
                    chatButton.GetComponent<Collider2D>().enabled = false;
                    chatButton.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);
                    interactedWithChat = true;
                    eligibleInteractions[2] = GetPreyCount() == 4 && achievements[9] && !berserkMode;
                    eligibleInteractions[3] = foodStock + sodaStock > 0;
                    eligibleInteractions[4] = imageIndex > 3;
                    eligibleInteractions[5] = pregnancyDays >= 20 && imageIndex >= 6;
                    eligibleInteractions[6] = stomachContents + gasContents >= stomachCapacity * trainingModifier * hungerModifier;
                    eligibleInteractions[7] = GetPreyCount() == 3 && stomachContents + gasContents <= adjustedStomachCapacity && !berserkMode && !alreadySeenInteractions[7];                   

                    int interactionIndex = Random.Range(0, eligibleInteractions.Length);
                    while (!eligibleInteractions[interactionIndex]) interactionIndex = Random.Range(0, eligibleInteractions.Length);

                    if ((eligibleInteractions[6] && interactionIndex != 6) || interactionIndex == lastSeenInteraction)
                    {
                        interactionIndex = Random.Range(0, eligibleInteractions.Length);
                        while (!eligibleInteractions[interactionIndex]) interactionIndex = Random.Range(0, eligibleInteractions.Length);
                    }
                    if (eligibleInteractions[6] && !alreadySeenInteractions[6]) interactionIndex = 6;
                    if (eligibleInteractions[4] && !alreadySeenInteractions[4]) interactionIndex = 4;
                    if (eligibleInteractions[3] && stomachContents + gasContents >= stomachCapacity * trainingModifier * hungerModifier && !alreadySeenInteractions[3]) interactionIndex = 3;
                    if (eligibleInteractions[7] && !alreadySeenInteractions[7]) interactionIndex = 7;
                    if (eligibleInteractions[3] && achievements[9] && preyOutside + preyInside == 0 && startedEmpty && stomachContents + intestineContents >= 21.6f && !berserkMode) interactionIndex = 3;
                    if (eligibleInteractions[2] && !alreadySeenInteractions[2]) interactionIndex = 2;
                    //interactionIndex = 4; //debug only

                    string subMessage = "";
                    string subMessage2 = "";

                    float totalBellyContents = Mathf.Round(stomachContents + intestineContents + wombContents + coomContents + gasContents + chubVolume + 0.0001f);
                    float totalDigestiveContents = Mathf.Round(stomachContents + gasContents + intestineContents + 0.0001f);

                    switch (interactionIndex)
                    {
                        case 0://elbows
                            subMessage = "You touch your elbows together without much difficulty.";
                            if (Mathf.Min(breastOverride, breastIndex) == 1) subMessage = "It's a struggle, but you barely manage to bring your elbows together.";
                            if (Mathf.Min(breastOverride, breastIndex) == 2 || (Mathf.Min(breastOverride, breastIndex) == 1 && imageIndex >= 12)) subMessage = "You try bringing your elbows together, but it's impossible for obvious reasons.";
                            bellyText.text = "\"can you touch your elbows together?\"\n\n" + (alreadySeenInteractions[0] ? "You're not falling for that again." : (subMessage + " What was that all about?"));
                            if (!alreadySeenInteractions[0])
                            {
                                if (didElbows)
                                {
                                    commentGenerator.GenerateComment(Random.Range(0, 2) == 0 ? "how does she keep falling for this" : "i bet she's doing that on purpose");
                                }
                                else
                                {
                                    commentGenerator.GenerateComment(Random.Range(0, 2) == 0 ? "lmao she fell for it" : "lol, classic elbow trick");
                                }
                                if (totalDigestiveContents < 9f) faces.SetCounterTo(1);
                            }
                            else
                            {
                                faces.SetCounterTo(18);
                                eligibleInteractions[0] = false;
                            }
                            didElbows = true;
                            break;
                        case 1://other streamer
                            int streamerIndex = Random.Range(0, preyInside > 0 ? 11 : 8);
                            bool allMentioned = true;
                            for (int i = 0; i < alreadyMentionedStreamers.Length; i++) { if ((i <= 7 && !alreadyMentionedStreamers[i]) || (i > 7 && preyInside > 0 && !alreadyMentionedStreamers[i])) allMentioned = false; }
                            while (alreadyMentionedStreamers[streamerIndex] && !allMentioned) streamerIndex = Random.Range(0, preyInside > 0 ? 11 : 8);
                            switch (streamerIndex)
                            {
                                case 0:
                                    subMessage = "Ayume";
                                    subMessage2 = "stuffing";
                                    break;
                                case 1:
                                    subMessage = "Roxanne";
                                    subMessage2 = "stuffing";
                                    break;
                                case 2:
                                    subMessage = "Emmie";
                                    subMessage2 = "stuffing";
                                    break;
                                case 3:
                                    subMessage = "Hazumi";
                                    subMessage2 = "pregnancy";
                                    break;
                                case 4:
                                    subMessage = "Leah";
                                    subMessage2 = "pregnancy";
                                    break;
                                case 5:
                                    subMessage = "Marie";
                                    subMessage2 = "pregnancy";
                                    break;
                                case 6:
                                    subMessage = "Mikami";
                                    subMessage2 = "pregnancy";
                                    break;
                                case 7:
                                    subMessage = "Mina";
                                    subMessage2 = "stuffing";
                                    break;
                                case 8:
                                    subMessage = "Sabrina";
                                    subMessage2 = "vore \"roleplay\"";
                                    break;
                                case 9:
                                    subMessage = "Tsumi";
                                    subMessage2 = "vore \"roleplay\"";
                                    break;
                                case 10:
                                    subMessage = "Dusk Lamia";
                                    subMessage2 = "vore \"roleplay\"";
                                    break;

                            }
                            alreadyMentionedStreamers[streamerIndex] = true;
                            if (allMentioned)
                            {
                                bellyText.text = "\"does anyone know any other streamers who do similar content\"\n\n" + "You tell the chatter that you've already mentioned all the belly content creators that you know of.";
                                eligibleInteractions[1] = false;
                            }
                            else
                            {
                                bellyText.text = "\"does anyone know any other streamers who do similar content\"\n\n" + "You playfully admonish the chatter for thinking about other girls, but mention that you know a girl named " + subMessage + " who does " + subMessage2 + " content.";
                                if (!alreadySeenInteractions[1]) commentGenerator.GenerateComment(subMessage + "? what game is she from");
                            }
                            if (totalDigestiveContents < 9f) faces.SetCounterTo(1);
                            break;
                        case 2://digestion sounds
                            bellyText.text = "With your belly stretched to a gigantic size by four squirming prey, you're certain that there is nothing more you need to prove to anyone. Your mind is overwhelmed by the feeling of unimaginable fullness, amplified further by the near constant sensation of all the prey struggling inside of you, and you are barely able to form a coherent thought.\n\nHowever, one eventually does emerge. \"Why stop at four?\"";
                            faces.SetCounterTo(15);
                            berserkMode = true;
                            hungerText.text = "Hunger multiplier: ???";
                            hungerText.color = Color.yellow;
                            UpdateOverlayText();
                            preyOutside++;
                            preySpawner.SpawnPrey();
                            break;
                        case 3://how much more
                            int amount = (int)Mathf.Ceil(((stomachCapacity * trainingModifier * hungerModifier) - stomachContents - gasContents) / 0.4f);
                            if (achievements[1]) amount++;
                            if (stomachContents + gasContents < stomachCapacity * trainingModifier * hungerModifier)
                            {
                                subMessage = "You estimate that your stomach" + (foodEaten == 0 ? " " : " still ") + "has enough room for " + amount + (foodEaten == 0 ? " " : " more ") + (amount == 1 ? "plate" : "plates") + " of food." + ((amount > 5 && amount + foodEaten > 25) ? " Some of your newer viewers don't seem to believe you." : "");
                            }
                            else
                            {
                                subMessage = "You tell them that you are stuffed to the limit, " + ((hungerModifier >= 4.4f && intestineContents + stomachContents >= 21.6f ) ? "and it is physically impossible to stuff yourself any further." : "but you might be able to force yourself to eat more with some encouragement from chat.");
                                if (berserkMode && stomachContents < 24f)
                                {
                                    subMessage = "Yes.";
                                    subMessage2 = "";
                                }
                                else if (gasContents > 0)
                                {
                                    subMessage2 = "\n\nYou can probably free up some space by burping.";
                                    faces.SetCounterTo(0);
                                }
                                else if (intestineContents < intestineCapacity * intestineMultiplier && stomachContents - flowRate < stomachCapacity * trainingModifier * hungerModifier)
                                {
                                    subMessage2 = "\n\nMaybe you can free up more space in your stomach if you could get some food to flow into your lower digestive tract.";
                                    faces.SetCounterTo(0);
                                }
                                else if (hungerTimer < 10)
                                {
                                    subMessage2 = "\n\nMaybe taking some appetite-increasing drugs would also help.";
                                    faces.SetCounterTo(0);
                                }
                                else if (weedStock > 0 || munchiesConsumed < 5)
                                {
                                    subMessage2 = "\n\nYou might be able to gulp down more food if you had some more weed in your system.";
                                    faces.SetCounterTo(0);
                                }
                                else if (hungerModifier < 4.4f)
                                {
                                    subMessage2 = "\n\nThough maybe not today. You feel like you could eat more on a day when you're feeling particularly strong cravings.";
                                    faces.SetCounterTo(0);
                                }
                                else if (achievements[9] && preyOutside + preyInside == 0 && startedEmpty && stomachContents + intestineContents >= 21.6f && !berserkMode)
                                {
                                    subMessage2 = " But is that really true? After all, you've already gotten this far, and there's still a decent amount of food left...\n\nAn overwhelming urge takes over. You will not be satisfied as long as there is anything edible within reach that is not yet inside your belly. Eat.";
                                    berserkMode = true;
                                    hungerText.text = "Hunger multiplier: ???";
                                    hungerText.color = Color.yellow;
                                    faces.SetCounterTo(15);
                                    UpdateOverlayText();
                                }
                                else if (stomachContents + intestineContents >= 20f)
                                {
                                    subMessage2 = "\n\nYour massively overstretched belly serves as proof of what you've accomplished during this stream, and you proudly show it off to the camera.";
                                    faces.SetCounterTo(15);
                                }
                            }
                            bellyText.text = "\"How much more do you think you can eat?\"\n\n" + subMessage + subMessage2;
                            
                            break;
                        case 4://guess how many babies
                            subMessage = "\"Oh, you're pregnant? Congratulations!!!\"";
                            string shortVersion = (preyInside > 0 ? ((stomachContents + intestineContents - 4 * preyInside > 0f ? "your " : "the ") + preyInside + " prey") : "") + (stomachContents + intestineContents - 4 * preyInside > 0f ? ((preyInside > 0 ? " and " : "") + (stomachContents + intestineContents - 4 * preyInside >= 4f ? ("the " + (stomachContents + intestineContents - 4 * preyInside >= 8f ? "massive amount of" : "huge amount of")) : "all the") + " food resting inside.") : " resting inside.");
                            if (stomachContents + intestineContents <= 0f) shortVersion = "something you're not sure of.";
                            if (chubVolume > stomachContents + intestineContents)
                            {
                                shortVersion = "all the weight you've been putting on.";
                            }
                            else if (gasContents > stomachContents + intestineContents)
                            {
                                shortVersion = "all the gas trapped inside.";
                            }
                            else if (coomContents > stomachContents + intestineContents)
                            {
                                shortVersion = "something you'd rather not say.";
                            }

                            if (totalBellyContents >= 5f) subMessage = "\"She definitely looks pregnant. Imagine if she was just trolling us with a food baby though\"";
                            if (totalBellyContents >= 7f) subMessage = "\"I thought she was already in her third trimester. is this a trick question?\"";
                            if (totalBellyContents >= 9f) subMessage = "\"She's way too big for a single pregnancy. I think maybe twins?\"";
                            if (totalBellyContents >= 11f) subMessage = "\"she's fucking HUGE!! is she having triplets?\"";
                            if (totalBellyContents >= 13f) subMessage = "\"guys I did the math, based on her size she looks like she's carrying " + (int)Mathf.Ceil((totalBellyContents - 6) / 2) + " babies, full term\"";                            
                            subMessage2 = "You tell them to look forward to how much bigger you'll be when the stream ends.";
                            if (stomachContents + intestineContents + coomContents + gasContents + chubVolume > 1f)
                            {
                                subMessage2 = "The rest of your belly size is the result of " + shortVersion;
                                //if (coomContents > 1f) subMessage2 += " (You decide not to tell them what else is in there.)";
                            }
                            string trimester = "are in roughly your first trimester. ";
                            if (pregnancyDays > 13) trimester = "are in roughly your second trimester. ";
                            if (pregnancyDays > 26) trimester = "are in roughly your third trimester. ";
                            if (pregnancyDays > 39) trimester = "your pregnancy has reached full term. ";
                            if (pregnancyDays > 4)
                            {
                                bellyText.text = "You ask some newly-joined viewers to guess how many babies you are carrying right now.\n\n" + subMessage + (alreadySeenInteractions[4] ? ("\n\nYou let the other chatters tell the newcomers that you are carrying " + (fetusCount == 1 ? "1 baby" : (fetusCount + " babies")) + (preyInside > 0 ? (" and " + preyInside + " prey") : "") + " in your belly" + ((stomachContents - 4 * preyInside > 0.3f) ? ", and the rest is all food." : ".")) : "\n\nYou reveal that you are carrying " + fetusCount + (fetusCount == 1 ? " baby" : " babies") + " and " + trimester + subMessage2);
                                faces.SetCounterTo(0);
                                if (!alreadySeenInteractions[4] && fetusCount > 1)
                                {
                                    switch (fetusCount)
                                    {
                                        case 2:
                                            subMessage = "twins? whoa nice";
                                            break;
                                        case 3:
                                            subMessage = "triplets? " + (wombContents > 6 ? "no wonder she's so huge" : "dang i can't wait to see how big she gets");
                                            break;
                                        case 4:
                                            subMessage = "quadruplets? is she serious?";
                                            break;
                                        case 5:
                                            subMessage = "five babies? you mean quintuplets?? is this for real???";
                                            break;
                                        case 6:
                                            subMessage = "six? six babies?! did I hear that correctly";
                                            break;
                                        case 7:
                                            subMessage = "seven babies? nah there's no way. that can't be possible";
                                            if (wombContents >= 15f) subMessage = "seven babies?? i mean it sounds crazy but look how huge she is. she might be telling the truth";
                                            break;
                                        case 8:
                                            subMessage = "show us the ultrasound, no way there's actually eight babies in there";
                                            if (wombContents >= 9f) subMessage = "8 babies? 8?? sure, it looks like multiples, but there's no way she's carrying 8";
                                            if (wombContents >= 16.5f) subMessage = "oh my god. she's serious. i think she actually IS carrying 8 babies";
                                            break;
                                        default:
                                            subMessage = IntToWord(fetusCount) + " babies? that can't possibly be legit" + (wombContents >= 18f ? " but i don't really care, this is so fucking hot" : "");
                                            break;
                                    }
                                    commentGenerator.GenerateComment(subMessage);
                                    //if (fetusCount == 3) commentGenerator.GenerateComment("oh baby a triple!!!");
                                }
                            }
                            else if (pregnancyDays > 0)
                            {
                                bellyText.text = "You ask some newly-joined viewers to guess how many babies you are carrying right now.\n\n" + subMessage + (alreadySeenInteractions[4] ? ("\n\nYou let the other chatters tell the newcomers that you are still in the early stages of pregnancy, and your " + GetBellyDescriptor() + " belly is the result of " + shortVersion) : ("\n\nYou reveal that " + (wombContents >= 1f ? "while it's still early, " : "") + "you're pretty sure that you are pregnant," + (wombContents >= 1f ? " probably multiples based on how fast your belly is growing." : " but it's too early to tell how many.") + " The " + GetBellyDescriptor() + " belly that they're seeing is the result of " + shortVersion));
                                faces.SetCounterTo(0);
                            }
                            else
                            {
                                bellyText.text = "You ask some newly-joined viewers to guess how many babies you are carrying right now.\n\n" + subMessage + (alreadySeenInteractions[4] ? ("\n\nYou let the other chatters tell the newcomers that you are not pregnant, and your " + GetBellyDescriptor() + " belly is the result of " + shortVersion) : ("\n\nYou reveal that you are not pregnant (yet), and the " + GetBellyDescriptor() + " belly that they're seeing is the result of " + shortVersion));
                                faces.SetCounterTo(0);
                            }
                            break;
                        case 5://babies kicking
                            if (stomachContents + intestineContents > 2f) subMessage = (stomachContents > stomachCapacity * trainingModifier) ? "overstuffed " : "full ";
                            bellyText.text = "Your " + (fetusCount == 1 ? "baby starts" : "babies start") + " kicking and squirming inside your " + subMessage + "belly. You turn towards the camera to present your viewers with the best possible view.";
                            //faces.SetCounterTo(gasContents > 0f ? 10 : 11);
                            if (!achievements[5]) UpdateAchievements(5);
                            StartCoroutine(Bounce(0.3f));
                            if (Mathf.Floor(Mathf.Round((stomachContents + intestineContents + gasContents) * 1000) / 1000) >= 5)
                            {
                                faces.SetCounterTo(BellyToFaceIndex(true));
                                stuffedMoansPlayer.PlayRandom();
                                if (stomachContents + intestineContents > 1.5f && Random.Range(0, Mathf.Max(0, 8 - imageIndex)) == 0)
                                {
                                    if (stomachContents + intestineContents > 10f) { gurglePlayer.PlayRandom(); } else { gurglePlayer.PlayCustom(gurgleSound); }
                                }
                            }
                            yield return StartCoroutine(BellyJiggle(false));
                            babiesKicking = true;
                            kickTimer = Random.Range(2.5f, 5f);                          
                            break;
                        case 6://dishes
                            subMessage = "Your round tummy presses into the counter, leaving you without much room to work with, but you manage to make some decent progress. ";
                            if (imageIndex > 7) subMessage = "You have to rest your huge belly on the edge of the sink to make room, but you manage to make some decent progress. ";
                            if (imageIndex > 13) subMessage = "You have to lean forward with your enormous belly pressed against the front of the counter in order to reach the sink, but you manage to at least wash a few dishes. ";
                            if (imageIndex > 19) subMessage = "Unfortunately, it is impossible to reach the sink with your gigantic belly blocking the way. Nevertheless, you keep trying a few times before giving up, and chat seems to enjoy watching you struggle. ";
                            subMessage2 = "\n\nWhile you move your body, you feel some of your stomach contents flow into the lower parts of your abdomen, freeing up some additional room.";
                            for (int i = 0; i < 2; i++)
                            {
                                if (intestineContents < intestineCapacity * intestineMultiplier)
                                {
                                    topHeavyAtStart = stomachContents + gasContents > intestineContents + wombContents + coomContents;
                                    preyVolume = GetPreyVolume();
                                    //if (stomachContents <= preyVolume) DamageAllPrey();
                                    if (stomachContents >= flowRate + preyVolume && (intestineContents + flowRate) <= intestineCapacity * intestineMultiplier)
                                    {
                                        stomachContents -= flowRate;
                                        intestineContents += flowRate;
                                        intestineLiquidContents += Mathf.Min(liquidContents, flowRate);
                                        activeSodaContents -= Mathf.Min(liquidContents, flowRate);
                                        liquidContents -= Mathf.Min(liquidContents, flowRate);
                                    }
                                    else if (stomachContents >= intestineCapacity * intestineMultiplier - intestineContents && intestineContents < (intestineCapacity * intestineMultiplier) && (intestineContents + flowRate) > intestineCapacity * intestineMultiplier && ((intestineCapacity * intestineMultiplier) - intestineContents) < stomachContents - preyVolume)
                                    {
                                        intestineLiquidContents += Mathf.Min(liquidContents, (intestineCapacity * intestineMultiplier) - intestineContents);
                                        activeSodaContents -= Mathf.Min(liquidContents, (intestineCapacity * intestineMultiplier) - intestineContents);
                                        liquidContents -= Mathf.Min(liquidContents, (intestineCapacity * intestineMultiplier) - intestineContents);
                                        stomachContents -= (intestineCapacity * intestineMultiplier) - intestineContents;
                                        intestineContents = intestineCapacity * intestineMultiplier;
                                        flowEnabled = false;
                                    }
                                    else if (stomachContents < flowRate + preyVolume)
                                    {
                                        intestineLiquidContents += Mathf.Min(liquidContents, stomachContents - preyVolume);
                                        activeSodaContents -= Mathf.Min(liquidContents, stomachContents - preyVolume);
                                        liquidContents -= Mathf.Min(liquidContents, stomachContents - preyVolume);
                                        intestineContents += stomachContents - preyVolume;
                                        stomachContents = preyVolume;
                                        if (preyVolume > 0f) flowEnabled = false;
                                    }
                                    else
                                    {
                                        //DamageAllPrey();
                                        subMessage2 = "\n\nAs you move your body, you feel the prey in your stomach weakening slightly.";

                                    }
                                    DamageAllPrey();
                                    if (intestineContents >= intestineCapacity * intestineMultiplier) reachedMaxIntestine = true;                                

                                    if (activeSodaContents < 0) activeSodaContents = 0f;
                                    //liquidContents -= flowRate;
                                    if (liquidContents < 0f) liquidContents = 0f;

                                    PrintStats();
                                    if (stomachContents + gasContents <= (intestineContents + wombContents + coomContents) && topHeavyAtStart && imageIndex > 3)
                                    {
                                        gurglePlayer.PlayCustom(gurgleSound);
                                        topHeavyAtStart = false;
                                    }
                                }
                                else if (i == 0)
                                {
                                    subMessage2 = "\n\nAs you move your body, you feel your belly, thoroughly stuffed all the way from your stomach to intestines, slowly churning away at the massive meal inside.";
                                    gurglePlayer.PlayRandom();
                                }
                            }
                            bellyText.text = "You are too full to eat another bite, so you decide it's a good time to take a break and wash some dishes. " + subMessage + subMessage2;
                            faces.SetCounterTo(0);
                            holdFaceDuration = 0.3f;
                            StartCoroutine(Bounce(0.3f));
                            if (lactationHours > 0 && Mathf.Min(breastOverride, breastIndex) > 0 && nakedMode) StartCoroutine(CreateMilkStream(1 + Random.Range(0, (bankedCalories - 50000) / 15000), 0.05f, 0f));
                            yield return StartCoroutine(BellyJiggle(false));
                            break;
                        case 7://prey taunt
                            bellyText.text = "\"is three the limit? that's too bad, I wanted to see her try to swallow one more\"\n\nIs that meant to be a challenge? You weren't planning to do it, but with your pride at stake, you decide to try to push past your limits. As long as there's still a tiny bit of room left in your stomach, it might just be possible to fit a fourth one in there.";
                            canSwallowFinalPrey = true;
                            preyOutside++;
                            preySpawner.SpawnPrey();
                            //preySpawner.UpdateValues(preyInside, (int)(stomachCapacity * trainingModifier * hungerModifier) / 4);
                            faces.SetCounterTo(18);
                            break;
                        case 8://measurements
                            float inches = Mathf.Round(10 * (24 + 2 * (stomachContents + intestineContents + wombContents + coomContents + gasContents + chubVolume))) / 10;
                            float centimetres = Mathf.Round(10 * 2.54f * inches) / 10;
                            float kilograms = Mathf.Round(10 * (foodEaten * 0.4f + preyInside * 4f)) / 10;
                            float pounds = Mathf.Round(10 * kilograms * 2.20462f) / 10;

                            bellyText.text = "\"can you measure your belly?\"\n\nYou get out the tape measure to check. It looks like your belly measures " + inches + " inches (" + centimetres + " cm) at the widest point." + (foodEaten > 0 ? "\n\nYou've " + (foodEaten > sodaDrunkOnStream ? ("eaten " + (foodEaten - sodaDrunkOnStream) + (foodEaten - sodaDrunkOnStream == 1 ? " plate" : " plates") + " of food") : ("drank " + (sodaDrunkOnStream) + (sodaDrunkOnStream > 1 ? " cans" : " can") + " of soda")) + ((foodEaten > sodaDrunkOnStream && sodaDrunkOnStream > 0) ? (" and " + (sodaDrunkOnStream) + (sodaDrunkOnStream > 1 ? " cans" : " can") + " of soda") : "") + (preyInside > 0 ? (", and also " + IntToWord(preyInside) + " prey,") : "") + " weighing a total of " + pounds + " pounds " + "(" + kilograms + " kg)." : "");
                            faces.SetCounterTo(11);
                            break;
                    }
                    UpdatePreyHealthbars();
                    lastSeenInteraction = interactionIndex;
                    alreadySeenInteractions[interactionIndex] = true;
                }

                if (clickedButtonName == "record_button" && !isStreaming)
                {
                    if (isNauseous)
                    {
                        foodDescription = "You feel nauseous. Doing a mukbang stream doesn't seem like a good idea.";
                        sawNauseaMessage = true;
                        faces.SetCounterTo(6);
                        holdFaceDuration = 1.5f;
                    }
                    else if (foodStock + sodaStock == 0)
                    {
                        foodDescription = "You can't start a mukbang stream without any food.";
                    }
                    else {
                        achievementText.text = "";
                        skipTime.SetCounterTo(1);
                        isStreaming = true;
                        startedEmpty = stomachContents + intestineContents == 0f;
                        foodButton.GetComponent<Collider2D>().enabled = false;
                        foodButton.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);
                        recordButton.GetComponent<Collider2D>().enabled = false;
                        //sexButton.GetComponent<Collider2D>().enabled = false;                     
                        sexButton.GetComponent<AnimateSprite>().EnableAnimations(false);
                        sexButton.GetComponent<AnimateSprite>().SetAllColors(new Color(1f, 1f, 1f, 0.2f));
                        chatButton.GetComponent<Collider2D>().enabled = true;
                        chatButton.GetComponent<SpriteRenderer>().color = Color.white;
                        startingSize = imageIndex;
                        //berserkMode = false;
                        hungerText.text = "Hunger multiplier: " + hungerModifier + "x";
                        hungerText.color = Color.white;
                        UpdateOverlayText();
                        lastJiggledSize = (imageIndex >= 6 ? (imageIndex - 1) : 5);
                        StartCoroutine(musicPlayer.ChangeTrackTo((currentTime > 7 && currentTime < 19) ? 2 : 3, 1.5f));
                        donationsText.text = "Donations: $" + streamEarnings;
                        UpdateMedicineText();
                    }
                }

                //if (clickedButtonName == "always_eat_button") alwaysUseEatingAnimation = !alwaysUseEatingAnimation;

                if (clickedButtonName == "pill_button")
                {
                    float mouseHeldDuration = 0f;
                    if (!cheatMode) UpdateMedicineText();
                    while (Input.GetMouseButton(0))
                    {
                        if (mouseHeldDuration < 3f && mouseHeldDuration + Time.deltaTime >= 3f)
                        {
                            cheatMode = true;
                            pillButton.ForceState(true);
                            UpdateMedicineText();
                            /*intestineMultiplier = 8f;
                            trainingModifier = 3f;
                            weedStock = Mathf.Min(5, 8 - munchiesConsumed);
                            weedButton.SetActive(weedStock > 0);
                            weedStockCounter.SetCounterTo(weedStock);
                            weedStockCounter.SetAltColor(weedStock >= 5);
                            bankedCalories = Mathf.Max(bankedCalories, 150000);
                            money = (int)Mathf.Max(money, 99999);
                            if (!isStreaming)
                            {
                                foodStock = 60;
                                foodButton.GetComponent<Collider2D>().enabled = foodStock < 60 && foodMinigameAvailable && !isStreaming;
                                foodButton.GetComponent<SpriteRenderer>().color = ((foodStock < 60 && foodMinigameAvailable && !isStreaming) ? Color.white : new Color(1f, 1f, 1f, 0.2f));
                                sodaStock = 20;
                            }
                            dailyCalories = Mathf.Max(dailyCalories, GetCalorieRequirement());
                            for (int i = 0; i < achievements.Length; i++)
                            {
                                if (!achievements[i]) UpdateAchievements(i);
                            }
                            achievementText.text = "";
                            PrintStats();
                            UpdateMedicineText();*/
                        }
                        /*if (mouseHeldDuration < 10f && mouseHeldDuration + Time.deltaTime >= 10f)
                        {
                            berserkMode = true;
                            hungerText.text = "Hunger multiplier: ???";
                            hungerText.color = Color.yellow;
                            UpdateOverlayText();
                            faces.SetCounterTo(15);
                            recordButton.GetComponent<Collider2D>().enabled = false;
                            while (preyInside + preyOutside < 5)
                            {
                                preyOutside++;
                                preySpawner.SpawnPrey();
                                yield return new WaitForSeconds(0.25f);
                            }
                            recordButton.GetComponent<Collider2D>().enabled = !isStreaming && !isAsleep && daysUntilNextStream <= 0;
                            UpdatePreyHealthbars();

                            foodStock = Mathf.Max(foodStock, 60 - (int)((intestineContents + stomachContents - 4 * (preyInside) + 0.001f) / 0.4f));
                            sodaStock = 20;
                            foodButton.GetComponent<Collider2D>().enabled = foodStock < 60 && foodMinigameAvailable && !isStreaming;
                            foodButton.GetComponent<SpriteRenderer>().color = ((foodStock < 60 && foodMinigameAvailable && !isStreaming) ? Color.white : new Color(1f, 1f, 1f, 0.2f));
                        }*/
                        mouseHeldDuration += Time.deltaTime;
                        yield return null;
                    }
                    if (mouseHeldDuration < 3f) cheatMode = false;
                    achievementText.text = "";
                    UpdateMedicineText();
                }

                if (clickedButtonName == "toggle_achievement")
                {
                    PrintAchievementBoard();
                    recordButton.GetComponent<Collider2D>().enabled = false;
                    pillButton.GetComponent<Collider2D>().enabled = false;
                    sideviewToggle.GetComponent<Collider2D>().enabled = false;
                    skipTime.GetComponent<Collider2D>().enabled = false;                   
                    deleteSaveText.text = (Settings.SaveEnabled ? "Delete save data" : "Resume old save");
                    switch (breastOverride)
                    {
                        case 0:
                            breastOverrideText.text = "Max breast size: small";
                            break;
                        case 1:
                            breastOverrideText.text = "Max breast size: large";
                            break;
                        case 2:
                            breastOverrideText.text = "Max breast size: huge";
                            break;
                        default:
                            break;
                    }
                    yield return null;
                    //while (clickedButtonName != "toggle_achievement") yield return null;
                    while (!(Input.GetMouseButtonDown(0) && !cursor.GetAllColliderNames(4).Contains("achievementTextBackdrop")))// || clickedButtonName == "always_eat_button" || clickedButtonName == "toggle_tattoo")
                    {
                        yield return null;
                        if (clickedButtonName == "always_eat_button")
                        {
                            alwaysUseEatingAnimation = alwaysEatButton.isActive;
                            SaveOnlySettings();
                        }
                        if (clickedButtonName == "skip_food_button")
                        {
                            skipFoodMinigame = skipFoodButton.isActive;
                            SaveOnlySettings();
                        }
                        if (clickedButtonName == "BG_button")
                        {
                            background.Increment();
                            backgroundIndex = background.index;
                            PrintStats();
                            SaveOnlySettings();
                        }
                        if (clickedButtonName == "breast_override_button")
                        {
                            breastOverride--;
                            if (breastOverride < 0) breastOverride = 2;
                            switch (breastOverride)
                            {
                                case 0:
                                    breastOverrideText.text = "Max breast size: small";
                                    break;
                                case 1:
                                    breastOverrideText.text = "Max breast size: large";
                                    break;
                                case 2:
                                    breastOverrideText.text = "Max breast size: huge";
                                    break;
                            }
                            SetBellySprites(stomachContents + gasContents > intestineContents + wombContents + coomContents, imageIndex);
                            SaveOnlySettings();
                        }
                        if (clickedButtonName == "toggle_tattoo") SaveOnlySettings();
                        if (clickedButtonName == "delete_save_button")
                        {
                            if (Settings.SaveEnabled)
                            {
                                deleteSaveText.text = "Press again to confirm";
                                deleteSaveText.color = new Color(1f, 0.2f, 0.2f, 1f);
                                deleteSaveButton.GetComponent<SpriteRenderer>().color = new Color(1f, 0.2f, 0.2f, 0.2f);
                                clickedButtonName = "";
                                yield return new WaitForSeconds(1f);
                                deleteSaveButton.GetComponent<SpriteRenderer>().color = new Color(1f, 0.2f, 0.2f, 1f);
                                while (!Input.GetMouseButtonDown(0))
                                {
                                    yield return null;
                                }
                                if (clickedButtonName == "delete_save_button")
                                {
                                    WipeSaveData();
                                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                                }
                                else
                                {
                                    deleteSaveText.text = "Delete save data";
                                    deleteSaveText.color = Color.white;
                                    deleteSaveButton.GetComponent<SpriteRenderer>().color = Color.white;
                                }
                            }
                            else
                            {
                                Settings.SaveEnabled = true;
                                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                            }
                        }
                        if (clickedButtonName == "restart_button")
                        {
                            //LoadBlankSaveData();
                            Settings.SaveEnabled = false;
                            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                        }
                    }
                    recordButton.GetComponent<Collider2D>().enabled = !isAsleep && daysUntilNextStream <= 0;
                    pillButton.GetComponent<Collider2D>().enabled = !isAsleep;
                    sideviewToggle.GetComponent<Collider2D>().enabled = !isAsleep;
                    skipTime.GetComponent<Collider2D>().enabled = true;
                    clickedButtonName = "toggle_achievement";
                    //achievementButton.GetComponent<ToggleButton>().ForceState(false);
                }

                /*if (Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.B))
                {
                    berserkMode = !berserkMode;
                    hungerText.text = "Hunger multiplier: " + (berserkMode ? "???" : (hungerModifier + "x"));
                    hungerText.color = (berserkMode ? Color.yellow : Color.white);

                }
                if (Input.GetMouseButtonDown(1))
                {
                    PrintStats();
                    UpdatePreyXray();
                    Debug.Log(Time.deltaTime);
                    if (Input.GetKey(KeyCode.LeftShift) && cursor.transform.position.x > -1 && cursor.transform.position.x < 6.5)
                    {
                        UpdateAchievements((int)((cursor.transform.position.x + 1) * 2));
                    }
                }*/

                if (clickedButtonName == "antiemetic")// && intestineMultiplier < 2f)
                {
                    if (cheatMode)
                    {
                        intestineMultiplier = 8f;
                        trainingModifier = 3f;
                        bankedCalories = Mathf.Max(bankedCalories, 150000);
                        PrintStats();
                        UpdateMedicineText();
                        if (!achievements[7]) UpdateAchievements(7);
                        if (!achievements[12]) UpdateAchievements(12);
                        if (!achievements[14]) UpdateAchievements(14);
                        achievementText.text = "";
                    }
                    else
                    {
                        foodDescription = "Your nausea wears off, and you suddenly feel much hungrier than normal.";
                        isNauseous = false;
                        sawNauseaMessage = false;
                        munchiesConsumed += 2;
                        hungerModifier = 1f + (Mathf.Min(hungerTimer, 10) * 0.2f) + (0.2f * munchiesConsumed);
                        if (!achievements[0] && hungerModifier >= 4f) UpdateAchievements(0);
                        hungerText.text = "Hunger multiplier: " + (berserkMode ? "???" : (hungerModifier + "x"));
                        hungerText.color = (berserkMode ? Color.yellow : Color.white);
                        UpdateOverlayText();
                        //intestineMultiplier += 0.1f;
                        //intestineMultiplier = Mathf.Round(intestineMultiplier * 10) / 10;
                        money -= medicinePrices[0];
                        PrintStats();
                        UpdateMedicineText();
                    }
                }

                if (clickedButtonName == "cervical_plug")// && !usedPlug)
                {
                    if (cheatMode)
                    {
                        for (int i = 0; i < achievements.Length; i++)
                        {
                            if (!achievements[i]) UpdateAchievements(i);
                        }
                        achievementText.text = "";
                    }
                    else
                    {
                        usedViagra = true;
                        coomStorage += 1f;
                        if (coomStorage > 3f) coomStorage = 3f;
                        if (coomStorage >= 2f && !isAsleep && fetusCount == 0)
                        {
                            sexButton.GetComponent<AnimateSprite>().EnableAnimations(true);
                        }
                        else
                        {
                            sexButton.GetComponent<AnimateSprite>().EnableAnimations(false);
                            sexButton.GetComponent<AnimateSprite>().SetAllColors((coomStorage >= 1f && !isAsleep) ? Color.white : new Color(1f, 1f, 1f, 0.2f));
                        }
                        money -= medicinePrices[6];
                        PrintStats();
                        UpdateMedicineText();
                    }
                }

                if (clickedButtonName == "mentos")// && fetusCount < maxFetusCount)
                {
                    if (cheatMode)
                    {
                        wombContents += 0.15f + (0.05f * fetusCount);
                        CapCoomContents();
                        pregnancyDays++;
                        actualDays++;
                        if (pregnancyDays >= 10) chubDays += (int)(100 * chubVolume);
                        if (pregnancyDays == 20)
                        {
                            if (chubDays >= Random.Range(0, 10000)) overdueDays = 3;
                            chubDays = 0;
                        }
                        if (pregnancyDays == 30 && overdueDays > 0)
                        {
                            if (chubDays + 5000 >= Random.Range(0, 10000)) overdueDays++;
                            chubDays = 0;
                        }
                        if (pregnancyDays == 40 && overdueDays > 0)
                        {
                            if (chubDays + 4000 >= Random.Range(0, 10000)) overdueDays++;
                        }
                        timeText.text = (ampmMode ? (ConvertToAMPM(currentTime)) : ((currentTime < 10 ? "0" : "") + currentTime + ":00")) + " | Day " + (fetusCount > 0 ? actualDays : "--");
                        UpdateOverlayText();
                        PrintStats();
                        UpdateMedicineText();
                    }
                    else
                    {
                        pillButton.ForceState(false);
                        cheatMode = false;
                        money -= medicinePrices[7];
                        PrintStats();
                        UpdateMedicineText();
                        yield return StartCoroutine(SodaBloat());
                    }
                }

                if (clickedButtonName == "enzyme")// && stomachContents > 0f && intestineContents < (intestineCapacity * intestineMultiplier))
                {
                    if (cheatMode)
                    {
                        weedStock = (currentTime < 16 ? 7 : 8) - munchiesConsumed;//Mathf.Min(5, 8 - munchiesConsumed);
                        weedButton.SetActive(weedStock > 0);
                        weedStockCounter.SetCounterTo(weedStock);
                        weedStockCounter.SetAltColor(weedStock >= 5);
                        enzymeStock = (achievements[12] ? 40 : 20);
                        foodStock = 60;//Mathf.Max(foodStock, 60 - (int)((intestineContents + stomachContents - 4 * (preyInside) + 0.001f) / 0.4f));
                        sodaStock = 20;
                        foodButton.GetComponent<Collider2D>().enabled = false;
                        foodButton.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.2f);

                        coomStorage = 3f;
                        if (!isAsleep && fetusCount == 0)
                        {
                            sexButton.GetComponent<AnimateSprite>().EnableAnimations(true);
                        }
                        else
                        {
                            sexButton.GetComponent<AnimateSprite>().EnableAnimations(false);
                            sexButton.GetComponent<AnimateSprite>().SetAllColors((coomStorage >= 1f && !isAsleep) ? Color.white : new Color(1f, 1f, 1f, 0.2f));
                        }

                        PrintStats();
                        UpdateMedicineText();
                    }
                    else
                    {
                        enzymeStock--;
                        topHeavyAtStart = stomachContents + gasContents > intestineContents + wombContents + coomContents;
                        /*if (stomachContents >= stomachCapacity * trainingModifier)
                        {
                            hungerTimer = 0;
                            hungerModifier = 1f + (hungerTimer * 0.2f) + (0.2f * munchiesConsumed);
                            hungerText.text = "Hunger multiplier: " + hungerModifier + "x";
                        }*/
                        preyVolume = GetPreyVolume();
                        /*if (stomachContents <= preyVolume)
                        {
                            DamageAllPrey();
                            //PrintStats();
                            //yield return new WaitForSeconds(0.2f);
                        }*/
                        if (stomachContents >= flowRate + preyVolume && (intestineContents + flowRate) <= intestineCapacity * intestineMultiplier)
                        {
                            stomachContents -= flowRate;
                            intestineContents += flowRate;
                            intestineLiquidContents += Mathf.Min(liquidContents, flowRate);
                            activeSodaContents -= Mathf.Min(liquidContents, flowRate);
                            liquidContents -= Mathf.Min(liquidContents, flowRate);
                        }
                        else if (stomachContents >= intestineCapacity * intestineMultiplier - intestineContents && intestineContents < (intestineCapacity * intestineMultiplier) && (intestineContents + flowRate) > intestineCapacity * intestineMultiplier && ((intestineCapacity * intestineMultiplier) - intestineContents) < stomachContents - preyVolume)
                        {
                            intestineLiquidContents += Mathf.Min(liquidContents, (intestineCapacity * intestineMultiplier) - intestineContents);
                            activeSodaContents -= Mathf.Min(liquidContents, (intestineCapacity * intestineMultiplier) - intestineContents);
                            liquidContents -= Mathf.Min(liquidContents, (intestineCapacity * intestineMultiplier) - intestineContents);
                            stomachContents -= (intestineCapacity * intestineMultiplier) - intestineContents;
                            intestineContents = intestineCapacity * intestineMultiplier;
                            flowEnabled = false;
                        }
                        else if (stomachContents < flowRate + preyVolume)
                        {
                            intestineLiquidContents += Mathf.Min(liquidContents, stomachContents - preyVolume);
                            activeSodaContents -= Mathf.Min(liquidContents, stomachContents - preyVolume);
                            liquidContents -= Mathf.Min(liquidContents, stomachContents - preyVolume);
                            intestineContents += stomachContents - preyVolume;
                            stomachContents = preyVolume;
                            if (preyVolume > 0f) flowEnabled = false;
                        }
                        else
                        {
                            //DamageAllPrey();
                            Debug.Log("all prey damaged by enzyme");
                        }
                        if (intestineContents >= intestineCapacity * intestineMultiplier) reachedMaxIntestine = true;

                        if (activeSodaContents < 0) activeSodaContents = 0f;
                        //liquidContents -= flowRate;
                        if (liquidContents < 0f) liquidContents = 0f;

                        DamageAllPrey();
                        money -= medicinePrices[1];
                        PrintStats();
                        if (stomachContents + gasContents <= (intestineContents + wombContents + coomContents) && topHeavyAtStart && imageIndex > 4)
                        {
                            gurglePlayer.PlayCustom(gurgleSound);
                            topHeavyAtStart = false;
                        }
                        UpdateMedicineText();
                        UpdatePreyHealthbars();
                    }
                }

                if (clickedButtonName == "laxative" || Input.GetKeyDown(KeyCode.Delete))
                {
                    if (cheatMode && !Input.GetKeyDown(KeyCode.Delete))
                    {
                        money = 88888888;
                        if (money > 88888888) money = 88888888;
                        moneyText.text = "$" + money;
                        UpdateMedicineText();
                    }
                    else if (!isStreaming)
                    {
                        dailyCalories += Mathf.Round(intestineContents * 1000);
                        if (intestineContents >= intestineCapacity * intestineMultiplier && intestineMultiplier < 8f)
                        {
                            intestineMultiplier += 0.4f;
                            if (intestineMultiplier > 8f) intestineMultiplier = 8f;
                            //if (intestineMultiplier < 8f && stomachContents > stomachCapacity * trainingModifier) intestineMultiplier += 0.1f;
                            intestineMultiplier = Mathf.Round(intestineMultiplier * 10) / 10;
                        }
                        if (!achievements[2] && (int)dailyCalories >= 10000) UpdateAchievements(2);
                        if (!achievements[12] && intestineMultiplier >= 8f) UpdateAchievements(12);
                        intestineContents = 0f;
                        intestineLiquidContents = 0f;
                        disposalTimer = 0;
                        money -= medicinePrices[2];
                        tookLaxative = true;
                        PrintStats();
                        UpdateMedicineText();
                    }
                }

                if (clickedButtonName == "folate")// && wombContents < (pregnancyDays * (0.15f + 0.05f * fetusCount))) //(fetusCount + 3f) * 0.05f * pregnancyDays)
                {
                    if (cheatMode)
                    {
                        if (chubVolume < 6f)
                        {
                            chubVolume += 1f;
                            if (chubVolume >= 6f) chubVolume = 6f;
                        }
                        else
                        {
                            chubVolume = 0f;
                        }
                        PrintStats();
                        UpdateMedicineText();
                    }
                    else if (pregnancyDays > 0 && wombContents < (pregnancyDays * (0.15f + 0.05f * fetusCount)))
                    {
                        wombContents += fetusCount * 0.05f;
                        //wombContents += (fetusCount + 3f) * 0.04f;
                        wombContents = Mathf.Round(wombContents * 10000) / 10000;
                        CapCoomContents();
                        money -= medicinePrices[3];
                        PrintStats();
                        UpdateMedicineText();
                    }
                    else if (fertilityBonus < maxFertilityBonus)
                    {
                        fertilityBonus++;
                        money -= medicinePrices[3];
                        PrintStats();
                        UpdateMedicineText();
                        UpdateMultiplesPreviewText();
                    }
                }

                if (clickedButtonName == "ghrelin")
                {
                    if (cheatMode)
                    {
                        recordButton.GetComponent<Collider2D>().enabled = false;
                        while (preyInside + preyOutside < 5)
                        {
                            preyOutside++;
                            preySpawner.SpawnPrey();
                            yield return new WaitForSeconds(0.25f);
                        }
                        recordButton.GetComponent<Collider2D>().enabled = !isStreaming && !isAsleep && daysUntilNextStream <= 0;
                        UpdatePreyHealthbars();
                        UpdateMedicineText();
                    }
                    else if (hungerTimer < 10)
                    {
                        hungerTimer++;
                        PrintStats();
                        if (hungerTimer > 3 && !gurglePlayer.GetComponent<AudioSource>().isPlaying)
                        {
                            gurglePlayer.PlayCustom(hungrySound, Mathf.Min(hungerTimer, 10) / 20f);
                            holdFaceDuration = hungrySound.length;
                        }
                        if (hungerTimer > 5)
                        {
                            faces.SetCounterTo(5);
                            //overrideFace.enabled = true;
                        }

                        hungerModifier = 1f + (Mathf.Min(hungerTimer, 10) * 0.2f) + (0.2f * munchiesConsumed);
                        UpdateDigestionSounds();
                        UpdatePreyHealthbars();
                        if (!achievements[0] && hungerModifier >= 4f) UpdateAchievements(0);
                        hungerText.text = "Hunger multiplier: " + (berserkMode ? "???" : (hungerModifier + "x"));
                        hungerText.color = (berserkMode ? Color.yellow : Color.white);
                        UpdateOverlayText();
                        money -= medicinePrices[4];
                        UpdateMedicineText();
                    }
                }

                if (clickedButtonName == "caffeine")
                {
                    if (cheatMode)
                    {
                        berserkMode = !berserkMode;
                        if (berserkMode)
                        {
                            hungerTimer = Mathf.Max(hungerTimer, 10);
                            munchiesConsumed = (currentTime < 16 ? 7 : 8) - weedStock;
                            hungerModifier = 1f + (Mathf.Min(hungerTimer, 10) * 0.2f) + (0.2f * munchiesConsumed);
                            UpdatePreyHealthbars();
                        }
                        hungerText.text = "Hunger multiplier: " + (berserkMode ? "???" : (hungerModifier + "x"));
                        hungerText.color = (berserkMode ? Color.yellow : Color.white);
                        UpdateOverlayText();
                        UpdateMedicineText();
                    }
                    else if (!tookCaffeine)
                    {
                        tookCaffeine = true;
                        if (currentTime == 23 && !isStreaming) skipTime.SetCounterTo(0);
                        money -= medicinePrices[5];
                        UpdateMedicineText();
                    }
                }

                if ((babiesKicking || preyInside > 0) && kickTimer <= 0f && !isPlayingJiggleAnim)
                {
                    mouthSprite.enabled = false;
                    if (lactationHours > 0 && Mathf.Min(breastOverride, breastIndex) > 0 && nakedMode) StartCoroutine(CreateMilkStream(1 + Random.Range(0, (bankedCalories - 50000) / 15000), 0.05f, 0f));
                    float multiplier = Random.Range(1f / (2 * preyInside + (babiesKicking ? Mathf.Max(1, fetusCount) : 1)), 1f);
                    StartCoroutine(BellyJiggle(false, multiplier));//Random.Range(1f / (2 * preyInside + fetusCount + 1), 1f)));
                    if (preyInside == 0)
                    {
                        if (!stuffedMoansPlayer.GetComponent<AudioSource>().isPlaying) faces.SetCounterTo(gasContents > 0f ? 10 : 11);
                        kickTimer = Random.Range(2.5f, 5f);
                    }
                    else
                    {
                        if (!stuffedMoansPlayer.GetComponent<AudioSource>().isPlaying)
                        {
                            faces.SetCounterTo(stomachContents + intestineContents + gasContents < 9 ? 20 : 19);
                            holdFaceDuration = (0.4f * (1 + multiplier)) * (1 + ((float)imageIndex / 20));
                        }
                        kickTimer = Random.Range(320f / (160f + GetTotalPreyHealth()), 1440f / (160f + GetTotalPreyHealth()));
                    }
                    if (multiplier < 0.25f) kickTimer = holdFaceDuration;
                }
                if ((babiesKicking || preyInside > 0) && kickTimer > 0f && !doingSpecialMessage) kickTimer -= Time.deltaTime;
                if (hiccupDelay > 0f) hiccupDelay -= Time.deltaTime;
                yield return null;
            }
            if (weedStock > 5) weedStock = 5;
            cheatMode = false;
            UpdateMedicineText();
            if (mouthSprite.enabled)
            {
                yield return new WaitForSeconds(holdFaceDuration);
                mouthSprite.enabled = false;
            }
            skipTime.SetCounterTo(currentTime == (tookCaffeine ? 2 : 23) ? 2 : 0);
            if (!isAsleep) achievementText.text = "";
            //playingDigestionSounds = false;
            //hungryDigestionSounds.Mute(true);
            bool canceledStream = false;
            if (isStreaming)
            {
                //sodaMode = false;
                canSwallowFinalPrey = false;
                UpdatePreyHealthbars();
                //foodButton.GetComponent<DigitCounter>().SetCounterTo(2);
                //streamFoodIcon.GetComponent<DigitCounter>().SetCounterTo(0);
                faces.SetCounterTo(BellyToFaceIndex(false));
                //playingDigestionSounds = false;
                //streamDigestionSounds.Mute(true);
                for (int i = 0; i < plates.Length; i++)
                {
                    plates[i].SetActive(false);
                }
                for (int i = 0; i < sentMessages.Length; i++)
                {
                    sentMessages[i] = false;
                }
                money += streamEarnings;
                cumulativeEarnings += streamEarnings;
                if (streamEarnings == 0 && !interactedWithChat) canceledStream = true;
                foodButton.SetActive(true);
                if (!achievements[9] && cumulativeEarnings >= 10000) UpdateAchievements(9);
                if (money > 88888888) money = 88888888;
                moneyText.text = "$" + money;
                StartCoroutine(musicPlayer.ChangeTrackTo(1, 1.5f));
                if (!canceledStream) daysUntilNextStream = achievements[9] ? 1 : 2;
            }
            recordButton.ForceState(false);
            isStreaming = false;            
            recordButton.GetComponent<Collider2D>().enabled = false;
            pillButton.ForceState(false);
            achievementButton.GetComponent<Collider2D>().enabled = false;
            pillButton.GetComponent<Collider2D>().enabled = false;

            foodDescription = "";
            foodText.text = foodDescription;

            //end of hour
            /*if (gasContents > 0f && currentTime == (tookCaffeine ? 2 : 23))
            {
                faces.SetCounterTo(10);
                holdFaceDuration = 0.9f;
                StartCoroutine(plapsPlayer.PlayCustomWaitFor(burpSounds[gasContents > 0.5f ? 1 : 0], stuffedMoansPlayer.GetComponent<AudioSource>()));
                StartCoroutine(ChangeFaceDuringClip(stuffedMoansPlayer, burpSounds[gasContents > 0.5f ? 1 : 0].length + 0.1f, 0.08f));
                gasContents = 0f;
                PrintStats();
            }*/

            topHeavyAtStart = stomachContents + gasContents > intestineContents + wombContents + coomContents;

            if (!ateThisTurn && (hungerModifier - 0.2f * munchiesConsumed) <= 1f) foodDescription = "";
            if (stomachContents + gasContents >= adjustedStomachCapacity && !isAsleep && (hungerModifier - 0.2f * munchiesConsumed) > 1.01f)
            {
                foodDescription = "The adrenaline from your feeding frenzy wears off, and the intense sensation of fullness hits you all at once.";
            }
            else if (canceledStream)
            {
                foodDescription = "You quickly shut off your stream before anyone notices that you were live.";
            }
            else if (isNauseous && currentTime == 11)
            {
                if (sawNauseaMessage) foodDescription = "Your nausea wears off and you feel like you can eat again.";
                isNauseous = false;
                sawNauseaMessage = false;
            }
            else 
            {
                foodDescription = "";
            }

            if (Time.time - lastHourTransition > 0.6f && foodDescription == "" && fetusCount > 0 && pregnancyDays >= 20 && Random.Range(0, 55 - pregnancyDays) == 1)
            {
                string babyDescriptor = "";
                string preyDescriptor = "";
                switch (fetusCount)
                {
                    case 1:
                        babyDescriptor = "your baby";
                        break;
                    case 2:
                        babyDescriptor = "your twins";
                        break;
                    case 3:
                        babyDescriptor = "your triplets";
                        break;
                    case 4:
                        babyDescriptor = "your quadruplets";
                        break;
                    case 5:
                        babyDescriptor = "your quintuplets";
                        break;
                    default:
                        babyDescriptor = "a lot of babies";
                        break;
                }
                switch (preyInside)
                {
                    case 0:
                        preyDescriptor = "";
                        break;
                    case 1:
                        preyDescriptor = " and the prey that you swallowed";
                        break;
                    case 2:
                        preyDescriptor = " and both of the prey that you swallowed";
                        break;
                    case 3:
                    case 4:
                        preyDescriptor = " and all of the prey that you swallowed";
                        break;
                    default:
                        preyDescriptor = " and more prey than you're supposed to have";
                        break;
                }
                if (stomachContents + intestineContents > 2.5f)
                {
                    foodDescription = "You feel " + babyDescriptor + preyDescriptor + " squirming in protest within your cramped, overstuffed tummy.";
                }
                else
                {
                    foodDescription = "You feel " + babyDescriptor + preyDescriptor + " shifting slightly inside your tummy.";
                }
                if (!achievements[5]) UpdateAchievements(5);
                if (preyInside > 0)
                {
                    foodDescription += " ";
                }
                foodText.text = foodDescription;
                if (lactationHours > 0 && Mathf.Min(breastOverride, breastIndex) > 0 && nakedMode) StartCoroutine(CreateMilkStream(1 + Random.Range(0, (bankedCalories - 50000) / 15000), 0.05f, 0f));
                if (preyInside == 0)
                {
                    yield return StartCoroutine(BellyJiggle(false));
                }
                else
                {
                    if (!isAsleep)
                    {
                        faces.SetCounterTo(9);
                        stuffedMoansPlayer.PlayRandom();
                    }
                    if (stomachContents + intestineContents > 10f) { gurglePlayer.PlayRandom(); } else { gurglePlayer.PlayCustom(gurgleSound); }
                    yield return StartCoroutine(BellyJiggle(false, 0.3f));
                    yield return StartCoroutine(BellyJiggle(false, 0.2f));
                    yield return new WaitForSeconds(0.2f);
                    yield return StartCoroutine(BellyJiggle(false, 0.3f));
                    faces.SetCounterTo(isAsleep ? 16 : 19);
                    yield return StartCoroutine(BellyJiggle(false, 0.2f));
                    yield return StartCoroutine(BellyJiggle(false, 0.8f));
                    yield return new WaitForSeconds(0.4f);
                    faces.SetCounterTo(BellyToFaceIndex(false));
                }
            }
            else if (Time.time - lastHourTransition > 0.6f && foodDescription == "" && Random.Range(0, 320) < GetTotalPreyHealth())
            {
                foodDescription = "You feel your prey struggling" + (preyHealth[0] > 20 ? "" : " weakly") + " inside your tummy.";
                foodText.text = foodDescription;
                if (lactationHours > 0 && Mathf.Min(breastOverride, breastIndex) > 0 && nakedMode) StartCoroutine(CreateMilkStream(1 + Random.Range(0, (bankedCalories - 50000) / 15000), 0.05f, 0f));
                yield return StartCoroutine(BellyJiggle(false));
            }

            if (activeSodaContents >= 0.1f)// && stomachContents + gasContents < 24f)
            {
                gasContents += Mathf.Max(0.1f, (int)(activeSodaContents / 0.4f) * 0.1f);
                activeSodaContents -= Mathf.Max(0.1f, (int)(activeSodaContents / 0.4f) * 0.1f);
                if (activeSodaContents < 0f) activeSodaContents = 0f;
            }
            if (stomachContents > 0)
            {
                preyVolume = GetPreyVolume();
                if (ateThisTurn)
                {
                    flowEnabled = false;
                    digestionTimer = achievements[2] ? 1 : 2; //upgrade to 1
                }
                else if (stomachContents <= preyVolume)
                {
                    flowEnabled = false;
                }
                else {
                    if (digestionTimer > 0) digestionTimer--;
                    if (digestionTimer == 0 && intestineContents < (intestineCapacity * intestineMultiplier)) flowEnabled = true;

                }
                hungerTimer = 0;
                /*if (stomachContents >= stomachCapacity * trainingModifier) */hungerModifier = 1f + (0.2f * munchiesConsumed);
            }
            else
            {
                stomachContents = 0f;
                if (intestineContents <= 0f && !isAsleep) hungerTimer++;

                /*if (hungerTimer > 3 && !gurglePlayer.GetComponent<AudioSource>().isPlaying)
                {
                    gurglePlayer.PlayCustom(hungrySound, hungerTimer / 20f);
                    holdFaceDuration = hungrySound.length;
                }*/
                if (!isAsleep)
                {
                    if (hungerTimer > 3)
                    {
                        faces.SetCounterTo(6);
                        holdFaceDuration = 3f;
                    }
                    if (hungerTimer > 5) faces.SetCounterTo(5);
                }        
                hungerModifier = 1f + (Mathf.Min(hungerTimer, 10) * 0.2f) + (0.2f * munchiesConsumed);
                if (!achievements[0] && hungerModifier >= 4f) UpdateAchievements(0);
                flowEnabled = false;
                //foodDescription = "";
            }
            foodText.text = foodDescription;

            if (coomContents > 0f)
            {
                coomContents -= 0.1f;
                if (coomContents < 0f) coomContents = 0f;
            }
            CapCoomContents();
            if (coomStorage < 3f)
            {
                coomStorage += (usedViagra ? 0.25f : 0.05f);
                if (coomStorage > 3f) coomStorage = 3f;
            }

            preyVolume = GetPreyVolume();
            //if (stomachContents > 0f && stomachContents <= preyVolume) DamageAllPrey();
            DamageAllPrey();

            if (flowEnabled)
            {
                if (stomachContents >= flowRate + preyVolume && (intestineContents + flowRate) <= intestineCapacity * intestineMultiplier)
                {
                    stomachContents -= flowRate;
                    intestineContents += flowRate;
                    intestineLiquidContents += Mathf.Min(liquidContents, flowRate);
                    activeSodaContents -= Mathf.Min(liquidContents, flowRate);
                    liquidContents -= Mathf.Min(liquidContents, flowRate);
                }
                else if (stomachContents >= intestineCapacity * intestineMultiplier - intestineContents && intestineContents < (intestineCapacity * intestineMultiplier) && (intestineContents + flowRate) > intestineCapacity * intestineMultiplier && ((intestineCapacity * intestineMultiplier) - intestineContents) < stomachContents - preyVolume)
                {
                    intestineLiquidContents += Mathf.Min(liquidContents, (intestineCapacity * intestineMultiplier) - intestineContents);
                    activeSodaContents -= Mathf.Min(liquidContents, (intestineCapacity * intestineMultiplier) - intestineContents);
                    liquidContents -= Mathf.Min(liquidContents, (intestineCapacity * intestineMultiplier) - intestineContents);
                    stomachContents -= (intestineCapacity * intestineMultiplier) - intestineContents;
                    intestineContents = intestineCapacity * intestineMultiplier;
                    flowEnabled = false;
                }
                else if (stomachContents < flowRate + preyVolume)
                {
                    intestineLiquidContents += Mathf.Min(liquidContents, stomachContents - preyVolume);
                    activeSodaContents -= Mathf.Min(liquidContents, stomachContents - preyVolume);
                    liquidContents -= Mathf.Min(liquidContents, stomachContents - preyVolume);
                    intestineContents += stomachContents - preyVolume;
                    stomachContents = preyVolume;
                    if (preyVolume > 0f) flowEnabled = false;
                }
                else
                {
                    Debug.Log("this should only happen if both stomach and intestines are stuffed, congratulations");
                    flowEnabled = false;
                }

                if (activeSodaContents < 0) activeSodaContents = 0f;
                //liquidContents -= flowRate;
                if (liquidContents < 0f) liquidContents = 0f;
            }
            if (intestineContents >= intestineCapacity * intestineMultiplier)
            {
                flowEnabled = false;
                reachedMaxIntestine = true;
            }

            if (intestineContents > 0)
            {
                if (!flowEnabled)
                {
                    disposalTimer++;
                }
                if ((currentTime == 23 || (currentTime == 2 && tookCaffeine)) && stomachContents == 0f && disposalTimer > 0)
                {
                    disposalTimer = disposalReq + 1;
                }
                if (disposalTimer > disposalReq && (!isAsleep || sleepCountdown == 1))
                {
                    dailyCalories += Mathf.Round(intestineContents * 1000);
                    if (intestineContents >= intestineCapacity * intestineMultiplier && intestineMultiplier < 8f)
                    {
                        intestineMultiplier += 0.4f;
                        if (intestineCapacity > 8f) intestineMultiplier = 8f;
                        //if (intestineMultiplier < 8f && stomachContents > stomachCapacity * trainingModifier) intestineMultiplier += 0.1f;
                        intestineMultiplier = Mathf.Round(intestineMultiplier * 10) / 10;
                    }
                    if (!achievements[2] && (int)dailyCalories >= 10000) UpdateAchievements(2);
                    if (!achievements[12] && intestineMultiplier >= 8f) UpdateAchievements(12);
                    intestineContents = 0f;
                    intestineLiquidContents = 0f;
                    disposalTimer = 0;
                }
            }
            currentTime++;
            if (currentTime % 4 == 0 && sodaStock < 20) sodaStock++;
            skipTime.SetCounterTo(currentTime == (tookCaffeine ? 2 : 23) ? 2 : 0);
            if (sleepCountdown > 0) sleepCountdown--;
            if (currentTime > 23)
            {
                currentTime = 0;
                if (fetusCount > 0) actualDays++;
            }
            if (currentTime == 0 + (tookCaffeine ? 3 : 0))
            { 
                sleepCountdown = 8 - (tookCaffeine ? 3 : 0);
                holdFaceDuration = 0f;
                isAsleep = true;
                if (!achievements[1] && eligibleForNoLunchBreak) UpdateAchievements(1);
            }

            foodButton.GetComponent<Collider2D>().enabled = (foodMinigameAvailable && foodStock < 60 && !isAsleep);
            foodButton.GetComponent<SpriteRenderer>().color = ((foodMinigameAvailable && foodStock < 60 && !isAsleep) ? Color.white : new Color(1f, 1f, 1f, 0.2f));
            //sexButton.GetComponent<Collider2D>().enabled = (coomStorage >= 1f && !isAsleep);          
            if (coomStorage >= 2f && !isAsleep && fetusCount == 0)
            {
                sexButton.GetComponent<AnimateSprite>().EnableAnimations(true);
            }
            else
            {
                sexButton.GetComponent<AnimateSprite>().EnableAnimations(false);
                sexButton.GetComponent<AnimateSprite>().SetAllColors((coomStorage >= 1f && !isAsleep) ? Color.white : new Color(1f, 1f, 1f, 0.2f));
            }

            timeText.text = (ampmMode ? (ConvertToAMPM(currentTime)) : ((currentTime < 10 ? "0" : "") + currentTime + ":00")) + " | Day " + (fetusCount > 0 ? actualDays : "--");
            hungerText.text = "Hunger multiplier: " + hungerModifier + "x";
            hungerText.color = Color.white;
            UpdateOverlayText();


            if (currentTime == 16 && achievements[0] && weedStock < 5) weedStock++;

            if (currentTime == 4)
            {
                munchiesConsumed = 0;
                enzymeStock = (achievements[12] ? 40 : 20);
                maintainEmptyBellyMessage = false;
                tookLaxative = false;
                tookCaffeine = false;
                if (weedStock < 5)
                {
                    weedStock++;
                    weedButton.SetActive(weedStock > 0);
                    weedStockCounter.SetCounterTo(weedStock);
                    weedStockCounter.SetAltColor(weedStock >= 5);
                    //if (achievements[0] && weedStock < 5) weedStock++;
                }
                if (fetusCount > 0) pregnancyDays++;
                if (pregnancyDays > 4 && pregnancyDays < (15 + fetusCount) && Random.Range(0, 100) < (20 + 5 * fetusCount)) isNauseous = true;
                if (daysUntilNextStream > 0) daysUntilNextStream--;
                //Debug.Log(pregnancyDays);
                if (fetusCount > 0)
                {
                    //if (dailyCalories >= 20000 && overdueDays < 5) overdueDays++;
                    if (pregnancyDays >= 10) chubDays += (int)(100 * chubVolume);
                    if (pregnancyDays == 20)
                    {
                        if (chubDays >= Random.Range(0, 10000)) overdueDays = 3;
                        chubDays = 0;
                    }
                    if (pregnancyDays == 30 && overdueDays > 0)
                    {
                        if (chubDays + 5000 >= Random.Range(0, 10000)) overdueDays++;
                        chubDays = 0;
                    }
                    if (pregnancyDays == 40 && overdueDays > 0)
                    {
                        if (chubDays + 4000 >= Random.Range(0, 10000)) overdueDays++;
                    }

                    if (pregnancyDays <= 40 + overdueDays)
                    {
                        if (dailyCalories >= GetCalorieRequirement())
                        {
                            wombContents += 0.15f + (0.05f * fetusCount);
                        }
                        else
                        {
                            if (GetCalorieRequirement() - dailyCalories <= chubVolume * 10000)
                            {
                                wombContents += 0.15f + (0.05f * fetusCount);
                            }
                            else
                            {
                                wombContents += 0.15f;
                            }
                            chubVolume -= (GetCalorieRequirement() - dailyCalories) / 10000;
                            chubVolume = Mathf.Clamp(chubVolume, 0f, 6f);
                        }
                        //wombContents += 0.15f + ((dailyCalories >= GetCalorieRequirement()) ? (0.05f * fetusCount) : 0f);
                        //Debug.Log(dailyCalories);
                        if (!ateNormalFood && dailyCalories >= GetCalorieRequirement())
                        {
                            daysEatingPreyOnly++;
                            if (!achievements[13] && daysEatingPreyOnly == 3) UpdateAchievements(13);
                        }
                        else
                        {
                            daysEatingPreyOnly = 0;
                        }
                        CapCoomContents();
                    }
                    else
                    {
                        StartCoroutine(musicPlayer.GraduallyMute(2f));
                        stomachCapacityBar.localScale = new Vector3(stomachCapacity * trainingModifier * barRatio, stomachCapacityBar.localScale.y, 1);
                        intestineCapacityBar.localScale = new Vector3(intestineCapacity * intestineMultiplier * barRatio, intestineCapacityBar.localScale.y, 1);
                        yield return StartCoroutine(AnimateBirth());
                        musicPlayer.GetComponent<AudioSource>().time = 0f;
                        StartCoroutine(musicPlayer.GraduallyUnmute(2f));
                        wombContents = 0;
                        pregnancyDays = 0;
                        lactationHours = 48;
                        overdueDays = 0;
                        actualDays = 0;
                        chubDays = 0;
                        lastSeenEmptyBelly = 0;
                        coomulativeTotal = 0f;
                        wombCapacityBar.localScale = new Vector3((6f + 2 * fetusCount) * barRatio, wombCapacityBar.localScale.y, 1);
                    }
                    fertilityBonus = 0;
                }
                else if (coomulativeTotal > 0f)
                {
                    for (int i = 0; i < (int)(Mathf.Min(coomulativeTotal + 1, 3)); i++)
                    {
                        if (Random.Range(0, 100) < 40 + (int)(Mathf.Min(coomulativeTotal, 3) * 20)) fetusCount++;
                    }
                    for (int i = 0; i < fertilityBonus; i++)
                    {
                        if (Random.Range(0, 100) < 25 + 5 * fertilityBonus + (int)(Mathf.Min(coomulativeTotal, 5) * 10)) fetusCount++;
                    }
                    coomulativeTotal = 0f;
                    fertilityBonus = 0;

                    UpdateMultiplesPreviewText();
                    PrintStats();
                    if (fetusCount > 0)
                    {
                        if (Random.Range(0, 10) == 0) overdueDays = 3;

                        pregnancyPreview.enabled = true;
                        toggleButtons[4].ForceState(true);
                        toggleButtons[3].ForceState(false);
                        xRayWomb.localPosition = xRayStartPosition;
                        //coomWomb.localPosition = xRayWomb.localPosition;
                        xRayWomb.localScale = new Vector3(Mathf.Max(0.2f, 0.05f + (6 + 2 * Mathf.Min(8, fetusCount)) * 0.05f), Mathf.Max(0.2f, 0.05f + (6 + 2 * Mathf.Min(8, fetusCount)) * 0.05f), 1f);
                        //coomWomb.localScale = new Vector3(Mathf.Max(0.2f, 0.05f + (6 + 2 * fetusCount + coomContents) * 0.05f), Mathf.Max(0.2f, 0.05f + (6 + 2 * fetusCount + coomContents) * 0.05f), 1f);
                        foreach (SpriteRenderer spr in coomWombSprite.GetComponentsInChildren<SpriteRenderer>())
                        {
                            spr.enabled = false;
                        }
                        wombSprites.SetCounterTo(censorXRay ? 0 : Mathf.Min(8, fetusCount));
                        Color wombColor = wombSprites.GetComponent<SpriteRenderer>().color;
                        //wombSprites.GetComponent<SpriteRenderer>().color = new Color(wombColor.r, wombColor.g, wombColor.b, 0.6f);// Mathf.Clamp(-0.75f + 0.075f * pregnancyDays, 0f, 0.75f));
                        if (nakedMode)
                        {
                            pregnancyPreview.sprite = nudeSpritesBtm[6 + 2 * Mathf.Min(8, fetusCount) + (Mathf.Min(breastOverride, breastIndex) * 28)];
                        }
                        else if (backgroundIndex == 0)
                        {
                            pregnancyPreview.sprite = characterSpritesBtm[6 + 2 * Mathf.Min(8, fetusCount) + (Mathf.Min(breastOverride, breastIndex) * 28)];
                        }
                        else
                        {
                            pregnancyPreview.sprite = altSpritesBtm[6 + 2 * Mathf.Min(8, fetusCount) + (Mathf.Min(breastOverride, breastIndex) * 28)];
                        }
                        Color previewColor;
                        Color xRayColor;
                        wombSprites.transform.GetChild(0).gameObject.SetActive(false);
                        float startingTime = Time.time;
                        timeText.text = (ampmMode ? (ConvertToAMPM(currentTime)) : ((currentTime < 10 ? "0" : "") + currentTime + ":00")) + " | Day " + (fetusCount > 0 ? actualDays : "--");
                        UpdateOverlayText();
                        foodText.text = "You feel a warm sensation spreading deep inside your body.";
                        bellyText.text = "(click anywhere to continue)";
                        while (!Input.GetMouseButtonDown(0))
                        {
                            previewColor = Color.Lerp(new Color(pregnancyPreview.color.r, pregnancyPreview.color.g, pregnancyPreview.color.b, 0f), new Color(pregnancyPreview.color.r, pregnancyPreview.color.g, pregnancyPreview.color.b, 0.4f), Mathf.PingPong(Time.time - startingTime, 1f));
                            pregnancyPreview.color = previewColor;
                            xRayColor = Color.Lerp(new Color(wombColor.r, wombColor.g, wombColor.b, 0f), new Color(wombColor.r, wombColor.g, wombColor.b, 0.3f), Mathf.PingPong(Time.time - startingTime, 1f));
                            wombSprites.GetComponent<SpriteRenderer>().color = xRayColor;
                            yield return null;
                        }
                        wombSprites.transform.GetChild(0).gameObject.SetActive(true);
                        pregnancyPreview.enabled = false;
                        toggleButtons[4].ForceState(toggledStates[4]);
                        toggleButtons[3].ForceState(toggledStates[3]);
                        PrintStats();
                    }
                }
                //if (dailyCalories >= 2000 + fetusCount * 800) wombContents += fetusCount * 0.025f;
                //Mathf.Clamp(wombContents, 0f, fetusCount * pregnancyDays * 0.05f);
                if (!reachedMaxIntestine && intestineMultiplier > 6f)
                {
                    intestineMultiplier -= 0.4f;
                    if (intestineMultiplier < 6f) intestineMultiplier = 6f;
                    intestineMultiplier = Mathf.Round(intestineMultiplier * 10) / 10;
                }
                reachedMaxIntestine = false;

                if (fetusCount > 0) bankedCalories += (int)dailyCalories - GetCalorieRequirement();
                chubVolume += (dailyCalories - GetCalorieRequirement() - 2000) / 100000;
                chubVolume = Mathf.Clamp(chubVolume, 0f, 6f);
                //bankedCalories -= fetusCount > 0 ? (600 - (pregnancyDays >= 20 ? (fetusCount * 300) : 0)) : 10000;
                //bankedCalories = Mathf.Clamp(bankedCalories, 0, 50000 + fetusCount * 10000);
                //Debug.Log("banked calories: " + bankedCalories);
                dailyCalories = 0;
            }
            bankedCalories -= fetusCount > 0 ? (20 - (pregnancyDays >= 20 ? (fetusCount * 10) : 0)) : (lactationHours > 0 ? 0 : 400);
            bankedCalories = Mathf.Clamp(bankedCalories, 0, 150000);
            if (lactationHours > 0) lactationHours--;

            if (isAsleep && sleepCountdown == 0)
            {
                isAsleep = false;
                if (!achievements[6] && stomachContents > stomachCapacity * trainingModifier) UpdateAchievements(6);
                if (!isNauseous && pregnancyDays > 3)
                {
                    if (Random.Range(0, 100) < (30 + 3 * fetusCount))
                    {
                        munchiesConsumed++;
                        if (Random.Range(0, 100) < (30 + 3 * fetusCount))
                        {
                            munchiesConsumed++;
                            foodDescription = "You wake up with intense cravings for food.\n\n";
                        }
                        else
                        {
                            foodDescription = "You wake up with heightened cravings for food.\n\n";
                        }
                        if (hungerModifier < 1f + (Mathf.Min(hungerTimer, 10) * 0.2f) + (0.2f * munchiesConsumed)) hungerModifier = 1f + (Mathf.Min(hungerTimer, 10) * 0.2f) + (0.2f * munchiesConsumed);
                    }
                }
                if (pregnancyDays == 41)
                {
                    foodDescription += "Your pregnancy has become overdue, and it seems like your " + (fetusCount == 1 ? "baby" : "babies") + " will grow for a few more days.";
                }
            }
            achievementButton.GetComponent<Collider2D>().enabled = !isAsleep;
            if (holdFaceDuration <= 0f && isAsleep)
            {
                //overrideFace.enabled = isAsleep;
                faces.SetCounterTo(0);
            }
            if (achievements[8] && foodStock < 30)
            {
                foodStock++;
            }
            if (stomachContents + gasContents <= (intestineContents + wombContents + coomContents) && topHeavyAtStart && imageIndex > 4) gurglePlayer.PlayCustom(gurgleSound);
            PrintStats();

            if (actualDays == 40 && currentTime == 23 && !achievements[11]) UpdateAchievements(11);

            if (isAsleep)
            {
                yield return new WaitForSeconds((Input.GetMouseButton(0) && cursor.GetColliderName(5) == "skip_time_button" && sleepCountdown < 8 - (tookCaffeine ? 3 : 0)) ? 0.15f : 1f);
            }
            else
            {
                yield return null;
            }
        }
    }

    void PrintStats()
    {
        int startingIndex = imageIndex;
        int startingTrueIndex = trueImageIndex;
        if (bankedCalories >= 100000)
        {
            breastIndex = 2;
        }
        else if (bankedCalories >= 50000)
        {
            breastIndex = 1;
            if (!achievements[14]) UpdateAchievements(14);
        }
        else
        {
            breastIndex = 0;
        }
        string bellyDescription = "You feel like a variable hasn't been assigned.";
        float totalBellyContents = stomachContents + intestineContents + wombContents + coomContents;
        float digestiveContents = Mathf.Round((stomachContents + intestineContents) * 1000) / 1000;
        switch (Mathf.Floor(digestiveContents))
        {
            case 0:
                if (digestiveContents > 0f)
                {
                    bellyDescription = "You feel like you can eat more.";
                }
                else
                {
                    bellyDescription = "Your belly is empty";
                    switch (hungerTimer)
                    {
                        case 0:
                        case 1:
                            //bellyDescription += "";
                            break;
                        case 2:
                        case 3:
                            bellyDescription += ", and you feel a bit hungry";
                            break;
                        case 4:
                        case 5:
                            bellyDescription += " and starting to growl loudly";
                            break;
                        case 6:
                        case 7:
                            bellyDescription += ", and feels like it could fit a meal for two and still have plenty of room left.";
                            break;
                        case 8:
                        case 9:
                        case 10:
                            bellyDescription += " and practically screaming to be crammed with as much food as it can possibly fit, and a few plates more for good measure.";
                            break;
                        default:
                            bellyDescription += " and practically screaming to be crammed with as much food as it can possibly fit, and a few plates more for good measure.";
                            break;
                    }
                }
                break;
            case 1:
                bellyDescription = "You feel satisfied.";
                break;
            case 2:
            case 3:
                bellyDescription = "You feel comfortably full.";
                break;
            case 4:
                bellyDescription = "You feel overwhelmingly full.";
                break;
            case 5:
                bellyDescription = "Your belly is so enormously stuffed that you can barely stand upright.";
                break;
            case 6:
            case 7:
                bellyDescription = "You can feel your immensely stuffed belly stretching to accomodate the tremendous amount of " + ((liquidContents + intestineLiquidContents) / (stomachContents + intestineContents) > 0.8f ? "liquid" : "food") + " packed inside of it.";
                break;
            case 8:
            case 9:
                bellyDescription = "Your hugely swollen belly is so thoroughly stuffed that it feels like a boulder. " + (imageIndex < 13 ? "Your arms can barely reach your belly button." : (imageIndex > 21 ? "Your arms can't even reach halfway to your belly button." : "Your arms can no longer reach your belly button."));
                break;
            case 10:
            case 11:
                bellyDescription = "The equivalent of an entire family-sized holiday feast now sits inside your massively engorged belly. You are so full that it is getting difficult to breathe.";
                break;
            case 12:
            case 13:
                bellyDescription = "The incredible amount of " + ((liquidContents + intestineLiquidContents) / (stomachContents + intestineContents) > 0.8f ? "liquid" : "food") + " in your belly " + (wombContents <= 8f ? "has expanded it beyond the size of a full-term pregnancy." : "feels as heavy as the weight of the " + IntToNumberofBabies(fetusCount) + " resting inside your distended womb.") + " The overwhelming sensation of fullness threatens to shut down your brain.";
                break;
            case 14:
            case 15:
            case 16:
                bellyDescription = "The signals of immense fullness from your ridiculously huge belly are laced with streaks of pain as you approach the physical limit of how much food you can cram into yourself.";
                break;
            case 17:
            case 18:
            case 19:
                bellyDescription = "Your gigantic belly has gone far beyond the limit of what the human body is meant to withstand. You feel your consciousness slipping away as your brain is bombarded with intense sensations of orgasmic pleasure and pain from your tightly stretched skin, abdominal muscles, and overstuffed guts.";
                break;
            case 20:
            case 21:
            case 22:
            case 23:
                bellyDescription = "Every inch of your digestive tract is stretched like a balloon, and your massively overstuffed belly contains what feels like an entire ocean of " + ((liquidContents + intestineLiquidContents) / (stomachContents + intestineContents) > 0.8f ? "liquid" : "food") + ". Even burping has become difficult, as most of the space in your enormously distended abdomen relieved by previous burps has already been " + (liquidContents / stomachContents > 0.8f ? "filled with even more soda" : "crammed with even more food") + ". By volume, you are almost more food than girl at this point and you feel like you might burst if you force down one more bite.";
                if (!achievements[3]) UpdateAchievements(3);
                break;
            default:
                bellyDescription = "What you've done is insane and you know it. Having pushed well past what should have been your absolute physical limit, your mind goes blank with pleasure as your gigantic belly desperately churns away at the " + (preyInside >= 4 ? "mass of squirming prey" : "sheer volume of food") + " within it. Even before that last act of overindulgence, your belly was already engorged several times beyond its capacity... and now, the absurd amount of food inside your belly, densely compacted by the immense pressure, has stretched it to such an indescribably enormous size that it could just as easily fit an entire adult person inside.";
                if (!achievements[3]) UpdateAchievements(3);
                break;

        }
        int volumeInt = (int)Mathf.Floor(totalBellyContents + gasContents + chubVolume + 0.001f);
        if (volumeInt <= 22)
        {
            imageIndex = (int)Mathf.Min(characterSpritesBtm.Length / 3 - 1, volumeInt);
        }
        else
        {
            imageIndex = (int)Mathf.Min(characterSpritesBtm.Length / 3 - 1, 22 + (volumeInt - 22) / 2);
        }
        trueImageIndex = volumeInt;
        if (trueImageIndex > startingTrueIndex && imageIndex >= 8 && !stretchPlayer.GetComponent<AudioSource>().isPlaying)
        {
            
            stretchPlayer.volumeMultiplier = imageIndex / 50f;
            stretchPlayer.PlayRandomSelf();
        }

        Vector3 leftOffset = Vector3.zero;
        Vector3 rightOffset = Vector3.zero;

        if (Mathf.Min(breastOverride, breastIndex) == 1)
        {
            switch (imageIndex)
            {
                case 22:
                    leftOffset = new Vector3(0.011f, 0.029f, 0f);
                    rightOffset = new Vector3(0f, 0.033f, 0f);
                    break;
                case 23:
                    leftOffset = new Vector3(0.015f, 0.058f, 0f);
                    rightOffset = new Vector3(0.011f, 0.055f, 0f);
                    break;
                case 24:
                    leftOffset = new Vector3(0.033f, 0.131f, 0f);
                    rightOffset = new Vector3(0.04f, 0.128f, 0f);
                    break;
                case 25:
                    leftOffset = new Vector3(0.037f, 0.172f, 0f);
                    rightOffset = new Vector3(0.072f, 0.178f, 0f);
                    break;
                case 26:
                    leftOffset = new Vector3(0.042f, 0.205f, 0f);
                    rightOffset = new Vector3(0.096f, 0.206f, 0f);
                    break;
                case 27:
                    leftOffset = new Vector3(0.028f, 0.224f, 0f);
                    rightOffset = new Vector3(0.139f, 0.23f, 0f);
                    break;
                default:
                    break;
            }
        }
        else if (Mathf.Min(breastOverride, breastIndex) == 2)
        {
            switch (imageIndex)
            {
                case 11:
                    leftOffset = new Vector3(-0.355f, -0.094f, 0f);
                    rightOffset = new Vector3(-0.177f, -0.106f, 0f);
                    break;
                case 12:
                    leftOffset = new Vector3(-0.342f, -0.06f, 0f);
                    rightOffset = new Vector3(-0.181f, -0.064f, 0f);
                    break;
                case 13:
                    leftOffset = new Vector3(-0.338f, -0.033f, 0f);
                    rightOffset = new Vector3(-0.173f, -0.026f, 0f);
                    break;
                case 14:
                    leftOffset = new Vector3(-0.342f, -0.003f, 0f);
                    rightOffset = new Vector3(-0.181f, 0.008f, 0f);
                    break;
                case 15:
                    leftOffset = new Vector3(-0.338f, 0.02f, 0f);
                    rightOffset = new Vector3(-0.185f, 0.027f, 0f);
                    break;
                case 16:
                    leftOffset = new Vector3(-0.342f, 0.035f, 0f);
                    rightOffset = new Vector3(-0.185f, 0.05f, 0f);
                    break;
                case 17:
                    leftOffset = new Vector3(-0.342f, 0.058f, 0f);
                    rightOffset = new Vector3(-0.181f, 0.069f, 0f);
                    break;
                case 18:
                    leftOffset = new Vector3(-0.342f, 0.069f, 0f);
                    rightOffset = new Vector3(-0.189f, 0.077f, 0f);
                    break;
                case 19:
                    leftOffset = new Vector3(-0.342f, 0.084f, 0f);
                    rightOffset = new Vector3(-0.193f, 0.085f, 0f);
                    break;
                case 20:
                    leftOffset = new Vector3(-0.346f, 0.088f, 0f);
                    rightOffset = new Vector3(-0.185f, 0.1f, 0f);
                    break;
                case 21:
                    leftOffset = new Vector3(-0.346f, 0.096f, 0f);
                    rightOffset = new Vector3(-0.185f, 0.111f, 0f);
                    break;
                case 22:
                    leftOffset = new Vector3(-0.342f, 0.107f, 0f);
                    rightOffset = new Vector3(-0.185f, 0.119f, 0f);
                    break;
                case 23:
                    leftOffset = new Vector3(-0.338f, 0.13f, 0f);
                    rightOffset = new Vector3(-0.177f, 0.149f, 0f);
                    break;
                case 24:
                    leftOffset = new Vector3(-0.33f, 0.175f, 0f);
                    rightOffset = new Vector3(-0.17f, 0.213f, 0f);
                    break;
                case 25:
                    leftOffset = new Vector3(-0.345f, 0.251f, 0f);
                    rightOffset = new Vector3(-0.161f, 0.279f, 0f);
                    break;
                case 26:
                    leftOffset = new Vector3(-0.307f, 0.269f, 0f);
                    rightOffset = new Vector3(-0.147f, 0.303f, 0f);
                    break;
                case 27:
                    leftOffset = new Vector3(-0.288f, 0.355f, 0f);
                    rightOffset = new Vector3(-0.128f, 0.404f, 0f);
                    break;
                default:
                    leftOffset = new Vector3(-0.326f, -0.194f, 0f);
                    rightOffset = new Vector3(-0.171f, -0.208f, 0f);
                    break;
            }
        }
        leftNipple.localPosition = leftNipStartPos + leftOffset;
        rightNipple.localPosition = rightNipStartPos + rightOffset;

        if (digestiveContents <= 0f && hungerTimer < 6)
        {
            if ((lastSeenEmptyBelly < imageIndex || maintainEmptyBellyMessage) && gasContents <= 0f && !isAsleep && wombContents > 1f)
            {
                if (coomContents < 1f)
                {
                    if (pregnancyDays <= 40)
                    {
                        switch ((int)wombContents)
                        {
                            case 0:
                                break;
                            case 1:
                                bellyDescription += ". \n\nYou're not sure if you're imagining it, but it feels a bit rounder than usual.";
                                break;
                            case 2:
                                bellyDescription += ". \n\nThere is definitely a slight swell to it compared to the last time you checked.";
                                break;
                            case 3:
                                bellyDescription += ". \n\nHowever, it is starting to stick out a bit. You won't be able to hide this bump for much longer.";
                                break;
                            case 4:
                                bellyDescription += ". \n\nIt is getting noticeably rounder thanks to the " + (fetusCount == 1 ? "baby" : "babies") + " growing inside.";
                                break;
                            case 5:
                                bellyDescription += ". \n\nYou are really starting to feel the weight of the " + (fetusCount == 1 ? "baby" : "babies") + " growing within it.";
                                break;
                            case 6:
                                bellyDescription += ". \n\nWith all of that food out of the way, you now have a chance to appreciate how big your " + (fetusCount == 1 ? "baby" : "babies") + " have gotten.";
                                break;
                            case 7:
                                bellyDescription += ". \n\nWith no more food in your system, you now have a full, unobstructed view of your heavily pregnant belly.";
                                break;
                            case 8:
                                bellyDescription += ". \n\nIt has now reached the size of a normal full-term pregnancy." + (fetusCount > 1 ? " You feel a combination of nervousness and excitement knowing that it will continue to grow larger still." : "");
                                break;
                            case 9:
                                bellyDescription += ". \n\nYou can feel it stretching to contain the babies growing inside, and it will have to stretch further still if you want to feed them the nutrition that they need.";
                                break;
                            case 10:
                                bellyDescription += ". \n\nIt has grown large enough that the lower part of your belly is now impossible to reach.";
                                break;
                            case 11:
                                bellyDescription += ". \n\nHowever, it is still much larger than a normal pregnancy, making it very obvious that it contains at least two babies.";
                                break;
                            case 12:
                                bellyDescription += ". \n\n" + (fetusCount == 3 ? "The three babies inside are now fully-grown and ready to be born at any moment." : "It is now equivalent in size to a full-term triplet pregnancy, and yet it is still not done growing.");
                                break;
                            case 13:
                                bellyDescription += ". \n\nYou take a look in the mirror to see just how far your pregnancy has developed. Despite how huge and round your belly is, your " + IntToWord(fetusCount) + " babies still have " + (40 - pregnancyDays) + " days left to finish growing.";
                                break;
                            case 14:
                                bellyDescription += ". \n\nAlthough you've grown somewhat accustomed to the weight of your " + IntToWord(fetusCount) + " babies by now, your belly still feels unbelievably heavy and tight.";
                                break;
                            case 15:
                                bellyDescription += ". \n\nAlthough your babies are not done growing, you feel an odd sense of pride in how huge they've gotten. The combined weight of the " + IntToWord(fetusCount) + " babies in your womb is now heavier than 2 bowling balls.";
                                break;
                            case 16:
                                bellyDescription += ". \n\nYou use this break between stuffing sessions as an opportunity to admire your massive belly, generously filled out with " + (fetusCount == 5 ? "five fully-grown babies." : (IntToWord(fetusCount) + " still-growing babies."));
                                break;
                            case 17:
                                bellyDescription += ". \n\nEven without a massive meal stretching it out, your belly is still unbelievably huge, with its incredible size dominating your otherwise slender frame.";
                                break;
                            case 18:
                                bellyDescription += ". \n\nIt is so enormous that most people couldn't even begin to imagine how many babies are growing inside.";
                                break;
                            case 19:
                                bellyDescription += ". \n\nAlthough your babies are not done growing yet, the incredible size of your belly makes it obvious that you are in the late stages of a very large multiple pregnancy.";
                                break;
                            case 20:
                                bellyDescription += ". \n\nYou take a moment to admire your belly in all of its glory, stretched to an enormous size by the " + IntToWord(fetusCount) + " babies tightly packed inside.";
                                break;
                            case 21:
                                bellyDescription += ". \n\nIt is almost difficult to believe that your absurdly huge belly can grow bigger still, but your " + IntToWord(fetusCount) + " babies still have a little bit of time left to finish growing.";
                                break;
                            case 22:
                                bellyDescription += ". \n\nYou've done it. You've " + (fetusCount == 8 ? "carried eight babies to full term" : "reached a size equivalent to full-term octuplets") + ", and the sheer size of your belly serves as proof of what you've accomplished. It occupies the entire bottom third of your field of vision, and is so unimaginably heavy that it takes nearly all your strength just to walk a few steps.";
                                break;
                            default:
                                bellyDescription += ". \n\nWith the power of save editing, you've gone beyond even the limits of the game's own programming. Some visual inconsistencies may occur from now on, but if it means that your belly can grow even bigger, it surely must be worth it.";
                                break;
                        }
                    }
                    else
                    {
                        switch (fetusCount)
                        {
                            case 0:
                                break;
                            case 1:
                                bellyDescription += ". \n\nThe baby inside seems like it wants to keep growing for a while longer.";
                                break;
                            case 2:
                                bellyDescription += ". \n\nIt seems like your twins want to keep growing for a while longer.";
                                break;
                            case 3:
                            case 4:
                            case 5:
                                bellyDescription += ". \n\nYou feel your womb stretching to the limit as your overdue " + IntToNumberofBabies(fetusCount) + " continue to grow.";
                                break;
                            default:
                                bellyDescription += ". \n\nYou feel your womb stretching past its limits as your " + IntToWord(fetusCount) + " overdue babies continue to grow.";
                                break;
                        }
                    }
                    lastSeenEmptyBelly = imageIndex;
                    maintainEmptyBellyMessage = true;
                }
                else
                {
                    bellyDescription += ". \n\nYou feel like your pregnancy may have progressed a bit, but it's hard to tell with your womb still pumped full of baby batter.";
                }

            }
            else
            {
                bellyDescription += ".";
            }
        }

        if (!achievements[8] && imageIndex == characterSpritesBtm.Length/3 - 1) UpdateAchievements(8);
        
        xRayWomb.localScale = new Vector3(Mathf.Max(0.2f, 0.05f + (int)(wombContents) * 0.05f), Mathf.Max(0.2f, 0.05f + (int)(wombContents) * 0.05f), 1f);
        coomWomb.localScale = new Vector3(Mathf.Max(0.2f, 0.05f + (int)(wombContents + coomContents) * 0.05f), Mathf.Max(0.2f, 0.05f + (int)(wombContents + coomContents) * 0.05f), 1f);
        foreach (SpriteRenderer spr in coomWombSprite.GetComponentsInChildren<SpriteRenderer>())
        {
            spr.enabled = coomContents > 0f;
        }
        UpdatePreyXray();
        UpdatePreyHealthbars();
        wombSprites.SetCounterTo(censorXRay ? 0 : Mathf.Min(8, fetusCount));
        Color wombColor = wombSprites.GetComponent<SpriteRenderer>().color;
        wombSprites.GetComponent<SpriteRenderer>().color = new Color(wombColor.r, wombColor.g, wombColor.b, Mathf.Clamp(-0.75f + 0.075f * pregnancyDays, 0f, 0.75f));
        caloriesText.text = Mathf.Round(displayedCalories) + " / " + (fetusCount > 0 ? GetCalorieRequirement() : "----");
        caloriesText.color = (Mathf.Round(dailyCalories) >= GetCalorieRequirement() && fetusCount > 0) ? new Color(0.5058824f, 1f, 0.3803922f, 1f) : Color.white;
        UpdateOverlayText();
        RefreshTouchColliders();
        UpdateWombTattoo(stomachContents + gasContents > intestineContents + wombContents + coomContents);
        SetBellySprites(stomachContents + gasContents > intestineContents + wombContents + coomContents, imageIndex);


        UpdateDigestionSounds();
        //Debug.Log("Total belly contents: " + (stomachContents + intestineContents) + " | " + bellyDescription);
        bellyText.text = bellyDescription;

        stomachContents = Mathf.Round(stomachContents * 10000) / 10000;
        gasContents = Mathf.Round(gasContents * 10000) / 10000;
        liquidContents = Mathf.Round(liquidContents * 10000) / 10000;
        activeSodaContents = Mathf.Round(activeSodaContents * 10000) / 10000;
        intestineLiquidContents = Mathf.Round(intestineLiquidContents * 10000) / 10000;
        intestineContents = Mathf.Round(intestineContents * 10000) / 10000;
        coomContents = Mathf.Round(coomContents * 10000) / 10000;
        wombContents = Mathf.Round(wombContents * 10000) / 10000;
        trainingModifier = Mathf.Round(trainingModifier * 1000) / 1000;
        coomStorage = Mathf.Round(coomStorage * 1000) / 1000;
        chubVolume = Mathf.Round(chubVolume * 10000) / 10000;

        coomStorageBar.localScale = new Vector3(coomStorage / 3f, coomStorageBar.localScale.y, 1);

        barRatio = 0.4f * Mathf.Min(10.4f / Mathf.Max(intestineCapacity * intestineMultiplier + chubVolume / 2, 10.4f), Mathf.Min((16.8f / Mathf.Max(stomachContents + gasContents + chubVolume / 2, 16.8f)), (23f / Mathf.Max(wombContents + coomContents, 23f))));

        stomachCapacityBar.localScale = new Vector3(stomachCapacity * trainingModifier * barRatio, stomachCapacityBar.localScale.y, 1);
        //stomachContentsBar.localScale = new Vector3(displayedStomachContents * barRatio, stomachContentsBar.localScale.y, 1);
        //gasContentsBar.localScale = new Vector3((displayedStomachContents + displayedGasContents) * barRatio, gasContentsBar.localScale.y, 1);
        contentsText[0].text = Mathf.Round((stomachContents + gasContents) * 100) / 100 + "L / " + Mathf.Round(stomachCapacity * trainingModifier * 100) / 100 + "L";
        intestineCapacityBar.localScale = new Vector3(intestineCapacity * intestineMultiplier * barRatio, intestineCapacityBar.localScale.y, 1);
        //intestineContentsBar.localScale = new Vector3(displayedIntestineContents * barRatio, intestineContentsBar.localScale.y, 1);
        contentsText[1].text = Mathf.Round(intestineContents * 100) / 100 + "L / " + Mathf.Round(intestineCapacity * intestineMultiplier * 100) / 100 + "L";
        //wombContentsBar.localScale = new Vector3(displayedWombContents * barRatio, wombContentsBar.localScale.y, 1);
        //coomContentsBar.localScale = new Vector3((displayedCoomContents + displayedWombContents) * barRatio, coomContentsBar.localScale.y, 1);
        wombCapacityBar.localScale = new Vector3((6f + 2 * fetusCount) * barRatio, wombCapacityBar.localScale.y, 1);
        contentsText[2].text = Mathf.Round((wombContents + coomContents) * 100) / 100 + "L / " + Mathf.Round((2 * fetusCount + 6) * 100) / 100 + "L";
        contentsText[3].text = (chubVolume >= 0.042f ? ("+ " + Mathf.Round(chubVolume * 50) / 100 + "L") : "");
        contentsText[4].text = (chubVolume >= 0.042f ? ("+ " + Mathf.Round(chubVolume * 50) / 100 + "L") : "");

        chubOffset.localPosition = new Vector3(chubVolume * barRatio / 2, 0f, 0f);
        stomachChubBar.localScale = new Vector3(chubVolume * barRatio / 2, stomachChubBar.localScale.y, 1);
        intestineChubBar.localScale = new Vector3(chubVolume * barRatio / 2, intestineChubBar.localScale.y, 1);

        //Debug.Log("Time: " + currentTime + ":00 | stomach: " + (Mathf.Round(stomachContents * 1000) / 1000) + "L / " + (stomachCapacity * trainingModifier) + "L | intestines: " + (Mathf.Round(intestineContents * 1000) / 1000) + "L / " + (intestineCapacity * intestineMultiplier * trainingModifier) + "L | hunger modifier = " + hungerModifier);

    }

    IEnumerator IncrementDisplayedValues()
    {
        float speedMultiplier = 5f;
        int slowTimer = 0;
        int altSlowTimer = 0;
        while (true)
        {
            displayedStomachContents += (stomachContents - displayedStomachContents) * Time.deltaTime * speedMultiplier;
            if (Mathf.Abs(stomachContents - displayedStomachContents) < 0.01f) displayedStomachContents = stomachContents;
            stomachContentsBar.localScale = new Vector3(displayedStomachContents * barRatio, stomachContentsBar.localScale.y, 1);
            displayedIntestineContents += (intestineContents - displayedIntestineContents) * Time.deltaTime * speedMultiplier;// / 100;
            if (Mathf.Abs(intestineContents - displayedIntestineContents) < 0.01f) displayedIntestineContents = intestineContents;
            intestineContentsBar.localScale = new Vector3(displayedIntestineContents * barRatio, intestineContentsBar.localScale.y, 1);
            displayedWombContents += (wombContents - displayedWombContents) * Time.deltaTime * speedMultiplier;// / 100;
            if (Mathf.Abs(wombContents - displayedWombContents) < 0.01f) displayedWombContents = wombContents;
            wombContentsBar.localScale = new Vector3(displayedWombContents * barRatio, wombContentsBar.localScale.y, 1);
            displayedCoomContents += (coomContents - displayedCoomContents) * Time.deltaTime * speedMultiplier;// / 100;
            if (Mathf.Abs(coomContents - displayedCoomContents) < 0.01f) displayedCoomContents = coomContents;
            coomContentsBar.localScale = new Vector3((displayedCoomContents + displayedWombContents) * barRatio, coomContentsBar.localScale.y, 1);
            displayedGasContents += (gasContents - displayedGasContents) * Time.deltaTime * speedMultiplier;// / 100;
            if (Mathf.Abs(gasContents - displayedGasContents) < 0.01f) displayedGasContents = gasContents;
            gasContentsBar.localScale = new Vector3((displayedGasContents + displayedStomachContents) * barRatio, gasContentsBar.localScale.y, 1);
            if (isStreaming && displayedEarnings < streamEarnings)
            {
                displayedEarnings += (streamEarnings - displayedEarnings > 10 ? 10 : 1);
                donationsText.text = "Donations: $" + displayedEarnings;
            }
            if (displayedFoodStock != (sodaMode ? sodaStock : foodStock))
            {
                slowTimer++;
                if (slowTimer > (int)(0.03f / Time.deltaTime))
                {
                    displayedFoodStock += (int)Mathf.Sign((sodaMode ? sodaStock : foodStock) - displayedFoodStock);
                    slowTimer = 0;
                }
                foodStockText.text = "x" + displayedFoodStock;
                foodStockText.color = (displayedFoodStock >= (sodaMode ? 20 : 60) ? Color.yellow : Color.white);
            }
            if (displayedAltStock != (sodaMode ? foodStock : sodaStock))
            {
                altSlowTimer++;
                if (altSlowTimer > (int)(0.03f / Time.deltaTime))
                {
                    displayedAltStock += (int)Mathf.Sign((sodaMode ? foodStock : sodaStock) - displayedAltStock);
                    altSlowTimer = 0;
                }
                altStockText.text = "x" + displayedAltStock;
                altStockText.color = (displayedAltStock >= (sodaMode ? 60 : 20) ? Color.yellow : Color.white);
            }

            if (((int)dailyCalories - displayedCalories) / 10 != 0)
            {
                displayedCalories += ((int)dailyCalories - displayedCalories) / 10;
            }
            else if ((int)dailyCalories != displayedCalories)
            {
                displayedCalories += (int)Mathf.Sign(dailyCalories - displayedCalories);
            }
            caloriesText.text = Mathf.Round(displayedCalories) + " / " + (fetusCount > 0 ? GetCalorieRequirement() : "----");
            UpdateOverlayText();
            yield return null;
        }
    }

    void SetBellySprites(bool isTopHeavy, int index)
    {
        float effectiveContents = Mathf.Clamp(stomachContents + gasContents, 0f, 22f);
        if (nakedMode)
        {
            spriteRenderer.sprite = (isTopHeavy ? nudeSpritesTop[index + (Mathf.Min(breastOverride, breastIndex) * 28)] : nudeSpritesBtm[index + (Mathf.Min(breastOverride, breastIndex) * 28)]);
        }
        else if (backgroundIndex == 0)
        {
            spriteRenderer.sprite = (isTopHeavy ? characterSpritesTop[index + (Mathf.Min(breastOverride, breastIndex) * 28)] : characterSpritesBtm[index + (Mathf.Min(breastOverride, breastIndex) * 28)]);
        }
        else
        {
            spriteRenderer.sprite = (isTopHeavy ? altSpritesTop[index + (Mathf.Min(breastOverride, breastIndex) * 28)] : altSpritesBtm[index + (Mathf.Min(breastOverride, breastIndex) * 28)]);
        }
        sideviewBase.GetComponent<DigitCounter>().SetCounterTo(Mathf.Min(breastOverride, breastIndex) + (int)(chubVolume) * 3);
        stomachSprites.SetCounterTo(Mathf.Min(stomachSprites.GetLength() + 1, (int)effectiveContents));
        stomachSprites.transform.localPosition = new Vector3(Mathf.Clamp(imageIndex - (int)effectiveContents, 0, stomachSprites.GetLength() + 1) * -0.02f, (imageIndex - (int)effectiveContents) * 0.025f + (isTopHeavy ? 0f : effectiveContents / -200f), 0f);
        if (isTopHeavy)
        {
            sideviewBottom.GetComponent<SpriteRenderer>().enabled = false;
            sideviewTop.GetComponent<SpriteRenderer>().enabled = true;
            sideviewTop.SetCounterTo(index + (Mathf.Min(breastOverride, breastIndex) * 28));
        }
        else
        {
            sideviewTop.GetComponent<SpriteRenderer>().enabled = false;
            sideviewBottom.GetComponent<SpriteRenderer>().enabled = true;
            sideviewBottom.SetCounterTo(index + (Mathf.Min(breastOverride, breastIndex) * 28));
        }
    }

    void RefreshTouchColliders()
    {
        for (int i = 0; i < touchColliders.Length; i++)
        {
            touchColliders[i].SetActive(i == imageIndex);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    void OnApplicationQuit()
    {
        Settings.SaveEnabled = true;
    }
}
