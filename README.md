# Haptic Factory Alarm (VR)
 
A VR factory alarm for **Meta Quest 2**, built with **Unity 6** and the **Meta XR All-in-One SDK**.
Press the red button: a red beacon flashes, both controllers vibrate and a siren sounds, all **perfectly in sync**. Walk to the green button to stop it.
 
## Highlights
 
- **Single clock**: light, haptics and audio are driven by one envelope `e(t)` computed once per frame, so they never drift apart.
- **State machine** (`Idle → Alarm → Resolved`): inputs in the wrong state are ignored.
- **Physical buttons** with instant visual and haptic feedback.
- **Safety**: max 3 flashes per second, vibration capped at 80%.
 
## Scripts
 
| Script | Role |
|---|---|
| `AlarmController.cs` | State machine, single clock, light / vibration / siren |
| `RedButton.cs` | Trigger button with press animation and haptic click |
| `FingerTip.cs` | Fingertip sphere on each controller |
 
## Run
 
1. Open the project with Unity 6 and install the Meta XR All-in-One SDK.
2. Run **Meta > Tools > Project Setup Tool > Fix All**.
3. Connect the Quest 2 with Meta Horizon Link and press **Play**.
 
**Controls:** touch the buttons with the controller tip, move with the thumbstick, **B** also stops the alarm.
