Name: Scrap Pickup
Summary: Items from furniture you scrap or demolish go into your trunk or backpack instead of falling on the ground. While exploring, your trunk or shopping cart gets them first. At home they go to your backpack. Items hit the floor only when nothing has room, so you stop chasing glass, metal and wood around the room. Your carry weight still counts.

Description (BBCode):
[center][img]https://sldb.core-directive.com/media/save/1-save-safe.png[/img][/center]

Demolishing furniture drops its materials on the floor, and scrapping it with a full backpack does the same. Scrap Pickup puts them away for you.

[size=5]Main features[/size]
[list]
[*][b]Trunk first while exploring[/b]: with a shopping cart or car, materials go to its trunk first, then your backpack. The [font=Courier New]ToTrunk[/font] setting turns this off.[/*]
[*][b]Backpack at home[/b]: the trunk is not with you at home, so materials go to your backpack.[/*]
[*][b]Ground only as a last resort[/b]: items drop on the ground only when the trunk and the backpack have no room.[/*]
[*][b]Both ways of removing furniture[/b]: works for Scrap and for Demolish.[/*]
[/list]
The backpack counts as full when it has no free slot or when the item would put you over your carry weight, the same check the game makes when you pick something up. Only furniture you remove yourself is affected.

Scrap Pickup adds nothing to your save and does not edit game files. You can remove it at any time.

Works in English and Chinese. On Mod Manager's Mods screen, the settings show in English, Chinese, Korean, Japanese, Russian, French and Spanish. Korean, Japanese, Russian, French and Spanish are machine translations and need Exiled's Toolkit 0.47.0 or later (0.53.1 for Spanish). The game has no French pack, so to get French, pick it in the Toolkit's Language setting.

[size=5]Known issues[/size]
Items stored inside a piece of furniture (a cabinet's contents, for example) still drop on the ground when you demolish it. Only the materials the furniture breaks down into are put away.

[center][img]https://sldb.core-directive.com/img/mods-banner.jpg[/img]
[size=4][url=https://www.nexusmods.com/survivallog/mods/73]Get Mod Manager[/url] to set up all your mods in game  |  [url=https://sldb.core-directive.com/en/]Open the Survival Log wiki[/url] for items, recipes and maps[/size][/center]

[size=5]Requirements[/size]
[list]
[*]Survival Log 1.2.24806. A game update can break it until the mod is updated.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]. Install it first.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.19.0 or newer. Scrap Pickup does not load without it. The Toolkit is what makes a setting you change on the Mod Manager's Mods screen apply without restarting the game.[/*]
[*]Optional: [url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]. With it, you can change every setting in game on its Mods screen and see what each one does, without opening the config file.[/*]
[/list]

[size=5]Installation[/size]
[list=1]
[*]Install [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i](if no other mods were installed before, start the game once so BepInEx finishes setup, then quit)[/i].[/*]
[*]Install Exiled's Toolkit the same way. Download its zip and extract it into the game folder.[/*]
[*]Download the zip from the Files tab.[/*]
[*]Extract it into the game folder (the folder with [font=Courier New]SurvivalLog.exe[/font]). The zip holds a BepInEx folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\ScrapPickup.dll[/code][/*]
[/list]

[size=5]Uninstall[/size]
Delete [font=Courier New]ScrapPickup.dll[/font] from the [font=Courier New]BepInEx\plugins[/font] folder.

[size=5]Configuration[/size]
To change settings, edit [font=Courier New]BepInEx\config\com.dev.survivallog.scrappickup.cfg[/font] while the game is closed, or do it in game on the Mod Manager's Mods screen, where changes apply right away (see [url=https://github.com/AnExiledDev/SurvivalLog-ScrapPickup/blob/main/CONFIG.md]CONFIG.md[/url] for every setting). [font=Courier New]Enabled[/font] turns the mod on and off. [font=Courier New]ToTrunk[/font] turns the trunk off, so items go straight to your backpack.

[size=5]Feedback[/size]
Found a bug or have an idea? Come say hi in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord for Survival Log[/url], or post in this page's Posts tab. For bugs, please include [font=Courier New]BepInEx\LogOutput.log[/font].
To reach me directly, message [b]exiled.dev[/b] on Discord. You can find me in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord[/url] and the [url=https://discord.gg/MZGg4gQAUe]official Survival Log Discord[/url]. I'm also on X as [url=https://x.com/AnExiledDev]@AnExiledDev[/url]. My mods are on the [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam Workshop[/url] too.

[size=5]Source and license[/size]
Open source under MIT: [url=https://github.com/AnExiledDev/SurvivalLog-ScrapPickup]github.com/AnExiledDev/SurvivalLog-ScrapPickup[/url]

[line]
[size=5]简体中文[/size]

拆除家具时，材料会掉在地上；背包满了时回收家具也一样。Scrap Pickup 会帮你把它们收好。

[size=5]主要功能[/size]
[list]
[*][b]外出时先放后备箱[/b]：有购物车或汽车时，材料先放进它的后备箱，再放进背包。可以用 [font=Courier New]ToTrunk[/font] 设置关闭。[/*]
[*][b]在家时放背包[/b]：在家时后备箱不在身边，所以材料放进背包。[/*]
[*][b]实在放不下才掉地上[/b]：只有后备箱和背包都没有空间时，物品才会掉在地上。[/*]
[*][b]两种方式都支持[/b]：「回收」和「拆除」家具都有效。[/*]
[/list]
背包没有空格，或者放入物品会超过负重时，就算作已满，和游戏里捡东西时的判断一样。只影响你自己拆掉的家具。

Scrap Pickup 不会往存档里添加任何内容，也不会修改游戏文件，随时可以移除。

支持英文和中文。在 Mod Manager 的「模组」界面，设置支持英文、中文、韩文、日文、俄文、法文和西班牙文。韩文、日文、俄文、法文和西班牙文是机器翻译，需要 Exiled's Toolkit 0.47.0 或更高版本（西班牙文需要 0.53.1）。游戏没有法语翻译包，想用法语请在 Toolkit 的「Language」设置中选择。

[size=5]已知问题[/size]
拆除家具时，家具里存放的物品（比如柜子里的东西）仍会掉在地上。只有家具拆出来的材料会被收好。

[url=https://www.nexusmods.com/survivallog/mods/73]获取 Mod Manager[/url]，在游戏里设置所有模组。[url=https://sldb.core-directive.com/zh/]打开 Survival Log 维基[/url]，物品、配方、地图一查就有。

[size=5]前置要求[/size]
[list]
[*]Survival Log 1.2.24806。游戏更新后模组可能暂时失效，直到模组更新为止。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]，请先安装。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.19.0 或更新版本。没有它本模组不会加载。它让在 Mod Manager 的「模组」界面修改的设置无需重启游戏即可生效。[/*]
[*]可选：[url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]。装了它，可以在游戏里用它的「模组」界面修改每项设置，并看到每项的说明，不用打开配置文件。[/*]
[/list]

[size=5]安装[/size]
[list=1]
[*]安装 [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i]（如果之前没有装过其他模组，先启动一次游戏，让 BepInEx 完成初始化，然后退出）[/i]。[/*]
[*]用同样的方式安装 Exiled's Toolkit，下载它的压缩包并解压到游戏目录。[/*]
[*]在「文件」页下载压缩包。[/*]
[*]把压缩包解压到游戏目录（[font=Courier New]SurvivalLog.exe[/font] 所在的文件夹）。压缩包里带有 BepInEx 文件夹，DLL 会自动放到正确位置。如果提示合并文件夹，选择合并。解压后应为：
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\ScrapPickup.dll[/code][/*]
[/list]

[size=5]卸载[/size]
从 [font=Courier New]BepInEx\plugins[/font] 文件夹中删除 [font=Courier New]ScrapPickup.dll[/font]。

[size=5]配置[/size]
可以在游戏内 Mod Manager 的「模组」界面修改，改动立即生效；也可以在游戏关闭时编辑 [font=Courier New]BepInEx\config\com.dev.survivallog.scrappickup.cfg[/font]。配置文件中每项设置都有中文说明，完整说明见 [url=https://github.com/AnExiledDev/SurvivalLog-ScrapPickup/blob/main/CONFIG.md]CONFIG.md[/url]（英文）。[font=Courier New]Enabled[/font] 可以开关本模组。[font=Courier New]ToTrunk[/font] 可以关闭后备箱，物品改为放进背包。

[size=5]反馈[/size]
发现 bug 或有好点子？欢迎来 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 打个招呼，或在本页的「Posts」标签里发帖。报告 bug 时，请附上 [font=Courier New]BepInEx\LogOutput.log[/font]。
想直接联系我，可以在 Discord 上给 [b]exiled.dev[/b] 发消息，我在 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 和 [url=https://discord.gg/MZGg4gQAUe]Survival Log 官方 Discord[/url] 里。也可以在 X 上找我：[url=https://x.com/AnExiledDev]@AnExiledDev[/url]。我的模组也发布在 [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam 创意工坊[/url]。

[size=5]源代码与许可[/size]
基于 MIT 许可开源：[url=https://github.com/AnExiledDev/SurvivalLog-ScrapPickup]github.com/AnExiledDev/SurvivalLog-ScrapPickup[/url]
