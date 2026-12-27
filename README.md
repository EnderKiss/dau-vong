# Dấu Vọng

A forest spirit needs its own past to unlock the exit. Reach the golden arch on the same turn that your echo stands on the jade ring.

**[Download Android APK](https://github.com/EnderKiss/dau-vong/releases/latest/download/DauVong.apk)** · [Releases](https://github.com/EnderKiss/dau-vong/releases) · [Game logic](Assets/Echo.cs) · [Tests](Tests.cs)

<p>
  <img src="DauVong-menu.png" width="30%" alt="Dấu Vọng title screen">
  <img src="DauVong.png" width="30%" alt="Dấu Vọng gameplay">
  <img src="DauVong-extra.png" width="30%" alt="Hint for the current path">
</p>

Unity 6000.6.7f1 · C# · Android 8.0+ · ARM64 and ARMv7 · Offline · Vietnamese UI

## How to play

Tap **Vào rừng** to start or **Chọn màn** to select any of nine puzzles. Move one tile at a time along gold outlines. Cracked tiles break after one visit. The echo retraces your path three, four or five steps behind.

**Lùi** undoes a move. **Gợi ý** marks a valid next step or tells you to backtrack. Solve without hints for a gold badge. Replaying with assistance preserves your best badge.

The menu lets you mute audio, reduce motion and switch to a plain background.

## Engineering notes

- [Echo.cs](Assets/Echo.cs) uses the path to derive the player's position, the echo and consumed tiles. An undo removes the last entry.
- The hint solver tries possible finish turns and searches legal moves. It prunes paths that cannot reach the ring or exit on time. Every attempted move is undone before the result reaches the UI.
- [Tests.cs](Tests.cs) replays all nine solutions, checks undo and validates that following hints solves every level without mutating the trail during each query.

## Run locally

1. Open the repository root in Unity Hub with Android Build Support, SDK, NDK and OpenJDK installed.
2. Open `Assets/Main.unity`, select a portrait Game view and press Play. A mouse click acts as a tap.
3. Switch to Android in Build Profiles, then choose **Portfolio → Build APK**. Output goes to `Build/DauVong.apk`.

Run `./Test.ps1` on Windows with Unity in its default installation folder. Alternatively, with Mono installed:

```sh
mcs -out:Tests.exe Tests.cs Assets/Echo.cs
mono Tests.exe
```

## Credits and validation

Built with AI assistance. ImageGen supplied the illustrations and Sound generated the ambience and effects. The fonts are [Patrick Hand](Assets/PatrickHand-OFL.txt) and [Be Vietnam Pro](Assets/BeVietnamPro-OFL.txt).

Screenshots come from the Windows build. The APK is a sideloadable demo. Physical Android device testing is pending.
