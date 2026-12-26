# Kabaddi: Tamil Nadu Cup, feature list

[x] = done in the current build. [ ] = planned.

## Core match
- [x] Alternating raids, six per match
- [x] Raid steering, TAG, and TACKLE
- [x] Bonus line (caught beyond the line gives the defence 2 points)
- [x] All-out (every defender tagged out: 2 bonus points, defence revived)
- [x] Stats affect speed, raid time, tag reach, strength, and tackle chance
- [x] Super tackle (with three or fewer defenders left, a tackle gives an extra point)
- [x] Chain tags (a second tag within two seconds adds a point, if the raid succeeds)
- [x] Do-or-die (after two empty raids in a row, the next raid must score, or the defence gets a point)
- [x] Raider revival (a caught raider is held for 2 seconds and revived once; a second catch scores)
- [x] Feints (a FEINT button or F key on your raid: defenders chase slowly and tackle rarely for 1.2 seconds, then a 4-second recharge)
- [x] Defender formations (pick WIDE, BALANCED or TIGHT before each of your defences; 6 seconds to choose, keys 1/2/3 on a keyboard)
- [x] Timeouts (two per match, during the formation pick; stops the clock; TIMEOUT button or T key; AI teams do not call them)
- [x] Mid-match substitutions (two per match, defenders only, during the formation pick; SUB button or S key)
- [x] Tie-break shootout (level after six raids: five raids each with no revivals or all-outs, then a golden raid)
- [x] Pause menu (PAUSE button or Esc; resume or quit to title)
- [x] Pause menu options: difficulty (applies to career and gauntlet matches; quick matches keep their own buttons) and left- or right-handed controls
- [x] Replay after a big tag or an all-out (a slow-motion moment; no full replay yet)

## Career and season
- [x] Random career: player, village, team, manager, and coach (REROLL)
- [x] Five-match season: four league matches, then the final
- [x] Fixtures page between rounds
- [x] Match report (raids, points, tags, stops, all-outs, bonus, player of the match)
- [x] Save and continue after every match
- [x] Squad of seven, four starters, captain selection
- [x] Training points: one per match, spent on the captain's stats
- [x] Injuries (about 1 in 12 per player who played; the injured player sits out the next match and a bench player comes in)
- [x] Morale (up 10 after a win, down 10 after a loss)
- [x] Scouting (the briefing names the opponent's weak defender, who tackles half as often)
- [ ] Player cards with rarity tiers (later release)

## Story and characters
- [x] Intro, tutorial, and a briefing before each match
- [x] Outro after each match, based on the result
- [x] Rival captain (named in every briefing, with a line for the final; a fuller storyline is still to do)
- [x] Village events between matches (two choices each, changing money, morale or training points)
- [x] Choices that change morale with teammates, the coach, and rivals (team talk, coach's review, rival's taunt)
- [x] Four endings based on the season result (perfect season, champions, proud runner-up, long road home)

## Presentation
- [x] Court with centre line, bonus lines, and side lines
- [x] Generated sounds: whistle, tag, tackle, score, and crowd
- [x] HUD that updates only when values change
- [x] Generated background music: a 4-bar loop with random tempo and key each launch
- [x] Camera shake and phone vibration on scores and tackles
- [x] Settings screen: music, sound and vibration on or off, saved on the device
- [x] Screen stays on during a match and can sleep in menus
- [x] Camera zoom on tags and scores (a short lens zoom, not a full broadcast camera)
- [ ] Tamil commentary cards during key moments
- [ ] Team kits and a simple emblem for each city
- [ ] Real player models and animation

## Tournaments and records
- [x] Festival cups (Pongal Cup in January, Tamil New Year Cup in April; each replaces the weekly challenge on its dates)
- [x] Weekly challenges (one per week, shown on the title screen; a career match that completes it gives +1 training point)
- [x] Knockout bracket after the league (top four go through to a semi-final and a final; other teams' results are simulated)
- [x] State-wide tiers (village, district, state): a season win unlocks the next tier via NEXT SEASON; the tier adds to opponent strength
- [x] Local record book (biggest raid, most tags in one raid, matches won, seasons and championships)
- [x] Share card: COPY RESULT copies a one-line season summary to the clipboard (you share it yourself)

## Language and platform
- [x] English dialogue and UI
- [ ] Tamil dialogue and UI
- [x] Low-end phone mode and a 30 fps option (Settings > LOW-END MODE)
- [ ] Play Store listing, icon, and splash screen (listing text drafted in PLAY_STORE_LISTING.md; icon and splash still to make)

## Principles
- Offline first, no ads, no tracking, free to play.
- Original names, teams, players, and art. No licensed content.
- Any future purchases are cosmetic only and never change match results.

## Market roadmap (research, December 2026)

What the market shows, and what it means for us:
- **Kabaddi games already exist, and some are popular.** Some online kabaddi apps already exist. Other kabaddi apps offer chain tags, super raids, breath management, and leaderboards. Our angle is different: a Tamil Nadu career, offline play, and a Tamil-first experience.
- **Mobile dominates India.** Mobile was about 79% of India's gaming market revenue in 2025, and Indian mobile gaming is forecast to keep growing through 2034.
- **Vernacular content is a growth driver.** One report says over 55% of new gamers come from smaller cities, and local-language content drives consumption there. This supports our Tamil-first plan.
- **Players want bite-sized sessions and live content.** Sports games now offer weekly and monthly challenges, short career chunks that reward quickly, and unexpected events that change the season.
- **Monetization is still a gap.** Many Indian mobile games earn less per player than the market size suggests. We don't need to chase ads or pay-to-win, and our no-tracking principle is a selling point.

### Priority A: needed before a public launch
- [x] Quick match (one match, random teams, Easy, Normal, or Hard, no career needed)
- [x] Onboarding: a short English tutorial before the first quick match and the first career
- [ ] Tamil dialogue, UI, and commentary (the main differentiator) (deferred: English only for now)
- [ ] Online 1v1, starting with async matches (send a raid squad, see results later), then real-time later
- [ ] Offline season kept fully playable with no internet (a selling point we already have)

### Priority B: strong retention
- [x] Weekly live challenges and festival cups (date-based and local; no live server yet)
- [x] Chain tags (done in the core match; see above)
- [x] Super raids (3+ tags, +1 point) and mega raids (5+ tags, +2 points)
- [x] Breath meter that drains during a raid, tied to the breath stat (shown as text: Breath [#####-----])
- [x] Difficulty levels: Easy, Normal, Hard (quick match)
- [x] Practice drills with objectives (four drills, one short match each: tag three, chain tags, stop a raid, all out)
- [x] Local leaderboard on this phone (names typed in on the same device; best gauntlet round and best season wins; nothing is sent anywhere)
- [x] Village events that feel like manager career surprises: injuries, money problems, a rival's offer (money problems and a rival's offer are in; injuries are a separate feature)

### Priority C: later, after the core is proven
- [x] Raider styles with XP and unlockable perks (Balanced, Quick, Power; a perk every three levels; chosen on the squad screen)
- [x] Formation preview: before each defence, a marker row shows where your defenders stand for WIDE, BALANCED and TIGHT
- [ ] Physics-based contact (skipped: needs tuning on a phone, so not built blind)
- [x] Gauntlet mode: escalating rounds, one loss ends the run; best round kept in the record book
- [ ] Cosmetic kits and emblems, purchasable only as cosmetics
- [x] Share card with your season result (you share it yourself)

### Notes
- Competitors offer 3D graphics and real-time multiplayer. We don't need to match them on graphics at first. Our strengths are the Tamil Nadu setting, offline play, and a clear career story.
- Keep every feature original. We take the ideas (for example, live challenges and career surprises) but not any game's names, art, or licensed content.
## Build log: latest round
Built this round:
- Raider revival, slow-motion replay moments, camera zoom on tags and scores.
- Injuries with bench substitutes, village events with money, team money and news.
- Rival captain named and briefed, four endings, copy-to-clipboard share card.
- Low-end mode (30 fps) in Settings, and a Play Store listing draft.

Skipped this round, with reasons:
- Knockout bracket: the league has no results for the other teams, so a bracket would need a simulated league first.
- Physics-based contact: a rewrite of the match itself. It is too risky to ship without playing it on a phone.
- Festival cups and weekly challenges: they need a date system and content. Next round.
- State-wide tiers and practice levels: they need a second season structure. Later.
- Friends and local leaderboards: they need an online service. The local record book stands in for now.
- Raider styles with XP, gauntlet mode, player cards, and cosmetic kits: each needs its own design and content. Later.
- Real player models, team kits, and emblems: they need art I cannot create here.
- Tamil dialogue, UI, and commentary: deferred, English only for now.
- Online 1v1: waiting for your decision between async and real-time.

## Batch 1 of the 100-feature list (items 1 to 25)
Built:
- [x] 1. Timeout gives the next defence a tackle boost (+20%)
- [x] 2. Raider substitution in the longer huddle before your own raid (4 seconds)
- [x] 3. Empty-raid counter on the HUD
- [x] 4. Bonus point needs at least three defenders still on the mat (the game has four per side, so this is the scaled version of six of seven)
- [x] 5. Out of bounds: your raider stepping past the sideline ends the raid (defence +1)
- [x] 6. Defender stepping out during their raid gives the raiders +1 (once per raid)
- [x] 7. Half-time break after three raids (8 seconds)
- [x] 8. Raid clock shown in tenths of a second
- [x] 9. Revival-ready indicator on the HUD
- [x] 10. Raider slows 15% once less than 40% of breath is left
- [x] 11. Your defender tires after each catch (tackle chance drops, to no less than 70% of base)
- [x] 12. Dry, wet or muddy court per career match (wet and muddy slow raiders)
- [x] 14. Captain's call: once per match, doubles the points of one raid
- [x] 15. Plan per raid: BALANCED, ATTACK (faster raider, more AI tackles), SAFE (fewer AI tackles)
- [x] 16. Double feint: press FEINT twice within 0.6 seconds for a longer feint
- [x] 21. Injuries last two or three matches
- [x] 22. Physio village event shortens injuries by one match
- [x] 24. Rival storyline: a team you beat in the league says so before the rematch
- [x] 25. Fixtures page shows the current festival or weekly challenge (full calendar still to do)

Skipped in this batch, with reasons:
- [ ] 13. Crowd-noise meter: needs a change to the sound code, left for a later batch
- [ ] 17. Hand or foot touch: overlaps with the plan and the tag button, so it adds little
- [ ] 18. Lane preview before your raid: defenders always stand in the same places on a raid, so a preview tells you nothing new
- [ ] 19. Replay camera angles: needs camera work that can't be checked without Unity
- [ ] 20. Movement heatmap: belongs with the stats batch
- [ ] 23. Bench morale: needs playing-time tracking, which the game doesn't keep yet

## Batch 2 of the 100-feature list (items 26 to 50)
Built:
- [x] 26. Trophy case: each cup win is kept in the Record Book (last eight shown)
- [x] 27. Transfer market: Rs 300 for the better of two players, who takes the weakest bench spot
- [x] 28. Scouting report with the next opponent: strength, weak defender, and a note if you beat them
- [x] 29. Wages: each player's pay comes out of the money after every match
- [x] 30. Village academy: at the start of each season a local recruit replaces the weakest bench player
- [x] 31. Retire and mentor: once a season, a veteran on the bench retires and a rookie inherits his best stat
- [x] 32. Season goal, set at the start: top two, three wins, or reach the final (Rs 300 and +10 morale if met)
- [x] 33. Sponsor deal with a condition: Rs 300 only if the next match is won
- [x] 34. Prize money by round: league wins pay, semi-final and final win bonuses, more in a state cup
- [x] 35. Press conference after each match: praise, credit, or blame, with morale and fan effects
- [x] 36. Fan-support meter: up 10 after a win, down 10 after a loss, 0 to 100; home gate money depends on it
- [x] 37. Derby: the third league match is flagged DERBY and pays double for a win
- [x] 38. Weather: one match in four is windy, which slows your raider's steering
- [x] 39. Home advantage: on home ground your defence tackles a little better (more at higher tiers)
- [x] 40. Season summary card: wins, points for and against, fans, money and the season goal, shown on the result screen
- [x] 41. Local achievements list (11), shown in the Record Book, with unlocks in the match report
- [x] 42. Stat cap rises by one after every five training points, up to two
- [x] 43. Kit colours: six colours, one more unlocked every four wins; your team takes the chosen colour
- [x] 44. Prestige: a state cup win is kept, and each new career starts with a little extra on every stat for the captain
- [x] 45. Hard difficulty unlocks after the first cup win
- [x] 46. Daily streak from the device date, shown on the title screen (counts a day you start a match)
- [x] 47. Weekly leaderboard reset: the board keeps this week's columns and an all-time column (already in place)
- [x] 48. Perfect-season badge: a cup win with all six matches won
- [x] 49. Lifetime tag milestones: 50 and 100 tags unlock achievements
- [x] 50. Lifetime stats on the title screen (matches and tags)

Fixed in this batch (found while checking): two string literals in Game.cs had raw line breaks, which would not compile (practice drill text and the drill result note).

Not verified: nothing has been compiled. The economy numbers (prizes, wages, fan changes, sponsor, goal bonus) and the weather and home-advantage strength are first guesses to tune on a phone.

## Batch 3 of the 100-feature list (items 51 to 75)

- [x] 51. Colour-blind option: the rival team is orange instead of red
- [x] 52. Text size option: small, normal or large, applied to existing text without a restart
- [x] 53. Haptics option: LIGHT vibrates on scores, STRONG also on tackles (Unity's vibration call has no strength setting, so STRONG means more moments, not a stronger buzz)
- [x] 54. Screen-shake toggle
- [x] 55. Camera style: FIXED or FOLLOW (pans gently toward the raider)
- [x] 56. Replay the tutorial from settings (MORE page)
- [x] 57. Confirm before leaving a career (LEAVE or STAY)
- [x] 58. Undo a formation pick within one second (UNDO button)
- [x] 59. Stat explanations: tap a stat to read what it does (phones have no hover, so this is tap-to-explain)
- [x] 60. One-time hints the first time each control is met
- [x] 61. Subtitles for crowd and whistle cues (off by default)
- [x] 62. Safe-area layout for the match HUD, so notches and rounded corners don't cover buttons (untested on a device)
- [x] 63. Three save slots, shown and cycled on the title screen
- [x] 64. Export and import a career as a text code (copy to clipboard, paste to import)
- [x] 65. Low-end mode also makes text and UI about 10% smaller (a convenience, not a measured speed-up)
- [x] 66. Crowd sound follows the score: louder when close, quieter in a rout
- [x] 67. Three whistle sounds, picked at random
- [x] 68. Separate music and effects volume, in steps of 25%
- [x] 69. Village ambience loop (bird calls) under the music, on a fourth audio source
- [x] 70. Bigger captions for key moments (scores, super tackles, all-out, out of bounds, captain's call, do-or-die), for two seconds
- [ ] 71. Two-player pass-and-play on one phone: skipped. The match engine has one human side; a second player needs the other side controlled by hand, which is a larger change.
- [ ] 72. Hot-seat quick match: skipped for the same reason as 71.
- [ ] 73. Gauntlet for a pair of players: skipped for the same reason as 71.
- [x] 74. Time attack: most points in three minutes (quick match menu, best score in records)
- [x] 75. Survival defence: they always raid, and the match ends when they reach five points; the score is raids stopped (quick match menu, best in records)

Batch 3 notes: the Settings screen is now two pages (MORE opens page 2). The MusicVolume and EffectsVolume settings are stored in PlayerPrefs. Save slot 1 keeps the original save key, so existing careers still load.

Not verified: nothing has been compiled. The new screens, the slot button, the export and import flow and the safe-area layout need a check on a phone.

## Batch 4 of the 100-feature list (items 76 to 100)

- [x] 76. Half-time talk: one pick for the second half (hit harder, fresh legs, feint now, keep calm)
- [x] 77. Tired defender: the human defender's kit fades toward red as they tire
- [x] 78. Ankle hold: a risky tackle button; a landed hold scores one extra point, a missed one gives the raider a point (tap only, no swipe)
- [x] 79. Triple feint: three feints in one raid (not necessarily in a row) earn one bonus point
- [x] 80. Coach's sub: after two missed tackles in a row, the next formation pick allows a free substitution
- [x] 81. Momentum: the last three raids, shown on the HUD
- [x] 82. Crowd roar: a meter of your scoring raids and stops in a row, shown on the HUD and raising crowd volume
- [x] 83. Slow-motion replays after big raids already existed; tapping now skips them
- [x] 84. Night matches: about one in four dims the sun and the court (needs a directional light in the scene)
- [ ] 85. Rain on wet courts: skipped. It needs a particle material that cannot be checked without Unity.
- [x] 86. Fatigue warning: TIGHT tackles more but tires your defenders. Reinterpreted from injury risk, since injuries exist only in the career
- [x] 87. Coin toss before every match: heads or tails; losing the toss means they raid first
- [x] 88. Captain style setting: calm starts each of your raids on SAFE, fiery on ATTACK (one setting for the whole game, not per captain)
- [x] 89. Rival raider adapts: after three stops in a row, its next raid is about 50% more aggressive
- [x] 90. Rival tight defence: after three of your scoring raids in a row, the rival defends tight until you fail a raid
- [x] 91. Slow-motion on the last raid when the score is level
- [x] 92. Stars (0 to 3) on the report: a win, a win by five or more, and eight or more tags
- [x] 93. Combo counter: tags in the current raid, on the HUD
- [x] 94. Hero tackle: a defence tackle in the final raid that keeps you level or ahead plays a sound and a caption
- [x] 95. Dummy defence in practice: the defence stands still and does not tackle
- [x] 96. Raid pace setting: SHORT, STANDARD or LONG (about 0.75x, 1x and 1.35x raid time)
- [x] 97. Defence tackles listed on the report. Reinterpreted: there are no per-player assist credits in the engine
- [x] 98. Raider grade (A to D) from tags, for your raider only, not every player
- [x] 99. Turnovers: your raids that did not score
- [x] 100. Personal-best banner on the report: biggest raid and most tags in one raid

Batch 4 notes: the coin toss adds one tap at the start of every career and quick match. Captain style and raid pace are on the MORE page of settings. The ankle hold button sits above the tackle button.

Not verified: nothing has been compiled. The toss, the half-time talk, the night lighting (it depends on the scene's directional light), and the balance of the new rules (rival adaptation, stars, ankle hold odds) all need a check on a phone.

## Batch 5 of the 100-feature list (items 101 to 125)

- [x] 101. Transfer window: three paid offers each off-season, one signing (Rs 100 or more, by quality)
- [x] 102. Contracts: one season at a time. Players renew for two seasons automatically; unhappy players leave. There are no negotiations.
- [x] 103. Player mood (-2 to 2): up after wins, down after losses. An unhappy captain won't train; a happy one gets a bonus training point.
- [x] 104. Coach trust: after wins it rises, after losses it falls, and the fixtures screen gives matching advice (advice only, nothing unlocks)
- [ ] 105. Academy promotions with age and potential: skipped. The game has no age system.
- [ ] 106. Season calendar with festival dates: skipped. The career has no dates or festival calendar to show.
- [x] 107. Physio: Rs 200 to hire. Injuries heal two matches per match instead of one; costs Rs 20 a match.
- [ ] 108. Sponsor renewal clauses: skipped. Sponsor deals are one-off, and a renewal clause needs a contract system.
- [x] 109. Stadium upgrades: two levels (Rs 400, then Rs 800). Each level adds a quarter to home gate money.
- [ ] 110. Recurring rival-captain storyline: skipped. Opponents are reshuffled each season, so there is no rival to carry over.
- [x] 111. Retirement shows a legacy score (the retiring player's total stats)
- [x] 112. Player of the Season: the captain is named on the season card. The captain is chosen, not picked by stats.
- [x] 113. Dressing-room chemistry: the squad's average mood lifts morale after a match when it is at least 1
- [x] 114. Budget line on the fixtures screen and season card: money in, wages, travel and purchases
- [x] 115. Away league matches cost travel money and a little morale
- [x] 116. Headlines: the last five results on the fixtures screen, with UPSET for beating the strongest teams
- [x] 117. The league table header now states the ranking rule. The ranking itself was already points, then points difference, then team number; only the label is new.
- [x] 118. Season archive: the last ten seasons are kept; the last five show on the records screen
- [x] 119. Form: difficulty rises by up to 10% on a winning run and falls on a losing one
- [x] 120. Already in place: records, trophies and prestige carry over between careers. No new work needed.
- [x] 121. Rookie draft: three free rookies each off-season, one pick. This replaces the automatic academy recruit at the start of each season.
- [ ] 122. Captaincy handover on retirement: skipped. Captains can't retire in this game; only bench veterans do.
- [x] 123. Fan mood label (packed stands, happy crowd, lukewarm, sulking) on the fixtures screen and season card
- [x] 124. Hidden talent: about one player in five. Scouts report it after three matches, and the player gets one extra point on the stat cap.
- [x] 125. Early finish: three league wins before the league ends pays Rs 450 instead of Rs 300

Batch 5 notes: the off-season screen appears before each new season and has a rookie draft, transfer window, physio and stadium. Old saves load, but players from old saves start with contract 0 and renew or leave at the next season change.

Not verified: nothing has been compiled. The off-season screen layout, the budget and headline text, and the balance of the money numbers (transfer prices, physio, stadium, travel, early-finish bonus) need a check on a phone.

## Batch 6 of the 100-feature list (items 126 to 150)

- [x] 126. Reduced motion: turns off screen shake, camera zoom and the camera pan (Settings, more page 3)
- [x] 127. High contrast: all text on screen turns pure white (button labels keep their colour). Panel backgrounds are unchanged, so this is partial.
- [ ] 128. Dyslexia-friendly font: skipped. It needs a licensed font file added to the project, which is not in this repo.
- [x] 129. Crowd clap rhythm: claps come faster when the score is close. There are no chant words.
- [x] 130. Scoreboard animation: the score pulses bigger on each change. It is a scale pulse, not a flip.
- [x] 131. Commentary lines: short English lines appear in the subtitles on each event (text only; needs Subtitles on)
- [ ] 132. Menu transition animations: skipped; not built in this batch.
- [ ] 133. Stadium banners with team names: skipped; not built in this batch.
- [ ] 134. Camera replay of big tackles: skipped. The tackle slow-motion option (147) and the existing super-raid replay cover part of this.
- [ ] 135. Adaptive music in three layers: skipped. The music is one generated loop; layering needs separate tracks.
- [x] 136. Victory fanfare: a short fanfare on every win and a longer one for a cup win
- [x] 137. Confetti on a cup win: small coloured cubes that fall for a few seconds
- [x] 138. Rotating tips on the title screen (Settings can switch them off, item 150)
- [x] 139. Haptic pattern: scores give a double buzz; strong tackles keep the single buzz. Partial: there is no separate pattern for every event type.
- [x] 140. Level-up chime when a stat is trained (one chime for all stats)
- [ ] 141. Original splash screen and logo: skipped; needs artwork.
- [ ] 142. App icon set for all sizes: skipped; needs image files made and set in Unity.
- [x] 143. Credits screen (Settings, more page 3)
- [ ] 144. Light and dark menu themes: skipped; the panels are built in code with fixed colours, and a light theme needs a full colour pass.
- [ ] 145. Simple trophy model on the title screen: skipped; the title screen is a flat UI with no 3D scene.
- [ ] 146. Player name badges on the court: skipped; players are not labelled by name on the court yet.
- [x] 147. Slow-motion toggle for tackles (Settings, more page 3)
- [x] 148. Photo mode: the pause menu is hidden for one frame and the screen is saved to the app's own storage (not the gallery)
- [ ] 149. Weather visuals per court type: skipped; needs particle effects that cannot be checked without Unity.
- [x] 150. Skip the tutorial pop-ups (Settings, more page 3, SKIP TIPS)

Batch 6 notes: 14 items built, 3 of them partial (127, 130, 139). 11 skipped, each with its reason above. The new Settings page 3 is reached from the MORE button on the second settings page.

Not verified: nothing has been compiled. The high-contrast text colour, the scoreboard pulse, the claps, the fanfare and chime volumes, the photo capture, and the slow-motion timing all need a check on a phone.
## Batch 7 of the 100-feature list (items 151 to 175)

- [ ] 151. Auto-save after every raid: skipped. The career only changes when a match ends, and that already saves. A save mid-match would also need the match state saved, which is not built.
- [x] 152. Backup copy of the career save: the previous good copy is kept, and it is restored automatically if the main save is damaged
- [x] 153. Save versioning with a migration step: saves now carry a version (2). Older saves are migrated on load, so players from before contracts get two seasons.
- [ ] 154. Settings included in the export code: skipped. The export code still holds the career only.
- [x] 155. Automatic frame-rate scaling: a phone that averages under 40 frames a second drops to 30. It is checked every three seconds.
- [ ] 156. Particle pooling: skipped. The game has no particle systems; confetti is created only on a cup win.
- [x] 157. Asset-size budget check: tools/check-budget.sh fails on any file over 5 MB or an Assets folder over 50 MB. Run it before each build.
- [x] 158. Edit-mode unit tests for the rules: three tests in Assets/Tests/Editor/RulesTests.cs (partial: they cover pricing and stadium costs only, and need the Unity Test Framework package). Not run.
- [ ] 159. Seeded matches: skipped. Match and sound effects share one random stream, so a seed would not replay the same result. A separate random source is needed first.
- [ ] 160. Share a match as a seed code: skipped; depends on 159.
- [x] 161. Badge tier on the achievements screen: bronze at three achievements, silver at six, gold for all
- [x] 162. Wins-per-season chart on the records screen (last ten seasons, as a text bar chart)
- [ ] 163. Season recap slideshow: skipped; not built.
- [ ] 164. String table for all text: skipped. Tamil is on hold, and the text is still written inline.
- [ ] 165. Tamil font fallback: skipped; Tamil is on hold.
- [x] 166. Keyboard controls for testing: already in place (A and D, Space, F, 1 to 3, T, S)
- [x] 167. Gamepad support (partial): the gamepad left stick moves the raider, through Unity's default Horizontal axis. Gamepad buttons are not mapped, and this is untested.
- [x] 168. Data-wipe button with confirmation: ERASE ALL DATA on the accessibility page takes two taps
- [x] 169. Privacy summary (partial): a privacy line on the credits screen. There is no separate screen.
- [ ] 170. In-game glossary: skipped; not built.
- [x] 171. Export match stats as a local CSV: STATS CSV on the accessibility page writes to the app's storage (not the gallery)
- [x] 172. Bug-report text copied to the clipboard: BUG REPORT on the accessibility page. Nothing is sent.
- [x] 173. Battery-saver setting: 30 frames a second, and no crowd claps or confetti
- [ ] 174. Opt-in festival reminder: skipped. It needs Android's notification API, which is not in the project.
- [ ] 175. Replayable tutorial for each new mechanic: skipped. The existing full tutorial can be replayed from Settings; per-mechanic replay is not built.

Batch 7 notes: 14 items built, 3 of them partial (158, 167, 169). 11 skipped, each with its reason above. 166 was already in place.

Not verified: nothing has been compiled. The save backup and migration, the frame-rate drop, the erase flow, the gamepad stick, the CSV file, and the bug-report clipboard all need a check on a phone. Run tools/check-budget.sh on the laptop before each build.
## Skipped items, built later

- [x] 105. Academy players with age and potential: rookies are 17 to 19, others 18 to 32. Age goes up each season. Potential (1 to 5) adds one to the stat cap at 4 or more. Shown on the squad and draft screens. Potential is a cap bonus only; it does not change growth yet.
- [x] 106. Festival calendar: the fixtures screen shows the next festival and how many days away it is (Pongal Cup, Tamil New Year Cup; fixed dates only, no lunar festivals)
- [x] 108. Sponsor renewal: a sponsor deal lasts two seasons. With fans at 50 or more, it renews at a 20 per cent rise (up to Rs 600). Otherwise it leaves.
- [x] 110. Recurring rival captain (partial): the strongest opponent keeps the same captain name every season. The rivalry itself is not tracked across matches.
- [x] 122. Captaincy handover: a captain aged 33 or more hands the armband to the best other starter at the season change, with a news line.
- [ ] 128. Dyslexia-friendly font: still not built, since it needs a font file. Partial instead: LINE SPACING (accessibility page) adds room between lines.
- [x] 132. Menu transitions: each menu grows from 96 to 100 per cent over 0.18 seconds (off in reduced motion)
- [ ] 133. Stadium banners with team names: not built this round.
- [ ] 134. Camera replay of big tackles: not built. A replay needs the match to be recorded, which the game does not do yet.
- [ ] 135. Layered adaptive music: not built this round.
- [x] 141. Splash logo: a text logo ("KABADDI, Tamil Nadu Cup") for 1.8 seconds at launch; tap to skip. No artwork.
- [x] 142. App icon PNGs: placeholder icons (navy square, orange disc, white K) at 48, 72, 96, 144, 192 and 512 pixels, in Assets/Icons. Made by tools/make_icons.py. Replace with real art before release.
- [ ] 144. Light theme: not built this round.
- [x] 145. Trophy on the title screen: drawn from UI blocks
- [ ] 146. Name badges on the court: not built this round.
- [ ] 149. Weather visuals per court: not built this round.
- [x] 154. Settings in the export code: new export codes carry the settings too. Old codes still import.
- [x] 156. Confetti pool: cubes are reused, not rebuilt on each cup win
- [x] 159. Seeded matches: each match uses its own random source, seeded from a code. The same code gives the same opponent behaviour and random events. Your own taps still decide the result, so the code is not a full replay.
- [x] 160. Share a match code (partial): the pause menu shows the match code. Entering a code to replay a match is not built.
- [x] 163. Season recap: five slides after the season ends (result, captain, latest headline, crowd and money)
- [x] 164. String table (partial): Strings.cs holds a few menu labels, used on the title screen. The rest of the text is still inline. Tamil is still on hold.
- [ ] 165. Tamil font fallback: not built. Tamil is on hold.
- [x] 170. Glossary: a glossary and guides screen, from the credits page
- [x] 174. Festival reminder (in-app only): an opt-in line on the title screen in the week before a festival. An Android notification needs a plugin, which is not in the project.
- [x] 175. Mechanic guides (partial): short guides in the glossary. The full tutorial can still be replayed from Settings; there is no per-mechanic replay.

Skipped items: still not built are 133, 134, 135, 144, 146, 149 and 151 (mid-match save: needs the full match state saved), and 165 (Tamil, on hold).

Not verified: nothing has been compiled. The new screens and labels, the export code with settings, the seeded match, the sponsor and captaincy changes, and the splash and menu pop-in need a check on a phone.