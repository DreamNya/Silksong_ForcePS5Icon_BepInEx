[资源替换版本](https://www.nexusmods.com/hollowknightsilksong/mods/13) |
[Asset Version](https://www.nexusmods.com/hollowknightsilksong/mods/13)

# 空洞骑士：丝之歌 —— 强制显示PS5手柄图标 (BepInEx版本)

## 前言

专为使用**无线连接**DualShock手柄的Steam玩家设计  
仅在Steam版本测试通过，未测试XGP版本

## 安装方式

1. 启用Steam输入  

2. 安装前置Mod [BepInEx_win_x64_5.4.23.3.zip](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.3)  
（或其他版本 BepInEx v5.x）  
解压到游戏根目录`Hollow Knight Silksong`下

3. 安装[本Mod](https://www.nexusmods.com/hollowknightsilksong/mods/69)  
解压到`Hollow Knight Silksong\BepInEx\plugins`  
(确保`Hollow Knight Silksong\BepInEx\plugins\ForcePS5Icons.dll`文件存在)

4. 开始游戏，所有手柄均会被识别为DualShock手柄  

## 卸载方式

删除`Hollow Knight Silksong\BepInEx\plugins\ForcePS5Icons.dll`文件

## 后记

第一次制作Unity BepInEx Mod，采用输入数据劫持方式实现，无布局错位问题，但需要安装Mod Manager
由于游戏内部针对左右菜单按键设置了意义不明的特殊逻辑，无法直接简单劫持，因此本Mod在ChatGPT的优化下，采用了相应的复杂处理方案加以实现。

----

# Hollow Knight: Silksong — Force Display PS5 controller Icons (BepInEx version)

## Introduction

Specifically designed for Steam players using **wireless** DualShock controller.
Only tested on the Steam version; the XGP version has not been tested.  

## Installation

1. Enable Steam Input

2. Install the prerequisite [BepInEx_win_x64_5.4.23.3.zip](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.3)  
(or other version BepInEx v5.x)  
Extract to the game root directory `Hollow Knight Silksong`

3. Install [this mod](https://www.nexusmods.com/hollowknightsilksong/mods/69)  
   Extract to `Hollow Knight Silksong\BepInEx\plugins`  
(Make sure the `Hollow Knight Silksong\BepInEx\plugins\ForcePS5Icons.dll` file exists)

4. Start the game; All controllers will now be recognized as DualShock controllers

## Uninstallation

Delete the file `Hollow Knight Silksong\BepInEx\plugins\ForcePS5Icons.dll`

## Postscript

This Mod is developed using an input data hijacking method. It does not cause layout misalignment issues, but it requires installation of a Mod Manager.

Due to the game’s internal system assigning unclear and unusual logic to the left and right menu keys, simple hijacking is not directly feasible. Therefore, with optimization assistance from ChatGPT, this Mod applies a more sophisticated processing solution to achieve the intended functionality.
