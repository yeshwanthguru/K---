using UnityEngine;
using UnityEngine.UI;

// Entry point. Runs the career:
// title -> create career -> intro -> tutorial -> squad -> briefing -> match
// -> outro -> match report -> fixtures -> squad -> briefing -> ... -> result.
// The career is saved after every match and can be continued from the title.
public class Game : MonoBehaviour
{
    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    const string GuideKey = "guide_seen";

    GameObject titlePanel, creationPanel, storyPanel, reportPanel, fixturesPanel, squadPanel, quickPanel, hud, resultPanel;
    GameObject continueButton, tagButton, tackleButton, feintButton, formationPanel, settingsPanel;
    Button timeoutButton, subButton;
    Button difficultyButton, handedButton;
    GameObject boardPanel;
    InputField nameInput;
    Text boardText, formationPreviewText;
    bool gauntlet;
    int gauntletRound;
    Text streakText;
    Text statsLabel;
    string squadNote = "";
    Text subtitleText;
    float subtitleLeft, captionLeft, timeAttackLeft, restX, lastTextScale;
    int quickKind;          // 0 normal quick match, 1 time attack, 2 survival
    GameObject confirmPanel, settingsPage2, undoButton;
    Text settingsText2;
    Button slotButton;
    InputField importInput;
    string saveNote = "";
    GameObject ankleButton, talkPanel, tossPanel;
    GameObject offseasonPanel;
    Text offseasonText;
    Button[] rookieButtons = new Button[3], offerButtons = new Button[3];
    Button physioButton, stadiumButton;
    System.Collections.Generic.List<PlayerData> rookies, offers;
    bool rookieSigned, offerSigned;
    System.Action offseasonNext;
    Button dummyButton;
    bool dummyOn;
    Light sun;
    Color dayAmbient;
    float dayIntensity = 1f;
    System.Collections.Generic.HashSet<string> hintsShown = new System.Collections.Generic.HashSet<string>();
    GameObject huddleSubButton, planButton, callButton;
    string hudStreak, hudPlan, hudRaiderSub;
    GameObject pausePanel, practicePanel;
    Button[] drillButtons = new Button[Drills.All.Length];
    Text practiceText;
    bool paused;
    int drillIndex = -1;    // which practice drill is running, or -1
    int nextBench;          // next bench player to bring on
    System.Collections.Generic.List<PlayerData> bench = new System.Collections.Generic.List<PlayerData>();
    Text settingsText;
    Text creationText, storyText, reportText, fixturesText, squadText, resultText;
    Text scoreText, infoText, eventText, timerText;
    HoldButton leftButton, rightButton;
    Transform camTransform;
    Vector3 camBase;
    float shakeLeft, shakeAmount;
    GameObject recordsPanel;
    Text recordsText;
    GameObject eventPanel, eventContinueButton;
    Text eventTitleText, eventBodyText;
    Button eventButtonA, eventButtonB;
    VillageEvent currentEvent;
    System.Action eventNext;
    string resultBody = "";
    string challengeNote = "";
    Text challengeLabel;
    Camera mainCam;
    float zoomLeft, zoomTotal, zoomAmount;
    float slowLeft;

    Tournament pending;
    Tournament career;
    Match match;
    bool matchEnded;
    bool quickMode;
    string quickOpponentCity = "";
    Sfx sfx;

    string[] storyLines;
    int storyIndex;
    System.Action storyDone;
    System.Action reportNext;
    System.Action fixturesNext;
    System.Action squadNext;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() => new GameObject("KabaddiGame").AddComponent<Game>();

    void Awake()
    {
        Application.targetFrameRate = FrameRate();
        BuildWorld();
        sfx = new Sfx(gameObject.AddComponent<AudioSource>(), gameObject.AddComponent<AudioSource>(), gameObject.AddComponent<AudioSource>(), gameObject.AddComponent<AudioSource>());
        sfx.StartMusic();
        BuildUI();
        ApplyContrast();
        ApplySpacing();
        lastTextScale = Settings.TextScale;
        ShowTitle();
    }

    void Update()
    {
        UpdateShake();
        UpdateFrameRate();
        if (splashPanel != null && splashPanel.activeSelf && (Input.GetMouseButtonDown(0) || (splashLeft -= Time.unscaledDeltaTime) <= 0f)) splashPanel.SetActive(false);
        UpdatePop();
        Confetti.Tick(Time.unscaledDeltaTime);
        if (scoreText != null) scoreText.transform.localScale = Vector3.one * (1f + 0.3f * scorePunch);
        if (scorePunch > 0f) scorePunch = Mathf.Max(0f, scorePunch - Time.unscaledDeltaTime * 3f);
        if (secondBuzz > 0f && (secondBuzz -= Time.unscaledDeltaTime) <= 0f && Settings.Vibration) Handheld.Vibrate();
        if (subtitleLeft > 0f && (subtitleLeft -= Time.unscaledDeltaTime) <= 0f) subtitleText.text = "";
        if (slowLeft > 0f)
        {
            slowLeft -= Time.unscaledDeltaTime;
            if (slowLeft <= 0f) Time.timeScale = 1f;
        }
        if (match != null && !matchEnded && Input.GetKeyDown(KeyCode.Escape)) TogglePause();
        if (slowLeft > 0f && Input.GetMouseButtonDown(0)) { slowLeft = 0f; Time.timeScale = 1f; } // tap to skip a slow-motion replay
        if (match == null || matchEnded || paused) return;
        if (match.TossOpen) return;
        clapLeft -= Time.unscaledDeltaTime;
        if (clapLeft <= 0f && !Settings.BatterySaver)
        {
            // The crowd chants faster when the score is close.
            float closeness = 1f - Mathf.Clamp01(Mathf.Abs(match.YourScore - match.TheirScore) / 6f);
            clapLeft = Mathf.Lerp(1f, 0.55f, closeness);
            sfx.PlayClap();
        }
        if (quickMode && quickKind == 1)
        {
            timeAttackLeft -= Time.unscaledDeltaTime;
            if (timeAttackLeft <= 0f) match.StopClock();
        }

        float lane = (rightButton.IsHeld ? 1f : 0f) - (leftButton.IsHeld ? 1f : 0f);
        lane += Input.GetAxisRaw("Horizontal"); // gamepad left stick, through the default Horizontal axis
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) lane += 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) lane -= 1f;
        match.LaneInput = Mathf.Clamp(lane, -1f, 1f);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            match.PressTag();
            match.PressTackle();
        }
        if (Input.GetKeyDown(KeyCode.F)) match.PressFeint();
        if (match.Phase == MatchPhase.Formation)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) ChooseFormation(DefenceFormation.Wide);
            if (Input.GetKeyDown(KeyCode.Alpha2)) ChooseFormation(DefenceFormation.Balanced);
            if (Input.GetKeyDown(KeyCode.Alpha3)) ChooseFormation(DefenceFormation.Tight);
            if (Input.GetKeyDown(KeyCode.T)) match.CallTimeout();
            if (Input.GetKeyDown(KeyCode.S)) SubstituteDefender();
        }

        // Slow motion for a moment after an all-out or a big raid (2.2 real seconds at 40% speed).
        if (match.TakeReplayFlag()) { Time.timeScale = 0.4f; slowLeft = 2.2f; }
        match.Update(Time.deltaTime);
        RefreshHud();

        if (match.Phase == MatchPhase.Finished) EndMatch();
    }

    // ---------- Feel ----------

    // Sounds from the match also give a short camera shake and a phone vibration on big moments.
    void OnMatchEvent(SfxType type)
    {
        sfx.Play(type);
        if (Settings.Subtitles) ShowSubtitle(type);
        switch (type)
        {
            case SfxType.Score:
                Shake(0.25f, 0.4f);
                Zoom(8f, 0.6f);
                if (Settings.Vibration) { Handheld.Vibrate(); secondBuzz = 0.25f; }
                break;
            case SfxType.Tag:
                Zoom(3f, 0.25f);
                break;
            case SfxType.Tackle:
                Shake(0.12f, 0.25f);
                if (Settings.TackleSlow) { Time.timeScale = 0.5f; slowLeft = 0.9f; }
                if (Settings.Vibration && Settings.StrongHaptics) Handheld.Vibrate();
                break;
        }
    }

    // Crowd and whistle cues written out, for anyone who needs them.
    void ShowSubtitle(SfxType type)
    {
        string cue = type == SfxType.Whistle ? "(whistle)" : type == SfxType.Tag ? "(crowd: ooh!)"
            : type == SfxType.Tackle ? "(crowd: thud)" : "(crowd: ROAR!)";
        subtitleText.text = Commentary.Pick(type) + "\n" + cue;
        subtitleLeft = 1.2f;
    }

    void Shake(float amount, float seconds)
    {
        if (!Settings.ScreenShake || Settings.ReduceMotion) return;
        shakeAmount = amount;
        shakeLeft = seconds;
    }

    // Moves the camera around its resting spot while shaking, then puts it back.
    // Big moments also narrow the lens for a moment, like a broadcast camera.
    void UpdateShake()
    {
        if (camTransform == null) return;
        if (shakeLeft > 0f)
        {
            shakeLeft -= Time.unscaledDeltaTime;
            float strength = shakeAmount * Mathf.Clamp01(shakeLeft / 0.25f);
            camTransform.position = CameraRest() + Random.insideUnitSphere * strength;
        }
        else
        {
            camTransform.position = CameraRest();
        }

        if (mainCam != null)
        {
            float fov = 50f;
            if (zoomLeft > 0f)
            {
                zoomLeft -= Time.unscaledDeltaTime;
                fov -= zoomAmount * Mathf.Clamp01(zoomLeft / zoomTotal);
            }
            if (!Mathf.Approximately(mainCam.fieldOfView, fov)) mainCam.fieldOfView = fov;
        }
    }

    // Where the camera rests: fixed, or panning gently toward the raider when camera follow is on.
    Vector3 CameraRest()
    {
        float target = Settings.CameraFollow && !Settings.ReduceMotion && match != null ? Mathf.Clamp(match.RaiderX * 0.5f, -4f, 4f) : 0f;
        restX = Mathf.Lerp(restX, target, Time.unscaledDeltaTime * 4f);
        return new Vector3(camBase.x + restX, camBase.y, camBase.z);
    }

    // Changes the text size everywhere on screen, without rebuilding the UI.
    void RescaleText()
    {
        float s = Settings.TextScale;
        float ratio = s / lastTextScale;
        foreach (Text t in FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            t.fontSize = Mathf.RoundToInt(t.fontSize * ratio);
        lastTextScale = s;
    }

    // A one-time tip, the first time the player meets a control. Never shown again on this phone.
    void Hint(string id, string text)
    {
        if (Settings.SkipTips || hintsShown.Contains(id)) return;
        hintsShown.Add(id);
        if (PlayerPrefs.GetInt("hint_" + id, 0) == 1) return;
        PlayerPrefs.SetInt("hint_" + id, 1);
        PlayerPrefs.Save();
        eventText.text = text;
    }

    // Narrows the lens for a short moment: used on tags, scores and all-outs.
    void Zoom(float amount, float seconds)
    {
        if (Settings.ReduceMotion) return;
        zoomAmount = amount;
        zoomTotal = seconds;
        zoomLeft = seconds;
    }

    // ---------- World ----------

    void BuildWorld()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
        }
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.04f, 0.07f, 0.11f);
        cam.fieldOfView = 50f;
        mainCam = cam;
        // Broadcast-style angle: a little lower and further back than before, so the players read as figures.
        cam.transform.position = new Vector3(0f, 10f, -14f);
        cam.transform.rotation = Quaternion.Euler(36f, 0f, 0f);
        camTransform = cam.transform;
        camBase = cam.transform.position;

        // Warm floodlight with soft shadows, plus a cool fill so the shadow side is not black.
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.2f;
        sun.color = new Color(1f, 0.95f, 0.85f);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.8f;
        sun.transform.rotation = Quaternion.Euler(55f, -30f, 0f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.42f, 0.46f, 0.55f);

        // Stadium floor, then the red earth court on top of it.
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.position = new Vector3(0f, -0.02f, 0f);
        floor.transform.localScale = new Vector3(6f, 1f, 4f); // 60 x 40 units
        Player.Paint(floor, new Color(0.14f, 0.36f, 0.2f));
        Object.Destroy(floor.GetComponent<Collider>());

        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Court";
        ground.transform.localScale = new Vector3(2f, 1f, 1f); // 20 x 10 units
        Player.Paint(ground, new Color(0.62f, 0.36f, 0.2f));   // red earth
        Object.Destroy(ground.GetComponent<Collider>());

        Strip(new Vector3(0f, 0.02f, 0f), new Vector3(0.12f, 0.02f, 10f));  // centre line
        Strip(new Vector3(4.5f, 0.02f, 0f), new Vector3(0.08f, 0.02f, 10f));  // bonus line
        Strip(new Vector3(-4.5f, 0.02f, 0f), new Vector3(0.08f, 0.02f, 10f)); // bonus line
        Strip(new Vector3(0f, 0.02f, 5f), new Vector3(20f, 0.02f, 0.12f)); // side line
        Strip(new Vector3(0f, 0.02f, -5f), new Vector3(20f, 0.02f, 0.12f)); // side line

        BuildStands();
    }

    static void Strip(Vector3 pos, Vector3 size)
    {
        Box(pos, size, Color.white);
    }

    static void Box(Vector3 pos, Vector3 size, Color color)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.transform.position = pos;
        g.transform.localScale = size;
        Player.Paint(g, color);
        Object.Destroy(g.GetComponent<Collider>());
    }

    // Stepped stands behind the far side and at both ends, with coloured seats along each step, so the court sits in a stadium.
    // The near side stays open so the camera can see the court.
    static void BuildStands()
    {
        Color concrete = new Color(0.22f, 0.24f, 0.29f);
        Color[] seats = { new Color(0.85f, 0.2f, 0.2f), new Color(0.95f, 0.8f, 0.2f), new Color(0.2f, 0.5f, 0.9f), new Color(0.9f, 0.9f, 0.92f) };
        for (int tier = 0; tier < 4; tier++)
        {
            float h = 0.8f + tier * 0.8f;
            float z = 8f + tier * 1.4f;
            Box(new Vector3(0f, h / 2f, z), new Vector3(28f, h, 1.4f), concrete);
            Box(new Vector3(0f, h + 0.05f, z), new Vector3(28f, 0.1f, 1.4f), seats[tier % seats.Length]);

            float x = 11f + tier * 1.4f;
            Box(new Vector3(x, h / 2f, 0f), new Vector3(1.4f, h, 16f), concrete);
            Box(new Vector3(x, h + 0.05f, 0f), new Vector3(1.4f, 0.1f, 16f), seats[(tier + 1) % seats.Length]);
            Box(new Vector3(-x, h / 2f, 0f), new Vector3(1.4f, h, 16f), concrete);
            Box(new Vector3(-x, h + 0.05f, 0f), new Vector3(1.4f, 0.1f, 16f), seats[(tier + 1) % seats.Length]);
        }
    }

    // ---------- UI ----------

    void BuildUI()
    {
        Transform canvas = UIBuilder.CreateCanvas().transform;

        titlePanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.85f)).gameObject;
        UIBuilder.Label(titlePanel.transform, "KABADDI", 140, Center, new Vector2(0, 260), new Vector2(1400, 220));
        UIBuilder.Label(titlePanel.transform, "Tamil Nadu Kabaddi Cup", 56, Center, new Vector2(0, 140), new Vector2(1400, 100));
        challengeLabel = UIBuilder.Label(titlePanel.transform, "", 34, Center, new Vector2(0, 60), new Vector2(1500, 50));
        statsLabel = UIBuilder.Label(titlePanel.transform, "", 30, Center, new Vector2(0, -515), new Vector2(1600, 40));
        tipText = UIBuilder.Label(titlePanel.transform, "", 30, Center, new Vector2(0, -440), new Vector2(1600, 40));
        BuildTrophy(titlePanel.transform);
        slotButton = UIBuilder.MenuButton(titlePanel.transform, "SLOT", new Vector2(0, 0), new Vector2(460, 110), CycleSlot);
        var slotRect = (RectTransform)slotButton.transform;
        slotRect.anchorMin = new Vector2(1f, 1f);
        slotRect.anchorMax = new Vector2(1f, 1f);
        slotRect.anchoredPosition = new Vector2(-260, -100);
        UIBuilder.MenuButton(titlePanel.transform, Strings.T("play"), new Vector2(-300, -60), new Vector2(420, 150), CreateCareer);
        UIBuilder.MenuButton(titlePanel.transform, Strings.T("gauntlet"), new Vector2(300, -60), new Vector2(420, 150), StartGauntlet);
        continueButton = UIBuilder.MenuButton(titlePanel.transform, "CONTINUE", new Vector2(-560, -230), new Vector2(420, 150), ContinueCareer).gameObject;
        UIBuilder.MenuButton(titlePanel.transform, "BOARD", new Vector2(0, -230), new Vector2(420, 150), ShowBoard);
        UIBuilder.MenuButton(titlePanel.transform, "SETTINGS", new Vector2(560, -230), new Vector2(420, 150), ShowSettings);
        UIBuilder.MenuButton(titlePanel.transform, "QUICK MATCH", new Vector2(-560, -400), new Vector2(420, 150), ShowQuickMenu);
        UIBuilder.MenuButton(titlePanel.transform, "PRACTICE", new Vector2(0, -400), new Vector2(420, 150), ShowPractice);
        UIBuilder.MenuButton(titlePanel.transform, "RECORDS", new Vector2(560, -400), new Vector2(420, 150), ShowRecords);

        recordsPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.9f)).gameObject;
        UIBuilder.Label(recordsPanel.transform, "Record Book", 70, Center, new Vector2(0, 380), new Vector2(1400, 120));
        recordsText = UIBuilder.Label(recordsPanel.transform, "", 34, Center, new Vector2(0, 40), new Vector2(1600, 520));
        UIBuilder.MenuButton(recordsPanel.transform, "BACK", new Vector2(0, -330), new Vector2(420, 140), ShowTitle);

        quickPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.9f)).gameObject;
        UIBuilder.Label(quickPanel.transform, "Quick Match", 70, Center, new Vector2(0, 300), new Vector2(1400, 120));
        UIBuilder.Label(quickPanel.transform, "One match, random teams, no career saved.", 40, Center, new Vector2(0, 180), new Vector2(1400, 100));
        UIBuilder.MenuButton(quickPanel.transform, "EASY", new Vector2(-520, 0), new Vector2(400, 150), () => StartQuickMatch(0.4f));
        UIBuilder.MenuButton(quickPanel.transform, "NORMAL", new Vector2(0, 0), new Vector2(400, 150), () => StartQuickMatch(0.7f));
        UIBuilder.MenuButton(quickPanel.transform, "HARD", new Vector2(520, 0), new Vector2(400, 150), () => StartQuickMatch(1.0f));
        UIBuilder.MenuButton(quickPanel.transform, "TIME ATTACK", new Vector2(-260, -130), new Vector2(460, 130), () => StartQuickMatch(0.7f, 1));
        UIBuilder.MenuButton(quickPanel.transform, "SURVIVAL", new Vector2(260, -130), new Vector2(460, 130), () => StartQuickMatch(0.7f, 2));
        UIBuilder.MenuButton(quickPanel.transform, "BACK", new Vector2(0, -300), new Vector2(420, 140), ShowTitle);

        creationPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.9f)).gameObject;
        UIBuilder.Label(creationPanel.transform, "Your Career", 70, Center, new Vector2(0, 380), new Vector2(1400, 120));
        creationText = UIBuilder.Label(creationPanel.transform, "", 46, Center, new Vector2(0, 40), new Vector2(1400, 480));
        UIBuilder.MenuButton(creationPanel.transform, "REROLL", new Vector2(-300, -250), new Vector2(420, 140), Reroll);
        UIBuilder.MenuButton(creationPanel.transform, "START", new Vector2(300, -250), new Vector2(420, 140), StartCareer);

        storyPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.9f)).gameObject;
        storyText = UIBuilder.Label(storyPanel.transform, "", 48, Center, new Vector2(0, 120), new Vector2(1500, 360));
        UIBuilder.MenuButton(storyPanel.transform, "CONTINUE", new Vector2(0, -220), new Vector2(520, 140), NextStoryLine);

        reportPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.9f)).gameObject;
        UIBuilder.Label(reportPanel.transform, "Match Report", 64, Center, new Vector2(0, 400), new Vector2(1400, 120));
        reportText = UIBuilder.Label(reportPanel.transform, "", 40, Center, new Vector2(0, 40), new Vector2(1500, 480));
        UIBuilder.MenuButton(reportPanel.transform, "CONTINUE", new Vector2(0, -400), new Vector2(520, 140), ContinueFromReport);

        fixturesPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.9f)).gameObject;
        UIBuilder.Label(fixturesPanel.transform, "Season Fixtures", 64, Center, new Vector2(0, 400), new Vector2(1400, 120));
        fixturesText = UIBuilder.Label(fixturesPanel.transform, "", 40, Center, new Vector2(0, 30), new Vector2(1500, 600));
        UIBuilder.MenuButton(fixturesPanel.transform, "CONTINUE", new Vector2(0, -400), new Vector2(520, 140), ContinueFromFixtures);

        squadPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.92f)).gameObject;
        UIBuilder.Label(squadPanel.transform, "Squad", 64, Center, new Vector2(0, 430), new Vector2(1400, 110));
        squadText = UIBuilder.Label(squadPanel.transform, "", 34, Center, new Vector2(0, 150), new Vector2(1700, 420));
        UIBuilder.MenuButton(squadPanel.transform, "SPEED", new Vector2(-640, -130), new Vector2(290, 110), () => TrainStat(StatType.Speed));
        UIBuilder.MenuButton(squadPanel.transform, "BREATH", new Vector2(-320, -130), new Vector2(290, 110), () => TrainStat(StatType.Breath));
        UIBuilder.MenuButton(squadPanel.transform, "STRENGTH", new Vector2(0, -130), new Vector2(290, 110), () => TrainStat(StatType.Strength));
        UIBuilder.MenuButton(squadPanel.transform, "RAID", new Vector2(320, -130), new Vector2(290, 110), () => TrainStat(StatType.Raid));
        UIBuilder.MenuButton(squadPanel.transform, "DEFENCE", new Vector2(640, -130), new Vector2(290, 110), () => TrainStat(StatType.Defence));
        UIBuilder.MenuButton(squadPanel.transform, "NEXT CAPTAIN", new Vector2(-300, -300), new Vector2(420, 130), CycleCaptain);
        UIBuilder.MenuButton(squadPanel.transform, "CONTINUE", new Vector2(300, -300), new Vector2(420, 130), ContinueFromSquad);
        UIBuilder.MenuButton(squadPanel.transform, "BUY PLAYER (Rs 300)", new Vector2(-300, -440), new Vector2(480, 120),
            () => { squadNote = career.BuyPlayer(); RefreshSquad(); });
        UIBuilder.MenuButton(squadPanel.transform, "RETIRE + MENTOR", new Vector2(300, -440), new Vector2(480, 120),
            () => { squadNote = career.RetireAndMentor(); RefreshSquad(); });

        hud = UIBuilder.SafeFill(canvas).gameObject;
        scoreText = UIBuilder.Label(hud.transform, "", 60, new Vector2(0.5f, 1f), new Vector2(0, -70), new Vector2(1600, 100));
        infoText = UIBuilder.Label(hud.transform, "", 32, new Vector2(0.5f, 1f), new Vector2(0, -150), new Vector2(1700, 70));
        eventText = UIBuilder.Label(hud.transform, "", 40, Center, new Vector2(0, 150), new Vector2(1200, 80));
        timerText = UIBuilder.Label(hud.transform, "", 40, new Vector2(1f, 1f), new Vector2(-24, -20), new Vector2(460, 130));
        timerText.alignment = TextAnchor.UpperRight;
        subtitleText = UIBuilder.Label(hud.transform, "", 36, Center, new Vector2(0, 230), new Vector2(1000, 60));
        AddOutline(eventText);
        AddOutline(subtitleText);

        leftButton = UIBuilder.ActionButton(hud.transform, "LEFT", Vector2.zero, new Vector2(230, 160), new Vector2(280, 200))
            .GetComponent<HoldButton>();
        rightButton = UIBuilder.ActionButton(hud.transform, "RIGHT", Vector2.zero, new Vector2(520, 160), new Vector2(280, 200))
            .GetComponent<HoldButton>();
        tagButton = UIBuilder.ActionButton(hud.transform, "TAG", new Vector2(1f, 0f), new Vector2(-260, 160), new Vector2(260, 200),
            () => { if (match != null) match.PressTag(); }).gameObject;
        tackleButton = UIBuilder.ActionButton(hud.transform, "TACKLE", new Vector2(1f, 0f), new Vector2(-260, 160), new Vector2(260, 200),
            () => { if (match != null) match.PressTackle(); }).gameObject;
        feintButton = UIBuilder.ActionButton(hud.transform, "FEINT", new Vector2(1f, 0f), new Vector2(-540, 160), new Vector2(260, 200),
            () => { if (match != null) match.PressFeint(); }).gameObject;
        ankleButton = UIBuilder.ActionButton(hud.transform, "ANKLE HOLD", new Vector2(1f, 0f), new Vector2(-260, 380), new Vector2(260, 120),
            () => { if (match != null) match.PressAnkleHold(); }).gameObject;
        ankleButton.SetActive(false);
        UIBuilder.ActionButton(hud.transform, "PAUSE", new Vector2(0f, 1f), new Vector2(130, -70), new Vector2(220, 100), TogglePause);
        streakText = UIBuilder.Label(hud.transform, "", 24, new Vector2(0f, 1f), new Vector2(20, -140), new Vector2(1100, 130));
        streakText.alignment = TextAnchor.UpperLeft;
        huddleSubButton = UIBuilder.ActionButton(hud.transform, "SUB RAIDER", new Vector2(0.5f, 0f), new Vector2(-300, 420), new Vector2(300, 120),
            () => SubstituteRaider()).gameObject;
        planButton = UIBuilder.ActionButton(hud.transform, "PLAN", new Vector2(0.5f, 0f), new Vector2(0, 420), new Vector2(300, 120),
            () => { if (match != null) match.CyclePlan(); }).gameObject;
        callButton = UIBuilder.ActionButton(hud.transform, "CAPTAIN'S CALL", new Vector2(0.5f, 0f), new Vector2(0, 420), new Vector2(360, 120),
            () => { if (match != null) match.CallCaptain(); }).gameObject;
        huddleSubButton.SetActive(false);
        planButton.SetActive(false);
        callButton.SetActive(false);
        undoButton = UIBuilder.ActionButton(hud.transform, "UNDO", new Vector2(0.5f, 0f), new Vector2(0, 420), new Vector2(300, 120),
            () => { if (match != null) match.UndoFormation(); }).gameObject;
        undoButton.SetActive(false);

        formationPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.35f)).gameObject;
        UIBuilder.Label(formationPanel.transform, "Pick your defence", 52, Center, new Vector2(0, 260), new Vector2(1400, 100));
        UIBuilder.MenuButton(formationPanel.transform, "1 WIDE", new Vector2(-600, 0), new Vector2(480, 200), () => ChooseFormation(DefenceFormation.Wide));
        UIBuilder.MenuButton(formationPanel.transform, "2 BALANCED", new Vector2(0, 0), new Vector2(480, 200), () => ChooseFormation(DefenceFormation.Balanced));
        UIBuilder.MenuButton(formationPanel.transform, "3 TIGHT", new Vector2(600, 0), new Vector2(480, 200), () => ChooseFormation(DefenceFormation.Tight));
        timeoutButton = UIBuilder.MenuButton(formationPanel.transform, "TIMEOUT", new Vector2(-320, -330), new Vector2(480, 150), () => { if (match != null) match.CallTimeout(); });
        subButton = UIBuilder.MenuButton(formationPanel.transform, "SUB", new Vector2(320, -330), new Vector2(480, 150), SubstituteDefender);
        formationPreviewText = UIBuilder.Label(formationPanel.transform, "", 30, Center, new Vector2(0, -150), new Vector2(1500, 150));
        formationPanel.SetActive(false);

        settingsPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.9f)).gameObject;
        UIBuilder.Label(settingsPanel.transform, "Settings", 70, Center, new Vector2(0, 340), new Vector2(1400, 120));
        settingsText = UIBuilder.Label(settingsPanel.transform, "", 34, Center, new Vector2(0, 200), new Vector2(1700, 200));
        UIBuilder.MenuButton(settingsPanel.transform, "MUSIC", new Vector2(-600, -40), new Vector2(460, 130), () => ToggleSetting(0));
        UIBuilder.MenuButton(settingsPanel.transform, "SOUND", new Vector2(0, -40), new Vector2(460, 130), () => ToggleSetting(1));
        UIBuilder.MenuButton(settingsPanel.transform, "VIBRATION", new Vector2(600, -40), new Vector2(460, 130), () => ToggleSetting(2));
        UIBuilder.MenuButton(settingsPanel.transform, "MUSIC VOLUME", new Vector2(-600, -170), new Vector2(460, 130), () => ToggleSetting(5));
        UIBuilder.MenuButton(settingsPanel.transform, "EFFECTS VOLUME", new Vector2(0, -170), new Vector2(460, 130), () => ToggleSetting(6));
        UIBuilder.MenuButton(settingsPanel.transform, "HAPTICS", new Vector2(600, -170), new Vector2(460, 130), () => ToggleSetting(7));
        UIBuilder.MenuButton(settingsPanel.transform, "TEXT SIZE", new Vector2(-600, -300), new Vector2(460, 130), () => ToggleSetting(8));
        UIBuilder.MenuButton(settingsPanel.transform, "COLOUR-BLIND", new Vector2(0, -300), new Vector2(460, 130), () => ToggleSetting(9));
        UIBuilder.MenuButton(settingsPanel.transform, "SUBTITLES", new Vector2(600, -300), new Vector2(460, 130), () => ToggleSetting(10));
        UIBuilder.MenuButton(settingsPanel.transform, "MORE", new Vector2(-300, -430), new Vector2(420, 130), ShowSettingsPage2);
        UIBuilder.MenuButton(settingsPanel.transform, "BACK", new Vector2(300, -430), new Vector2(420, 130), ShowTitle);

        // Page 2: low-end, kit colour, tutorial, shake and camera, and save export and import.
        settingsPage2 = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.9f)).gameObject;
        UIBuilder.Label(settingsPage2.transform, "Settings (more)", 70, Center, new Vector2(0, 440), new Vector2(1400, 120));
        settingsText2 = UIBuilder.Label(settingsPage2.transform, "", 34, Center, new Vector2(0, 250), new Vector2(1700, 200));
        UIBuilder.MenuButton(settingsPage2.transform, "LOW-END MODE", new Vector2(-600, -40), new Vector2(460, 130), () => ToggleSetting(3));
        UIBuilder.MenuButton(settingsPage2.transform, "KIT COLOUR", new Vector2(0, -40), new Vector2(460, 130), () => ToggleSetting(4));
        UIBuilder.MenuButton(settingsPage2.transform, "TUTORIAL", new Vector2(600, -40), new Vector2(460, 130), ReplayTutorial);
        UIBuilder.MenuButton(settingsPage2.transform, "SCREEN SHAKE", new Vector2(-600, -170), new Vector2(460, 130), () => ToggleSetting(11));
        UIBuilder.MenuButton(settingsPage2.transform, "CAMERA", new Vector2(0, -170), new Vector2(460, 130), () => ToggleSetting(12));
        UIBuilder.MenuButton(settingsPage2.transform, "CAPTAIN STYLE", new Vector2(600, -170), new Vector2(460, 130), () => ToggleSetting(14));
        UIBuilder.MenuButton(settingsPage2.transform, "RAID PACE", new Vector2(700, -300), new Vector2(300, 130), () => ToggleSetting(13));
        UIBuilder.MenuButton(settingsPage2.transform, "EXPORT SAVE", new Vector2(-300, -300), new Vector2(420, 130), ExportSave);
        UIBuilder.MenuButton(settingsPage2.transform, "IMPORT SAVE", new Vector2(300, -300), new Vector2(420, 130), ImportSave);
        importInput = MakeInputField(settingsPage2.transform, new Vector2(-300, -430), new Vector2(1000, 110), 0);
        UIBuilder.MenuButton(settingsPage2.transform, "MORE", new Vector2(-700, -300), new Vector2(300, 130), ShowSettingsPage3);
        UIBuilder.MenuButton(settingsPage2.transform, "BACK", new Vector2(600, -430), new Vector2(420, 130), ShowSettings);
        settingsPage2.SetActive(false);

        settingsPage3 = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.9f)).gameObject;
        UIBuilder.Label(settingsPage3.transform, "Settings (accessibility)", 70, Center, new Vector2(0, 440), new Vector2(1400, 120));
        settingsText3 = UIBuilder.Label(settingsPage3.transform, "", 34, Center, new Vector2(0, 250), new Vector2(1700, 200));
        UIBuilder.MenuButton(settingsPage3.transform, "REDUCED MOTION", new Vector2(-600, -40), new Vector2(460, 130), () => ToggleSetting(15));
        UIBuilder.MenuButton(settingsPage3.transform, "HIGH CONTRAST", new Vector2(0, -40), new Vector2(460, 130), () => ToggleSetting(16));
        UIBuilder.MenuButton(settingsPage3.transform, "TACKLE SLOW-MO", new Vector2(600, -40), new Vector2(460, 130), () => ToggleSetting(17));
        UIBuilder.MenuButton(settingsPage3.transform, "SKIP TIPS", new Vector2(-600, -170), new Vector2(460, 130), () => ToggleSetting(18));
        UIBuilder.MenuButton(settingsPage3.transform, "CREDITS", new Vector2(0, -170), new Vector2(460, 130), ShowCredits);
        UIBuilder.MenuButton(settingsPage3.transform, "BATTERY SAVER", new Vector2(0, -300), new Vector2(460, 130), () => ToggleSetting(19));
        UIBuilder.MenuButton(settingsPage3.transform, "BUG REPORT", new Vector2(-600, -300), new Vector2(460, 130), CopyBugReport);
        UIBuilder.MenuButton(settingsPage3.transform, "STATS CSV", new Vector2(600, -300), new Vector2(460, 130), ExportStatsCsv);
        UIBuilder.MenuButton(settingsPage3.transform, "ERASE ALL DATA", new Vector2(-600, -430), new Vector2(460, 130), EraseAllData);
        UIBuilder.MenuButton(settingsPage3.transform, "LINE SPACING", new Vector2(0, -430), new Vector2(460, 130), () => ToggleSetting(20));
        UIBuilder.MenuButton(settingsPage3.transform, "FESTIVAL REMINDER", new Vector2(600, -430), new Vector2(460, 130), () => ToggleSetting(21));
        UIBuilder.MenuButton(settingsPage3.transform, "BACK", new Vector2(600, -170), new Vector2(460, 130), ShowSettingsPage2);
        settingsPage3.SetActive(false);

        creditsPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.92f)).gameObject;
        UIBuilder.Label(creditsPanel.transform, "Credits", 70, Center, new Vector2(0, 400), new Vector2(1400, 120));
        UIBuilder.Label(creditsPanel.transform, "Kabaddi: Tamil Nadu Cup\n" + "All code, sound effects and music are original, generated in code.\n" + "No licensed music, real players, kits, emblems or 3D models are used.\n" + "Teams, players and kits are fictional.\n" + "No ads, no tracking, no internet use. Works offline.\n" + "All saves and records stay on this phone. Nothing is sent anywhere.", 34, Center, new Vector2(0, 80), new Vector2(1600, 420));
        UIBuilder.MenuButton(creditsPanel.transform, "GLOSSARY", new Vector2(-300, -330), new Vector2(460, 130), ShowGlossary);
        UIBuilder.MenuButton(creditsPanel.transform, "BACK", new Vector2(300, -330), new Vector2(460, 130), ShowSettingsPage3);
        creditsPanel.SetActive(false);

        glossaryPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.92f)).gameObject;
        UIBuilder.Label(glossaryPanel.transform, "Glossary and guides", 60, Center, new Vector2(0, 460), new Vector2(1400, 100));
        UIBuilder.Label(glossaryPanel.transform, Glossary.Text(), 26, Center, new Vector2(0, 40), new Vector2(1700, 760));
        UIBuilder.MenuButton(glossaryPanel.transform, "BACK", new Vector2(0, -430), new Vector2(460, 130), ShowCredits);
        glossaryPanel.SetActive(false);

        // Splash: a text logo for a moment at launch. Tap to skip.
        splashPanel = UIBuilder.Panel(canvas, new Color(0.05f, 0.1f, 0.2f, 1f)).gameObject;
        UIBuilder.Label(splashPanel.transform, "KABADDI", 140, Center, new Vector2(0, 80), new Vector2(1400, 220));
        UIBuilder.Label(splashPanel.transform, "Tamil Nadu Cup", 56, Center, new Vector2(0, -60), new Vector2(1400, 100));

        resultPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.9f)).gameObject;
        resultText = UIBuilder.Label(resultPanel.transform, "", 34, Center, new Vector2(0, 170), new Vector2(1600, 460));
        UIBuilder.MenuButton(resultPanel.transform, "COPY RESULT", new Vector2(-340, -260), new Vector2(480, 140), CopyResult);
        UIBuilder.MenuButton(resultPanel.transform, "BACK TO TITLE", new Vector2(340, -260), new Vector2(560, 140), ShowTitle);
        UIBuilder.MenuButton(resultPanel.transform, "NEXT SEASON", new Vector2(0, -420), new Vector2(560, 140), StartNextSeason);

        eventPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.92f)).gameObject;
        eventTitleText = UIBuilder.Label(eventPanel.transform, "", 64, Center, new Vector2(0, 330), new Vector2(1400, 120));
        eventBodyText = UIBuilder.Label(eventPanel.transform, "", 40, Center, new Vector2(0, 120), new Vector2(1500, 300));
        eventButtonA = UIBuilder.MenuButton(eventPanel.transform, "A", new Vector2(0, -60), new Vector2(1100, 140), () => ChooseEvent(0));
        eventButtonB = UIBuilder.MenuButton(eventPanel.transform, "B", new Vector2(0, -230), new Vector2(1100, 140), () => ChooseEvent(1));
        eventContinueButton = UIBuilder.MenuButton(eventPanel.transform, "CONTINUE", new Vector2(0, -230), new Vector2(520, 140), ContinueFromEvent).gameObject;
        eventContinueButton.SetActive(false);

        pausePanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.85f)).gameObject;
        UIBuilder.Label(pausePanel.transform, "Paused", 90, Center, new Vector2(0, 280), new Vector2(1400, 160));
        UIBuilder.Label(pausePanel.transform, "Quitting goes back to the title. Your career resumes from the last save.", 36, Center, new Vector2(0, 100), new Vector2(1400, 120));
        UIBuilder.MenuButton(pausePanel.transform, "RESUME", new Vector2(0, -60), new Vector2(520, 150), TogglePause);
        UIBuilder.MenuButton(pausePanel.transform, "QUIT TO TITLE", new Vector2(0, -240), new Vector2(560, 150), AskQuit);
        difficultyButton = UIBuilder.MenuButton(pausePanel.transform, "DIFFICULTY", new Vector2(-300, -400), new Vector2(520, 130), CycleDifficulty);
        handedButton = UIBuilder.MenuButton(pausePanel.transform, "HANDED", new Vector2(300, -400), new Vector2(520, 130), ToggleHanded);
        UIBuilder.MenuButton(pausePanel.transform, "PHOTO", new Vector2(-600, -240), new Vector2(420, 150), TakePhoto);
        pauseNote = UIBuilder.Label(pausePanel.transform, "", 30, Center, new Vector2(0, 185), new Vector2(1400, 50));
        pausePanel.SetActive(false);

        confirmPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.95f)).gameObject;
        UIBuilder.Label(confirmPanel.transform, "Leave this match?", 70, Center, new Vector2(0, 200), new Vector2(1400, 120));
        UIBuilder.Label(confirmPanel.transform, "A career is saved after each match, so you can continue it from the title. The match in progress is lost.", 36, Center, new Vector2(0, 40), new Vector2(1400, 200));
        UIBuilder.MenuButton(confirmPanel.transform, "LEAVE", new Vector2(-300, -180), new Vector2(420, 140), ShowTitle);
        UIBuilder.MenuButton(confirmPanel.transform, "STAY", new Vector2(300, -180), new Vector2(420, 140), CancelQuit);
        confirmPanel.SetActive(false);

        talkPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.92f)).gameObject;
        UIBuilder.Label(talkPanel.transform, "Half time: one talk for the second half", 60, Center, new Vector2(0, 360), new Vector2(1500, 120));
        UIBuilder.MenuButton(talkPanel.transform, "HIT HARDER", new Vector2(-340, 120), new Vector2(560, 130), () => PickTalk(0));
        UIBuilder.MenuButton(talkPanel.transform, "FRESH LEGS", new Vector2(340, 120), new Vector2(560, 130), () => PickTalk(1));
        UIBuilder.MenuButton(talkPanel.transform, "FEINT NOW", new Vector2(-340, -40), new Vector2(560, 130), () => PickTalk(2));
        UIBuilder.MenuButton(talkPanel.transform, "KEEP CALM", new Vector2(340, -40), new Vector2(560, 130), () => PickTalk(3));
        talkPanel.SetActive(false);

        offseasonPanel =UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.94f)).gameObject;
        UIBuilder.Label(offseasonPanel.transform, "Off-season", 60, Center, new Vector2(0, 480), new Vector2(1600, 90));
        UIBuilder.Label(offseasonPanel.transform, "Rookie draft (free, one signing):", 36, Center, new Vector2(0, 400), new Vector2(1600, 60));
        UIBuilder.Label(offseasonPanel.transform, "Transfer window (one signing, costs money):", 36, Center, new Vector2(0, 200), new Vector2(1600, 60));
        UIBuilder.Label(offseasonPanel.transform, "Club: physio and stadium", 36, Center, new Vector2(0, -40), new Vector2(1600, 60));
        for (int i = 0; i < 3; i++)
        {
            int index = i;
            rookieButtons[i] = UIBuilder.MenuButton(offseasonPanel.transform, "ROOKIE", new Vector2(-600 + 600 * i, 300), new Vector2(540, 120), () => SignRookie(index));
            offerButtons[i] = UIBuilder.MenuButton(offseasonPanel.transform, "OFFER", new Vector2(-600 + 600 * i, 100), new Vector2(540, 120), () => SignOffer(index));
        }
        physioButton = UIBuilder.MenuButton(offseasonPanel.transform, "HIRE PHYSIO", new Vector2(-300, -150), new Vector2(540, 120), BuyPhysio);
        stadiumButton = UIBuilder.MenuButton(offseasonPanel.transform, "STADIUM", new Vector2(300, -150), new Vector2(540, 120), BuyStadium);
        offseasonText = UIBuilder.Label(offseasonPanel.transform, "", 30, Center, new Vector2(0, -290), new Vector2(1600, 110));
        UIBuilder.MenuButton(offseasonPanel.transform, "CONTINUE", new Vector2(0, -420), new Vector2(460, 130), ContinueFromOffseason);
        offseasonPanel.SetActive(false);

        tossPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.92f)).gameObject;
        UIBuilder.Label(tossPanel.transform, "Call the coin toss", 70, Center, new Vector2(0, 260), new Vector2(1400, 120));
        UIBuilder.MenuButton(tossPanel.transform, "HEADS", new Vector2(-300, -20), new Vector2(460, 150), () => PickToss(true));
        UIBuilder.MenuButton(tossPanel.transform, "TAILS", new Vector2(300, -20), new Vector2(460, 150), () => PickToss(false));
        tossPanel.SetActive(false);

        practicePanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.9f)).gameObject;
        UIBuilder.Label(practicePanel.transform, "Practice Drills", 70, Center, new Vector2(0, 360), new Vector2(1400, 120));
        practiceText = UIBuilder.Label(practicePanel.transform, "", 34, Center, new Vector2(0, 110), new Vector2(1600, 340));
        for (int i = 0; i < Drills.All.Length; i++)
        {
            int index = i;
            drillButtons[i] = UIBuilder.MenuButton(practicePanel.transform, Drills.All[i].Title,
                new Vector2(i % 2 == 0 ? -340 : 340, i < 2 ? -170 : -310), new Vector2(560, 120), () => StartDrill(index));
        }
        dummyButton = UIBuilder.MenuButton(practicePanel.transform, "DUMMY DEFENCE: OFF", new Vector2(-340, -440), new Vector2(460, 130), ToggleDummy);
        UIBuilder.MenuButton(practicePanel.transform, "BACK", new Vector2(340, -440), new Vector2(420, 130), ShowTitle);
        practicePanel.SetActive(false);

        boardPanel = UIBuilder.Panel(canvas, new Color(0f, 0f, 0f, 0.9f)).gameObject;
        UIBuilder.Label(boardPanel.transform, "Local Board", 70, Center, new Vector2(0, 400), new Vector2(1400, 120));
        nameInput = MakeInputField(boardPanel.transform, new Vector2(-250, 290), new Vector2(900, 110));
        UIBuilder.MenuButton(boardPanel.transform, "SAVE NAME", new Vector2(550, 290), new Vector2(380, 110), SaveBoardName);
        boardText = UIBuilder.Label(boardPanel.transform, "", 34, Center, new Vector2(0, -20), new Vector2(1600, 560));
        UIBuilder.MenuButton(boardPanel.transform, "BACK", new Vector2(0, -420), new Vector2(420, 130), ShowTitle);
        boardPanel.SetActive(false);

        ApplyHandedness();
        RefreshPauseOptions();
    }

    void SetOnly(GameObject active)
    {
        titlePanel.SetActive(active == titlePanel);
        creationPanel.SetActive(active == creationPanel);
        storyPanel.SetActive(active == storyPanel);
        reportPanel.SetActive(active == reportPanel);
        fixturesPanel.SetActive(active == fixturesPanel);
        squadPanel.SetActive(active == squadPanel);
        if (offseasonPanel != null) offseasonPanel.SetActive(active == offseasonPanel);
        quickPanel.SetActive(active == quickPanel);
        hud.SetActive(active == hud);
        resultPanel.SetActive(active == resultPanel);
        recordsPanel.SetActive(active == recordsPanel);
        practicePanel.SetActive(active == practicePanel);
        boardPanel.SetActive(active == boardPanel);
        if (eventPanel != null) eventPanel.SetActive(active == eventPanel);
        if (settingsPanel != null) settingsPanel.SetActive(active == settingsPanel);
        if (settingsPage2 != null) settingsPage2.SetActive(active == settingsPage2);
        if (settingsPage3 != null) settingsPage3.SetActive(active == settingsPage3);
        if (creditsPanel != null) creditsPanel.SetActive(active == creditsPanel);
        if (glossaryPanel != null) glossaryPanel.SetActive(active == glossaryPanel);
        if (confirmPanel != null && active != confirmPanel && active != hud) confirmPanel.SetActive(false);

        // Menus pop in: each new screen starts a little small and grows to full size. Off in reduced motion, and never for the match HUD.
        if (active != null && active != hud && !Settings.ReduceMotion) { popTarget = active.transform; popLeft = 0.18f; }

        // The screen stays on only during a match, so menus still let the phone sleep.
        Screen.sleepTimeout = active == hud ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting;
    }

    void ShowSettings()
    {
        RefreshSettingsText();
        SetOnly(settingsPanel);
    }

    void ToggleSetting(int which)
    {
        switch (which)
        {
            case 0: Settings.Music = !Settings.Music; break;
            case 1: Settings.Sound = !Settings.Sound; break;
            case 2: Settings.Vibration = !Settings.Vibration; break;
            case 3:
                Settings.LowEnd = !Settings.LowEnd;
                Application.targetFrameRate = FrameRate();
                break;
            case 4: Settings.CycleKit(); break;
            case 5: Settings.CycleMusicVolume(); break;
            case 6: Settings.CycleEffectsVolume(); break;
            case 7: Settings.StrongHaptics = !Settings.StrongHaptics; break;
            case 8: Settings.CycleTextSize(); break;
            case 9: Settings.ColorBlind = !Settings.ColorBlind; break;
            case 10: Settings.Subtitles = !Settings.Subtitles; break;
            case 11: Settings.ScreenShake = !Settings.ScreenShake; break;
            case 12: Settings.CameraFollow = !Settings.CameraFollow; break;
            case 13: Settings.CyclePace(); break;
            case 14: Settings.CaptainFiery = !Settings.CaptainFiery; break;
            case 15: Settings.ReduceMotion = !Settings.ReduceMotion; break;
            case 16: Settings.HighContrast = !Settings.HighContrast; ApplyContrast(); break;
            case 17: Settings.TackleSlow = !Settings.TackleSlow; break;
            case 18: Settings.SkipTips = !Settings.SkipTips; break;
            case 19: Settings.BatterySaver = !Settings.BatterySaver; Application.targetFrameRate = FrameRate(); break;
            case 20: Settings.LineSpacing = !Settings.LineSpacing; ApplySpacing(); break;
            case 21: Settings.FestivalReminder = !Settings.FestivalReminder; break;
        }
        sfx?.ApplySettings();
        RescaleText();
        RefreshSettingsText();
    }

    void RefreshSettingsText()
    {
        settingsText.text = Settings.Summary;
        if (settingsText2 != null) settingsText2.text = Settings.Summary + "\n" + saveNote;
        if (settingsText3 != null) settingsText3.text = Settings.ExtraSummary + "\n" + saveNote;
    }

    void ShowSettingsPage2()
    {
        RefreshSettingsText();
        SetOnly(settingsPage2);
    }

    void ShowSettingsPage3()
    {
        RefreshSettingsText();
        SetOnly(settingsPage3);
    }

    void ShowCredits() => SetOnly(creditsPanel);

    void ShowGlossary() => SetOnly(glossaryPanel);

    // Advances the menu pop-in: the screen grows from 96 to 100 per cent over 0.18 seconds.
    void UpdatePop()
    {
        if (popTarget == null) return;
        popLeft = Mathf.Max(0f, popLeft - Time.unscaledDeltaTime);
        popTarget.localScale = Vector3.one * Mathf.Lerp(0.96f, 1f, 1f - popLeft / 0.18f);
        if (popLeft <= 0f) popTarget = null;
    }

    // Line spacing for everyone who needs it: more room between lines.
    void ApplySpacing()
    {
        foreach (Text t in FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            t.lineSpacing = Settings.LineSpacing ? 1.4f : 1f;
    }

    // A simple trophy drawn from UI blocks, on the title screen.
    void BuildTrophy(Transform parent)
    {
        Color gold = new Color(0.95f, 0.75f, 0.2f);
        RectTransform t = UIBuilder.Rect(parent, new Vector2(0.5f, 0.5f), new Vector2(660, 150), new Vector2(200, 300));
        TrophyBlock(t, new Vector2(0, -130), new Vector2(150, 26), gold); // base
        TrophyBlock(t, new Vector2(0, -85), new Vector2(26, 70), gold);   // stem
        TrophyBlock(t, new Vector2(0, 0), new Vector2(130, 110), gold);   // cup
        TrophyBlock(t, new Vector2(-78, 10), new Vector2(34, 60), gold);  // left handle
        TrophyBlock(t, new Vector2(78, 10), new Vector2(34, 60), gold);   // right handle
    }

    void TrophyBlock(Transform parent, Vector2 pos, Vector2 size, Color c)
    {
        RectTransform rt = UIBuilder.Rect(parent, new Vector2(0.5f, 0.5f), pos, size);
        rt.gameObject.AddComponent<Image>().color = c;
    }

    // Each match gets its own random source, seeded from a code shown on the pause menu.
    void SeedMatch()
    {
        matchSeed = Random.Range(100000, 999999);
        MatchRandom.Seed(matchSeed);
    }

    static string SeedCode(int seed) => "KB-" + seed.ToString("X");

    // A rookie from the draft is young (17 to 19). Potential is rolled by PlayerData.Create.
    PlayerData YoungPlayer()
    {
        PlayerData p = PlayerData.Create();
        p.Age = Random.Range(17, 20);
        return p;
    }

    // Frame rate: 30 for low-end, battery saver, or a phone that could not hold 40 frames a second.
    int FrameRate() => Settings.LowEnd || Settings.BatterySaver || autoLowFps ? 30 : 60;

    // Checked every three seconds. A phone that averages under 40 frames a second drops to 30 for smoother play.
    void UpdateFrameRate()
    {
        if (autoLowFps || Settings.LowEnd || Settings.BatterySaver) return;
        fpsTime += Time.unscaledDeltaTime;
        fpsFrames++;
        if (fpsTime < 3f) return;
        float avgFps = fpsFrames / fpsTime;
        fpsTime = 0f;
        fpsFrames = 0;
        if (avgFps < 40f)
        {
            autoLowFps = true;
            Application.targetFrameRate = 30;
        }
    }

    // Copies device and settings details to the clipboard for a bug report. Nothing is sent by the game.
    void CopyBugReport()
    {
        string report = "Kabaddi: Tamil Nadu Cup bug report\n" +
            $"Device: {SystemInfo.deviceModel}, {SystemInfo.operatingSystem}\n" +
            $"Memory: {SystemInfo.systemMemorySize} MB, graphics: {SystemInfo.graphicsDeviceName}\n" +
            $"Game version: {Application.version}\n" +
            "Settings:\n" + Settings.Summary + "\n" + Settings.ExtraSummary + "\n" +
            "What happened: ";
        GUIUtility.systemCopyBuffer = report;
        saveNote = "Bug report copied. Paste it into your message to the developer. Nothing was sent.";
        RefreshSettingsText();
    }

    // Writes the lifetime stats to a CSV file in the app's own storage (not the gallery). Nothing is sent.
    void ExportStatsCsv()
    {
        try
        {
            RecordBook b = Records.Book;
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("stat,value");
            sb.AppendLine($"matches_played,{b.matchesPlayed}");
            sb.AppendLine($"matches_won,{b.matchesWon}");
            sb.AppendLine($"lifetime_tags,{b.lifetimeTags}");
            sb.AppendLine($"biggest_raid,{b.biggestRaid}");
            sb.AppendLine($"most_tags_in_raid,{b.mostTagsInRaid}");
            sb.AppendLine($"seasons_completed,{b.seasonsCompleted}");
            sb.AppendLine($"championships,{b.championships}");
            sb.AppendLine($"best_gauntlet,{b.bestGauntlet}");
            sb.AppendLine($"best_time_attack,{b.bestTimeAttack}");
            sb.AppendLine($"best_survival,{b.bestSurvival}");
            foreach (int w in b.seasonWins) sb.AppendLine($"season_wins,{w}");
            string file = Application.persistentDataPath + "/kabaddi_stats.csv";
            System.IO.File.WriteAllText(file, sb.ToString());
            saveNote = "Stats saved to the app's storage as kabaddi_stats.csv (not your gallery).";
        }
        catch (System.Exception e)
        {
            saveNote = "Could not save the stats file: " + e.Message;
        }
        RefreshSettingsText();
    }

    // Two taps: the first arms it, the second deletes every save, record and setting on this phone.
    void EraseAllData()
    {
        if (!eraseArmed)
        {
            eraseArmed = true;
            saveNote = "Tap ERASE ALL DATA again to delete every career, record and setting on this phone. This cannot be undone.";
            RefreshSettingsText();
            return;
        }
        eraseArmed = false;
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Records.Reset();
        Application.targetFrameRate = 60;
        sfx?.ApplySettings();
        ShowTitle();
    }

    void ReplayTutorial() => ShowStory(Story.Tutorial, ShowSettings);

    void ExportSave()
    {
        string code = SaveSystem.Export();
        if (code == "") saveNote = "Nothing to export in this slot yet.";
        else
        {
            GUIUtility.systemCopyBuffer = code;
            saveNote = "Save copied. Keep it somewhere safe; paste it back with IMPORT SAVE.";
        }
        RefreshSettingsText();
    }

    void ImportSave()
    {
        Tournament c = SaveSystem.Import(importInput.text);
        if (c == null) saveNote = "That text is not a valid career save.";
        else
        {
            SaveSystem.Save(c);
            importInput.text = "";
            saveNote = $"Career imported into slot {SaveSystem.Slot + 1}.";
        }
        RefreshSettingsText();
    }

    void CycleSlot()
    {
        SaveSystem.Slot = (SaveSystem.Slot + 1) % SaveSystem.Slots;
        ShowTitle();
    }

    // Leaving a career asks first. Quick matches leave straight away.
    void AskQuit()
    {
        if (career == null || quickMode) { ShowTitle(); return; }
        pausePanel.SetActive(false);
        confirmPanel.SetActive(true);
    }

    void CancelQuit()
    {
        confirmPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    void ShowRecords()
    {
        recordsText.text = Records.Text() + "\n" + Achievements.Text();
        SetOnly(recordsPanel);
    }

    // Only touches the UI when something changed, so the game doesn't build new strings every frame.
    int hudYourScore = -1, hudTheirScore = -1, hudSeconds = -1;
    string hudInstruction, hudEvent, hudTimeout, hudSub;
    bool hudTagShown, hudTackleShown;
    bool hudButtonsSet;
    float clapLeft, scorePunch, secondBuzz;   // crowd clap timer, score punch, second vibration pulse
    GameObject settingsPage3, creditsPanel;
    Text settingsText3, pauseNote, tipText;
    bool eraseArmed, autoLowFps;   // ERASE ALL DATA is two taps; autoLowFps drops to 30 on a slow phone
    GameObject splashPanel, glossaryPanel;
    float splashLeft = 1.8f;
    Transform popTarget;
    float popLeft;
    int matchSeed;
    float fpsTime;
    int fpsFrames;
    readonly System.Collections.Generic.Dictionary<Text, Color> savedTextColours = new System.Collections.Generic.Dictionary<Text, Color>();

    void RefreshHud()
    {
        if (match.YourScore != hudYourScore || match.TheirScore != hudTheirScore)
        {
            hudYourScore = match.YourScore;
            hudTheirScore = match.TheirScore;
            scorePunch = 1f;
            sfx.SetCrowdLevel(Mathf.Max(1f - Mathf.Clamp01(Mathf.Abs(match.YourScore - match.TheirScore) / 6f), match.RoarLevel / 5f));
            scoreText.text = quickMode
                ? (gauntlet ? $"Gauntlet round {gauntletRound}    YOU {hudYourScore} - {hudTheirScore} {quickOpponentCity.ToUpper()}"
                    : $"Quick match    YOU {hudYourScore} - {hudTheirScore} {quickOpponentCity.ToUpper()}")
                : $"{career.RoundLabel}    YOU {hudYourScore} - {hudTheirScore} {career.CurrentOpponent.City.ToUpper()}";
        }

        if (match.Instruction != hudInstruction)
        {
            hudInstruction = match.Instruction;
            infoText.text = hudInstruction;
        }

        if (match.LastEvent != hudEvent)
        {
            hudEvent = match.LastEvent;
            eventText.text = hudEvent;
            // Key moments get a bigger caption for two seconds.
            bool bigMoment = hudEvent.Contains("scored") || hudEvent.Contains("SUPER") || hudEvent.Contains("MEGA")
                || hudEvent.Contains("ALL-OUT") || hudEvent.Contains("Great tackle") || hudEvent.Contains("OUT OF BOUNDS")
                || hudEvent.Contains("DOUBLE") || hudEvent.Contains("CAPTAIN") || hudEvent.Contains("DO-OR-DIE");
            eventText.fontSize = Mathf.RoundToInt((bigMoment ? 64 : 40) * Settings.TextScale);
            captionLeft = bigMoment ? 2f : 0f;
        }
        if (captionLeft > 0f && (captionLeft -= Time.unscaledDeltaTime) <= 0f)
            eventText.fontSize = Mathf.RoundToInt(40 * Settings.TextScale);

        bool yourRaid = match.Phase == MatchPhase.YourRaid;
        bool theirRaid = match.Phase == MatchPhase.TheirRaid;
        bool inRaid = yourRaid || theirRaid;

        int seconds = inRaid ? Mathf.CeilToInt(Mathf.Max(0f, match.RaidTimeLeft) * 10f) : -2; // in tenths of a second
        int bars = inRaid ? Mathf.Clamp(Mathf.CeilToInt(match.BreathFraction * 10f), 0, 10) : 0;
        int key = inRaid ? seconds * 11 + bars : -2;
        if (key != hudSeconds)
        {
            hudSeconds = key;
            timerText.text = inRaid ? BreathText(seconds / 10f, bars) : "";
        }

        if (!hudButtonsSet || yourRaid != hudTagShown || theirRaid != hudTackleShown)
        {
            hudButtonsSet = true;
            hudTagShown = yourRaid;
            hudTackleShown = theirRaid;
            tagButton.SetActive(yourRaid);
            feintButton.SetActive(yourRaid);
            tackleButton.SetActive(theirRaid);
            ankleButton.SetActive(theirRaid);
        }

        if (talkPanel.activeSelf && !match.HalfTimeTalkOpen) talkPanel.SetActive(false);
        if (match.HalfTimeTalkOpen && !talkPanel.activeSelf) talkPanel.SetActive(true);
        bool huddle = match.YourRaidNext;
        if (yourRaid) Hint("raid", "Steer LEFT and RIGHT. TAG a defender in reach, then get back before the tackle.");
        if (theirRaid) Hint("defend", "Steer to shadow the raider, and press TACKLE when he is close.");
        if (huddle) Hint("huddle", "Before your raid: SUB RAIDER brings a fresh raider, PLAN picks ATTACK, BALANCED or SAFE.");
        if (match.Phase == MatchPhase.Formation) Hint("formation", "Pick a defence: WIDE spreads your defenders, TIGHT packs them in close.");
        huddleSubButton.SetActive(huddle);
        planButton.SetActive(huddle);
        callButton.SetActive(yourRaid && match.CaptainCallReady);
        undoButton.SetActive(match.CanUndo);
        if (huddle)
        {
            string plan = "PLAN: " + match.PlanName;
            if (plan != hudPlan) { hudPlan = plan; planButton.GetComponentInChildren<Text>().text = plan; }
            bool subsOpen = match.SubsLeft > 0 && nextBench < bench.Count;
            string raiderSub = subsOpen ? $"SUB RAIDER ({match.SubsLeft})" : "NO SUBS";
            if (raiderSub != hudRaiderSub) { hudRaiderSub = raiderSub; huddleSubButton.GetComponentInChildren<Text>().text = raiderSub; }
        }
        string streak = quickMode && quickKind == 1 ? $"Time left: {Mathf.CeilToInt(Mathf.Max(0f, timeAttackLeft))}s    Points: {match.YourScore}"
            : quickMode && quickKind == 2 ? $"Raids stopped: {match.RaidsStopped}    Lives left: {match.LivesLeft}"
            : $"Empty raids in a row: {match.EmptyStreak}    Revival: {(match.RevivalAvailable ? "ready" : "used")}" +
            (quickMode ? "" : $"\n{match.WeatherName} weather, {match.CourtName} court");
        streak += "\n" + match.MomentumText + "    Roar " + new string('|', match.RoarLevel) + (yourRaid ? $"    Combo {match.TagsThisRaid}" : "");
        if (streak != hudStreak) { hudStreak = streak; streakText.text = streak; }

        bool formation = match.Phase == MatchPhase.Formation;
        if (formation != formationPanel.activeSelf)
        {
            formationPanel.SetActive(formation);
            if (formation) ShowFormationPreview();
        }
        if (formation)
        {
            string timeoutState = match.TimeoutCalled ? "TIMEOUT CALLED"
                : match.TimeoutsLeft > 0 ? $"TIMEOUT ({match.TimeoutsLeft} left)" : "NO TIMEOUTS LEFT";
            if (timeoutState != hudTimeout)
            {
                hudTimeout = timeoutState;
                timeoutButton.GetComponentInChildren<Text>().text = timeoutState;
                timeoutButton.interactable = match.TimeoutsLeft > 0 && !match.TimeoutCalled;
            }
            bool subsOpen = (match.SubsLeft > 0 || match.SubSuggested) && nextBench < bench.Count;
            string subState = subsOpen ? $"SUB ({match.SubsLeft} left)" : "NO SUBS LEFT";
            if (subState != hudSub)
            {
                hudSub = subState;
                subButton.GetComponentInChildren<Text>().text = subState;
                subButton.interactable = subsOpen;
            }
        }
    }

    // High contrast: text becomes pure white (button labels keep their own colour). Turning it off restores each colour.
    void ApplyContrast()
    {
        foreach (Text t in FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (t.GetComponentInParent<Button>() != null) continue;
            if (Settings.HighContrast)
            {
                if (!savedTextColours.ContainsKey(t)) savedTextColours[t] = t.color;
                t.color = Color.white;
            }
        }
        if (!Settings.HighContrast)
        {
            foreach (var pair in savedTextColours)
                if (pair.Key != null) pair.Key.color = pair.Value;
            savedTextColours.Clear();
        }
    }

    // Photo mode: hides the pause menu for one frame and saves the screen to the app's own storage.
    void TakePhoto() => StartCoroutine(PhotoRoutine());

    System.Collections.IEnumerator PhotoRoutine()
    {
        pausePanel.SetActive(false);
        yield return new WaitForEndOfFrame();
        string file = Application.persistentDataPath + "/kabaddi_photo_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
        ScreenCapture.CaptureScreenshot(file);
        yield return null;
        pausePanel.SetActive(true);
        pauseNote.text = "Photo saved in the app's storage (not your gallery).";
    }

    void TogglePause()
    {
        if (match == null || matchEnded) return;
        paused = !paused;
        if (paused && pauseNote != null) pauseNote.text = "Match code: " + SeedCode(matchSeed) + "  (same opponent and random events)";
        pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : (slowLeft > 0f ? 0.4f : 1f);
    }

    // Brings the next fit bench player on to defend. Two subs per match.
    void SubstituteDefender()
    {
        if (match == null || nextBench >= bench.Count) return;
        if (match.SubstituteDefender(bench[nextBench])) nextBench++;
    }

    void ShowPractice()
    {
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < Drills.All.Length; i++)
        {
            Drills.Drill d = Drills.All[i];
            bool done = Drills.Done(d.Id);
            drillButtons[i].GetComponentInChildren<Text>().text = d.Title + (done ? "  (passed)" : "");
            sb.AppendLine(d.Title + ": " + d.Goal);
        }
        practiceText.text = sb.ToString() + "\nEach drill is one short match. Passing one saves it.";
        SetOnly(practicePanel);
    }

    void StartDrill(int index)
    {
        career = null;
        quickKind = 0;
        quickMode = true;
        drillIndex = index;
        quickOpponentCity = "Drill";
        paused = false;
        bench = new System.Collections.Generic.List<PlayerData>();
        nextBench = 0;

        match?.Dispose();
        SeedMatch();
        match = new Match(PlayerData.Create(), PlayerData.Create(), "Drill", 0.6f, -1, Drills.Raids);
        match.SetDummy(dummyOn);
        ApplyLighting(false);
        match.OnEvent = OnMatchEvent;
        sfx.StartCrowd();
        matchEnded = false;
        Time.timeScale = 1f;

        hudYourScore = -1;
        hudTheirScore = -1;
        hudSeconds = -1;
        hudInstruction = null; hudTimeout = null; hudSub = null;
        hudEvent = null;
        hudButtonsSet = false;
        SetOnly(hud);
    }

    // The drill result, shown on the report. A passed drill is saved.
    string DrillNote()
    {
        Drills.Drill d = Drills.All[drillIndex];
        bool passed = Drills.Met(d, match);
        if (passed) Drills.MarkDone(d.Id);
        return "\n\n" + (passed ? "DRILL PASSED: " : "DRILL NOT MET: ") + d.Title + ". " + d.Goal;
    }

    void StartGauntlet()
    {
        gauntlet = true;
        gauntletRound = 1;
        career = null;
        StartGauntletRound();
    }

    // One round of the gauntlet: a random team, a little stronger each round. A loss ends the run.
    void StartGauntletRound()
    {
        quickMode = true;
        quickKind = 0;
        drillIndex = -1;
        paused = false;
        bench = new System.Collections.Generic.List<PlayerData>();
        nextBench = 0;
        quickOpponentCity = TNData.Pick(TNData.Cities);
        Team opponent = Team.Create(quickOpponentCity, 3);
        float difficulty = Mathf.Min(1.4f, 0.5f + 0.1f * gauntletRound) * Settings.DifficultyFactor;

        match?.Dispose();
        SeedMatch();
        match = new Match(PlayerData.Create(), PlayerData.Create(), opponent.Name, difficulty);
        match.OnEvent = OnMatchEvent;
        sfx.StartCrowd();
        matchEnded = false;
        Time.timeScale = 1f;

        hudYourScore = -1;
        hudTheirScore = -1;
        hudSeconds = -1;
        hudInstruction = null; hudTimeout = null; hudSub = null;
        hudEvent = null;
        hudButtonsSet = false;
        SetOnly(hud);
    }

    // After a season win the next season is one tier up; after a loss, the same tier again.
    void StartNextSeason()
    {
        if (career == null) { ShowTitle(); return; }
        int next = career.Champion ? Mathf.Min(2, career.Tier + 1) : career.Tier;
        pending = career.NextSeason(next);
        ShowOffseason(StartCareer);
    }

    void CycleDifficulty()
    {
        int next = (Settings.Difficulty + 1) % 3;
        if (next == 2 && !Settings.HardUnlocked) next = 0; // hard waits for the first cup win
        Settings.Difficulty = next;
        RefreshPauseOptions();
    }

    void ToggleHanded()
    {
        Settings.LeftHanded = !Settings.LeftHanded;
        ApplyHandedness();
        RefreshPauseOptions();
    }

    void RefreshPauseOptions()
    {
        difficultyButton.GetComponentInChildren<Text>().text = "DIFFICULTY: " + Settings.DifficultyName;
        handedButton.GetComponentInChildren<Text>().text = Settings.LeftHanded ? "LEFT-HANDED" : "RIGHT-HANDED";
    }

    // Right-handed (default): lane buttons bottom-left, action buttons bottom-right. Left-handed swaps them.
    void ApplyHandedness()
    {
        bool l = Settings.LeftHanded;
        Vector2 lanes = l ? new Vector2(1f, 0f) : Vector2.zero;
        Vector2 acts = l ? Vector2.zero : new Vector2(1f, 0f);
        PlaceRect(leftButton.gameObject, lanes, l ? new Vector2(-540, 160) : new Vector2(230, 160));
        PlaceRect(rightButton.gameObject, lanes, l ? new Vector2(-260, 160) : new Vector2(520, 160));
        PlaceRect(tagButton, acts, l ? new Vector2(230, 160) : new Vector2(-260, 160));
        PlaceRect(tackleButton, acts, l ? new Vector2(230, 160) : new Vector2(-260, 160));
        PlaceRect(feintButton, acts, l ? new Vector2(520, 160) : new Vector2(-540, 160));
    }

    static void PlaceRect(GameObject go, Vector2 anchor, Vector2 pos)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
    }

    // Shows where your four defenders stand for each formation, as a simple marker row.
    void ShowFormationPreview()
    {
        formationPreviewText.text = "Where your defenders stand (o = defender)\n" +
            PreviewRow("WIDE    ", match.FormationZs(DefenceFormation.Wide)) + "\n" +
            PreviewRow("BALANCED", match.FormationZs(DefenceFormation.Balanced)) + "\n" +
            PreviewRow("TIGHT   ", match.FormationZs(DefenceFormation.Tight));
    }

    static string PreviewRow(string label, float[] zs)
    {
        char[] row = new string('.', 24).ToCharArray();
        foreach (float z in zs)
            row[Mathf.Clamp(Mathf.RoundToInt((z + 5f) / 10f * 23f), 0, 23)] = 'o';
        return label + "  |" + new string(row) + "|";
    }

    void ShowBoard()
    {
        nameInput.text = Board.PlayerName;
        boardText.text = Board.Text();
        SetOnly(boardPanel);
    }

    void SaveBoardName()
    {
        Board.SetPlayerName(nameInput.text);
        nameInput.text = Board.PlayerName;
        boardText.text = Board.Text();
    }

    static InputField MakeInputField(Transform parent, Vector2 pos, Vector2 size, int limit = 16)
    {
        var go = new GameObject("NameInput", typeof(RectTransform), typeof(Image), typeof(InputField));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Center;
        rt.anchorMax = Center;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var image = go.GetComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0.15f);
        var input = go.GetComponent<InputField>();
        input.targetGraphic = image;
        Text text = UIBuilder.Label(go.transform, "", 40, Center, Vector2.zero, size - new Vector2(20, 10));
        text.alignment = TextAnchor.MiddleLeft;
        input.textComponent = text;
        input.characterLimit = limit;
        return input;
    }

    // Each career match is on a dry, wet or muddy court. Wet and muddy courts slow the raiders.
    void ApplyCourt(Match m)
    {
        int c = Random.Range(0, 3);
        if (c == 0) m.SetCourt("dry", 1f);
        else if (c == 1) m.SetCourt("wet", 0.92f);
        else m.SetCourt("muddy", 0.85f);
        bool windy = Random.value < 0.25f; // one match in four is windy
        m.SetWeather(windy ? "windy" : "clear", windy ? 0.85f : 1f);
    }

    // Huddle before your raid: bring the next fit bench player on to raid.
    void SubstituteRaider()
    {
        if (match == null || nextBench >= bench.Count) return;
        if (match.SubstituteRaider(bench[nextBench])) nextBench++;
    }

    void ChooseFormation(DefenceFormation f)
    {
        if (match != null) match.ChooseFormation(f);
    }

    // A dark outline keeps HUD text readable where it sits over the court.
    static void AddOutline(Text t)
    {
        var o = t.gameObject.AddComponent<Outline>();
        o.effectColor = new Color(0f, 0f, 0f, 0.9f);
        o.effectDistance = new Vector2(2f, -2f);
    }

    // Breath meter as text: ten cells that empty during a raid.
    static string BreathText(float seconds, int bars) =>
        "Breath\n[" + new string('#', bars) + new string('-', 10 - bars) + "] " + seconds.ToString("0.0") + "s";

    // ---------- Flow ----------

    void ShowTitle()
    {
        matchEnded = true;
        Time.timeScale = 1f;
        sfx?.StopCrowd();
        match?.Dispose();
        match = null;
        career = null;
        quickMode = false;
        drillIndex = -1;
        paused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (tipText != null) tipText.text = "Tip: " + Tips.Next();
        gauntlet = false;
        continueButton.SetActive(SaveSystem.HasSave);
        slotButton.GetComponentInChildren<Text>().text = $"SLOT {SaveSystem.Slot + 1}: " + (SaveSystem.HasSave ? "SAVED" : "EMPTY");
        if (confirmPanel != null) confirmPanel.SetActive(false);
        challengeLabel.text = Challenges.Describe() + Festivals.ReminderLine(System.DateTime.Now);
        statsLabel.text = Streak.Text() + "     " + Records.LifetimeText();
        SetOnly(titlePanel);
    }

    void CreateCareer()
    {
        if (SaveSystem.HasSave)
        {
            challengeLabel.text = "This slot already has a career. Continue it, or switch to an empty slot.";
            return;
        }
        Reroll();
        SetOnly(creationPanel);
    }

    void Reroll()
    {
        pending = new Tournament(TNData.RandomPersonName(), TNData.RandomVillage(), TNData.Pick(TNData.Cities));
        pending.ApplyPrestige(Records.Book.prestige);
        creationText.text =
            $"Name: {pending.PlayerName}\n" +
            $"Village: {pending.Village}\n" +
            $"Team: {pending.Home.Name}\n" +
            $"Manager: {pending.Home.Manager}\n" +
            $"Coach: {pending.Home.Coach}\n\n" +
            "Four league matches, then a semi-final and a final. One champion.";
    }

    void StartCareer()
    {
        career = pending;
        SaveSystem.Save(career);
        ShowStory(Story.Intro(career), () => ShowStory(Story.Tutorial,
            () => ShowSquad(() => ShowStory(Story.Briefing(career), StartMatch))));
    }

    void ContinueCareer()
    {
        career = SaveSystem.Load();
        if (career == null || career.Finished || !career.IsValid)
        {
            SaveSystem.Delete();
            ShowTitle();
            return;
        }
        ShowStory(Story.Briefing(career), StartMatch);
    }

    void StartMatch()
    {
        Streak.Touch();
        match?.Dispose();
        quickMode = false;
        drillIndex = -1;
        paused = false;
        Time.timeScale = 1f;
        bench = career.FitBench();
        nextBench = 0;
        SeedMatch();
        match = new Match(career.RaiderForMatch, career.Defender, career.CurrentOpponent.Name, career.Difficulty * career.MoraleFactor * Settings.DifficultyFactor,
            Scouting.WeakIndex(career.CurrentOpponent));
        match.OnEvent = OnMatchEvent;
        sfx.StartCrowd();
        matchEnded = false;

        ApplyCourt(match);
        match.SetHomeAdvantage(career.HomeBonus);
        match.SetCaptainStyle(Settings.CaptainFiery);
        ApplyLighting(Random.value < 0.25f);
        match.OpenToss();
        tossPanel.SetActive(true);
        // Reset the HUD cache so the new match's text is drawn.
        hudYourScore = -1;
        hudTheirScore = -1;
        hudSeconds = -1;
        hudInstruction = null; hudTimeout = null; hudSub = null;
        hudEvent = null;
        hudButtonsSet = false;
        SetOnly(hud);
    }

    void PickTalk(int pick)
    {
        match?.ChooseTalk(pick);
        talkPanel.SetActive(false);
    }

    void PickToss(bool heads)
    {
        match?.ChooseToss(heads);
        tossPanel.SetActive(false);
    }

    // Practice only: the defence stands still, so a drill can be rehearsed without a fight.
    void ToggleDummy()
    {
        dummyOn = !dummyOn;
        dummyButton.GetComponentInChildren<Text>().text = dummyOn ? "DUMMY DEFENCE: ON" : "DUMMY DEFENCE: OFF";
    }

    // About one match in four is at night: the sun is dimmed and the court is darker.
    void ApplyLighting(bool night)
    {
        if (sun == null)
        {
            foreach (Light l in FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (l.type == LightType.Directional) { sun = l; break; }
            }
            if (sun == null) return;
            dayIntensity = sun.intensity;
            dayAmbient = RenderSettings.ambientLight;
        }
        sun.intensity = night ? dayIntensity * 0.35f : dayIntensity;
        RenderSettings.ambientLight = night ? dayAmbient * 0.35f : dayAmbient;
    }

    // Shown on the report when this match beats your best biggest raid or most tags in one raid.
    string PersonalBestNote()
    {
        var b = Records.Book;
        if (b.matchesPlayed == 0) return "";
        string note = "";
        if (match.BiggestRaid > b.biggestRaid) note += $"\nNEW PERSONAL BEST: biggest raid, {match.BiggestRaid} points.";
        if (match.MostTagsInRaid > b.mostTagsInRaid) note += $"\nNEW PERSONAL BEST: most tags in one raid, {match.MostTagsInRaid}.";
        return note;
    }

    // The off-season screen: a free rookie, a paid transfer, and club purchases, before the new season starts.
    void ShowOffseason(System.Action next)
    {
        offseasonNext = next;
        rookieSigned = false;
        offerSigned = false;
        rookies = new System.Collections.Generic.List<PlayerData>();
        offers = new System.Collections.Generic.List<PlayerData>();
        for (int i = 0; i < 3; i++)
        {
            rookies.Add(YoungPlayer());
            offers.Add(PlayerData.Create());
        }
        RefreshOffseason("Sign one rookie and, if you can afford it, one transfer. Then continue.");
        SetOnly(offseasonPanel);
    }

    void RefreshOffseason(string message)
    {
        for (int i = 0; i < 3; i++)
        {
            PlayerData r = rookies[i];
            PlayerData o = offers[i];
            SetButtonText(rookieButtons[i], $"{r.Name} ({r.Total}, age {r.Age}, potential {r.Potential})");
            SetButtonText(offerButtons[i], $"{o.Name} ({o.Total}) Rs {Tournament.OfferCost(o)}");
            rookieButtons[i].interactable = !rookieSigned;
            offerButtons[i].interactable = !offerSigned && pending.Money >= Tournament.OfferCost(o);
        }
        SetButtonText(physioButton, pending.HasPhysio ? "PHYSIO HIRED" : "HIRE PHYSIO (Rs 200)");
        physioButton.interactable = !pending.HasPhysio;
        SetButtonText(stadiumButton, pending.StadiumLevel >= 2 ? "STADIUM AT MAX" : $"STADIUM LEVEL {pending.StadiumLevel + 1} (Rs {Tournament.StadiumCost(pending.StadiumLevel)})");
        stadiumButton.interactable = pending.StadiumLevel < 2;
        offseasonText.text = message + "\n" + $"Money: Rs {pending.Money}";
    }

    static void SetButtonText(Button b, string text)
    {
        Text t = b.GetComponentInChildren<Text>();
        t.text = text;
        t.fontSize = 30;
    }

    void SignRookie(int i)
    {
        if (rookieSigned || pending == null) return;
        rookieSigned = true;
        RefreshOffseason(pending.SignRookie(rookies[i]));
    }

    void SignOffer(int i)
    {
        if (offerSigned || pending == null) return;
        string message = pending.SignOffer(offers[i]);
        if (message.StartsWith("Signed")) offerSigned = true;
        RefreshOffseason(message);
    }

    void BuyPhysio() { if (pending != null) RefreshOffseason(pending.HirePhysio()); }
    void BuyStadium() { if (pending != null) RefreshOffseason(pending.UpgradeStadium()); }

    void ContinueFromOffseason()
    {
        System.Action next = offseasonNext;
        offseasonNext = null;
        offseasonPanel.SetActive(false);
        next?.Invoke();
    }

    // Plain-language captain mood for the squad screen.
    static string MoodName(int m) => m >= 2 ? "happy" : m >= 0 ? "fine" : m == -1 ? "unhappy" : "angry";

    void ShowQuickMenu()
    {
        SetOnly(quickPanel);
    }

    // A one-off match with random squads. Nothing is saved, and the career is not touched.
    void StartQuickMatch(float difficulty, int kind = 0)
    {
        // First time only: show the tutorial, then start the same match.
        if (PlayerPrefs.GetInt(GuideKey, 0) == 0)
        {
            PlayerPrefs.SetInt(GuideKey, 1);
            PlayerPrefs.Save();
            ShowStory(Story.Tutorial, () => StartQuickMatch(difficulty, kind));
            return;
        }

        career = null;
        quickMode = true;
        drillIndex = -1;
        paused = false;
        bench = new System.Collections.Generic.List<PlayerData>();
        nextBench = 0;
        quickOpponentCity = TNData.Pick(TNData.Cities);
        Team opponent = Team.Create(quickOpponentCity, 3);

        match?.Dispose();
        SeedMatch();
        match = new Match(PlayerData.Create(), PlayerData.Create(), opponent.Name, difficulty, -1, kind == 0 ? 6 : 999);
        match.SetSurvival(kind == 2 ? 5 : 0);
        match.SetCaptainStyle(Settings.CaptainFiery);
        ApplyLighting(Random.value < 0.25f);
        match.OpenToss();
        tossPanel.SetActive(true);
        quickKind = kind;
        timeAttackLeft = 180f;
        match.OnEvent = OnMatchEvent;
        sfx.StartCrowd();
        matchEnded = false;

        hudYourScore = -1;
        hudTheirScore = -1;
        hudSeconds = -1;
        hudInstruction = null; hudTimeout = null; hudSub = null;
        hudEvent = null;
        hudButtonsSet = false;
        SetOnly(hud);
    }

    void EndMatch()
    {
        matchEnded = true;
        Time.timeScale = 1f;
        sfx.StopCrowd();
        ApplyLighting(false);
        if (match.YourScore > match.TheirScore) sfx.PlayFanfare(false);

        if (quickMode)
        {
            if (gauntlet)
            {
                if (match.YourScore > match.TheirScore)
                {
                    gauntletRound++;
                    challengeNote = $"\n\nGAUNTLET: round {gauntletRound - 1} cleared. Next: round {gauntletRound}.";
                    ShowReport(StartGauntletRound);
                }
                else
                {
                    int cleared = gauntletRound - 1;
                    Records.AddGauntlet(cleared);
                    if (cleared >= 5) Achievements.Grant("gauntlet5");
                    Board.RecordGauntlet(cleared);
                    gauntlet = false;
                    challengeNote = $"\n\nGAUNTLET OVER: {cleared} round(s) cleared.";
                    ShowReport(ShowTitle);
                }
                return;
            }
            if (quickKind != 0)
            {
                if (quickKind == 1)
                {
                    Records.AddTimeAttack(match.YourScore);
                    challengeNote = $"\n\nTIME ATTACK: {match.YourScore} points in three minutes.";
                }
                else
                {
                    Records.AddSurvival(match.RaidsStopped);
                    challengeNote = $"\n\nSURVIVAL: {match.RaidsStopped} raids stopped.";
                }
                ShowReport(ShowTitle);
                return;
            }
            if (drillIndex >= 0)
            {
                challengeNote = DrillNote();
            }
            else
            {
                challengeNote = CheckChallenge(false) + PersonalBestNote();
                Records.AddMatch(match, match.YourScore > match.TheirScore);
                Achievements.Unlock(match, match.YourScore > match.TheirScore);
            }
            ShowReport(ShowTitle);
            return;
        }

        bool won = match.YourScore > match.TheirScore;
        string[] outro = Story.Outro(career, won, match.YourScore, match.TheirScore);
        career.RecordResult(won, match.YourScore, match.TheirScore);
        string best = PersonalBestNote();
        Records.AddMatch(match, won);
        Achievements.Unlock(match, won);
        challengeNote = CheckChallenge(true) + best;
        challengeNote += career.AddRaiderXp(2 + match.RaidPoints);

        if (career.Finished)
        {
            Records.AddSeason(career.Champion);
            Records.AddSeasonLog(career.ArchiveLine());
            Records.AddSeasonWins(career.Wins);
            if (career.Champion) { sfx.PlayFanfare(true); if (!Settings.BatterySaver) Confetti.Burst(camTransform.position + camTransform.forward * 4f); }
            Board.RecordSeason(career.Wins);
            if (career.Champion)
            {
                Records.AddTrophy($"{career.TierName} {System.DateTime.Now.Year}");
                Achievements.Grant("title");
                if (career.Wins == Tournament.TotalMatches) Achievements.Grant("perfect");
                if (career.Tier == 2) Records.AddPrestige();
            }
            SaveSystem.Delete();
            ShowStory(outro, () => ShowStory(Recap.Lines(career), ShowResult));
        }
        else
        {
            SaveSystem.Save(career);
            ShowStory(outro, () => ShowReport(() => ShowEvent(() => ShowEvent(() => ShowFixtures(() => ShowSquad(
                () => ShowStory(Story.Briefing(career), StartMatch)))), VillageEvent.Press(won))));
        }
    }

    // A line for the report if this match completed today's challenge. A career match also gets a training point.
    string CheckChallenge(bool careerMatch)
    {
        if (!Challenges.CompleteIfMet(match, out string title)) return "";
        if (careerMatch) career.AddTraining(1);
        return "\n\nCHALLENGE DONE: " + title + (careerMatch ? " (+1 training point)" : "");
    }

    void ShowReport(System.Action next)
    {
        reportText.text = match.ReportText() + challengeNote + Achievements.TakeNote();
        challengeNote = "";
        reportNext = next;
        SetOnly(reportPanel);
    }

    void ContinueFromReport()
    {
        System.Action next = reportNext;
        reportNext = null;
        next?.Invoke();
    }

    void ShowFixtures(System.Action next)
    {
        fixturesText.text = Challenges.Describe() + "\n" + Festivals.Countdown(System.DateTime.Now) + "\n" + career.FixturesText();
        fixturesNext = next;
        SetOnly(fixturesPanel);
    }

    void ContinueFromFixtures()
    {
        System.Action next = fixturesNext;
        fixturesNext = null;
        next?.Invoke();
    }

    void ShowSquad(System.Action next)
    {
        squadNext = next;
        squadNote = "";
        RefreshSquad();
        SetOnly(squadPanel);
    }

    void RefreshSquad()
    {
        var sb = new System.Text.StringBuilder();
        string points = career.TrainingPoints > 0
            ? $"Training points: {career.TrainingPoints}   (training applies to the captain)"
            : "No training points left. Win or play a match to earn more.";
        sb.AppendLine(points + $"   Money: Rs {career.Money}   Wages: Rs {career.WageBill} a match");
        sb.AppendLine($"Captain mood: {MoodName(career.Squad[career.Captain].Mood)}   Chemistry: {career.Chemistry}   Fans: {career.FanMood}");
        if (squadNote != "") sb.AppendLine(squadNote);
        sb.AppendLine();

        var lineup = career.Lineup();
        for (int i = 0; i < Tournament.Starters; i++)
        {
            PlayerData p = lineup[i];
            PlayerData regular = career.Squad[i];
            string captainTag = i == career.Captain ? "  [CAPTAIN]" : "";
            string subTag = p != regular ? "  [SUB for injured]" : "";
            string injuryTag = regular.Injured ? "  [INJURED]" : "";
            sb.AppendLine($"{p.Name}{captainTag}{subTag}{injuryTag}   {p.Role}   age {p.Age}");
            sb.AppendLine($"SPD {p.Speed}   BRE {p.Breath}   STR {p.Strength}   RAI {p.Raid}   DEF {p.Defence}");
        }
        squadText.text = sb.ToString();
    }

    void TrainStat(StatType s)
    {
        bool ok = career.Train(s);
        if (ok) sfx.PlayLevelUp();
        squadNote = (ok ? "Trained. " : "Can't train that now. ") + StatInfo(s);
        RefreshSquad();
    }

    // What each stat does in a match. Shown when a stat is tapped.
    static string StatInfo(StatType s)
    {
        if (s == StatType.Speed) return "SPEED: how fast the raider runs on a raid.";
        if (s == StatType.Breath) return "BREATH: how long the raider has before the raid ends.";
        if (s == StatType.Strength) return "STRENGTH: how hard the raider is to stop in a tackle.";
        if (s == StatType.Raid) return "RAID: how far the raider reaches to tag a defender.";
        return "DEFENCE: how often your defender's tackle lands.";
    }

    void CycleCaptain()
    {
        career.CycleCaptain();
        RefreshSquad();
    }

    void ContinueFromSquad()
    {
        SaveSystem.Save(career);
        System.Action next = squadNext;
        squadNext = null;
        next?.Invoke();
    }

    void ShowResult()
    {
        string[] ending = Story.Ending(career);
        resultBody = ending[0] + "\n" + ending[1] + "\n\n" + career.Home.Name + "\n" +
            $"Wins {career.Wins}   Losses {career.Losses}" + "\n" + career.SeasonCard() + Achievements.TakeNote();
        resultText.text = resultBody;
        SetOnly(resultPanel);
    }

    // Copies a one-line season summary to the clipboard, so the player can share it themselves.
    void CopyResult()
    {
        if (career == null) return;
        GUIUtility.systemCopyBuffer = Story.ShareCard(career);
        resultText.text = resultBody + "\n\nCopied. Paste it into any app to share.";
    }

    // Between matches: a village choice. Each option changes money, morale or training.
    void ShowEvent(System.Action next, VillageEvent e = null)
    {
        currentEvent = e ?? VillageEvent.Pick();
        eventNext = next;
        eventTitleText.text = currentEvent.Title;
        eventBodyText.text = currentEvent.Text;
        eventButtonA.GetComponentInChildren<Text>().text = currentEvent.Labels[0];
        eventButtonB.GetComponentInChildren<Text>().text = currentEvent.Labels[1];
        SetEventChoices(true);
        SetOnly(eventPanel);
    }

    void ChooseEvent(int option)
    {
        if (currentEvent == null || career == null) return;
        string result = VillageEvent.Apply(career, currentEvent, option);
        SaveSystem.Save(career);
        eventBodyText.text = result + $"\n\nMoney: Rs {career.Money}     Morale: {career.Morale}/100";
        SetEventChoices(false);
    }

    void SetEventChoices(bool choosing)
    {
        eventButtonA.gameObject.SetActive(choosing);
        eventButtonB.gameObject.SetActive(choosing);
        eventContinueButton.SetActive(!choosing);
    }

    void ContinueFromEvent()
    {
        currentEvent = null;
        System.Action next = eventNext;
        eventNext = null;
        next?.Invoke();
    }

    void ShowStory(string[] lines, System.Action done)
    {
        SetOnly(storyPanel);
        storyLines = lines;
        storyIndex = 0;
        storyDone = done;
        storyText.text = lines[0];
    }

    void NextStoryLine()
    {
        storyIndex++;
        if (storyIndex < storyLines.Length)
        {
            storyText.text = storyLines[storyIndex];
            return;
        }
        System.Action done = storyDone;
        storyDone = null;
        done?.Invoke();
    }
}
