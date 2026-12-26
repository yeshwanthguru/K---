# Kabaddi: Tamil Nadu Cup (prototype)

A playable Unity prototype. You create a career, play a five-match season with
randomly generated Tamil Nadu teams, managers and coaches, and try to win the cup.
Dialogue and UI are in English for now.

## What is in the prototype

- **Random career**: player name, village, home team, manager, coach and captain. REROLL gives new ones.
- **Tutorial**: a short coach briefing before your first match and your first quick match.
- **Season**: a five-team league (you and four Tamil Nadu cities). Each team plays four matches, and the top four go through to a semi-final and a final. The other teams' results are simulated, and the league table is on the fixtures page.
- **Squad**: seven players, four on court. Pick the captain and spend training points on the captain's stats.
- **Injuries**: a player who plays can get hurt (about 1 in 12 chance per match). An injured player sits out the next match, and a bench player comes in.
- **Village events**: between matches, a short choice that changes money, morale or training points. Money starts at Rs 1000.
- **Fixtures page**: results so far, upcoming opponents, morale, money and team news.
- **Save and continue**: the career is saved after every match. CONTINUE on the title screen resumes it. Finishing the season clears the save.
- **Endings**: four endings based on the season result: perfect season, champions, proud runner-up, or a long road home.
- **COPY RESULT**: copies a one-line season summary to the clipboard so you can share it yourself. Nothing is posted automatically.
- **Weekly challenge and festival cups**: one challenge a week, such as tagging 3 defenders in one raid. The Pongal Cup (January) and the Tamil New Year Cup (April) replace it on their dates. The title screen shows it, and completing it adds a tick.
- **Gauntlet**: one run from the title. Each round is a stronger random team; a loss ends the run.
- **Local board**: names typed in on this phone, with best gauntlet round and best season wins. Nothing is sent anywhere.
- **State tiers**: after winning a season, NEXT SEASON starts the next tier (village, district, state) with stronger opponents.
- **Practice**: four drills, each one short match with one goal (tag three in one raid, chain tags, stop a raid, all out). Passing one saves it.
- **Quick match**: one match against a random team on Easy, Normal or Hard. The career is not touched, but the record book and challenge still update.
- **Record book**: biggest raid, most tags in one raid, matches won, seasons and championships. Saved on the device.
- **Match rules**:
  - Alternating raids. You raid on odd rounds and defend on even rounds.
  - Raiding: steer LEFT/RIGHT, press TAG to touch a defender, then get back to your own side of the court.
  - Caught raiders are held for 2 seconds and revived once. A second catch scores for the defence.
  - Bonus line: a raid caught beyond the line gives the defence 2 points.
  - Super tackle: with three or fewer defenders left, a tackle gives the defence one extra point.
  - Chain tags: a second tag within two seconds adds a point, if the raid succeeds.
  - Do-or-die: after two empty raids in a row, the next raid must score, or the defence gets a point.
  - Super raid (3 or more tags, +1 point) and mega raid (5 or more tags, +2 points).
  - ALL-OUT: if every defender is tagged out, the raiding side gets 2 bonus points and the defence comes back on court.
  - Feint: a short burst that slows the defenders' chase and makes them tackle less.
  - Defence formation: before each of your defences, pick WIDE, BALANCED or TIGHT.
- Timeout: two per match, during the formation pick. It stops the 6-second clock so you can take your time. Keyboard: T.
- Substitute: during the formation pick, SUB brings a fresh bench defender on. Two per match. Keyboard: S.
- Pause: the PAUSE button or Esc. Resume, or quit to the title (your career resumes from the last save). The pause menu also sets difficulty (career and gauntlet) and left- or right-handed controls.
  - Breath meter: the raid timer shows how much breath is left.
- **Feel**: a slow-motion moment after an all-out or a big raid, a camera zoom on tags and scores, and a short shake and vibration on big moments.
- **Sound and music**: whistle, tag, tackle and score sounds, crowd noise, and a looping background tune. All are generated in code, so there are no audio files yet.
- **Settings**: music, sound, vibration and LOW-END MODE (caps the game at 30 frames per second on older phones).

Everything is built in code. You do not need to set up any prefabs or UI.

## Setup (Unity 6 LTS)

1. Install Unity Hub, then Unity 6 LTS with the **Android Build Support** module (it includes the SDK, NDK and JDK).
2. In Unity Hub, create a new project using the **3D (URP)** template. Name it `KabaddiGame`.
3. Copy the `Assets/Scripts` folder from this project into your project's `Assets` folder.
4. Open **Edit > Project Settings > Player** and set:
   - **Active Input Handling**: `Both`. The touch buttons and keyboard both need this.
   - **Other Settings > Package Name**: for example `com.yourname.kabaddi`.
   - **Other Settings > Minimum API Level**: `Android 7.0 (API 24)`.
   - **Resolution and Presentation > Default Orientation**: `Landscape Left`.
5. Open `SampleScene` (or any scene). You do not need to add anything to it.
6. Press Play. The game builds its own camera, court, UI and match.

If you are on Unity 2022 instead of Unity 6, change `LegacyRuntime.ttf` to `Arial.ttf` in `UIBuilder.cs`.

## Controls

- **Touch**: hold LEFT or RIGHT to steer. TAG, FEINT and TACKLE are the buttons on the right.
- **Keyboard (editor)**: A/D or the arrow keys to steer. Space for TAG or TACKLE. F for FEINT. 1, 2 and 3 to pick a defence formation.

## Test in the editor

- Play one match, then stop Play mode, press Play again, and use CONTINUE to check the save.
- Use the RECORDS button after a quick match to check the record book.
- Use SETTINGS to check that music, sound, vibration and LOW-END MODE switch on and off.

## Build the APK

1. **File > Build Profiles**, select **Android**, then press **Switch Platform**.
2. Under Android's settings, turn off **Build App Bundle (Google Play)** so Unity builds an `.apk`.
3. Connect your phone with USB debugging on, or skip this step.
4. Press **Build** (or **Build and Run**). Choose a folder for `KabaddiGame.apk`.
5. Copy the APK to your phone and install it. You may need to allow installs from unknown sources.

For Google Play later, you will need a release keystore and the App Bundle (`.aab`) instead of an APK. The listing text draft is in `PLAY_STORE_LISTING.md`.

## Known limits of this prototype

- Players are capsules, and the match is an arcade version of kabaddi. There is no physics-based contact yet.
- The slow-motion moment is a replay in slow motion, not a full replay.
- Opponents follow simple rules, and difficulty only changes how often they tackle.
- Sounds are simple generated tones, not real recordings.
- Starting a new career with PLAY replaces the saved one.
- The rival captain has a name and lines in the briefing, but no separate storyline yet.
- No Tamil language yet, and no commentary. No state tiers, online play, or cosmetic shop yet.
- Only defenders can be substituted, and only in the formation pick. AI teams do not call timeouts or subs. The pause menu has no difficulty or handedness options yet. A drawn match counts as a loss.
- This code has not been compiled in Unity. If you get compile errors, paste them and the fix will follow.

## Next steps

1. Compile and play one full season. Fix anything that breaks.
2. Tune the numbers that matter most on a real phone: injury rate, village event costs, and the revival hold time.
3. Add state-wide tiers.
4. Replace capsules with a simple kabaddi player model and animations.
5. Add Tamil dialogue and commentary.