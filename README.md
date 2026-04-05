# Spartan Survivors

This repository contains the complete codebase for the game **Spartan Survivors**.   
The project target .Net 8 with MonoGame and WebView2. Below is an overview of its components:

## Core Libraries

- **BathrobeCore**: A customized version of MonoGame.Extended. [License](https://github.com/craftworkgames/MonoGame.Extended/blob/develop/LICENSE).
- **BathrobeCore.Content.Pipeline**: A modified version of the MonoGame.Extended Pipeline. [License](https://github.com/craftworkgames/MonoGame.Extended/blob/develop/LICENSE).
- **Aether.Physics2D.MG**: A tailored version of Aether.Physics2D. [License](https://github.com/nkast/Aether.Physics2D/blob/main/LICENSE).

## Platform-Specific Projects

- **SpartanSurvivors.Android**: The Android version of the game.
- **SpartanSurvivors.iOS**: The iOS version of the game.
- **SpartanSurvivors.Windows**: The Windows version of the game.

## Tools and Editors

- **SpartanSurvivors.Tool**: A WPF-based editor using MonoGame viewport. It allows game designers to configure the game, create new weapons, enemies, and more. This is part of the Toolkit.
- **SpartanSurvivors.ToolGame**: A special version of the game that bypasses the MonoGame MGCB, enabling fast testing and hot reloading. This is also part of the Toolkit.
- **SpriteFactory**: A customized version of [SpriteFactory](https://github.com/craftworkgames/SpriteFactory/blob/develop/LICENSE).

## External Tools

They are not included in the source code, but the SS Toolkit also uses the following projects: 

- [Tiled](https://www.mapeditor.org/)
- [Bitmap font generator](https://www.angelcode.com/products/bmfont/)
- MonoGame MGCB Standalone

## How to Build?

1. Open your **Game.xml** configuration file using the Toolkit.  
2. Navigate to the menu and select **Tools > Build**.  
   This action will generate a new folder named **Build** inside the **Assets** folder.  

3. In your project, copy and paste the contents of the newly generated **Build** folder into **SpartanSurvivors.Shared/Content**.  

4. Open Visual Studio, double-click on **Content.mgcb**, and import the assets.  

5. In Visual Studio, set the configuration to **Release** and build the **SpartanSurvivors.Windows** project.

## UWP
For UWP, we have to modify the mgcb file manually to :

```
/reference:..\..\BathrobeCore.Content.Pipeline\bin\Release\net6.0\BathrobeCore.Content.Pipeline.dll
```