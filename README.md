# Jackpot Arcade

A simulated-credit Unity slot machine using the supplied cabinet and four pixel-art symbols. Match all three symbols on the illuminated center line to collect the payout.

## Play in Unity

1. Open this folder as a project in Unity **6000.3.7f1**.
2. Open `Assets/Scenes/Jackpot.unity` and press **Play**.
3. Choose a 10, 50, or 100 credit bet. Click **Spin**, click the lever, or press **Space**. Reset restores 500 credits. Use **Sound On / Off** to mute or unmute.

## WebGL

Install **Web Build Support** for the same Editor version. Select **Jackpot → Build WebGL** in Unity to export to `Build/WebGL`. From the project folder, serve the build over HTTP.

```sh
python -m http.server 8000 --directory Build/WebGL
```

Open [localhost:8000](http://localhost:8000) in a desktop browser. The build script uses uncompressed output so a basic static server can serve the files. The menu command is also available through Unity's batch mode as `-buildTarget WebGL -executeMethod Jackpot.JackpotBuild.BuildWeb`.

## Payouts

Each reel independently samples one of four equally likely symbols. The displayed payout is the total credit award for a match after the stake has been deducted.

| Matching center line | Credit award |
| --- | ---: |
| Three sevens | 24× bet |
| Three cherries | 8× bet |
| Three bells | 12× bet |
| Three triple-BAR symbols | 16× bet |
| Other outcomes | 0 |

There are 64 equally likely combinations, of which four pay. The expected award is 60/64 of the stake, or 93.75%, across many spins.

## Approach

`SlotSession` locks the bet and chooses all symbols before animation starts. `ReelView` scrolls a masked strip in each of the three instances of the same reel prefab. The reels accelerate, cruise, then brake to the preselected symbols. The machine settles the spin only after all three reels stop. Credit and bet controls are locked while the reels are moving.

The supplied GIF informed the cabinet placement and three bet sizes. The side panel keeps the balance, bet, current payouts, and spin control visible. Triple sevens have a faster payline light effect and a separate chime. The other symbols use the same three-of-a-kind rule. The sound cues are synthesized, and the Barlow font licenses are included under `Assets/UI`.

## Verify the rules

Run the standalone checks from PowerShell 7 or later. They cover all 64 outcomes at each of the three bet sizes, repeated settlement, credit depletion, and reset.

```powershell
pwsh -File Tests/Test-SlotRules.ps1
```

The Editor also has a batch play-mode smoke test. Run Unity with `-batchmode -nographics -projectPath <project-folder> -executeMethod Jackpot.JackpotSmokeTest.Run`. It checks the imported art, reel masks, one 50-credit spin, settlement against the stopped symbols, and credit reset.

## Assignment references

- [Unity Slot Game Assignment](https://app.notion.com/p/Unity-Slot-Game-Assignment-246d48d8867b804198a1f4d3365cf67e)
- [Supplied art and GIF](https://drive.google.com/file/d/1LA8Ma42PWi1sz8xlvIsbpHQfNSLwSamF/view)
