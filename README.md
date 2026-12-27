# Calcium

An SPT 5.0 mod that makes the Pack of milk worth drinking.

<video src="preview.mp4" controls width="720"></video>

[Watch the preview](preview.mp4)

- Drinking milk plays the Minecraft drinking sound.
- Finishing it removes your negative effects: bleeds, fresh wounds, fractures, pain, contusion, stun, tremor, tunnel vision, intoxication, radiation, tear gas, muscle pain and so on.

It works in raids and from the stash. In a raid you have to finish the drink: cancelling it cures nothing.

Milk does not restore destroyed limbs or lost health, end stimulator side effects, or fix being overweight, exhausted or dehydrated.

## Install

Extract `Calcium.zip` into your SPT folder.

The sound's volume can be changed in the configuration manager. To use another sound, replace `BepInEx\plugins\Calcium\minecraft-drinking.mp3` and keep the file name.

## Build

`dotnet build Calcium.slnx -c Release` writes `Calcium.zip` to this folder. If SPT is installed somewhere else, add `-p:SPTPath="D:\Your\SPT"`.
