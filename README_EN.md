# FaraAvatarMultiExporter

An Editor extension tool for Unity to batch export multiple avatars in VRM format.
It allows you to batch export to multiple destinations with optimized settings for avatars using lilToon or MToon.

### Key Features

- **Batch Export**: Specify multiple avatar prefabs and export them all in a single operation.
- **Automatic Shader Adjustment**:
    - **lilToon**: Disables unnecessary layers (Main2nd, Main3rd, Emission2nd) before exporting.
    - **MToon**: Automatically converts shaders (like lilToon) to MToon before exporting.
- **Multi-path Output**: Simultaneous output to different directories for different purposes (e.g., one for lilToon, one for MToon).
- **Multi-language Support**: Supports switching the UI between Japanese and English.

### How to Use

1. Open the window via `FaraScripts` -> `AvatarMultiExporter` in the Unity menu.
2. Add the avatar prefabs you want to export to the list in `Avatar Settings`.
    - You can also add multiple files at once by dragging and dropping them.
3. Specify the output folders in `Export Settings`.
4. Click the `Process and Export All` button to start the export process.

### Requirements

- Unity 2019.4 or later
- VRM 0.x (UniVRM)
- lilToon (Optional)

### License

Please refer to the [LICENSE](LICENSE) file.
