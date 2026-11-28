# 🌌 Solar System Model

An interactive 3D model of the solar system built in **Unity**. The Sun, eight planets, and the Moon spin on their own axes and orbit with relative speeds, with a stream of comets passing through, a minimap, and click-to-focus camera controls.

> **Play it now:** download a build from the [**Releases page**](https://github.com/Tanvir-Rahaman-Pranto/Solar-System-model/releases) (Windows, macOS, or Web).

![Solar System screenshot](Screenshots/Screenshot_1920x1080_1.png)

## ✨ Features

- The Sun and all 8 planets with textured surfaces
- The Moon orbiting Earth
- Each planet orbits the Sun and rotates on its own axis at its own speed
- Comets spawned continuously across the scene
- Click any object to focus the camera on it, and right-click to go back to the Sun
- Minimap camera in the bottom-left corner
- Space background and ambient sound
- Built-in screenshot utility

## 🎮 Controls

| Action | Input |
|---|---|
| Focus the camera on a planet, moon, or object | **Left click** on it |
| Return the camera to the Sun | **Right click** |
| Take a screenshot | **S** (in the Unity Editor) |

## 📥 Download and Play

Go to the [**Releases**](https://github.com/Tanvir-Rahaman-Pranto/Solar-System-model/releases) page and download the version for your system:

| Platform | How to run |
|---|---|
| **Windows** | Download the zip, extract it, and run the `.exe` file. Keep the `_Data` folder next to it. |
| **macOS** | Download the zip, extract it, and open the app. If macOS blocks it, right-click the app and choose **Open**. |
| **Web (WebGL)** | Download the zip and host it on a web server (or upload to itch.io / GitHub Pages). Opening `index.html` directly from disk may not work in some browsers. |

## 🛠️ Open the Project in Unity

1. Install **Unity 2022.3.62f3** (or a close 2022.3 LTS version) with Unity Hub.
2. Clone the repository:
   ```bash
   git clone https://github.com/Tanvir-Rahaman-Pranto/Solar-System-model.git
   ```
3. In Unity Hub, click **Add > Add project from disk** and select the cloned folder.
4. Open the scene `Assets/Scenes/Solar System.unity`.
5. Press **Play**.

The first time you open it, Unity will regenerate the `Library` folder, which can take a few minutes.

## 📁 Project Structure

```
Assets/
├── Scenes/      # Solar System scene
├── Scripts/     # RotateAround, LookAtTarget, Spawner, Projectile, ScreenshotUtility
├── Textures/    # Planet, Sun, Moon, comet, and space textures
├── Materials/   # Materials for each body
├── Prefabs/     # Comet prefab
├── Sounds/      # Ambient audio
└── Icons/
Packages/
ProjectSettings/
```

## 🧠 How It Works

- **`RotateAround`** is attached to every body. One instance orbits the object around the Sun, and a second one spins it around its own center, each with its own speed.
- **`LookAtTarget`** on the Main Camera points at the Sun by default and switches to whatever you click.
- **`Spawner`** launches comets at a fixed interval, and **`Projectile`** moves them and removes them when they travel too far.
- Planet sizes and distances are scaled for viewing, not realistic proportions.

## 🚀 What's Next

This model is the base for a bigger project: **Solar Traveler**, a game where you fly a spacecraft through the solar system. It will live in its own repository.

## 🧰 Built With

- [Unity](https://unity.com/) 2022.3 LTS
- C#

## 👤 Author

**Tanvir Rahaman Pranto**
GitHub: [@Tanvir-Rahaman-Pranto](https://github.com/Tanvir-Rahaman-Pranto)
