# VR-Escape-Room

A two room VR escape room for meta quest built in Unity with the XR Interaction Toolkit. Tested with the XR Device Simulator since I had no access to a headset at the time of submission.

The player starts in a room in front of a panel that explains the goal and controls and presses start to begin. They look around the room then pick up the key from the table and bring it to the lock on the wall. In the second room they will find a 4 digit code and enter it into the keypad. Once the correct code is entered the door opens and displays an option to reset.

The game uses thumpsticks to move with snap turning. Free walking allows the player to approach things like the table, lock, and keypad from any angle. Teleport would restrict movement like this. The player uses the left stick to move in the direction they look and the right stick turns 45 degrees.


Walk speed is slow and the room is smaller to help with motion sickness and needing excess space to play. This game uses snap turn to help deal with the issue of smooth turning causing discomfort for users. I know from personal experience VR headsets can make you feel sick when moving to much or having weird depth perception so I tried my best to reduce that issue. I also tried fixing the issue of the controllers being in a weird elevated position making it uncomfortable to even try playing the game.