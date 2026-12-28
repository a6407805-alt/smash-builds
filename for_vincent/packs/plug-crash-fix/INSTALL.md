# Toaster Knight crash fix

Stops a rare crash in the game itself: Toaster Knight's plug sometimes looks for a fighter who is not there. One small paste.

The "find" lines come from a rebuilt copy of version 2026.12.27.10, so names of local variables can differ from the real source. Look for the same place, not the same letters.

## 1. Small changes in the game's own files

### World.cs

**Toaster Knight's plug: `p.done` sometimes holds numbers that are not fighters**

Find (inside `private void StepPlug(`):
```csharp
foreach (int item in p.done)
{
```
Add after it:
```csharp
	if (item < 0 || item >= f.Count)
	{
		continue;
	}
```


## Check

Tested by putting only this into the clean game, building it and letting the computer play matches: no errors. LAN: everyone needs the same build.
