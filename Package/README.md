# MuchBetterTames Barrier Fix

Companion plugin for MuchBetterTames. Its stuck "hard reset" calls `RemoveAllStatusEffects`, which strips effects such as the Staff of Protection shield from tames before they expire. This plugin skips that call during the hard reset only; knocked-out recovery is unchanged.

Install on every client and the server that runs MuchBetterTames. If MuchBetterTames renames the patched methods, this plugin logs a warning and does nothing.
