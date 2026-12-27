

# Calcium

An SPT 5.0 mod that makes the Pack of milk worth drinking.

https://github.com/user-attachments/assets/c4b56f31-79c5-4fc9-8d2c-3824927db5f2


- Drinking milk plays the Minecraft drinking sound, which lasts as long as the carton is raised.
- Finishing it removes your negative effects: bleeds, fresh wounds, fractures, pain, contusion, stun, tremor, tunnel vision, intoxication, radiation, tear gas, muscle pain and so on.

It works in raids and from the stash. In a raid you have to finish the drink: cancelling it cures nothing.

Milk does not restore destroyed limbs or lost health, end stimulator side effects, or fix being overweight, exhausted or dehydrated.

## Install

Extract `Calcium.zip` into your SPT folder.

The sound's volume can be changed in the configuration manager. To use another sound, replace `BepInEx\plugins\Calcium\minecraft-drinking.mp3` and keep the file name. In a raid the sound is lengthened by repeating its gulps, which are 0.2 seconds apart, so a different rhythm may repeat unevenly.

## Build

`dotnet build Calcium.slnx -c Release` writes `Calcium.zip` to this folder. If SPT is installed somewhere else, add `-p:SPTPath="D:\Your\SPT"`.
