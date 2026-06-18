# Tank Shooter
A top-down tank shooter game where the player (blue tank) fights against other three AI-state controlled tanks on a procedurally generated grid.

## Opening the game
Upon entering you are greeted by three different game modes:
- Play - the classic game mode where you fight against three other enemies
- Map Generator - a fun demo just to showcase how the map generates by chaning some parameters
- Path Finder - interactive demo to visualise and debug the A* algorithm implementation by controlling a tank with only a click

**Important note**: the game does not restart by itself. You have to manually go back to the menu and choose your preffered game mode, which resets everything.

## Controls
The menu includes them in the bottom-right corner, but here is a more readable format:

- **WASD** - move around
- **Mouse** - aim the cannon with your cursor
- **Left Click** - shoot a projectile
- **ESC** - toggle menu

## Enemy Behaviour
The tank AI has 4 states:
- Idle: stays in place; does not move
- Patrol: moves to a random location on the map after some time staying in Idle
- Seek: hunts an enemy after breaking direct line of sight in a 5-block radius (it can "see" through walls). If it goes out of the radius it returns back to Patrol
- Attack: shoots a projectile when it is in a direct line of sight with an enemy

Tank enemies can attack each other.

They navigate the game area using the A* pathfinding algorithm, using the Mannhatan distance as a heuristic function.

![Player fighting against the other tanks](media/enemy_and_controls.gif)

## Map Generator
Behind the scenes there is a 2D matrix with values from 0.0 to 1.0. For each cell there is a solid block if it goes past the threshold, or empty space otherwise.

The parameters are as follow:
- Threshold - every cell with a calculated value bigger than the threshold is a solid block
- Base Weight - the initial value of each cell
- Clustering - how grouped or sparse are the solid blocks
- Straightness - how flat or uneven are the surfaces of solid block structures
- Error Interval - summing the current cell with a value from `[-x/2 , x/2]`, where `x` is the error interval; adds randomness

![Generating some maps and changing the clustering](media/map_generation.gif)

## Path Finder Visualiser
If you are interested to see how enemy tanks navigate around the map, you are free to "play" the Path Finder game mode.

Here, you control a yellow tank by clicking your cursor on an empty cell. Its path is a trail of blue squares. You can even change its path while it is still moving.

![Player controlling a tank and visualising its path](media/path_finder.gif)

## Personal Notes
I am quite happy of how this project turned out. Of course, some things can be made better. For example enemy tanks sometimes stay in long standoffs while attacking each-other because projectiles are colliding with each other. Or I could have used a version control system before even touching any kind of code. But I did appreciate the progress nonetheless.

One of my favorite features is the mechanism for procedurally generating a binary matrix which resides in `MapMatrix.cs`. The separation of concerns and the lack of dependency (aside from Unity's RNG) made me appreciate clean and flexible code.