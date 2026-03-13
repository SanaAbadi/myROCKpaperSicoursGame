# Rock Paper Scissors 🪨📄✂️

A simple Rock Paper Scissors game built with C# and Windows Forms (.NET).

## How to Play

- Click on the image of your choice (Rock, Paper, or Scissors)
- The computer will randomly pick its choice
- Your pick is highlighted in **green**, the computer's pick is highlighted in **red**
- A message will tell you if you won, lost, or drew

## Built With

- C#
- Windows Forms
- .NET

## How to Run

1. Clone the repository
2. Open `myROCKpaperSicoursGame.sln` in Visual Studio
3. Press **F5** to build and run

## Screenshots

> Add a screenshot of your game here

---

## Problems Faced & How They Were Fixed

### 1. `random` causing an error
`private Random random = new Random();` was placed inside the constructor instead of at the class level. Moving it outside the constructor fixed it.

### 2. Click events not working
The click methods were wired up in the designer but their bodies were empty — they weren't calling `PlayRound`. Adding `PlayRound("Rock", rock);` etc. inside each method fixed it.

### 3. No highlights showing
Setting `BackColor` on the PictureBox had no effect because the image covers the background. The fix was to use `BorderStyle.Fixed3D` for a border highlight, and wrap each PictureBox inside a Panel to get color highlights around the image.

### 4. `Color.Transparent` not resetting the panel color
Between rounds, the old highlight color was staying on the panel. `Color.Transparent` does not properly clear a Panel's color. Replacing it with `SystemColors.Control` reset it to the default background correctly.

### 5. Game bugging when player and computer pick the same
When both picked the same choice, the computer's color was overwriting the player's green highlight with red on the same panel. The fix was to only apply the computer's red highlight if the computer's PictureBox is different from the player's.

### 6. Couldn't click Rock
After wrapping the PictureBoxes in Panels, the Panel itself was intercepting the clicks before they reached the PictureBox. The fix was to add click events to the Panels as well, pointing to the same `PlayRound` method.

---

## Author

Sana
