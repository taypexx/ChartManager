# ChartManager

ChartManager is a Muse Dash mod helpful for people who want to manage their custom charts.

## Adding charts

To add/create a chart click go to the chart selection menu and
click on the plus button at the bottom right.

![image](Assets/Readme/1.png)

You can:
- Get charts from the MDMC website
- Load charts from files
- Create charts from scratch

## Editing charts

To edit a chart click on the edit button or
open the custom charts list and select one.

Note: You cannot only edit folder charts. 
To edit archive charts you must convert them first.

![image](Assets/Readme/2.png)

You will be presented with the editing window.

Here you can pick assets, edit info, manage maps and more.

![image](Assets/Readme/3.png)

### Assets

In the assets window you can pick the following files for the chart:
- Cover `(*.png)`
- Demo `(*.ogg, *.mp3)`
- Music `(*.ogg, *.mp3)`

Click on the buttons to browse files on your pc and select them.

### Info

In the info window you can either use in-game buttons to
set the values of the info file, edit the file manually or
load the info from another file.

Scroll down to see all the buttons.

After clicking `< Edit manually >` the info file will be opened with the default text editor.

`< Load from file >` opens the file browser where you can select the info file.

Note: You cannot change `Difficulty` and `LevelDesigner` fields in this window
without manually editing the file.
They are managed automatically when you add/edit/delete maps.

![image](Assets/Readme/4.png)

### Maps

In the maps window you can manage all of your maps and their properties.

Click on the existing difficulties to edit their maps and info
or add new ones by clicking `< Add difficulty >`.

You can edit the selected map or load it from file just like the info file.

In the map editing window you can also change the `Difficulty` and `LevelDesigner`.

`*.talk` files are managed automatically.

![image](Assets/Readme/5.png)

If you like editing your chart and testing it right away,
you can access the editing button in the pause menu during gameplay.

All you need to do is periodically save the map file in the editor and restart the battle.
Incoming changes will be applied immediately.

![image](Assets/Readme/6.png)

### Other

After editing your chart you can either `< Save >` or `< Revert >`.

Saving will overwrite existing chart files and reverting will pull the original files back.

Depending on the chart you will have one of he two additional options:
- `< Save as MDM >` for folder charts
- `< Convert to folder >` for archive charts

These buttons convert the current chart to a new form.

Unfortunately, CustomAlbums hot reload cannot process the conversion properly (at least for now),
so you have to restart the game to access the chart.

And lastly, you can click `< Show in explorer >` to quickly access the chart in the file explorer
or `< Delete >` the chart completely.

## Notes

You must have 
[LocalizeLib](https://raw.githubusercontent.com/taypexx/ChartManager/master/Assets/Readme/LocalizeLib.dll) 
and 
[PopupLib](https://raw.githubusercontent.com/taypexx/ChartManager/master/Assets/Readme/PopupLib.dll) 
installed to run this mod. 

Save them to your mods folder and you're all set.

And of course, to have custom charts in your game, you must have [CustomAlbums](https://github.com/MDMods/CustomAlbums).
To edit charts you also need the charting software installed. You can get it in the [MDMC discord server](https://discord.gg/mdmc).
Your `.bms` files must be associated with the map editor.

Also note that this mod is still in development.

You can always
[report an issue](https://github.com/taypexx/ChartManager/issues)
or
[create a pull request](https://github.com/taypexx/ChartManager/pulls)
if you find something not working properly.

## Download

- [Latest release](https://github.com/taypexx/ChartManager/releases/latest)
- [All versions](https://github.com/taypexx/ChartManager/releases)
