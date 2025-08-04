# 🎵 Rhythm Game Prototype

This is a small rhythm game made with Unity, focused on:
- A custom note judgment system: **Perfect / Great / Miss**
- Accuracy system based on note hits
- Support for **Hold Notes**
- A custom **SFX Manager** using the Singleton pattern
- Сustom **shaders** using the Shader Graph

---

## 🔧 How to Run

1. Open the project in **Unity 2022.3 LTS** (or another compatible version)
2. Open the scene: Assets/Scenes/Menu.unity 
3. Press ▶️ Play

---

## 📁 Project Structure

| Folder                    | Description                                 |
|---------------------------|---------------------------------------------|
| `Assets/Maps`             | JSON data to spawn notes                    |
| `Assets/Prefabs`          | Note prefabs, SFX objects, markers          |
| `Assets/Scripts`          | Core logic: spawning, timing, scoring       |
| `Assets/SoundClips`       | SFX and music used in gameplay              |
| `Assets/Scenes`           | Main playable scene                         |

---

## 🔑 Features

- Note judgment using **Physics.Raycast**
- Hold Notes supported with release-based judgment
- **SFXManager** — Singleton preserved across scenes
- Buttons and heart animations using shaders created with a ShaderGraph

---

## 👤 Author

**[HerrDaniil](https://github.com/HerrDaniil)**  
Unity Developer • Rhythm Game Enthusiast

---

## ⚠️ License

This project is made for educational and portfolio purposes. Sounds and visuals are used for demonstration only.
