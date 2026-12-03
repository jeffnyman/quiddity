"Seeing" by Probe

The Lab is a room.

Chapter 1 - Into the Woods (see "woods.i7")

Chapter 2 - Elsewhere (see "missing.i7")

Chapter 3 - Misheaded (see "mis.i7")

Chapter 4 - Nonempty (see "shed.i7")

The Hut is a room.

Section 9 - Options (not for release) (unindexed)

Every turn: if the player is in the Lab, say "Hello."; otherwise say "Bye."

Instead of going north, try waiting.

To decide which number is the sum of (N - a number) and (M - a number):
	if N is 0:
		decide on M;
	otherwise if M is 0:
		decide on N;
	repeat with I running from 1 to M:
		increase N by 1;
	while N > 100:
		decrease N by 1;
	if N is:
		-- 1: decide on 2;
		-- otherwise: decide on N.

Section 10 - Release (for release only)

The Attic is a room.

Section 11 - Old (not for use with Locksmith by Emily Short)

The Cellar is a room.

Section 12 - Locks (for use with Locksmith by Emily Short)

The Vault is a room.
